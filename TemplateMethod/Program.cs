abstract class DocumentProcessor
{
    // Template Method
    public void ProcessDocument()
    {
        OpenDocument();
        ReadDocument();
        AnalyzeDocument();
        SaveDocument();
    }

    protected abstract void ReadDocument();
    protected abstract void AnalyzeDocument();

    // Concrete metode
    protected void OpenDocument()
    {
        Console.WriteLine("Document opened.");
    }

    protected void SaveDocument()
    {
        Console.WriteLine("Document saved.");
    }
}

// Konkretna klasa
class PdfProcessor : DocumentProcessor
{
    protected override void ReadDocument()
    {
        Console.WriteLine("Reading PDF document...");
    }

    protected override void AnalyzeDocument()
    {
        Console.WriteLine("Analyzing PDF document...");
    }
}

class WordProcessor : DocumentProcessor
{
    protected override void ReadDocument()
    {
        Console.WriteLine("Reading Word document...");
    }

    protected override void AnalyzeDocument()
    {
        Console.WriteLine("Analyzing Word document...");
    }
}

// Korišćenje
class Program
{
    static void Main()
    {
        DocumentProcessor pdf = new PdfProcessor();
        pdf.ProcessDocument();

        DocumentProcessor word = new WordProcessor();
        word.ProcessDocument();
    }
}