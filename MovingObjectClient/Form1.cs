using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace MovingObject
{
    public partial class Form1 : Form
    {
        private Point pos = new Point(50, 50);
        private Socket clientSocket;
        private byte[] buffer = new byte[1024];

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Paint += Form1_Paint;

            ConnectToServer("127.0.0.1"); // ganti dengan IP server kalau beda device
        }

        private void ConnectToServer(string ip)
        {
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            clientSocket.BeginConnect(new IPEndPoint(IPAddress.Parse(ip), 3333), ConnectCallback, null);
        }

        private void ConnectCallback(IAsyncResult ar)
        {
            try
            {
                clientSocket.EndConnect(ar);
                clientSocket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, ReceiveCallback, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to connect: " + ex.Message);
            }
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            int received = clientSocket.EndReceive(ar);
            string data = Encoding.ASCII.GetString(buffer, 0, received);

            string[] parts = data.Split(',');
            if (parts.Length == 2 &&
                int.TryParse(parts[0], out int x) &&
                int.TryParse(parts[1], out int y))
            {
                pos = new Point(x, y);
                this.Invoke((Action)(() => this.Invalidate()));
            }

            clientSocket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, ReceiveCallback, null);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Blue, new Rectangle(pos, new Size(30, 30)));
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Kosong, biar gak error
        }
    }
}
