string filename = @"C:\Users\tomas\Documents\Duál\Citanie textu";
string text = File.ReadAllText(filename);
Console.WriteLine(text);
string[] words = text.Split(' ');
int WordsCount = words.Length;
Console.WriteLine("V texte je " + WordsCount + " " + "slov.");