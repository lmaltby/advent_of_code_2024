// See https://aka.ms/new-console-template for more information

string filepath = "C:\\Users\\Maltb\\RiderProjects\\advent_of_code_2024\\advent_of_code_2024\\text.txt";

// read lines from file
string[] lines = File.ReadAllLines(filepath);

// parse w/ LINQ into two arrays
string[] leftArray = lines
    .Select(line => line.Split(' ')[0])
    .ToArray();
    
string[] rightArray = lines
    .Select(line => line.Split(' ')[1])
    .ToArray();
    
// write to console to test    
Console.WriteLine("leftArray:");
foreach (string item in leftArray)
{
    Console.WriteLine(item);
}
Console.WriteLine("\nrightArray:");
foreach (string item in rightArray)
{
    Console.WriteLine(item);
}