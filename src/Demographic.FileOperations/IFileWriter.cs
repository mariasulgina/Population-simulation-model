namespace Demographic.FileOperations;

public interface IFileWriter<in T>
{
    void WriteAllFiles(T result, string outputFolder);
}
