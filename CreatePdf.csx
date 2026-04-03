#r "nuget: PdfSharpCore, 1.3.65"
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;

var doc = new PdfDocument();
var page = doc.AddPage();
var gfx = XGraphics.FromPdfPage(page);
var font = new XFont("Arial", 14);

var lines = new[]
{
    "Company: TechNova Solutions",
    "Founded: 2015",
    "CEO: John Smith",
    "Employees: 500",
    "",
    "Leave Policy:",
    "- Annual Leave: 24 days per year",
    "- Sick Leave: 12 days per year",
    "- Work From Home: 3 days per week",
    "",
    "Office Locations:",
    "- Headquarters: New York, USA",
    "- Branch: London, UK",
    "- Branch: Bangalore, India",
    "",
    "Products:",
    "- CloudSync: Cloud storage solution",
    "- DataPulse: Real-time analytics platform",
    "- SecureVault: Cybersecurity tool"
};

int y = 50;
foreach (var line in lines)
{
    gfx.DrawString(line, font, XBrushes.Black, 50, y);
    y += 25;
}

doc.Save("wwwroot/sample.pdf");
Console.WriteLine("PDF created at wwwroot/sample.pdf");
