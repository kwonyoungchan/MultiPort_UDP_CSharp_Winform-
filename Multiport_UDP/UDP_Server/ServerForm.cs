using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UdpTestApp
{
    public partial class ServerForm : Form
    {
        private ServerDataManager _dataManager = new ServerDataManager();
        private int _basePort = 50000;
        private bool _isRunning = false;

        // 포트별 버튼을 관리하기 위한 딕셔너리
        private Dictionary<int, Button> _portButtons = new Dictionary<int, Button>();

        // 버튼들을 담을 컨테이너 (자동 정렬)
        private FlowLayoutPanel _flowLayoutPanel;

        private System.Windows.Forms.Timer _colorUpdateTimer;
        private ConcurrentDictionary<int, bool> _receiveFlags = new ConcurrentDictionary<int, bool>();

        public ServerForm()
        {
            InitializeComponent();
            SetupUI();

            // 개별 호출 대신 100ms마다 한 번씩 모든 버튼 상태를 체크하여 색상 변경
            _colorUpdateTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _colorUpdateTimer.Tick += (s, e) => {
                foreach (var item in _receiveFlags)
                {
                    if (item.Value && _portButtons.TryGetValue(item.Key, out Button btn))
                    {
                        if (btn.BackColor != Color.LightGreen) btn.BackColor = Color.LightGreen;
                    }
                }
            };
            _colorUpdateTimer.Start();
        }

        private void SetupUI()
        {
            // FlowLayoutPanel 초기화 (상단 버튼 영역인 50px 아래부터 배치)
            _flowLayoutPanel = new FlowLayoutPanel
            {
                Location = new System.Drawing.Point(0, 50), // 상단 여백 확보
                Width = this.ClientSize.Width,
                Height = this.ClientSize.Height - 50,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                Padding = new Padding(10),
                BackColor = Color.WhiteSmoke // 버튼들과 구분되도록 배경색 살짝 추가
            };

            this.Controls.Add(_flowLayoutPanel);

            // 패널을 맨 뒤로 보내어 혹시 모를 겹침 현상을 방지합니다.
            _flowLayoutPanel.SendToBack();
        }
        private System.Windows.Forms.Timer _uiRefreshTimer;
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;
            int portCount = (int)nudPortCount.Value;
            _isRunning = true;
            btnStart.Enabled = false;

            for (int i = 0; i < portCount; i++)
            {
                int port = _basePort + i;
                CreatePortButton(port);
                StartListening(port);
            }
            // UI 업데이트 전용 타이머 (200ms 정도가 적당합니다)
            _uiRefreshTimer = new System.Windows.Forms.Timer { Interval = 200 };
            _uiRefreshTimer.Tick += (s, ev) => RefreshUIStatus();
            _uiRefreshTimer.Start();
        }

        // 1.1 n개의 포트 수 만큼 UI 버튼 배치
        private void CreatePortButton(int port)
        {
            Button btn = new Button
            {
                Text = $"Port\n{port}",
                Tag = port, // 버튼에 포트 번호 저장
                Width = 80,
                Height = 80,
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("맑은 고딕", 10, FontStyle.Bold)
            };

            btn.Click += PortButton_Click;
            _portButtons[port] = btn;
            _flowLayoutPanel.Controls.Add(btn);
        }

        private void StartListening(int port)
        {
            // Task.Run을 통해 통신 무한 루프를 UI 스레드와 완전히 분리합니다.
            Task.Run(async () =>
            {
                using (UdpClient server = new UdpClient(port))
                {
                    while (_isRunning)
                    {
                        try
                        {
                            var result = await server.ReceiveAsync().ConfigureAwait(false);

                            // 데이터 저장은 스레드 안전한 DataManager가 처리 (UI 간섭 NO)
                            _dataManager.ProcessAndStore(result.Buffer, port);

                            // 에코 전송 (UI Context 복귀 차단)
                            await server.SendAsync(result.Buffer, result.Buffer.Length, result.RemoteEndPoint).ConfigureAwait(false);
                        }
                        catch { break; }
                    }
                }
            });
        }
        private void RefreshUIStatus()
        {
            // 타이머에 의해 0.2초마다 한 번씩만 실행됨 (메시지 큐 폭주 방지)
            foreach (var port in _portButtons.Keys)
            {
                // DataManager에 해당 포트 데이터가 있는지 확인만 함
                if (_dataManager.GetPacket(port) != null)
                {
                    if (_portButtons[port].BackColor != Color.LightGreen)
                        _portButtons[port].BackColor = Color.LightGreen;
                }
            }
        }
        // 1.3 녹색이 된 버튼을 누르면 subform 팝업
        private void PortButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.BackColor != Color.LightGreen)
            {
                MessageBox.Show("아직 데이터를 수신하지 않은 포트입니다.", "알림");
                return;
            }

            int port = (int)btn.Tag;

            // SubForm(PortDetailForm) 생성 및 전시
            PortDetailForm subForm = new PortDetailForm(_dataManager, port);
            subForm.Show();
        }
    }
}