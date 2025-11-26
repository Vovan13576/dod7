namespace OOP_Demo_Custom
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            buttonStart = new Button();
            buttonStop = new Button();
            labelPlan = new Label();
            labelLog = new Label();
            SuspendLayout();
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(12, 12);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(100, 35);
            buttonStart.TabIndex = 0;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(120, 12);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(100, 35);
            buttonStop.TabIndex = 1;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // labelPlan
            // 
            labelPlan.BorderStyle = BorderStyle.FixedSingle;
            labelPlan.Location = new Point(12, 60);
            labelPlan.Name = "labelPlan";
            labelPlan.Size = new Size(380, 200);
            labelPlan.TabIndex = 2;
            // 
            // labelLog
            // 
            labelLog.BorderStyle = BorderStyle.FixedSingle;
            labelLog.Location = new Point(12, 270);
            labelLog.Name = "labelLog";
            labelLog.Size = new Size(380, 220);
            labelLog.TabIndex = 3;
            // 
            // Form1
            // 
            ClientSize = new Size(410, 520);
            Controls.Add(buttonStart);
            Controls.Add(buttonStop);
            Controls.Add(labelPlan);
            Controls.Add(labelLog);
            Name = "Form1";
            Text = "ПВЄ OOP Demonstration";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.Label labelPlan;
        private System.Windows.Forms.Label labelLog;
    }
}
