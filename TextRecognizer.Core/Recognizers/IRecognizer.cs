namespace TextRecognizer.Core.Recognizers
{
    public interface IRecognizer
    {
        string Recognize(MemoryStream memoryStream, out float meanConfidence);
    }
}
