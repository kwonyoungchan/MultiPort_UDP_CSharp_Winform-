namespace UdpTestApp
{
    partial class PortDetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI 컨트롤 선언
        private System.Windows.Forms.TreeView treeViewData;
        private System.Windows.Forms.Timer timerUpdate;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.treeViewData = new System.Windows.Forms.TreeView();
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // treeViewData
            // 
            this.treeViewData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewData.Font = new System.Drawing.Font("Consolas", 11.25F);
            this.treeViewData.Location = new System.Drawing.Point(0, 0);
            this.treeViewData.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewData.Name = "treeViewData";
            this.treeViewData.Size = new System.Drawing.Size(334, 289);
            this.treeViewData.TabIndex = 0;
            // 
            // timerUpdate
            // 
            this.timerUpdate.Interval = 1000;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);
            // 
            // PortDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 289);
            this.Controls.Add(this.treeViewData);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "PortDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "포트 상세 모니터링";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PortDetailForm_FormClosing);
            this.Load += new System.EventHandler(this.PortDetailForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
    }
}