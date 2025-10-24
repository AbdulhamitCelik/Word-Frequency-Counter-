using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Net.Quic;
using System.Reflection.Metadata.Ecma335;
using VersOne.Epub.ConsoleDemo;

namespace WordFrequencyProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //epubToTxtFile();
            
            int TotalWordNo = 0;
            int wordOccuranceNo = 0;
            string filePath = "";
            int[][][] data = new int[1][][];
            for (int i = 0; i < 1; i++)
            {
                data[i] = new int[26][];
            }
            
            

            bool quit = false;
            while (!quit)
            {
                Console.WriteLine("Choose and option 1-6:");
                Console.WriteLine("1 - Quit");
                Console.WriteLine("2 - Make Tree");
                Console.WriteLine("3 - Get Word Occurance Number");
                Console.WriteLine("4 - Get Word Occurance Frequency");
                Console.WriteLine("5 - Get Total Word Count");
                Console.WriteLine("6 - Input New Text File (correct format, necessary before options 3-5)");
                string inputUsr = Console.ReadLine();
                switch (inputUsr)
                {
                    case "1":
                        quit = true;
                        break;
                    case "2":
                        Console.WriteLine("Enter text file path with no quotation marks:");
                        string path1 = Console.ReadLine();
                        Console.WriteLine("Enter folder to save path with no quotation marks:");
                        string path2 = Console.ReadLine();
                        Console.WriteLine("Enter new file name with format filename.txt:");
                        path2 = path2+Console.ReadLine();
                        MakeTree(path1, path2);
                        break;
                    case "3":
                        wordOccuranceNo = GetWordOccuranceNo(data, "");
                        Console.WriteLine("Word occurance no: " + wordOccuranceNo);
                        break;
                    case "4":
                        wordOccuranceNo = GetWordOccuranceNo(data, "");
                        TotalWordNo = GetTotalWordNo(data);
                        double wordFrequency = GetTotalFrequency(wordOccuranceNo, TotalWordNo);
                        Console.WriteLine("Word frequency: " + wordFrequency + "%");
                        break;
                    case "5":
                        TotalWordNo = GetTotalWordNo(data);
                        Console.WriteLine("Total word no: " + TotalWordNo);
                        break;
                    case "6":
                        Console.WriteLine("Enter file directory (file must be compatible): ");
                        filePath = Console.ReadLine();
                        data = GetData(filePath);
                        break;
                    default:
                        Console.WriteLine("Enter a valid option.");
                        break;
                }
                GetAllFrequenciesGrouped(@"C:\Users\user\Downloads\Text File\FileTree.txt", @"C:\Users\user\Downloads\Text File\File.txt", @"C:\Users\user\Downloads\Text File\TestCountsFile\");

            }
        }
        static void MakeTree(string path, string path2)
        {
            //Console.WriteLine("Getting Text");
            List<int> list = new List<int>();

            using (StreamReader sr = new(path))
            {
                while (true)
                {
                    try
                    {
                        int character = sr.Read();
                        if (character == -1) throw new Exception();
                        list.Add(character);
                    }
                    catch (Exception)
                    {
                        break;
                    }
                }
            }

            Console.WriteLine("File Read");

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] >= 65 && list[i] <= 90 || list[i] >= 97 && list[i] <= 122)
                {

                    string a = Convert.ToString((char)list[i]);
                    a = a.ToLower();
                    list[i] = (int)Convert.ToChar(a);
                }
                else if(list[i] == 32)
                {

                }
                else if (!(list[i] >= 65 && list[i] <= 90 || list[i] >= 97 && list[i] <= 122 || list[i] == 32))
                {
                    list[i] = 32;
                    i--;
                }
                
            }

            Console.WriteLine("Speacial Chars Removed");

            List<(int,string,int,string)> arr = new List<(int, string, int, string)> ();

            string wordString = "";

            for (int i = 0; i < list.Count; i++)
            {
                wordString += (char)list[i];
            }

            Console.WriteLine("File Turned Into a String");

            string[] words = wordString.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Console.WriteLine("String Split");

            for (int i = 0; i < words.Length; i++)
            {
                for(int j = 0; j < words[i].Length; j++)
                {
                    if (j == 0 && words[i].Length == 1)
                    {
                        arr.Add((0, Convert.ToString((char)words[i][words[i].Length - 1]), 1, "~"));
                    }
                    else if (j == 0 && words[i].Length != 1)
                    {
                        arr.Add((0, Convert.ToString((char)words[i][0]), 0, "~"));
                    }
                    else if (j == words[i].Length - 1)
                    {
                        arr.Add((j, Convert.ToString((char)words[i][j]), 1, Convert.ToString((char)words[i][j-1])));
                    }
                    else
                    {
                        arr.Add((j, Convert.ToString((char)words[i][j]), 0, Convert.ToString((char)words[i][j - 1])));
                    }
                }
            }

            Console.WriteLine("File Turned Into Tree Format");

            List<(int, string, string)> arrTemp = new List<(int, string, string)>();

            
            for (int i = 0; i < arr.Count; i++)
            {
                (int a0, string b0, int c0, string d0) = arr[i];
                arrTemp.Add((a0, b0, d0));
            }

            Console.WriteLine("Semi-Copy of Tree Created");

            for (int i = 0; i < arr.Count; i++)
            {
                if(i == arr.Count - 1)
                {

                }
                else if(i < arr.Count - 1)
                {
                    (int a, string b, int c, string d) = arr[i];
                    (int a1, string b1, string d1) = arrTemp[i];
                    int lastIndex = arrTemp.LastIndexOf((a1, b1, d1));
                    int firstIndex = arrTemp.IndexOf((a1, b1, d1));
                    //Console.WriteLine("arr[i]: {0}, i: {2}, arr[lastIndex]: {1}, lastIndex: {3}", arr[i], arr[lastIndex], i, lastIndex);
                    if (firstIndex != i && lastIndex != firstIndex)
                    {
                        (int a2, string b2, int c2, string d2) = arr[firstIndex];
                        arr[firstIndex] = (a2, b2, (c + c2), d2);
                        arr.RemoveAt(i);
                        arrTemp.RemoveAt(i);
                        i--;
                    }
                }
            }

            Console.WriteLine("Tree Simplified");

            var file = File.Create(path2);
            file.Close();

            using (StreamWriter sw = new(path2))
            {
                for (int i = 0; i < arr.Count; i++)
                {
                    (int q, string w, int z, string e) = arr[i];
                    sw.WriteLine(q+","+ w + "," + z + "," +e);
                }
            }

            Console.WriteLine("Final Tree Saved");
        }
        static int[][][] GetData(string path)
        {
            //Console.WriteLine("Getting Text");
            List<string> list = new List<string>();

            using (StreamReader sr = new(path))
            {
                while (true)
                {
                    try
                    {
                        string line = sr.ReadLine();
                        if (line == null) throw new Exception();
                        list.Add(line);
                    }
                    catch (Exception)
                    {
                        break;
                    }
                }
            }

            int[][][] arr = new int[list.Count - 1][][];
            for(int i = 0; i < list.Count - 1; i++)
            {
                arr[i] = new int[26][];
            }
            string[] splitIndex;
            int levelCounter;
            int occuranceCounter;
            char previousCharacter;

            for (int i = 0; i < list.Count; i++)
            {
                string index = list[i];
                splitIndex = index.Split(',');
                bool successful1 = int.TryParse(splitIndex[0], out levelCounter);
                bool successful2 = int.TryParse(splitIndex[2], out occuranceCounter);
                previousCharacter = Convert.ToChar(splitIndex[3]);
                if (successful1 && successful2)
                {
                    if (arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97] != null)
                    {
                        Array.Resize<int>(ref arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97], arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97].Length + 2);
                        arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97][arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97].Length - 2] = occuranceCounter;
                        arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97][arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97].Length - 1] = previousCharacter;
                    }
                    else
                    {
                        arr[levelCounter][(int)Convert.ToChar(splitIndex[1]) - 97] = new[] { occuranceCounter, previousCharacter };
                    }
                }
            }
            /* //To output array obtained by text file
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    try
                    {
                        //Console.WriteLine("{0}, {1}", i, j);
                        if (arr[i] == null)
                        {
                            continue;
                        }
                        else if (arr[i][j] == null)
                        {
                            continue;
                        }
                        else if(arr[i][j].Length > 2)
                        {
                            for(int a = 0; a < arr[i][j].Length; a+=2)
                            {
                                Console.WriteLine(i + "," + (char)(97 + j) + "," + arr[i][j][a] + "," + (char)arr[i][j][a+1]);
                            }
                        }
                        else
                        {
                            Console.WriteLine( i +","+ (char)(97 + j) +","+ arr[i][j][0] + "," + (char)arr[i][j][1]);
                        }
                        
                        
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
            }
            */

            return arr;
        }
        static void epubToTxtFile()
        {
            Console.WriteLine("Enter path of epub to make into tree: ");
            string path = Console.ReadLine();
            Console.WriteLine("Enter path of txt location: ");
            string path2 = Console.ReadLine();

            VersOne.Epub.ConsoleDemo.ExtractPlainText.Run(path, path2);
        }
        static int GetWordOccuranceNo(int[][][] data, string word)
        {
            if (word == "")
            {
                Console.WriteLine("Enter Word to search for number of occurances: ");
                word = Console.ReadLine().ToLower();
            }

            
            char[] wordChar = new char[word.Length];
            for (int i = 0; i < word.Length; i++)
            {
                wordChar[i] = word[i];
            }

            bool exit = true;
            bool containsWord = false;
            int wordLength = wordChar.Length;
            int levelCounter = wordLength - 1;
            int alphabetIndex = wordChar[levelCounter] - 97;
            int aFromForLoop = 1;

            while (exit)
            {
                
                try
                {
                            
                    if (data[levelCounter][alphabetIndex] != null)
                    {

                        if (data[levelCounter][alphabetIndex][1] == (int)'~')
                        {
                            containsWord = true;
                            exit = false;
                        }
                        else
                        {
                            for (int a = 1; a < data[levelCounter][alphabetIndex].Length; a += 2)
                            {
                                if ((char)data[levelCounter][alphabetIndex][a] == wordChar[levelCounter - 1])
                                {
                                    if (levelCounter == wordChar.Length - 1)
                                    {
                                        aFromForLoop = a;
                                    }
                                    //Console.WriteLine("levelCounter: {0}, alphabetIndex: {1}, wordChar[levelCounter]: {2}, data: {3}", levelCounter, alphabetIndex, wordChar[levelCounter], (char)data[levelCounter][alphabetIndex][a]);
                                    levelCounter--;
                                    alphabetIndex = (int)wordChar[levelCounter] - 97;
                                    break;
                                }
                                else if (data[levelCounter][alphabetIndex][a] != (int)wordChar[levelCounter - 1] && a == data[levelCounter][alphabetIndex].Length - 1)
                                {
                                    //Console.WriteLine("levelCounter: {0}, alphabetIndex: {1}, wordChar[levelCounter]: {2}, data: {3}", levelCounter, alphabetIndex, wordChar[levelCounter], (char)data[levelCounter][alphabetIndex][a]);
                                    containsWord = false;
                                    exit = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        containsWord = false;
                        exit = false;
                    }
                }
                catch (Exception)
                {

                }
            }

            if(containsWord)
            {
                return data[wordLength - 1][(int)wordChar[wordLength - 1] - 97][aFromForLoop - 1];
            }
            return 0;
        }
        static int GetTotalWordNo(int[][][] arr)
        {
            int total = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    try
                    {
                        if (arr[i] == null)
                        {
                            continue;
                        }
                        else if (arr[i][j] == null)
                        {
                            continue;
                        }
                        else if (arr[i][j].Length > 2)
                        {
                            for (int a = 0; a < arr[i][j].Length; a += 2)
                            {
                                total += arr[i][j][a];
                            }
                        }
                        else
                        {
                            total += arr[i][j][0];
                        }

                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
            }
            return total;
        }
        static double GetTotalFrequency(int a, int b)
        {
            return ((double)a/(double)b) * 100.0;
        }

        static void GetAllFrequenciesGrouped(string inputPathTree, string inputPathOriginal, string outputPath)
        {
            string filename = "";
            int[][][] arr = GetData(inputPathTree);
            List<(string, string)> output = new List<(string, string)>();
            List<(string, string)> outputOrdered = new List<(string, string)>();
            int totalWordNo = GetTotalWordNo(arr);

            List<int> list = new List<int>();

            using (StreamReader sr = new(inputPathOriginal))
            {
                while (true)
                {
                    try
                    {
                        int character = sr.Read();
                        if (character == -1) throw new Exception();
                        list.Add(character);
                    }
                    catch (Exception)
                    {
                        break;
                    }
                }
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] >= 65 && list[i] <= 90 || list[i] >= 97 && list[i] <= 122)
                {

                    string a = Convert.ToString((char)list[i]);
                    a = a.ToLower();
                    list[i] = (int)Convert.ToChar(a);
                }
                else if (list[i] == 32)
                {

                }
                else if (!(list[i] >= 65 && list[i] <= 90 || list[i] >= 97 && list[i] <= 122 || list[i] == 32))
                {
                    list[i] = 32;
                    i--;
                }

            }

            string wordString = "";

            for (int i = 0; i < list.Count; i++)
            {
                wordString += (char)list[i];
            }

            string[] tempWords = wordString.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            List<string> words = new List<string>();
            for(int i = 0; i < tempWords.Length; i++)
            {
                words.Add(tempWords[i]);
            }

            for (int i = 0; i < words.Count; i++)
            {
                if (i == words.Count - 1)
                {

                }
                else if (i < words.Count - 1)
                {
                    int lastIndex = words.LastIndexOf(words[i]);
                    int firstIndex = words.IndexOf(words[i]);
                    if (firstIndex != i && lastIndex != firstIndex)
                    {
                        words.RemoveAt(i);
                        i--;
                    }
                }
            }
            Console.WriteLine(words.Count);

            for(int i = 0; i < words.Count; i++)
            {
                output.Add((words[i], Convert.ToString(GetWordOccuranceNo(arr, words[i]))));
            }

            outputOrdered = output.OrderByDescending(x => x.Item2).ToList();


            var directory = Directory.CreateDirectory(outputPath);
            directory.Create();

            filename = "WordCounts.txt";
            var file = File.Create(outputPath + filename);
            file.Close();

            using (StreamWriter sw = new(outputPath + filename))
            {
                for (int j = 0; j < outputOrdered.Count; j++)
                {
                    (string a, string b) = outputOrdered[j];
                    sw.WriteLine(a + ", " + b);
                }
            }
        }

    }
}
