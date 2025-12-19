using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

class ChatServer
{
    static void Main()
    {
        string logFile = "chat_log.txt";

        // создаем или очищаем файл лога
        File.WriteAllText(logFile, "=== НАЧАЛО СЕССИИ ЧАТА ===\n");

        TcpListener server = new TcpListener(IPAddress.Parse("127.0.0.1"), 8888);
        server.Start();
        Console.WriteLine("Сервер запущен. Ожидание подключения...");

        TcpClient client = server.AcceptTcpClient();
        NetworkStream stream = client.GetStream();
        Console.WriteLine("Клиент подключен!");

        // получаем IP клиента для лога
        string clientIP = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();

        while (true)
        {
            // получаем сообщение от клиента
            byte[] buffer = new byte[256];
            int bytes = stream.Read(buffer, 0, buffer.Length);
            string clientMessage = Encoding.UTF8.GetString(buffer, 0, bytes);
            string time = DateTime.Now.ToString("HH:mm:ss");

            Console.WriteLine($"[{time}] КЛИЕНТ: {clientMessage}");

            // записываем в файл
            File.AppendAllText(logFile, $"[{time}] КЛИЕНТ [{clientIP}]: {clientMessage}\n");

            // проверяем на выход
            if (clientMessage.ToLower() == "exit")
            {
                string exitTime = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"[{exitTime}] Клиент отключился");
                File.AppendAllText(logFile, $"[{exitTime}] Клиент отключился\n");
                break;
            }

            // отправляем ответ
            string response = $"Сообщение '{clientMessage}' получено в {time}";
            byte[] responseData = Encoding.UTF8.GetBytes(response);
            stream.Write(responseData, 0, responseData.Length);

            // записываем ответ в файл
            File.AppendAllText(logFile, $"[{DateTime.Now.ToString("HH:mm:ss")}] СЕРВЕР: {response}\n");
        }

        stream.Close();
        client.Close();
        server.Stop();
        Console.WriteLine("Сервер остановлен. Лог сохранен в chat_log.txt");
        Console.ReadKey();
    }
}