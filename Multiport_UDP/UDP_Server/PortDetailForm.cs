using System;
using System.Windows.Forms;

namespace UdpTestApp
{
    public partial class PortDetailForm : Form
    {
        private ServerDataManager _dataManager;
        private int _targetPort;

        public PortDetailForm(ServerDataManager dataManager, int port)
        {
            // Designer.cs에 정의된 컨트롤과 UI 세팅을 불러옵니다.
            InitializeComponent();

            _dataManager = dataManager;
            _targetPort = port;
        }
        // 1. 처음 한 번만 트리의 구조(뼈대)를 생성합니다.
        private void InitTreeNodes()
        {
            treeViewData.BeginUpdate();
            treeViewData.Nodes.Clear();

            // packHeader 노드 및 하위 더미 노드 생성
            TreeNode headerNode = new TreeNode("packHeader");
            headerNode.Nodes.Add("Id       : -"); // Index 0
            headerNode.Nodes.Add("MsgCode  : -"); // Index 1
            headerNode.Nodes.Add("Length   : -"); // Index 2
            headerNode.Nodes.Add("Time     : -"); // Index 3

            // body 노드 및 하위 더미 노드 생성
            TreeNode bodyNode = new TreeNode("body");
            bodyNode.Nodes.Add("D1 : -"); // Index 0
            bodyNode.Nodes.Add("D2 : -"); // Index 1
            bodyNode.Nodes.Add("D3 : -"); // Index 2
            bodyNode.Nodes.Add("D4 : -"); // Index 3
            bodyNode.Nodes.Add("D5 : -"); // Index 4
            bodyNode.Nodes.Add("D6 : -"); // Index 5
            bodyNode.Nodes.Add("Status : OK"); // Index 6

            treeViewData.Nodes.Add(headerNode);
            treeViewData.Nodes.Add(bodyNode);

            treeViewData.ExpandAll();
            treeViewData.EndUpdate();
        }

        // 2. 새로운 데이터가 들어오면 기존 노드의 Text만 교체합니다.
        private void UpdateNodeValues(PacketInfo info)
        {
            treeViewData.BeginUpdate();

            // 1 Depth: packHeader (Nodes[0]) 업데이트
            var header = treeViewData.Nodes[0];
            header.Nodes[0].Text = $"Id       : {info.Id}";
            header.Nodes[1].Text = $"MsgCode  : {info.MsgCode}";
            header.Nodes[2].Text = $"Length   : {info.Length}";
            header.Nodes[3].Text = $"Time     : {info.ReceiveTime:HH:mm:ss.fff}";

            // 1 Depth: body (Nodes[1]) 업데이트
            var body = treeViewData.Nodes[1];
            body.Nodes[0].Text = $"D1 : {info.D1}";
            body.Nodes[1].Text = $"D2 : {info.D2}";
            body.Nodes[2].Text = $"D3 : {info.D3}";
            body.Nodes[3].Text = $"D4 : {info.D4}";
            body.Nodes[4].Text = $"D5 : {info.D5}";
            body.Nodes[5].Text = $"D6 : {info.D6}";
            body.Nodes[6].Text = $"Status : {info.Status}";

            treeViewData.EndUpdate();
        }

        // 폼이 화면에 로드될 때 실행되는 이벤트
        private void PortDetailForm_Load(object sender, EventArgs e)
        {
            this.Text = $"포트 {_targetPort} 상세 모니터링";
            timerUpdate.Interval = 100;
            timerUpdate.Start(); // 데이터 갱신 타이머 시작
        }

        // (추가) 가장 마지막에 화면에 띄운 패킷의 ID를 기억
        private int _lastMessageId = -1;

        private void timerUpdate_Tick(object sender, EventArgs e)
        {
            PacketInfo info = _dataManager.GetPacket(_targetPort);
            if (info == null || info.Id == _lastMessageId) return;
            _lastMessageId = info.Id;

            // 트리 전체를 지우지 않고 값만 업데이트하는 방식
            if (treeViewData.Nodes.Count == 0)
            {
                InitTreeNodes(); // 처음 한 번만 구조 생성
            }

            UpdateNodeValues(info);
        }


        // 폼이 닫힐 때 백그라운드에서 타이머가 계속 도는 것을 방지
        private void PortDetailForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerUpdate.Stop();
        }
    }
}