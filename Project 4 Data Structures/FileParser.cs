using Microsoft.VisualBasic.FileIO;

namespace Project_4_Data_Structures;

internal static class FileParser
{
    /// <summary>
    ///     A static function that handles parsing of csv files into a List of Book objects.
    /// </summary>
    /// <param name="filePath">
    ///     File path to a .csv file with the following format:
    ///     Title,"Last Name, First Name",Page Amount, Publisher
    /// </param>
    /// <returns>A list of Book objects if successful, otherwise returns false</returns>
    internal static List<Book>? ParseBook(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Error: File does not exist.");
            return null;
        }

        if (Path.GetExtension(filePath) != ".csv")
        {
            Console.WriteLine("Error: File is not a .csv file.");
            return null;
        }

        List<Book> Books = new();
        // I found this specific built in parser and cried a little. It's so beautiful and easy to use.
        using var parser = new TextFieldParser(filePath);
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;

        while (!parser.EndOfData)
        {
            var parsedData = parser.ReadFields();

            var isParsed = int.TryParse(parsedData[2], out var pageCount);
            if (!isParsed)
            {
                Console.WriteLine(
                    $"Error: Parsing page count of book {parsedData[0]} has failed. Ensure all data in the csv is properly formatted like so:\n" +
                    $"Title,\"Last Name, First Name\",Page Amount, Publisher");
                return null;
            }

            Book book = new(parsedData[0], parsedData[1], pageCount, parsedData[3]);
            Books.Add(book);
        }

        return Books;
    }
}