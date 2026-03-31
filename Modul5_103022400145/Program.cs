using Modul5_103022400145_;

internal class Program
{
    private static void Main(string[] args)
    {
        PemrosesData data = new PemrosesData();
        int terbesar = data.getmaxnilai(12, 34, 56);
        Console.WriteLine($"Nilai terbesar: {terbesar}");

    }
}