namespace UdpTestApp
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.NumericUpDown nudPortCount;

        private void InitializeComponent()
        {
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.nudPortCount = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudPortCount)).BeginInit();
            this.SuspendLayout();
            // 
            // rtbLog
            // 
            this.rtbLog.Location = new System.Drawing.Point(12, 45);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(600, 300);
            this.rtbLog.TabIndex = 0;
            this.rtbLog.Text = "";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(120, 10);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "클라이언트 시작";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // nudPortCount
            // 
            this.nudPortCount.Location = new System.Drawing.Point(12, 12);
            this.nudPortCount.Name = "nudPortCount";
            this.nudPortCount.Size = new System.Drawing.Size(120, 21);
            this.nudPortCount.TabIndex = 1;
            this.nudPortCount.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // ClientForm
            // 
            this.ClientSize = new System.Drawing.Size(624, 361);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.nudPortCount);
            this.Controls.Add(this.btnStart);
            this.Name = "ClientForm";
            this.Text = "클라이언트 송수신";
            this.Load += new System.EventHandler(this.ClientForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPortCount)).EndInit();
            this.ResumeLayout(false);

        }
    }
}