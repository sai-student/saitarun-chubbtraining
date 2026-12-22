
using System;

class FileStorageProgram
{
    static void Main(string[] args)
    {
        FileManager manager = new FileManager();

        IFileStorage local = new LocalFileStorage();

        manager.Upload(local, "Resume.pdf");

        string[] files =
        {
            "Photo.jpg",
            "Document.pdf",
            "Report.docx"
        };

        manager.Upload(local, files);

        Console.WriteLine("----------------------------");

        IFileStorage azure = new AzureFileStorage();

        manager.Upload(azure, "Project.pdf");

        Console.WriteLine("----------------------------");

        IFileStorage aws = new AwsFileStorage();

        manager.Upload(aws, "Backup.zip");

        aws.Delete("Backup.zip");
    }
}
