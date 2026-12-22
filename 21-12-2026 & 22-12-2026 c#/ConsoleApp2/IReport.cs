using System;
using System.Collections.Generic;
using System.Text;

//namespace ConsoleApp2
//{
//    //internal class ReportService
//    //{
//    //    public void Generate(string reportType)
//    //    {
//    //        if (reportType == "PDF")
//    //        {
//    //            Console.WriteLine("Generating PDF Report");
//    //        }
//    //        else if (reportType == "Excel")
//    //        {
//    //            Console.WriteLine("Generating Excel Report");
//    //        }
//    //        else if(reportType=="CSV")
//    //        {
//    //            Console.WriteLine("Generating CSV Report");
//    //        }
//    //        else
//    //        {
//    //            Console.WriteLine("Invalid Report Type");
//    //        }
//    //    }

//    //}
//}


interface IReport
{
    void Generate();

}
class PDFReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generating PDF Report");
    }
}
class ExcelReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generating Excel Report");
    }
}
class CSVReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generating CSV Report");
    }
}