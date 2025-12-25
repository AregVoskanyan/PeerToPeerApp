using System.Net.Sockets;
using System.Text;

namespace PeerToPeerApp
{
    public class NetworkManager
    {
        public static void BroadcastMessage(Message msg, string[] peers)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg.ToString());

            foreach (var p in peers)
            {
                try
                {
                    string[] parts = p.Trim().Split(':');
                    string ip = parts[0];
                    int port = int.Parse(parts[1]);

                    TcpClient client = new TcpClient(ip, port);
                    NetworkStream stream = client.GetStream();
                    stream.Write(data, 0, data.Length);
                    client.Close();
                }
                catch
                {
                    Console.WriteLine($"Failed to send to {p}");
                }
            }
        }
    }
}
