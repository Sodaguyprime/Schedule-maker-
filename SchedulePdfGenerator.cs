using System.Collections.Generic;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ScheduleEditor
{
    public class SchedulePdfGenerator
    {
        public static void GeneratePdf(List<WeekSchedule> scheduleData, string filePath)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Height(60)
                        .Background(Colors.Grey.Lighten3)
                        .Padding(10)
                        .Column(column =>
                        {
                            column.Item().AlignCenter().Text("Rheumatology Unit Schedule of Clinical Activities and On-call Rota")
                                .FontSize(16)
                                .Bold();

                            column.Item().AlignCenter().Text($"Generated: {System.DateTime.Now:MMMM dd, yyyy}")
                                .FontSize(10)
                                .FontColor(Colors.Grey.Darken2);
                        });

                    page.Content()
                        .PaddingVertical(10)
                        .Column(column =>
                        {
                            foreach (var week in scheduleData)
                            {
                                // Week header
                                column.Item().PaddingTop(15).Text(week.WeekName)
                                    .FontSize(14)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken2);

                                // Week table
                                column.Item().PaddingTop(5).Table(table =>
                                {
                                    // Define columns
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(90);  // Date
                                        columns.RelativeColumn();     // DayCare Spec
                                        columns.RelativeColumn();     // DayCare Cons
                                        columns.RelativeColumn();     // Clinic Spec
                                        columns.RelativeColumn();     // Clinic Cons
                                        columns.RelativeColumn();     // On-call
                                    });

                                    // Header rows
                                    table.Header(header =>
                                    {
                                        // FIRST ROW - Main headers
                                        header.Cell().RowSpan(2).Background(Colors.Grey.Darken3)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Day/Date").FontColor(Colors.White).Bold();

                                        header.Cell().ColumnSpan(2).Background(Colors.Grey.Darken3)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Day Care Unit/Consults").FontColor(Colors.White).Bold();

                                        header.Cell().ColumnSpan(2).Background(Colors.Grey.Darken3)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Clinic").FontColor(Colors.White).Bold();

                                        header.Cell().RowSpan(2).Background(Colors.Grey.Darken3)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Consultant On-call").FontColor(Colors.White).Bold();

                                        // SECOND ROW - Sub-headers for Day Care Unit/Consults
                                        header.Cell().Background(Colors.Grey.Darken2)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Specialist").FontColor(Colors.White).Bold();

                                        header.Cell().Background(Colors.Grey.Darken2)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Consultant").FontColor(Colors.White).Bold();

                                        // SECOND ROW - Sub-headers for Clinic
                                        header.Cell().Background(Colors.Grey.Darken2)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Specialist").FontColor(Colors.White).Bold();

                                        header.Cell().Background(Colors.Grey.Darken2)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text("Consultant").FontColor(Colors.White).Bold();
                                    });

                                    // Data rows
                                    foreach (var day in week.Days)
                                    {
                                        // Date cell
                                        table.Cell().Background(Colors.Grey.Lighten3)
                                            .BorderBottom(1).BorderColor(Colors.Grey.Medium)
                                            .Padding(5).AlignCenter().AlignMiddle()
                                            .Text(day.Date).Bold();

                                        // DayCare Specialist
                                        table.Cell().Border(1).BorderColor(Colors.Grey.Medium)
                                            .Padding(5).AlignCenter().AlignTop()
                                            .Column(col =>
                                            {
                                                AddCellContent(col, day.DayCareSpec);
                                            });

                                        // DayCare Consultant
                                        table.Cell().Border(1).BorderColor(Colors.Grey.Medium)
                                            .Padding(5).AlignCenter().AlignTop()
                                            .Column(col =>
                                            {
                                                AddCellContent(col, day.DayCareCons);
                                            });

                                        // Clinic Specialist
                                        table.Cell().Border(1).BorderColor(Colors.Grey.Medium)
                                            .Padding(5).AlignCenter().AlignTop()
                                            .Column(col =>
                                            {
                                                AddCellContent(col, day.ClinicSpec);
                                            });

                                        // Clinic Consultant
                                        table.Cell().Border(1).BorderColor(Colors.Grey.Medium)
                                            .Padding(5).AlignCenter().AlignTop()
                                            .Column(col =>
                                            {
                                                AddCellContent(col, day.ClinicCons);
                                            });

                                        // On-call
                                        table.Cell().Border(1).BorderColor(Colors.Grey.Medium)
                                            .Padding(5).AlignCenter().AlignTop()
                                            .Column(col =>
                                            {
                                                AddCellContent(col, day.OnCall);
                                            });
                                    }
                                });

                                // Add spacing between weeks
                                column.Item().PaddingBottom(10);
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                            x.Span(" of ");
                            x.TotalPages();
                        });
                });
            })
            .GeneratePdf(filePath);
        }

        private static void AddCellContent(ColumnDescriptor column, List<string> items)
        {
            if (items == null || items.Count == 0)
                return;

            foreach (var item in items)
            {
                var backgroundColor = GetItemBackgroundColor(item);
                var textColor = GetItemTextColor(item);
                var displayText = item == "BLACK_BOX" ? "" : item;

                column.Item().Background(backgroundColor)
                    .Padding(3)
                    .AlignCenter()
                    .Text(displayText)
                    .FontColor(textColor)
                    .Bold()
                    .FontSize(9);
            }
        }

        private static string GetItemBackgroundColor(string item)
        {
            return item switch
            {
                "BLOCKED" => Colors.Grey.Darken1,
                "Holiday" => Colors.Blue.Medium,
                "consult" => Colors.Teal.Medium,
                "BLACK_BOX" => Colors.Black,
                _ => Colors.Green.Medium
            };
        }

        private static string GetItemTextColor(string item)
        {
            return Colors.White;
        }
    }
}