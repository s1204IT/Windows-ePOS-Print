namespace ePOS_Print
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            ipAddr = new TextBox();
            devId = new TextBox();
            ipAddr_label = new Label();
            devId_label = new Label();
            xml = new TextBox();
            xml_label = new Label();
            send = new Button();
            SuspendLayout();
            // 
            // ipAddr
            // 
            ipAddr.Font = new Font("Yu Gothic UI", 14F);
            ipAddr.Location = new Point(102, 28);
            ipAddr.Name = "ipAddr";
            ipAddr.PlaceholderText = "192.168.x.xx";
            ipAddr.Size = new Size(404, 32);
            ipAddr.TabIndex = 0;
            // 
            // devId
            // 
            devId.Font = new Font("Yu Gothic UI", 14F);
            devId.Location = new Point(104, 80);
            devId.Name = "devId";
            devId.PlaceholderText = "local_printer";
            devId.Size = new Size(402, 32);
            devId.TabIndex = 1;
            devId.Text = "local_printer";
            // 
            // ipAddr_label
            // 
            ipAddr_label.AutoSize = true;
            ipAddr_label.Font = new Font("Yu Gothic UI", 14F);
            ipAddr_label.Location = new Point(12, 31);
            ipAddr_label.Name = "ipAddr_label";
            ipAddr_label.Size = new Size(84, 25);
            ipAddr_label.TabIndex = 2;
            ipAddr_label.Text = "IPアドレス";
            // 
            // devId_label
            // 
            devId_label.AutoSize = true;
            devId_label.Font = new Font("Yu Gothic UI", 14F);
            devId_label.Location = new Point(12, 83);
            devId_label.Name = "devId_label";
            devId_label.Size = new Size(86, 25);
            devId_label.TabIndex = 3;
            devId_label.Text = "デバイスID";
            // 
            // xml
            // 
            xml.Font = new Font("Yu Gothic UI", 10F);
            xml.Location = new Point(104, 136);
            xml.Multiline = true;
            xml.Name = "xml";
            xml.PlaceholderText = "<epos-print xmlns='http://www.epson-pos.com/schemas/2011/03/epos-print'>";
            xml.Size = new Size(402, 212);
            xml.TabIndex = 4;
            xml.Text = resources.GetString("xml.Text");
            // 
            // xml_label
            // 
            xml_label.AutoSize = true;
            xml_label.Font = new Font("Yu Gothic UI", 14F);
            xml_label.Location = new Point(26, 223);
            xml_label.Name = "xml_label";
            xml_label.Size = new Size(49, 25);
            xml_label.TabIndex = 5;
            xml_label.Text = "XML";
            // 
            // send
            // 
            send.Font = new Font("Yu Gothic UI", 21F);
            send.Location = new Point(219, 377);
            send.Name = "send";
            send.Size = new Size(99, 47);
            send.TabIndex = 6;
            send.Text = "送信";
            send.UseVisualStyleBackColor = true;
            send.Click += send_Click;
            // 
            // Form1
            // 
            AcceptButton = send;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(541, 436);
            Controls.Add(send);
            Controls.Add(xml_label);
            Controls.Add(xml);
            Controls.Add(devId_label);
            Controls.Add(ipAddr_label);
            Controls.Add(devId);
            Controls.Add(ipAddr);
            Name = "Form1";
            Text = "ePOS-Print";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ipAddr;
        private TextBox devId;
        private Label ipAddr_label;
        private Label devId_label;
        private TextBox xml;
        private Label xml_label;
        private Button send;
    }
}
