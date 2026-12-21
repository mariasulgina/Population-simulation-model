namespace Demographic.FileOperations;

public interface IFileReader<T>
{
    T ReadFile(string filePath);
}
