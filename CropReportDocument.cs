using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;

public class CropReportDocument : IDocument
{
    public string BusinessName { get; set; }
    public string LogoPath { get; set; }
    public string Logo2Path { get; set; }
    public string FieldID { get; set; }
    public string Year { get; set; }
    public string Season { get; set; }
    public string Acres { get; set; }
    public string CropType { get; set; }
    public string DatePlanted { get; set; }
    public string CurrentStage { get; set; }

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
                      .Text("Crop Cycle Report")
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

                AddBullet($"Field ID: {FieldID}");
                AddBullet($"Year: {Year}");
                AddBullet($"Season: {Season}");
                AddBullet($"Acres: {Acres}");
                AddBullet($"Crop Type: {CropType}");
                AddBullet($"Date Planted: {DatePlanted:yyyy-MM-dd}");
                AddBullet($"Current Stage: {CurrentStage}");

                column.Item().PaddingTop(20)
                      .Text($"This report summarizes the crop cycle for field {FieldID} during the {Season} season of {Year}. " +
                            $"The crop type {CropType} spans {Acres} acres and is currently in the {CurrentStage} stage, planted on {DatePlanted:yyyy-MM-dd}.")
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