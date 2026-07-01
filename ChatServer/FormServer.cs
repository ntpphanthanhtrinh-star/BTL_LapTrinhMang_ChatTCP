using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class FormServer : Form
    {
        TcpListener server;

        List<TcpClient> clients = new List<TcpClient>();
        List<string> users = new List<string>();

        public FormServer()
        {
            InitializeComponent();
            this.Text = "Server Chat TCP";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            server = new TcpListener(IPAddress.Any, 5000);

            server.Start();

            txtLog.AppendText("Server đã chạy...\r\n");

            Thread t = new Thread(ListenClient);
            t.IsBackground = true;
            t.Start();
        }

        void ListenClient()
        {
            while (true)
            {
                TcpClient client = server.AcceptTcpClient();

                clients.Add(client);

                Invoke(new Action(() =>
                {
                    txtLog.AppendText("Client kết nối\r\n");
                }));

                Thread t = new Thread(() =>
                {
                    Receive(client);
                });

                t.IsBackground = true;
                t.Start();
            }
        }

        void Receive(TcpClient client)
        {
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];

            while (true)
            {
                try
                {
                    int count = stream.Read(buffer, 0, buffer.Length);

                    string msg = Encoding.UTF8.GetString(buffer, 0, count);

                    if (msg.StartsWith("USER:"))
                    {
                        string username = msg.Substring(5);

                        if (!users.Contains(username))
                        {
                            users.Add(username);

                            Invoke(new Action(() =>
                            {
                                lstOnline.Items.Clear();

                                foreach (string u in users)
                                {
                                    lstOnline.Items.Add(u);
                                }
                            }));
                        }

                        continue;
                    }

                    Invoke(new Action(() =>
                    {
                        txtLog.AppendText(msg + "\r\n");
                    }));

                    foreach (TcpClient c in clients)
                    {
                        if (c != client)
                        {
                            NetworkStream ns = c.GetStream();

                            byte[] data = Encoding.UTF8.GetBytes(msg);

                            ns.Write(data, 0, data.Length);
                        }
                    }
                }
                catch
                {
                    clients.Remove(client);
                    break;
                }
            }
        }
    }
}