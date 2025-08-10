using System;
using System.IO; 

class MessageHandler
{
    private string message;

    public MessageHandler(string message)
    {
        this.message = message;
    }

    public void SaveToFile(string filePath)
    {
        File.WriteAllText(filePath, message);
        Console.WriteLine($"Message saved to file: {Path.GetFullPath(filePath)}");
    }

    public void SendAsSMS()
    {
        //  SMS
        Console.WriteLine($"Message sent as SMS: {message}");
    }

    public void PrintToConsole()
    {
        Console.WriteLine($"Display message: {message}");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Please enter a text: ");
        string userInput = Console.ReadLine();

        MessageHandler handler = new MessageHandler(userInput);
        handler.SaveToFile("message.txt");
        handler.SendAsSMS();
        handler.PrintToConsole();
    }
}
