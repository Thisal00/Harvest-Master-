using Harvest_Master;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Linq;

public class HarvestComparisonDocument : IDocument
{
    public string BusinessName { get; set; }
    public string LogoPath { get; set; }
    public string Logo2Path { get; set; }
    public string[] FieldID { get; set; } = new string[3];
    public string[] Year { get; set; } = new string[3];
    public string[] Season { get; set; } = new string[3];
    public string[] Name { get; set; } = new string[3];
    public string[] Acres { get; set; } = new string[3];
    public string[] CropType { get; set; } = new string[3];
    public string[] HarvestKg { get; set; } = new string[3];
    public string[] HarvestPerAcre { get; set; } = new string[3];
    public string[] TotalCost { get; set; } = new string[3];
    public string[] TotalIncome { get; set; } = new string[3];
    public string[] TotalProfit { get; set; } = new string[3];
    public string[] CostPerKg { get; set; } = new string[3];
    public string[] PricePerKg { get; set; } = new string[3];
    public string[] ProfitPerKg { get; set; } = new string[3];
    public string[] ProfitForCost { get; set; } = new string[3];


    public DocumentSettings GetSettings() => DocumentSettings.Default;
    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
        page.Size(PageSizes.A4);
        page.Margin(40);
        page.DefaultTextStyle(x => x.FontSize(12));

            page.Content().Column(column =>
            {
                column.Item().AlignCenter().Width(120)
                      .Image(LogoPath)
                      .FitArea();

                column.Item().AlignCenter()
                      .Text(BusinessName)
                      .FontSize(24)
                      .Bold()
                      .FontColor(QuestPDF.Infrastructure.Color.FromHex("#228B22"));

                column.Item().AlignRight().PaddingTop(1)
                      .Text(DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
                      .FontSize(10);

                column.Item().PaddingTop(1)
                      .LineHorizontal(1)
                      .LineColor(Colors.Grey.Lighten2);
                column.Item().PaddingTop(15).AlignCenter().PaddingBottom(15)
                          .Text("Harvest Data Comparison")
                          .FontSize(18)
                          .SemiBold();

                column.Spacing(15);

                column.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
            });

                table.Header(header =>
            {
                header.Cell().Element(CellStyle).Text("Criterion").SemiBold();
                header.Cell().Element(CellStyle).Text($"Field {FieldID[0]}").SemiBold();
                header.Cell().Element(CellStyle).Text($"Field {FieldID[1]}").SemiBold();
                header.Cell().Element(CellStyle).Text($"Field {FieldID[2]}").SemiBold();
            });

                (string Criterion, string[] Values)[] rows =
            {
                        ("Year", Year),
                        ("Season", Season),
                        ("Name", Name),
                        ("Acres", Acres),
                        ("Crop Type", CropType),
                        ("Harvest (kg)", HarvestKg),
                        ("Harvest per Acre", HarvestPerAcre),
                        ("Total Cost", TotalCost),
                        ("Total Income", TotalIncome),
                        ("Total Profit", TotalProfit),
                        ("Cost per kg", CostPerKg),
                        ("Price per kg", PricePerKg),
                        ("Profit per kg", ProfitPerKg),
                        ("Profit-to-Cost Ratio", ProfitForCost)
                        };

                foreach (var row in rows)
                {
                    table.Cell().Element(CellStyle).Text(row.Criterion);
                    table.Cell().Element(CellStyle).Text(row.Values[0] ?? "-");
                    table.Cell().Element(CellStyle).Text(row.Values[1] ?? "-");
                    table.Cell().Element(CellStyle).Text(row.Values[2] ?? "-");
                }

            });
                
            });

            page.Footer().Column(column =>
            {
                column.Item().PaddingTop(10)
                      .LineHorizontal(1)
                      .LineColor(Colors.Grey.Lighten2);

                column.Item().PaddingTop(15).AlignCenter().Width(150)
                      .Image(Logo2Path)
                      .FitArea();
            });
        });
    }

    static IContainer CellStyle(IContainer container) =>
        container.PaddingVertical(4).PaddingHorizontal(6)
                 .BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
}