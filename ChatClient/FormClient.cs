using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class FormClient : Form
    {
        TcpClient client;

        public FormClient()
        {
            InitializeComponent();
            this.Text = "Client Chat TCP";
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient();

                client.Connect("127.0.0.1", 5000);

                string user = "USER:" + txtName.Text;

                byte[] userData =
                    Encoding.UTF8.GetBytes(user);

                client.GetStream().Write(
                    userData,
                    0,
                    userData.Length);

                MessageBox.Show("Kết nối thành công");

                Thread t = new Thread(ReceiveMessage);

                t.IsBackground = true;

                t.Start();
            }
            catch
            {
                MessageBox.Show("Không kết nối được Server");
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (txtMessage.Text.Trim() == "")
                return;

            string msg =
                txtName.Text + ": " + txtMessage.Text;

            txtChat.AppendText(msg + "\r\n");

            NetworkStream stream =
                client.GetStream();

            byte[] data =
                Encoding.UTF8.GetBytes(msg);

            stream.Write(data, 0, data.Length);

            txtMessage.Clear();
        }

        void ReceiveMessage()
        {
            NetworkStream stream =
                client.GetStream();

            byte[] buffer = new byte[1024];

            while (true)
            {
                try
                {
                    int count =
                        stream.Read(buffer, 0, buffer.Length);

                    string msg =
                        Encoding.UTF8.GetString(
                            buffer,
                            0,
                            count);

                    Invoke(new Action(() =>
                    {
                        txtChat.AppendText(msg + "\r\n");
                    }));
                }
                catch
                {
                    break;
                }
            }
        }

        private void txtChat_TextChanged(object sender, EventArgs e)
        {

        }
    }
}