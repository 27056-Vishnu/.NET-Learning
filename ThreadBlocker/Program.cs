namespace ThreadBlocker
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //ExecuteWithNonBlocker();
            ExecuteWithBlocker();
            Console.WriteLine("Other Tasks");
            Console.ReadKey();
        }

        private async static Task ExecuteWithNonBlocker()
        {
            FileReader file = new FileReader();

            Task<string> content1 = file.ReadFileContentAsync("file1.txt");
            Task<string> content2 = file.ReadFileContentAsync("file2.txt");
            Task<string> content3 = file.ReadFileContentAsync("file3.txt");


            // Thread get released until the operation completes
            await Task.WhenAll(content1, content2, content3);

            Console.WriteLine(content1.Result);
            Console.WriteLine(content2.Result);
            Console.WriteLine(content3.Result);
        }

        private async static Task ExecuteWithBlocker()
        {
            FileReader file = new FileReader();

            Task<string> content1 = file.ReadFileContentAsync("file1.txt");
            Task<string> content2 = file.ReadFileContentAsync("file2.txt");
            Task<string> content3 = file.ReadFileContentAsync("file3.txt");
            
            // Holdes the thread until operation completes
            Console.WriteLine(content1.Result);
            Console.WriteLine(content2.Result);
            Console.WriteLine(content3.Result);
        }
    }
}
