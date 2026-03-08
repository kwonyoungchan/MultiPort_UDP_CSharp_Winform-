namespace UdpTestApp
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.NumericUpDown nudPortCount;

        private void InitializeComponent()
        {
            this.btnStart = new System.Windows.Forms.Button();
            this.nudPortCount = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudPortCount)).BeginInit();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(120, 10);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "서버 시작";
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
            // ServerForm
            // 
            this.ClientSize = new System.Drawing.Size(624, 361);
            this.Controls.Add(this.nudPortCount);
            this.Controls.Add(this.btnStart);
            this.Name = "ServerForm";
            this.Text = "서버 모니터링";
            ((System.ComponentModel.ISupportInitialize)(this.nudPortCount)).EndInit();
            this.ResumeLayout(false);

        }
    }
}