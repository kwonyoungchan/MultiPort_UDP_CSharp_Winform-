using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace UdpTestApp
{
    // ==========================================
    // 1. UI 모니터링용 데이터 모델 (컬럼 분리)
    // ==========================================
    public class PacketInfo
    {
        public int Port { get; set; }
        public int Id { get; set; }
        public int MsgCode { get; set; }
        public int Length { get; set; }
        public string D1 { get; set; } = "-";
        public string D2 { get; set; } = "-";
        public string D3 { get; set; } = "-";
        public string D4 { get; set; } = "-";
        public string D5 { get; set; } = "-";
        public string D6 { get; set; } = "-";
        public string Status { get; set; } = "OK";
        public DateTime ReceiveTime { get; set; }
    }

    // ==========================================
    // 2. 관리자 클래스 (서버 & 클라이언트)
    // ==========================================
    public class ServerDataManager
    {
        private ConcurrentDictionary<int, PacketInfo> _latestData = new ConcurrentDictionary<int, PacketInfo>();

        public PacketInfo ProcessAndStore(byte[] rawData, int port)
        {
            PacketInfo packet = PacketParser.Parse(rawData);
            packet.Port = port;
            packet.ReceiveTime = DateTime.Now;
            _latestData[port] = packet; // UI 전시용 최신 데이터 갱신
            return packet;
        }

        public System.Collections.Generic.List<PacketInfo> GetSnapshot()
        {
            return _latestData.Values.OrderBy(p => p.Port).ToList();
        }
        public PacketInfo GetPacket(int port)
        {
            if (_latestData.TryGetValue(port, out PacketInfo info))
                return info;
            return null;
        }
    }

    public class ClientDataManager
    {
        private ConcurrentDictionary<int, byte[]> _sentCache = new ConcurrentDictionary<int, byte[]>();
        private int _msgIdCounter = 0;

        public byte[] GenerateAndStorePacket(int msgCode)
        {
            int id = Interlocked.Increment(ref _msgIdCounter);
            byte[] packet = PacketParser.CreatePacket(id, msgCode);
            _sentCache[id] = packet; // 에코 검증을 위해 원본 패킷(빅 엔디안) 복사본 저장
            return packet;
        }

        public string ValidateEcho(byte[] receivedData, out int id)
        {
            id = EndianHelper.ToInt32(receivedData, 0); // 헤더의 ID 추출
            if (_sentCache.TryRemove(id, out byte[] sentData))
            {
                return sentData.SequenceEqual(receivedData) ? "유효함(일치)" : "데이터 오염(불일치)";
            }
            return "캐시 누락(알 수 없는 ID)";
        }
    }

    // ==========================================
    // 3. 통신 규격 구조체 (Pack = 8 적용)
    // ==========================================
    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    public struct MsgHeader
    {
        public int Id;
        public int MsgCode;
        public int MsgLength;

        public static MsgHeader Parse(byte[] data, ref int offset)
        {
            MsgHeader h = new MsgHeader();
            h.Id = EndianHelper.ToInt32(data, offset); offset += 4;
            h.MsgCode = EndianHelper.ToInt32(data, offset); offset += 4;
            h.MsgLength = EndianHelper.ToInt32(data, offset); offset += 4;
            return h;
        }

        public byte[] ToBytes() => EndianHelper.CombineBytes(
            EndianHelper.GetBytes(Id), EndianHelper.GetBytes(MsgCode), EndianHelper.GetBytes(MsgLength));
    }

    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    public struct Body1
    {
        public short D1; public int D2; public long D3; public byte D4; public float D5; public double D6;

        public static Body1 Parse(byte[] data, ref int offset)
        {
            Body1 b = new Body1();
            b.D1 = EndianHelper.ToInt16(data, offset); offset += 2;
            b.D2 = EndianHelper.ToInt32(data, offset); offset += 4;
            b.D3 = EndianHelper.ToInt64(data, offset); offset += 8;
            b.D4 = data[offset]; offset += 1;
            b.D5 = EndianHelper.ToSingle(data, offset); offset += 4;
            b.D6 = EndianHelper.ToDouble(data, offset); offset += 8;
            return b;
        }

        public byte[] ToBytes() => EndianHelper.CombineBytes(
            EndianHelper.GetBytes(D1), EndianHelper.GetBytes(D2), EndianHelper.GetBytes(D3),
            new byte[] { D4 }, EndianHelper.GetBytes(D5), EndianHelper.GetBytes(D6));
    }

    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    public struct Body2
    {
        public int D1; public float D2;

        public static Body2 Parse(byte[] data, ref int offset)
        {
            Body2 b = new Body2();
            b.D1 = EndianHelper.ToInt32(data, offset); offset += 4;
            b.D2 = EndianHelper.ToSingle(data, offset); offset += 4;
            return b;
        }

        public byte[] ToBytes() => EndianHelper.CombineBytes(
            EndianHelper.GetBytes(D1), EndianHelper.GetBytes(D2));
    }

    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    public struct Body3
    {
        public long D1; public double D2;

        public static Body3 Parse(byte[] data, ref int offset)
        {
            Body3 b = new Body3();
            b.D1 = EndianHelper.ToInt64(data, offset); offset += 8;
            b.D2 = EndianHelper.ToDouble(data, offset); offset += 8;
            return b;
        }

        public byte[] ToBytes() => EndianHelper.CombineBytes(
            EndianHelper.GetBytes(D1), EndianHelper.GetBytes(D2));
    }

    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    public struct Body4
    {
        public short D1; public byte D2;

        public static Body4 Parse(byte[] data, ref int offset)
        {
            Body4 b = new Body4();
            b.D1 = EndianHelper.ToInt16(data, offset); offset += 2;
            b.D2 = data[offset]; offset += 1;
            return b;
        }

        public byte[] ToBytes() => EndianHelper.CombineBytes(
            EndianHelper.GetBytes(D1), new byte[] { D2 });
    }

    // ==========================================
    // 4. 패킷 파서 및 엔디안 헬퍼 (빅 엔디안 수동 제어)
    // ==========================================
    public static class PacketParser
    {
        public static byte[] CreatePacket(int id, int msgCode)
        {
            byte[] bodyBytes = new byte[0];

            switch (msgCode)
            {
                case 1:
                    bodyBytes = new Body1 { D1 = 10, D2 = 20, D3 = 30, D4 = 40, D5 = 50.5f, D6 = 60.6d }.ToBytes();
                    break;
                case 2:
                    bodyBytes = new Body2 { D1 = 100, D2 = 200.2f }.ToBytes();
                    break;
                case 3:
                    bodyBytes = new Body3 { D1 = 300, D2 = 400.4d }.ToBytes();
                    break;
                case 4:
                    bodyBytes = new Body4 { D1 = 500, D2 = 255 }.ToBytes();
                    break;
                default:
                    throw new ArgumentException($"알 수 없는 MsgCode: {msgCode}");
            }

            MsgHeader header = new MsgHeader { Id = id, MsgCode = msgCode, MsgLength = bodyBytes.Length };
            return EndianHelper.CombineBytes(header.ToBytes(), bodyBytes);
        }

        public static PacketInfo Parse(byte[] data)
        {
            if (data == null || data.Length < 12)
                return new PacketInfo { Status = "Invalid Packet (Too Short)" };

            int offset = 0;
            MsgHeader header = MsgHeader.Parse(data, ref offset);
            PacketInfo info = new PacketInfo { Id = header.Id, MsgCode = header.MsgCode, Length = header.MsgLength };

            try
            {
                switch (header.MsgCode)
                {
                    case 1:
                        if (data.Length >= offset + 27)
                        {
                            Body1 b1 = Body1.Parse(data, ref offset);
                            info.D1 = b1.D1.ToString(); info.D2 = b1.D2.ToString(); info.D3 = b1.D3.ToString();
                            info.D4 = b1.D4.ToString(); info.D5 = b1.D5.ToString("F1"); info.D6 = b1.D6.ToString("F1");
                        }
                        else info.Status = "Length Error (Body1)";
                        break;
                    case 2:
                        if (data.Length >= offset + 8)
                        {
                            Body2 b2 = Body2.Parse(data, ref offset);
                            info.D1 = b2.D1.ToString(); info.D2 = b2.D2.ToString("F1");
                        }
                        else info.Status = "Length Error (Body2)";
                        break;
                    case 3:
                        if (data.Length >= offset + 16)
                        {
                            Body3 b3 = Body3.Parse(data, ref offset);
                            info.D1 = b3.D1.ToString(); info.D2 = b3.D2.ToString("F1");
                        }
                        else info.Status = "Length Error (Body3)";
                        break;
                    case 4:
                        if (data.Length >= offset + 3)
                        {
                            Body4 b4 = Body4.Parse(data, ref offset);
                            info.D1 = b4.D1.ToString(); info.D2 = b4.D2.ToString();
                        }
                        else info.Status = "Length Error (Body4)";
                        break;
                    default:
                        info.Status = $"Unknown Code: {header.MsgCode} [{BitConverter.ToString(data.Take(Math.Min(12, data.Length)).ToArray())}]";
                        break;
                }
            }
            catch (Exception ex)
            {
                info.Status = $"Parse Error: {ex.Message}";
            }

            return info;
        }
    }

    public static class EndianHelper
    {
        private static byte[] CheckReverse(byte[] bytes) { if (BitConverter.IsLittleEndian) Array.Reverse(bytes); return bytes; }

        // 데이터 조합 유틸리티
        public static byte[] CombineBytes(params byte[][] arrays)
        {
            byte[] rv = new byte[arrays.Sum(a => a.Length)];
            int offset = 0;
            foreach (byte[] array in arrays) { Buffer.BlockCopy(array, 0, rv, offset, array.Length); offset += array.Length; }
            return rv;
        }

        // To Big-Endian (송신용)
        public static byte[] GetBytes(short value) => CheckReverse(BitConverter.GetBytes(value));
        public static byte[] GetBytes(int value) => CheckReverse(BitConverter.GetBytes(value));
        public static byte[] GetBytes(long value) => CheckReverse(BitConverter.GetBytes(value));
        public static byte[] GetBytes(float value) => CheckReverse(BitConverter.GetBytes(value));
        public static byte[] GetBytes(double value) => CheckReverse(BitConverter.GetBytes(value));

        // From Big-Endian (수신용)
        public static short ToInt16(byte[] data, int offset) { byte[] temp = new byte[2]; Buffer.BlockCopy(data, offset, temp, 0, 2); return BitConverter.ToInt16(CheckReverse(temp), 0); }
        public static int ToInt32(byte[] data, int offset) { byte[] temp = new byte[4]; Buffer.BlockCopy(data, offset, temp, 0, 4); return BitConverter.ToInt32(CheckReverse(temp), 0); }
        public static long ToInt64(byte[] data, int offset) { byte[] temp = new byte[8]; Buffer.BlockCopy(data, offset, temp, 0, 8); return BitConverter.ToInt64(CheckReverse(temp), 0); }
        public static float ToSingle(byte[] data, int offset) { byte[] temp = new byte[4]; Buffer.BlockCopy(data, offset, temp, 0, 4); return BitConverter.ToSingle(CheckReverse(temp), 0); }
        public static double ToDouble(byte[] data, int offset) { byte[] temp = new byte[8]; Buffer.BlockCopy(data, offset, temp, 0, 8); return BitConverter.ToDouble(CheckReverse(temp), 0); }
    }
}