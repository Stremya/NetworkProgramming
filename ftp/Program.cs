using System;
using System.IO;
using System.Net;

namespace FtpTask
{
    class Program
    {
        static string _ftpServer = "ftp://ftp.dlptest.com";
        static string _user = "dlpuser";
        static string _pass = "rNrKYTX9g7z3RgJRmxWu";

        static void Main(string[] args)
        {
            Console.WriteLine("=== FTP Клиент ===");
            Console.WriteLine($"Сервер: {_ftpServer}");
            Console.WriteLine($"Пользователь: {_user}");

            while (true)
            {
                Console.WriteLine("\n--- Меню ---");
                Console.WriteLine("1. Показать список файлов на сервере");
                Console.WriteLine("2. Загрузить файл backup.txt на сервер");
                Console.WriteLine("3. Скачать файл test.txt с сервера");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowFileList();
                            break;
                        case "2":
                            UploadFile();
                            break;
                        case "3":
                            DownloadFile();
                            break;
                        case "4":
                            Console.WriteLine("Выход...");
                            return;
                        default:
                            Console.WriteLine("Неверный выбор.");
                            break;
                    }
                }
                catch (WebException ex)
                {
                    if (ex.Response is FtpWebResponse ftpResp)
                    {
                        Console.WriteLine($"[ОШИБКА FTP]: {ftpResp.StatusCode} - {ftpResp.StatusDescription}");
                    }
                    else
                    {
                        Console.WriteLine($"[СЕТЕВАЯ ОШИБКА]: {ex.Message}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ОБЩАЯ ОШИБКА]: {ex.Message}");
                }
            }
        }

        static void ShowFileList()
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_ftpServer + "/");

            request.Method = WebRequestMethods.Ftp.ListDirectory;
            request.Credentials = new NetworkCredential(_user, _pass);

            request.UsePassive = true;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                Console.WriteLine("Файлы на сервере:\n" + reader.ReadToEnd());
            }
        }

        static void UploadFile()
        {
            string localFileName = "backup.txt";
            string content = $"Резервная копия создана: {DateTime.Now}";
            File.WriteAllText(localFileName, content);
            Console.WriteLine($"Локальный файл '{localFileName}' создан.");

            string remotePath = $"{_ftpServer}/{localFileName}";
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(remotePath);

            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(_user, _pass);
            request.UsePassive = true;

            byte[] fileContents = File.ReadAllBytes(localFileName);
            request.ContentLength = fileContents.Length;

            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(fileContents, 0, fileContents.Length);
            }

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine($"Загрузка завершена. Статус: {response.StatusDescription}");
            }
        }

        static void DownloadFile()
        {
            string remoteFileName = "test.txt";
            string localSavePath = "downloaded_" + remoteFileName;

            string remoteUrl = $"{_ftpServer}/{remoteFileName}";
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(remoteUrl);

            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(_user, _pass);
            request.UsePassive = true;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (FileStream fileStream = File.Create(localSavePath))
            {
                responseStream.CopyTo(fileStream);

                Console.WriteLine($"Файл скачан как '{localSavePath}'. Размер: {response.ContentLength} байт.");
            }
        }
    }
}