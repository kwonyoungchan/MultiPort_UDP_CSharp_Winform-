using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UdpTestApp
{
    public partial class ClientForm : Form
    {
        private ClientDataManager _dataManager = new ClientDataManager();
        private int _baseServerPort = 50000;
        private bool _isRunning = false;

        // ⭐ Windows UDP 통신 시 발생하는 10054 (Connection Reset) 에러 무시를 위한 상수
        private const int SIO_UDP_CONNRESET = -1744830452;

        public ClientForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;
            int portCount = (int)nudPortCount.Value;
            _isRunning = true;
            btnStart.Enabled = false;

            for (int i = 0; i < portCount; i++)
            {
                StartClientTask(_baseServerPort + i);
            }
        }

        private void StartClientTask(int targetPort)
        {
            UdpClient client = new UdpClient(0);
            IPEndPoint targetEp = new IPEndPoint(IPAddress.Loopback, targetPort);
            Random rand = new Random();

            // =========================================================
            // 1. 수신 및 검증 스레드 (비동기 유지)
            // 수신은 들어오는 즉시 처리하면 되므로 기존 비동기 방식을 유지합니다.
            // =========================================================
            _ = Task.Run(async () =>
            {
                while (_isRunning)
                {
                    try
                    {
                        var result = await client.ReceiveAsync().ConfigureAwait(false);
                        string validationResult = _dataManager.ValidateEcho(result.Buffer, out int msgId);

                        // 초당 수십~수백 번의 로그를 찍으면 UI가 뻗으므로, 수신 로그는 필요할 때만 켜세요.
                        Log($"[수신] Port:{targetPort} | ID:{msgId} | {validationResult}");
                    }
                    catch (SocketException se) when (se.SocketErrorCode == SocketError.ConnectionReset) { continue; }
                    catch (ObjectDisposedException) { break; }
                    catch { /* 기타 예외 무시 */ }
                }
            });

            // =========================================================
            // 2. ⭐ 정밀 주파수(Hz) 송신 전용 스레드 (동기 방식)
            // =========================================================
            int targetHz = 50; // 예: 50Hz (초당 50번 전송)
            double targetIntervalMs = 1000.0 / targetHz; // 50Hz = 20ms 주기

            Thread sendThread = new Thread(() =>
            {
                // 고해상도 타이머 (CPU 틱 카운터 사용)
                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

                while (_isRunning)
                {
                    sw.Restart(); // 타이머 시작

                    try
                    {
                        int msgCode = rand.Next(1, 5);
                        byte[] packet = _dataManager.GenerateAndStorePacket(msgCode);

                        //비동기(SendAsync)가 아닌 동기식(Send)으로 즉각 전송!
                        client.Send(packet, packet.Length, targetEp);
                    }
                    catch (Exception ex)
                    {
                        Log($"[송신 에러] Target:{targetPort} | {ex.Message}");
                    }

                    // --- 핵심: 정밀 대기 (Precision Wait) 로직 ---
                    while (sw.Elapsed.TotalMilliseconds < targetIntervalMs)
                    {
                        double remainingMs = targetIntervalMs - sw.Elapsed.TotalMilliseconds;

                        if (remainingMs > 5.0) // 2ms에서 5ms로 상향 조정하여 더 여유롭게 Sleep
                        {
                            Thread.Sleep(1);
                        }
                        else if (remainingMs > 0.5) // 아주 짧은 시간만 SpinWait
                        {
                            Thread.SpinWait(100);
                        }
                        // 아주 미세한 시간은 Yield를 통해 다른 스레드(UI 등)에게 순서를 양보
                        else
                        {
                            Thread.Yield();
                        }
                    }
                }
            });

            // 스레드 우선순위를 최고로 올려서 윈도우 스케줄러가 절대 방해하지 못하게 설정
            sendThread.Priority = ThreadPriority.Highest;
            sendThread.IsBackground = true; // 메인 프로그램 종료 시 같이 죽도록 설정
            sendThread.Start();
        }
        // 송신/수신 스레드에서 안전하게 로그를 담아둘 보관함
        private ConcurrentQueue<string> _logBuffer = new ConcurrentQueue<string>();
        private System.Windows.Forms.Timer _logFlushTimer;
        private void Log(string msg)
        {
            // 큐에 로그 메시지 추가 (UI 스레드 간섭 없음)
            _logBuffer.Enqueue($"[{DateTime.Now:HH:mm:ss.fff}] {msg}");
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            // 생성자 또는 Setup 로직에 추가
            _logFlushTimer = new System.Windows.Forms.Timer { Interval = 100 }; // 200ms 주기가 적당합니다.
            _logFlushTimer.Tick += (s, evt) => { 
                if (_logBuffer.IsEmpty) return;

                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                // 현재 큐에 쌓인 모든 로그를 하나의 문자열로 합침
                while (_logBuffer.TryDequeue(out string message))
                {
                    sb.AppendLine(message);
                }

                // UI 업데이트 (단 한 번의 접근으로 수십 개의 로그 처리)
                rtbLog.AppendText(sb.ToString());

                // 로그가 너무 많아지면 성능 저하 방지를 위해 오래된 텍스트 삭제 (선택 사항)
                if (rtbLog.TextLength > 10000) rtbLog.Clear();

                rtbLog.ScrollToCaret();
            };
            _logFlushTimer.Start();
        }
    }
}