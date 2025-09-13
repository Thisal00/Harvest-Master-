using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;

public class HarvestDataReport : IDocument
{
    public string BusinessName { get; set; }
    public string LogoPath { get; set; }
    public string Logo2Path { get; set; }

    public int FieldId { get; set; }
    public string Year { get; set; }
    public string Season { get; set; }
    public string CropType { get; set; }
    public double Acres { get; set; }
    public double HarvestKg { get; set; }
    public double HarvestAcre { get; set; }
    public double TotalCost { get; set; }
    public double TotalIncome { get; set; }
    public double TotalProfit { get; set; }
    public double CostPerKg { get; set; }
    public double PricePerKg { get; set; }
    public double ProfitPerKg { get; set; }
    public double CostProfit { get; set; }

    public DocumentSettings GetSettings() => DocumentSettings.Default;
    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(x => x.FontSize(12));

            page.Header().Column(column =>
            {
                column.Item().AlignCenter().Width(120)
                      .Image(LogoPath)
                      .FitArea();

                column.Item().AlignCenter()
                      .Text(BusinessName)
                      .FontSize(24)
                      .Bold()
                      .FontColor(QuestPDF.Infrastructure.Color.FromHex("#228B22"));

                column.Item().AlignRight().PaddingTop(5)
                      .Text(DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
                      .FontSize(10);

                column.Item().PaddingTop(5)
                      .LineHorizontal(1)
                      .LineColor(Colors.Grey.Lighten2);

                column.Item().PaddingTop(15).AlignCenter().PaddingBottom(25)
                      .Text("Harvest Data Report")
                      .FontSize(18)
                      .SemiBold();
            });

            page.Content().Column(column =>
            {
                column.Spacing(7);

                void AddBullet(string text)
                {
                    column.Item().Row(row =>
                    {
                        row.ConstantItem(10).Text("•");
                        row.RelativeItem().Text(text);
                    });
                }

                AddBullet($"Field ID: {FieldId}");
                AddBullet($"Year: {Year}");
                AddBullet($"Season: {Season}");
                AddBullet($"Crop Type: {CropType}");
                AddBullet($"Acres: {Acres:N2}");
                AddBullet($"Harvest (Kg): {HarvestKg:N2}");
                AddBullet($"Harvest per Acre (Kg): {HarvestAcre:N2}");
                AddBullet($"Total Cost: Rs.{TotalCost:N2}");
                AddBullet($"Total Income: Rs.{TotalIncome:N2}");
                AddBullet($"Total Profit: Rs.{TotalProfit:N2}");
                AddBullet($"Cost per Kg: Rs.{CostPerKg:N2}");
                AddBullet($"Price per Kg: Rs.{PricePerKg:N2}");
                AddBullet($"Profit per Kg: Rs.{ProfitPerKg:N2}");
                AddBullet($"Cost/Profit Ratio: {CostProfit:N2}%");

                column.Item().PaddingTop(20)
                      .Text($"This report presents the harvest performance for field {FieldId} during the {Season} season of {Year}. " +
                            $"The crop type {CropType} spans {Acres:N2} acres and produced {HarvestKg:N2} kg overall " +
                            $"({HarvestAcre:N2} kg per acre). " +
                            $"The total cost incurred was Rs.{TotalCost:N2}, generating an income of Rs.{TotalIncome:N2} " +
                            $"and a profit of Rs.{TotalProfit:N2}. On a per kilogram basis, the crop cost Rs.{CostPerKg:N2} to produce, " +
                            $"was sold at Rs.{PricePerKg:N2}, achieving a profit margin of Rs.{ProfitPerKg:N2} per kg. " +
                            $"The profit for cost percentage stands at {CostProfit:N2}%.")
                      .FontSize(12)
                      .LineHeight(1.4f);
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
}
