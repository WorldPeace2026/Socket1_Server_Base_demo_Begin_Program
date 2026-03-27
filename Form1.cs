using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SocketServer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // //定义回调：解决跨线程的访问问题，，
        // private delegate void SetTextValueCallBack(string strValue);
        // //定义接受客户端发送消息的回调
        // private delegate void ReceiveMsgCallBack(string strReceive);
        // //声明回调好抽象这东西
        // //可以把这个改成Task.Run(new (Action) =>());
        //private SetTextValueCallBack setCallBack;
        // //声明接受客户端发送消息的回调
        // private ReceiveMsgCallBack receiveCallBack;
        // //定义回调……给ComboBox控件添加元素
        // private delegate void SetCmbCallBack(string strItem);
        // //声明，不知道声明啥,想把这些全都删了，太坑了
        // private SetCmbCallBack setCmbCallBack;
        // //定义发送文件的回调
        // private delegate void SendFileCallBack(byte[] bf);
        // //声明发送文件的回调
        // private SendFileCallBack sendCallBack;




        //用于通信的socket
        Socket socketSend;
        //用于监听的socket
        Socket socketWatch;

        //将远程连接的客户端的IP地址和Socket存入集合中……
        Dictionary<string, ClientSession> dicSocket = new Dictionary<string, ClientSession>();
        //声明一个锁
        private readonly object lock1 = new object();
        //没用的代码给注释掉了创建监听连接的线程  //Thread AcceptSocketThread; //接受客户端发送消息的线程 //Thread threadReceive;都没用了
        private System.Timers.Timer _reaperTimer = new System.Timers.Timer();
        //开始监听

        private void ReaperPatrol(object sender, System.Timers.ElapsedEventArgs e)
        {
            List<string> deadIps = new List<string>();
            lock (lock1)
            {
                foreach (var kvp in dicSocket)
                {
                    if ((DateTime.Now - kvp.Value.realTime).TotalSeconds > 10)
                    {
                        deadIps.Add(kvp.Key);
                    }
                }
                foreach (var ip in deadIps)
                {
                    try { if (dicSocket[ip].socketD != null) dicSocket[ip].socketD.Close(); } catch { }
                    dicSocket.Remove(ip);
                    cmb_Socket.BeginInvoke((Action)(() => { cmb_Socket.Items.Remove(ip); }));
                    txt_Log.BeginInvoke((Action)(() => { txt_Log.AppendText($"[心跳断开] 清理死链接: {ip}\r\n"); }));
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            if (txt_IP.Text == "")
            {
                MessageBox.Show("IP号不能为空！");
                return;
            }
            ;
            if (txt_Port.Text == "")
            {
                MessageBox.Show("端口号不能为空！");
                return;
            }
            
            //开始监听，在服务器创建一个负责监听IP地址和端口号
            socketWatch = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            //获取IP
            IPAddress ip = IPAddress.Parse(this.txt_IP.Text.Trim());

            //创建端口号并且跟Ip拼接在一起
            IPEndPoint point = new IPEndPoint(ip, Convert.ToInt32(this.txt_Port.Text.Trim()));

            //绑定IP地址和端口号……
            socketWatch.Bind(point);
            this.txt_Log.AppendText("监听成功" + " \r \n ");
            //开始监听
            socketWatch.Listen(10);
            btn_Start.Enabled = false;
            btn_StopListen.Enabled = true;
            ////实例化回调
            //setCallBack = new SetTextValueCallBack(SetTextValue);
            //receiveCallBack = new ReceiveMsgCallBack(ReceiveMsg);
            //setCmbCallBack = new SetCmbCallBack(AddCmbItem);
            ////这个括号里代表什么意思？
            //sendCallBack = new SendFileCallBack(SendFile);

            ////创造线程
            //AcceptSocketThread = new Thread(new ParameterizedThreadStart(StartListen));
            //AcceptSocketThread.IsBackground = true;
            //AcceptSocketThread.Start(socketWatch);
            Task.Run(() =>
            {
                StartListen(socketWatch);


            });
            _reaperTimer = new System.Timers.Timer(5000); // 设定齿轮周期5秒
            _reaperTimer.Elapsed += ReaperPatrol;         // 把电线接在刚才的行动指南上
            _reaperTimer.Start();                         // 按下绿灯，开始倒数！

        }

        private void ReceiveMsg(string strMsg)
        {
            this.txt_Log.AppendText(strMsg + " \r \n");
        }

        //private void StartListen(object obj)
        // 注意！参数直接变成了明确的 Socket 类型！再也不用 object 强转了！
        private void StartListen(Socket socketWatch)
        {

            try
            {
                _isListening = true; // 类级别标志位
                while (_isListening)
                {
                    Socket clientSocket = socketWatch.Accept(); // 阻塞操作
                    //现在进行实例化工具箱
                    ClientSession session = new ClientSession();
                    session.socketD = clientSocket;
                    session.realTime = DateTime.Now;
                    //获取IP，通过Socket的RemoteEndPoint方法
                    string strIp = clientSocket.RemoteEndPoint.ToString();
                    lock (lock1)
                    {
                        //锁区进行赋值字典
                        dicSocket.Add(strIp, session);

                    }
                    ////cmb_Socket.Invoke(setCmbCallBack,strIp);
                    cmb_Socket.BeginInvoke((Action)(() => { cmb_Socket.Items.Add(strIp); }));

                    string msg = $"远程主机 {socketSend.RemoteEndPoint} 连接成功";
                    txt_Log.BeginInvoke((Action)(() => { txt_Log.AppendText(msg + "\r\n"); }));

                    // 启动接收消息线程
                    //threadReceive = new Thread(Receive);
                    //threadReceive.IsBackground = true;
                    //threadReceive.Start(socketSend);
                    Task.Run(() => { Receive(clientSocket); });
                }
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.Interrupted)
            {
                // 正常关闭监听时的预期异常
                txt_Log.Invoke((Action)(() => { txt_Log.AppendText("监听已安全停止"); }));
            }
            catch (Exception ex)
            {
                txt_Log.Invoke((Action)(() => { txt_Log.AppendText($"监听异常: {ex.Message}"); }));
            }
            finally
            {
                socketWatch?.Close();
                socketWatch = null;
            }
        }
        private volatile bool _isReceiving = false;  // 控制接收消息循环

        //服务器不断地接收客户端发送的消息
        private void Receive(Socket socketSend)
        {
            _isReceiving = true;
            string clientIp = socketSend.RemoteEndPoint.ToString();
            try
            {
                List<byte> bufL = new List<byte>();
                while (_isReceiving && socketSend.Connected) // 双重条件控制
                {
                    byte[] buffer = new byte[2048];
                    int count = socketSend.Receive(buffer);
                    if (count == 0)
                    { break; }
                    string currentIp = socketSend.RemoteEndPoint.ToString();
                    //先获取IP和端口，找锁
                    lock (lock1)
                    {
                        //加一个查目录的保险
                        if (dicSocket.ContainsKey(currentIp))
                        {
                            dicSocket[currentIp].realTime = DateTime.Now;
                            bufL.AddRange(buffer.Take(count));
                            while (bufL.Count >= 5)
                            {
                                int payloadLength = BitConverter.ToInt32(bufL.ToArray(), 1);
                                int totalLen = 1 + 4 + payloadLength;
                                if (bufL.Count < totalLen) { break; }
                                byte head = (byte)bufL[0];
                                byte[] payload = bufL.Skip(5).Take(payloadLength).ToArray();
                                switch (head)
                                {
                                    case 0x01:
                                        string str = Encoding.GetEncoding("GBK").GetString(payload);
                                        txt_Log.BeginInvoke((Action)(() => { txt_Log.AppendText($"[{DateTime.Now:HH:mm:ss.fff}]来自{currentIp}:{str}\r\n"); }));
                                        break;
                                    case 0x99:
                                        txt_Log.BeginInvoke((Action)(() => { txt_Log.AppendText($"[{DateTime.Now:HH:mm:ss.fff}]收到{currentIp}的心跳包\r\n"); }));
                                        byte[] data = new byte[5];
                                        data[0] = 0x99;
                                        socketSend.Send(data);
                                        break;
                                    default:
                                        txt_Log.BeginInvoke((Action)(() => { txt_Log.AppendText($"收到未知标签包裹！标签码为：{head}\r\n"); }));
                                        break;
                                }

                                bufL.RemoveRange(0, totalLen);
                            }
                        }
                        //string str = Encoding.Default.GetString(buffer, 0, count);
                        ////不行，这里要加个缓冲处理粘包半包问题,算了，之后再改，跟着AI的进度来

                        ////string strReceiveMsg = $"接收 {socketSend.RemoteEndPoint} 的消息：{str}";
                        ////txt_Log.Invoke(receiveCallBack, strReceiveMsg);
                        //txt_Log.BeginInvoke((Action)(()=> { txt_Log.AppendText(strReceiveMsg+"\r\n"); }));
                    }
                }
            }
            catch (SocketException ex)
            {
                txt_Log.Invoke((Action)(() => { txt_Log.AppendText($"连接异常: {ex.Message}"); }));

            }
            finally
            {
                socketSend?.Close();
                lock (lock1)
                {  dicSocket.Remove(clientIp); }
                cmb_Socket.BeginInvoke((Action)(() => { cmb_Socket.Items.Remove(clientIp); }));
                socketSend?.Close();
            }
        }
        //回调委托需要执行的办法

        //private void SetTextValue(string strValue)
        //{
        //    //向文本框txt_Log追加文本内容
        //    this.txt_Log.AppendText(strValue + "\r\n");
        //}
        //用于向一个下拉列表框（ComboBox）中添加一个新的选项
        //private void AddCmbItem(string strItem)
        //{
        //    this.cmb_Socket.Items.Add(strItem);
        //}

        // 服务器给客户端发送消息
        private void txt_IP_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_Port_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void SendMsg(byte head, string message)
        {
            string mes = message.Trim();
            byte[] buffer = Encoding.GetEncoding("GBK").GetBytes(mes);
            int len = buffer.Length;
            byte[] readLen = BitConverter.GetBytes(len);
            byte[] buf_Real = new byte[1 + 4 + len];
            buf_Real[0] = head;
            Array.Copy(readLen,0,buf_Real,1,4);
            Array.Copy(buffer,0,buf_Real,5,len);
            string ip = this.cmb_Socket.SelectedItem.ToString();
            dicSocket[ip].socketD.Send(buf_Real);
        }

        private void btn_Send_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.cmb_Socket.SelectedItem == null)
                {
                    MessageBox.Show("请先在下拉框中选择要发送的客户端IP！");
                    return;
                }
                string strMsg = this.txt_Msg.Text.Trim();
                SendMsg(0x01, strMsg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("发送出错:" + ex.Message);
            }
            //socketSend.Send(buffer);
        }
        //选择要发送的文件
        private void btn_Select_Click(object sender, EventArgs e)
        {
            // 创建文件选择对话框
            OpenFileDialog dia = new OpenFileDialog();
            //设置初始目录（此处为空，表示默认"我的文档"）
            dia.InitialDirectory = @"";
            // 设置对话框标题
            dia.Title = "请选择要发送的文件";
            //过滤文件类型（允许选择所有文件类型）
            dia.Filter = "所有文件|*.*";
            // 显示对话框
            dia.ShowDialog();
            // 将用户选择的文件完整路径显示在文本框中
            this.txt_FilePath.Text = dia.FileName;
        }
        //发送文件
        private void btn_SendFile_Click(object sender, EventArgs e)
        {
            // 创建动态字节列表
            List<byte> list = new List<byte>();
            // 获取文件路径
            string strPath = this.txt_FilePath.Text.Trim();

            using (FileStream sw = new FileStream(strPath, FileMode.Open, FileAccess.Read))
            {
                byte[] buffer = new byte[2048];// 读取缓冲区
                // 读取文件内容
                int r = sw.Read(buffer, 0, buffer.Length);
                // 协议头：1表示文件数据
                list.Add(1);
                // 追加文件内容
                list.AddRange(buffer.Take(r).ToArray());// 只添加实际读取的字节
                // 转换为字节数组
                byte[] newBuffer = list.ToArray();
                // 通过委托发送
                // btn_SendFile_Click(sender, new EventArgs());// 通过委托发送
                // 正确调用发送方法
                SendFile(newBuffer); // 直接调用发送方法

            }
        }
        private volatile bool _isListening = false;  // 控制监听循环
        private void SendFile(byte[] sendBuffer)
        {
            try
            {
                // 从下拉框获取选中的客户端IP，通过字典找到对应Socket发送数据
                dicSocket[cmb_Socket.SelectedItem.ToString()].socketD.Send(sendBuffer, SocketFlags.None);
            }
            catch (Exception ex)
            {
                MessageBox.Show("发送文件出错：" + ex.Message);
            }
        }
        //​​向选定的客户端发送"震动提醒"指令​​。

        private void btn_Shock_Click(object sender, EventArgs e)
        {
            byte[] buffer = new byte[1] { 2 };//​​new byte[1]​​：纸条长度=1个格子（只能写1个数字）程序员规则：2 = 震动
            dicSocket[cmb_Socket.SelectedItem.ToString()].socketD.Send(buffer);//cmb_Socket.SelectedItem.ToString()查询当前选中的客户并获取地址
            //dicSocket[...]请求发送消息
            //.Send(buffer)
        }

        private void txt_Log_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_FilePath_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_StopListen_Click(object sender, EventArgs e)
        { // 1. 设置标志位终止监听循环
            _isListening = false;

            // 2. 安全关闭监听Socket
            if (socketWatch != null)
            {
                try
                {
                    // 先Shutdown确保Accept解除阻塞
                    socketWatch.Shutdown(SocketShutdown.Both);
                }
                catch { /* 忽略已关闭的Socket */ }
                finally
                {
                    socketWatch.Close();
                    socketWatch = null;
                }
            }

            // 3. 关闭所有客户端连接
            foreach (var client in dicSocket.Values)
            {
                client.socketD.Close();
            }
            dicSocket.Clear();

            // 4. 终止接收线程（可选）
            //if (threadReceive != null && threadReceive.IsAlive)
            //{
            //    threadReceive.Join(1000); // 等待线程安全退出
            //    if (threadReceive.IsAlive)
            //        threadReceive.Abort();
            //}

            txt_Log.AppendText("服务已完全停止\r\n");
            btn_StopListen.Enabled = false;
            btn_Start.Enabled = true;
            if (_reaperTimer != null)
            {
                _reaperTimer.Stop();     // 第一步：先刹车停转
                _reaperTimer.Dispose();  // 第二步：拔下墙扔进垃圾桶
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
