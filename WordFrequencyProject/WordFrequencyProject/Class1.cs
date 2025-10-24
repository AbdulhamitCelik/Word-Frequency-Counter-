using System;
using System.IO;
using System.Text;
using HtmlAgilityPack;
using VersOne;

namespace VersOne.Epub.ConsoleDemo
{
    internal static class ExtractPlainText
    {
        public static void Run(string filePath, string SavePath)
        {
            EpubBook book = EpubReader.ReadBook(filePath);
            foreach (EpubLocalTextContentFile textContentFile in book.ReadingOrder)
            {
                PrintTextContentFile(textContentFile, SavePath);
            }
        }

        private static void PrintTextContentFile(EpubLocalTextContentFile textContentFile, string path)
        {
            HtmlDocument htmlDocument = new();
            htmlDocument.LoadHtml(textContentFile.Content);
            StringBuilder sb = new();
            foreach (HtmlNode node in htmlDocument.DocumentNode.SelectNodes("//text()"))
            {
                sb.AppendLine(node.InnerText.Trim());
            }
            string contentText = sb.ToString();

            int length = contentText.Length;

            var file = File.Create(path);
            file.Close();

            using (StreamWriter sw = new(path))
            {
                for (int i = 0; i < length; i++)
                {
                    sw.Write(contentText[i]);
                }
            }
        }
    }
}
