namespace ThreadBlocker
{
    public class FileReader
    {
        public async Task<string> ReadFileContentAsync(string fileName)
        {
            string content =await File.ReadAllTextAsync(fileName);
            await Task.Delay(1000);
            return $"Content of {fileName} : {content}";
        }
    }
}
