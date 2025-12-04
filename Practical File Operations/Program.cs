using System;
using System.Diagnostics;
using System.Text;
using System.IO;
using System.Runtime.CompilerServices;
class SmartLogAnalyser
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SMART LO ANALYSER ===");
        try
        {
            Console.WriteLine("Enter Log file path(e.g., logs.txt): ");
            string filepath = Console.ReadLine();
            
            if(!File.Exists(filepath))
            {
                Console.WriteLine("Error: File does not exist");
                return;
            }
            string[] lines = File.ReadAllLines(filepath); //This reads the entire file into memory as an array of strings each element is on line
            //from the file(File.Readlines will throw an exception if something goes wrong

            //Initializing the counter
            int errorcount = 0, warncount = 0, infocount = 0;
            
            //Analyse line by line
            foreach(string line in lines)
            {
                if(line.Contains("ERROR", StringComparison.OrdinalIgnoreCase)) 
                    errorcount++;
                else if(line.Contains("WARN", StringComparison.OrdinalIgnoreCase))
                    warncount++;
                else if(line.Contains("INFO", StringComparison.OrdinalIgnoreCase))
                    infocount++;
            }

            //To prepare for summary
            StringBuilder summary = new StringBuilder();

            summary.AppendLine("=== LOG ANALYSIS SUMMARY ===");
            summary.AppendLine($"File: {Path.GetFileName(filepath)}"); //this is to get file name only 
            summary.AppendLine($"Analysed on: {DateTime.Now}");
            summary.AppendLine($"Errors: {errorcount}");
            summary.AppendLine($"Warnings: {warncount}");
            summary.AppendLine($"Info Messages: {infocount}");
            summary.AppendLine("==========================");

            //saving summary to a new file
            string summarypath = "summary.txt";
            File.WriteAllText(summarypath, summary.ToString());

            //Show confirmation 
            Console.WriteLine("\nLog analysis Complete!");
            Console.WriteLine($"Summary save to {Path.GetFullPath(summarypath)}"); //Get.FullPath covert summart.txt into an absolute path.
            
        }
        catch (IOException ex)
        {
            Console.WriteLine($"I/O Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
