using System;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace SmtpLab
{
    class Program
    {
        static void Main(string[] args)
        {
            string smtpServer = "smtp.gmail.com"; 
            
            int port = 587; 

            string senderEmail = "saskefight@gmail.com";       
            string senderPassword = "Qsxftgbnm11.11.11";      
            
            string recipientEmail = "saskefight@gmail.com";     

            string filePath = "report.txt";

            try
            {
                
                File.WriteAllText(filePath, "Этот отчет был создан автоматически кодом C#.\nДата: " + DateTime.Now);
                Console.WriteLine($"Файл '{filePath}' создан.");
                
                using (SmtpClient client = new SmtpClient(smtpServer, port))
                {
                    client.EnableSsl = true; 

                    client.Credentials = new NetworkCredential(senderEmail, senderPassword);

                    client.Timeout = 10000; 
                    
                    using (MailMessage message = new MailMessage())
                    {
                        message.From = new MailAddress(senderEmail, "Студент Практикант");

                        message.To.Add(new MailAddress(recipientEmail));

                        message.Subject = "Практическая работа по SMTP: HTML + Вложение";
                        message.Body = @"
                            <html>
                                <head></head>
                                <body>
                                    <h2 style='color: blue;'>Привет!</h2>
                                    <p>Это письмо отправлено из моего C# приложения.</p>
                                    
                                    <h3>Что я умею:</h3>
                                    <ul>
                                        <li>Настраивать SmtpClient</li>
                                        <li>Верстать HTML в теле письма</li>
                                        <li>Прикреплять файлы через Attachment</li>
                                    </ul>
                                    
                                    <p><em>С уважением,<br/>Ваш студент</em></p>
                                </body>
                            </html>";

                        message.IsBodyHtml = true;

                        message.BodyEncoding = System.Text.Encoding.UTF8;
                        
                        Attachment attachment = new Attachment(filePath);
                        
                        message.Attachments.Add(attachment);
                        
                        Console.WriteLine("Отправка письма...");
                        client.Send(message); 
                        
                        Console.WriteLine("Письмо успешно отправлено!");
                    } 
                } 
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"Ошибка SMTP: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Детали: {ex.InnerException.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка файла: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка: {ex.Message}");
            }
            finally
            {
                Console.ReadKey(); 
            }
        }
    }
}