using System.Net;
using System.Net.Sockets;
using System.Text;

namespace PeerToPeerApp
{
    public class Peer
    {
        public int Port { get; }
        private List<Message> messageStore;

        public Peer(int port)
        {
            Port = port;
            messageStore = new List<Message>();
        }

        public void StartListening()
        {
            Thread listenerThread = new Thread(() =>
            {
                TcpListener listener = new TcpListener(IPAddress.Any, Port);
                listener.Start();
                Console.WriteLine($"Listening on port {Port}...");

                while (true)
                {
                    TcpClient client = listener.AcceptTcpClient();
                    Thread clientThread = new Thread(() => HandleClient(client));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            });
            listenerThread.IsBackground = true;
            listenerThread.Start();
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int length = stream.Read(buffer, 0, buffer.Length);
            string messageText = Encoding.UTF8.GetString(buffer, 0, length);

            var msg = new Message("Peer", messageText);
            lock (messageStore)
            {
                messageStore.Add(msg);
            }

            Console.WriteLine(msg);
            client.Close();
        }

        public void AddMessage(Message msg)
        {
            lock (messageStore)
            {
                messageStore.Add(msg);
            }
        }

        public List<Message> GetAllMessages()
        {
            lock (messageStore)
            {
                return new List<Message>(messageStore);
            }
        }
    }
}
