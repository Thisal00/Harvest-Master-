using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;

public class IrrigationReport : IDocument
{
    public string BusinessName { get; set; }
    public string LogoPath { get; set; }
    public string Logo2Path { get; set; }

    public int FieldId { get; set; }
    public string FieldName { get; set; }
    public string SoilType { get; set; }
    public string CropType { get; set; }
    public double AcresUsed { get; set; }
    public DateTime DatePlanted { get; set; }
    public string CropStage { get; set; }
    public double AvgTemps { get; set; }
    public double AvgShowers { get; set; }
    public double IrrigationNeed { get; set; }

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
                      .FontSize(22)
                      .Bold()
                      .FontColor(QuestPDF.Infrastructure.Color.FromHex("#228B22"));

                column.Item().AlignRight().PaddingTop(5)
                      .Text(DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
                      .FontSize(10);

                column.Item().PaddingTop(5)
                      .LineHorizontal(1)
                      .LineColor(Colors.Grey.Lighten2);

                column.Item().PaddingTop(15).AlignCenter().PaddingBottom(5)
                      .Text("Weekly Irrigation Report")
                      .FontSize(18)
                      .SemiBold();
                column.Item().PaddingTop(5).AlignCenter().PaddingBottom(20)
                      .Text($"{DateTime.Today:yyyy-MM-dd} - {DateTime.Today.AddDays(7):yyyy-MM-dd}")
                      .FontSize(14)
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
                AddBullet($"Field Name: {FieldName}");
                AddBullet($"Soil Type: {SoilType}");
                AddBullet($"Crop Type: {CropType}");
                AddBullet($"Acres Used: {AcresUsed:N2}");
                AddBullet($"Date Planted: {DatePlanted:yyyy-MM-dd}");
                AddBullet($"Current Crop Stage: {CropStage}");
                AddBullet($"Average Temperature (Week): {AvgTemps:N2} °C");
                AddBullet($"Average Showers (Week): {AvgShowers:N2} mm");
                AddBullet($"Estimated Irrigation Need (Next Week): {IrrigationNeed:N2} Litres");

                column.Item().PaddingTop(20)
                      .Text($"This weekly irrigation report for the Field '{FieldName}' (Field ID {FieldId}) provides an estimate of water requirements " +
                            $"based on soil type {SoilType}, crop type {CropType}, and current crop stage {CropStage}. " +
                            $"The field spans {AcresUsed:N2} acres and was planted on {DatePlanted:yyyy-MM-dd}. " +
                            $"For the next 7 days, an average temperature of {AvgTemps:N2} °C and an average rainfall of {AvgShowers:N2} mm can be expected. " +
                            $"The estimated irrigation requirement for the upcoming week is {IrrigationNeed:N2} Litres, to ensure optimal crop growth.")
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
