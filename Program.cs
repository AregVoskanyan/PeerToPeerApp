namespace PeerToPeerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your peer port:");
            int port = int.Parse(Console.ReadLine());

            Peer peer = new Peer(port);
            peer.StartListening();

            while (true)
            {
                Console.WriteLine("Enter peers to connect (ip:port, comma separated) or type 'send':");
                string line = Console.ReadLine();

                if (line.ToLower() == "send")
                {
                    Console.Write("Enter message to broadcast: ");
                    string content = Console.ReadLine();
                    var msg = new Message($"Peer:{port}", content);

                    Console.WriteLine("Enter peers (ip:port), separated by commas:");
                    string input = Console.ReadLine();
                    string[] peers = input.Split(',');

                    NetworkManager.BroadcastMessage(msg, peers);
                    peer.AddMessage(msg); // Save locally
                }
            }
        }
    }
}
