namespace SocketServer
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_Start = new System.Windows.Forms.Button();
            this.btn_StopListen = new System.Windows.Forms.Button();
            this.btn_Select = new System.Windows.Forms.Button();
            this.btn_Send = new System.Windows.Forms.Button();
            this.btn_SendFlie = new System.Windows.Forms.Button();
            this.txt_IP = new System.Windows.Forms.TextBox();
            this.txt_Port = new System.Windows.Forms.TextBox();
            this.txt_Log = new System.Windows.Forms.TextBox();
            this.cmb_Socket = new System.Windows.Forms.ComboBox();
            this.txt_FilePath = new System.Windows.Forms.TextBox();
            this.txt_Msg = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btn_Start
            // 
            this.btn_Start.Location = new System.Drawing.Point(372, 12);
            this.btn_Start.Name = "btn_Start";
            this.btn_Start.Size = new System.Drawing.Size(103, 30);
            this.btn_Start.TabIndex = 0;
            this.btn_Start.Text = "开始监听";
            this.btn_Start.UseVisualStyleBackColor = true;
            this.btn_Start.Click += new System.EventHandler(this.btn_Start_Click);
            // 
            // btn_StopListen
            // 
            this.btn_StopListen.Location = new System.Drawing.Point(501, 12);
            this.btn_StopListen.Name = "btn_StopListen";
            this.btn_StopListen.Size = new System.Drawing.Size(90, 30);
            this.btn_StopListen.TabIndex = 1;
            this.btn_StopListen.Text = "停止监听";
            this.btn_StopListen.UseVisualStyleBackColor = true;
            this.btn_StopListen.Click += new System.EventHandler(this.btn_StopListen_Click);
            // 
            // btn_Select
            // 
            this.btn_Select.Location = new System.Drawing.Point(505, 353);
            this.btn_Select.Name = "btn_Select";
            this.btn_Select.Size = new System.Drawing.Size(98, 41);
            this.btn_Select.TabIndex = 2;
            this.btn_Select.Text = "选择";
            this.btn_Select.UseVisualStyleBackColor = true;
            this.btn_Select.Click += new System.EventHandler(this.btn_Select_Click);
            // 
            // btn_Send
            // 
            this.btn_Send.Location = new System.Drawing.Point(505, 400);
            this.btn_Send.Name = "btn_Send";
            this.btn_Send.Size = new System.Drawing.Size(97, 38);
            this.btn_Send.TabIndex = 3;
            this.btn_Send.Text = "发送消息";
            this.btn_Send.UseVisualStyleBackColor = true;
            this.btn_Send.Click += new System.EventHandler(this.btn_Send_Click);
            // 
            // btn_SendFlie
            // 
            this.btn_SendFlie.Location = new System.Drawing.Point(634, 352);
            this.btn_SendFlie.Name = "btn_SendFlie";
            this.btn_SendFlie.Size = new System.Drawing.Size(98, 42);
            this.btn_SendFlie.TabIndex = 4;
            this.btn_SendFlie.Text = "发送文件";
            this.btn_SendFlie.UseVisualStyleBackColor = true;
            this.btn_SendFlie.Click += new System.EventHandler(this.btn_SendFile_Click);
            // 
            // txt_IP
            // 
            this.txt_IP.Location = new System.Drawing.Point(12, 12);
            this.txt_IP.Name = "txt_IP";
            this.txt_IP.Size = new System.Drawing.Size(102, 25);
            this.txt_IP.TabIndex = 5;
            this.txt_IP.TextChanged += new System.EventHandler(this.txt_IP_TextChanged);
            // 
            // txt_Port
            // 
            this.txt_Port.Location = new System.Drawing.Point(153, 12);
            this.txt_Port.Name = "txt_Port";
            this.txt_Port.Size = new System.Drawing.Size(152, 25);
            this.txt_Port.TabIndex = 6;
            this.txt_Port.TextChanged += new System.EventHandler(this.txt_Port_TextChanged);
            // 
            // txt_Log
            // 
            this.txt_Log.Location = new System.Drawing.Point(33, 65);
            this.txt_Log.Multiline = true;
            this.txt_Log.Name = "txt_Log";
            this.txt_Log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Log.Size = new System.Drawing.Size(605, 140);
            this.txt_Log.TabIndex = 7;
            this.txt_Log.TextChanged += new System.EventHandler(this.txt_Log_TextChanged);
            // 
            // cmb_Socket
            // 
            this.cmb_Socket.FormattingEnabled = true;
            this.cmb_Socket.Location = new System.Drawing.Point(634, 19);
            this.cmb_Socket.Name = "cmb_Socket";
            this.cmb_Socket.Size = new System.Drawing.Size(137, 23);
            this.cmb_Socket.TabIndex = 9;
            this.cmb_Socket.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // txt_FilePath
            // 
            this.txt_FilePath.Location = new System.Drawing.Point(66, 372);
            this.txt_FilePath.Multiline = true;
            this.txt_FilePath.Name = "txt_FilePath";
            this.txt_FilePath.Size = new System.Drawing.Size(258, 46);
            this.txt_FilePath.TabIndex = 10;
            this.txt_FilePath.TextChanged += new System.EventHandler(this.txt_FilePath_TextChanged);
            // 
            // txt_Msg
            // 
            this.txt_Msg.Location = new System.Drawing.Point(33, 223);
            this.txt_Msg.Multiline = true;
            this.txt_Msg.Name = "txt_Msg";
            this.txt_Msg.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Msg.Size = new System.Drawing.Size(605, 105);
            this.txt_Msg.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txt_Msg);
            this.Controls.Add(this.txt_FilePath);
            this.Controls.Add(this.cmb_Socket);
            this.Controls.Add(this.txt_Log);
            this.Controls.Add(this.txt_Port);
            this.Controls.Add(this.txt_IP);
            this.Controls.Add(this.btn_SendFlie);
            this.Controls.Add(this.btn_Send);
            this.Controls.Add(this.btn_Select);
            this.Controls.Add(this.btn_StopListen);
            this.Controls.Add(this.btn_Start);
            this.Name = "Form1";
            this.Text = "Server";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Start;
        private System.Windows.Forms.Button btn_StopListen;
        private System.Windows.Forms.Button btn_Select;
        private System.Windows.Forms.Button btn_Send;
        private System.Windows.Forms.Button btn_SendFlie;
        private System.Windows.Forms.TextBox txt_IP;
        private System.Windows.Forms.TextBox txt_Port;
        private System.Windows.Forms.TextBox txt_Log;
        private System.Windows.Forms.ComboBox cmb_Socket;
        private System.Windows.Forms.TextBox txt_FilePath;
        private System.Windows.Forms.TextBox txt_Msg;
    }
}

