// See https://aka.ms/new-console-template for more information

internal class Program
{
    public static void Main(string[] args)
    {
        string[] lines = File.ReadAllLines("input.txt");
        List<int> leftColumn = new List<int>();
        List<int> rightColumn = new List<int>();

        foreach (string line in lines)
        {
            string[] parts = line.Split(' ');
            leftColumn.Add(int.Parse(parts[0]));
            rightColumn.Add(int.Parse(parts[1]));
        }
        
        // solve
        SortData(new List<int>(leftColumn), new List<int>(rightColumn));
    }
    public static void SortData(List<int> leftColumn, List<int> rightColumn)
    {
        // time to sort
        leftColumn.Sort();
        rightColumn.Sort();

        long totalDifference = 0;
        for (int i = 0; i < leftColumn.Count; i++)
        {
            totalDifference += Math.Abs(leftColumn[i] - rightColumn[i]);
        }
        Console.WriteLine("Total difference: " + totalDifference);
    }
}