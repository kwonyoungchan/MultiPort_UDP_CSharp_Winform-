using System;
using System.Windows.Forms;

namespace UdpTestApp
{
    internal static class Program
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // UI 스타일 및 렌더링 기본 설정
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. 서버 폼을 먼저 메모리에 생성하고 독립된 창으로 띄웁니다.
            ServerForm serverForm = new ServerForm();
            serverForm.StartPosition = FormStartPosition.Manual;
            serverForm.Location = new System.Drawing.Point(100, 100); // 화면 좌측 배치
            serverForm.Show();

            // 2. 클라이언트 폼을 생성합니다.
            ClientForm clientForm = new ClientForm();
            clientForm.StartPosition = FormStartPosition.Manual;
            clientForm.Location = new System.Drawing.Point(750, 100); // 화면 우측 배치

            // 3. 클라이언트 폼을 메인 애플리케이션 루프(Event Loop)로 실행합니다.
            // 주의: 메인 루프인 클라이언트 창을 닫으면 프로그램 전체(서버 포함)가 종료됩니다.
            Application.Run(clientForm);
        }
    }
}