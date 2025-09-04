using System;
using System.Collections.Generic;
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
        private Socket serverSocket;
        private List<Socket> clients = new List<Socket>();

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;

            StartServer();
        }

        private void StartServer()
        {
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            serverSocket.Bind(new IPEndPoint(IPAddress.Any, 3333));
            serverSocket.Listen(5);
            serverSocket.BeginAccept(AcceptCallback, null);
        }

        private void AcceptCallback(IAsyncResult ar)
        {
            Socket client = serverSocket.EndAccept(ar);
            clients.Add(client);
            serverSocket.BeginAccept(AcceptCallback, null);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) pos.Y -= 5;
            if (e.KeyCode == Keys.Down) pos.Y += 5;
            if (e.KeyCode == Keys.Left) pos.X -= 5;
            if (e.KeyCode == Keys.Right) pos.X += 5;

            this.Invalidate();   // redraw
            BroadcastPosition(); // kirim ke semua client
        }

        private void BroadcastPosition()
        {
            string msg = $"{pos.X},{pos.Y}";
            byte[] buffer = Encoding.ASCII.GetBytes(msg);

            foreach (var client in clients)
            {
                try
                {
                    client.BeginSend(buffer, 0, buffer.Length, SocketFlags.None, null, null);
                }
                catch { }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Blue, new Rectangle(pos, new Size(30, 30)));
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // ga dipakai lagi, biarin kosong
        }
    }
}
