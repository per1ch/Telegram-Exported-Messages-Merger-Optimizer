using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace TelegramExportMerger
{
    class Program
    {
        static void Main(string[] args)
        {
            // Установка кодировки для консоли (чтобы видеть русский текст)
            Console.OutputEncoding = Encoding.UTF8;

            string rootPath = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
            Console.WriteLine($"[*] Поиск файлов в: {rootPath}");

            // 1. Исправлено распознавание имен (messages*.html)
            var files = Directory.GetFiles(rootPath, "messages*.html")
                .Select(f => new { Path = f, Number = ExtractNumber(Path.GetFileNameWithoutExtension(f)) })
                .Where(x => x.Number.HasValue)
                // 2. Исправлен порядок (сортировка по числу)
                .OrderBy(x => x.Number.Value)
                .Select(x => x.Path)
                .ToList();

            if (!files.Any())
            {
                Console.WriteLine("[!] Файлы messages*.html не найдены.");
                return;
            }

            Console.WriteLine($"[*] Найдено файлов: {files.Count}");

            var finalMessages = new List<MessageOutput>();
            string lastSender = "Unknown";
            string lastDate = "";

            foreach (var file in files)
            {
                Console.WriteLine($"[>] Обработка {Path.GetFileName(file)}...");
                var doc = new HtmlDocument();
                // 3. Исправлена кодировка UTF8
                doc.Load(file, Encoding.UTF8);

                // Выбираем блоки сообщений и разделители дат
                var nodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'history')]//div[contains(@class, 'message') or contains(@class, 'date')]");

                if (nodes == null) continue;

                foreach (var node in nodes)
                {
                    // Если это разделитель даты (новый день)
                    if (node.Attributes["class"]?.Value.Contains("date") == true && !node.Attributes["class"].Value.Contains("message"))
                    {
                        lastDate = node.InnerText.Trim();
                        continue;
                    }

                    // Если это сообщение
                    if (node.Attributes["class"]?.Value.Contains("message") == true)
                    {
                        // 4. Пропуск стикеров
                        if (node.SelectSingleNode(".//div[contains(@class, 'sticker')]") != null) continue;

                        var fromNameNode = node.SelectSingleNode(".//div[contains(@class, 'from_name')]");
                        var textNode = node.SelectSingleNode(".//div[contains(@class, 'text')]");
                        var timeNode = node.SelectSingleNode(".//div[contains(@class, 'pull_right')]");

                        string currentSender = fromNameNode?.InnerText.Trim();
                        string text = textNode?.InnerText.Trim();
                        string time = timeNode?.Attributes["title"]?.Value ?? timeNode?.InnerText.Trim();

                        // 5. Обработка "Unknown" (если имя скрыто, берем последнего отправителя)
                        if (string.IsNullOrEmpty(currentSender))
                            currentSender = lastSender;
                        else
                            lastSender = currentSender;

                        if (string.IsNullOrEmpty(text)) continue;

                        string fullDate = string.IsNullOrEmpty(lastDate) ? time : $"{lastDate} {time}";

                        // 6. Объединение последовательных сообщений от одного лица
                        var lastMsg = finalMessages.LastOrDefault();
                        if (lastMsg != null && lastMsg.Sender == currentSender)
                        {
                            lastMsg.Text += "\n" + text;
                        }
                        else
                        {
                            finalMessages.Add(new MessageOutput
                            {
                                Chat = Path.GetFileNameWithoutExtension(file),
                                Sender = currentSender,
                                Date = fullDate,
                                Text = text
                            });
                        }
                    }
                }
            }

            // Сохранение результата
            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string outputPath = Path.Combine(rootPath, "all_messages.json");
            File.WriteAllText(outputPath, JsonSerializer.Serialize(finalMessages, jsonOptions), Encoding.UTF8);

            Console.WriteLine($"\n[SUCCESS] Готово! Объединено сообщений: {finalMessages.Count}");
            Console.WriteLine($"[SUCCESS] Файл сохранен: {outputPath}");
        }

        static int? ExtractNumber(string name)
        {
            var match = Regex.Match(name, @"\d+");
            return match.Success ? int.Parse(match.Value) : (int?)null;
        }
    }

    public class MessageOutput
    {
        [JsonPropertyName("chat")] public string Chat { get; set; }
        [JsonPropertyName("sender")] public string Sender { get; set; }
        [JsonPropertyName("date")] public string Date { get; set; }
        [JsonPropertyName("text")] public string Text { get; set; }
    }
}