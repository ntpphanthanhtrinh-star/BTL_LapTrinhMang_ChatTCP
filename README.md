using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class FormClient : Form
    {
        private TcpClient client;
        private NetworkStream stream; // Đưa stream ra làm biến toàn cục để quản lý chung
        private Thread receiveThread;

        // Clean Code: Đưa IP và Port ra thành Hằng số (Constants) tránh lỗi "Magic Numbers"
        private const string SERVER_IP = "127.0.0.1";
        private const int SERVER_PORT = 5000;

        public FormClient()
        {
            InitializeComponent();
            this.Text = "Client Chat TCP";
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            // Bắt lỗi UX: Không cho phép nhập tên trống
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên trước khi kết nối!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                client = new TcpClient();
                client.Connect(SERVER_IP, SERVER_PORT);
                stream = client.GetStream(); // Gán stream dùng chung

                // Gửi gói tin định danh (Handshake)
                string user = "USER:" + txtName.Text.Trim();
                byte[] userData = Encoding.UTF8.GetBytes(user);
                stream.Write(userData, 0, userData.Length);

                MessageBox.Show("Kết nối thành công tới Server!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Tối ưu UX: Khóa nút Kết nối và ô Tên sau khi đã kết nối thành công
                btnConnect.Enabled = false;
                txtName.Enabled = false;

                // Khởi tạo luồng nhận tin nhắn
                receiveThread = new Thread(ReceiveMessage);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                // In ra lỗi cụ thể để dễ debug thay vì báo chung chung
                MessageBox.Show("Không kết nối được Server. Lỗi: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            // Chặn lỗi văng app nếu bấm Gửi khi chưa kết nối
            if (client == null || !client.Connected)
            {
                MessageBox.Show("Bạn chưa kết nối tới Server!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Dùng IsNullOrWhiteSpace chuẩn hơn là == ""
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            try
            {
                string msg = txtName.Text.Trim() + ": " + txtMessage.Text.Trim();
                
                // In lên khung chat cục bộ (dùng Environment.NewLine thay cho \r\n cho chuẩn C#)
                txtChat.AppendText(msg + Environment.NewLine);

                // Gửi dữ liệu qua luồng
                byte[] data = Encoding.UTF8.GetBytes(msg);
                stream.Write(data, 0, data.Length);

                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi tin nhắn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReceiveMessage()
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                try
                {
                    int count = stream.Read(buffer, 0, buffer.Length);
                    
                    // Phải bắt trường hợp count = 0 (Server chủ động ngắt kết nối)
                    if (count == 0) throw new Exception("Server disconnected.");

                    string msg = Encoding.UTF8.GetString(buffer, 0, count);

                    Invoke(new Action(() =>
                    {
                        txtChat.AppendText(msg + Environment.NewLine);
                    }));
                }
                catch
                {
                    // Thoát vòng lặp và mở lại nút Kết nối nếu Server sập
                    Invoke(new Action(() =>
                    {
                        txtChat.AppendText("--- Đã mất kết nối với Server ---" + Environment.NewLine);
                        btnConnect.Enabled = true;
                        txtName.Enabled = true;
                    }));
                    break;
                }
            }
        }

        // Clean Code: LUÔN LUÔN dọn dẹp tài nguyên mạng khi tắt ứng dụng
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (stream != null) stream.Close();
            if (client != null) client.Close();
        }

        // Xóa hàm txtChat_TextChanged rỗng đi cho code sạch
    }
}
