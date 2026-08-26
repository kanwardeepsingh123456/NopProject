using iTextSharp.text;
using iTextSharp.text.pdf;
using Nop.Services.Localization;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.Pdf;

public static class CustomCartPdfBuilder
{
    public static async Task BuildAsync(
        Stream stream,
        CustomCartModel model,
        ILocalizationService localizationService)
    {
        await Build(stream, model, localizationService);
    }

    private static async Task Build(
        Stream stream,
        CustomCartModel model,
        ILocalizationService localizationService)
    {
        var document = new Document(PageSize.A4, 30, 30, 30, 30);
        var writer = PdfWriter.GetInstance(document, stream);

        try
        {
            document.Open();

            // Fonts

            var titleFont = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD,
                14,
                BaseColor.Black);

            var labelBoldFont = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD,
                9,
                BaseColor.Black);

            var normalFont = FontFactory.GetFont(
                FontFactory.HELVETICA,
                9,
                BaseColor.Black);

            var smallFont = FontFactory.GetFont(
                FontFactory.HELVETICA,
                8,
                BaseColor.Black);

            var italicFont = FontFactory.GetFont(
                FontFactory.HELVETICA_OBLIQUE,
                8,
                BaseColor.Black);

            var headerFont = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD,
                8,
                BaseColor.Black);

            var tableFont = FontFactory.GetFont(
                FontFactory.HELVETICA,
                8,
                BaseColor.Black);

            var tableBoldFont = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD,
                8,
                BaseColor.Black);

            // Title
            var shoppingCartDownload =
                await localizationService.GetResourceAsync("SHOPPINGCARTDOWNLOAD");

            document.Add(new Paragraph(
                shoppingCartDownload,
                titleFont)
            {
                SpacingAfter = 10
            });

            // Top block
            var topTable = new PdfPTable(2)
            {
                WidthPercentage = 100
            };

            topTable.SetWidths(new float[] { 1.3f, 1f });

            // Left column
            var left = new PdfPCell
            {
                Border = Rectangle.NO_BORDER,
                Padding = 0
            };

            var orderDate =
                await localizationService.GetResourceAsync("OrderDate");

            var orderStatus =
                await localizationService.GetResourceAsync("OrderStatus");

            var invoiceTo =
                await localizationService.GetResourceAsync("InvoiceTo");

            left.AddElement(new Paragraph(
                $"{orderDate} {model.OrderDate:d MMMM yyyy}",
                normalFont));

            left.AddElement(new Paragraph(
                $"{orderStatus} {model.OrderStatusText}",
                normalFont)
            {
                SpacingAfter = 8
            });

            if (!string.IsNullOrWhiteSpace(model.CustomerFullName) ||
                model.CustomerAddressLines?.Any() == true)
            {
                left.AddElement(new Paragraph(
                    invoiceTo,
                    labelBoldFont));

                if (!string.IsNullOrWhiteSpace(model.CustomerFullName))
                {
                    left.AddElement(new Paragraph(
                        model.CustomerFullName,
                        normalFont));
                }

                if (!string.IsNullOrWhiteSpace(model.CustomerEmail))
                {
                    left.AddElement(new Paragraph(
                        model.CustomerEmail,
                        normalFont));
                }

                if (model.CustomerAddressLines != null)
                {
                    foreach (var line in model.CustomerAddressLines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            left.AddElement(new Paragraph(
                                line,
                                normalFont));
                        }
                    }
                }
            }

            topTable.AddCell(left);

            // Right column
            var right = new PdfPCell
            {
                Border = Rectangle.NO_BORDER,
                Padding = 0
            };

            var phone =
                await localizationService.GetResourceAsync("Phone");

            var paymentMethod =
                await localizationService.GetResourceAsync("PaymentMethod");

            if (!string.IsNullOrWhiteSpace(model.CompanyPhone))
            {
                right.AddElement(new Paragraph(
                    $"P: {model.CompanyPhone}",
                    normalFont));
            }

            if (!string.IsNullOrWhiteSpace(model.CompanyEmail))
            {
                right.AddElement(new Paragraph(
                    $"E: {model.CompanyEmail}",
                    normalFont));
            }

            if (!string.IsNullOrWhiteSpace(model.CompanyWebsite))
            {
                right.AddElement(new Paragraph(
                    $"W: {model.CompanyWebsite}",
                    normalFont)
                {
                    SpacingAfter = 8
                });
            }

            if (!string.IsNullOrWhiteSpace(model.CustomerPhone))
            {
                right.AddElement(new Paragraph(
                    $"{phone} {model.CustomerPhone}",
                    normalFont));
            }

            if (!string.IsNullOrWhiteSpace(model.PaymentMethodText))
            {
                right.AddElement(new Paragraph(
                    $"{paymentMethod} {model.PaymentMethodText}",
                    normalFont));
            }

            topTable.AddCell(right);

            document.Add(topTable);

            document.Add(new Paragraph(
                " ",
                smallFont)
            {
                SpacingAfter = 6
            });

            // Items table
            var table = new PdfPTable(6)
            {
                WidthPercentage = 100
            };

            table.SetWidths(new float[]
            {
                1.4f,
                3.6f,
                1.6f,
                1.4f,
                0.7f,
                1.6f
            });

            var sku =
                await localizationService.GetResourceAsync("SKU");

            var name =
                await localizationService.GetResourceAsync("Name");

            var warehouseName =
                await localizationService.GetResourceAsync("WarehouseName");

            var unitPriceExclGST =
                await localizationService.GetResourceAsync("UnitPriceexclGST");

            var qty =
                await localizationService.GetResourceAsync("Qty");

            var totalPriceExclGST =
                await localizationService.GetResourceAsync("TotalPriceexclGST");

            var uom =
                await localizationService.GetResourceAsync("UOM");

            AddHeader(
                table,
                sku,
                headerFont,
                Element.ALIGN_LEFT);

            AddHeader(
                table,
                name,
                headerFont,
                Element.ALIGN_LEFT);

            AddHeader(
                table,
                warehouseName,
                headerFont,
                Element.ALIGN_LEFT);

            AddHeader(
                table,
                unitPriceExclGST,
                headerFont,
                Element.ALIGN_RIGHT);

            AddHeader(
                table,
                qty,
                headerFont,
                Element.ALIGN_RIGHT);

            AddHeader(
                table,
                totalPriceExclGST,
                headerFont,
                Element.ALIGN_RIGHT);

            // Product items
            if (model?.Items != null)
            {
                foreach (var item in model.Items)
                {
                    AddBodyCell(
                        table,
                        item.Sku ?? string.Empty,
                        tableFont,
                        Element.ALIGN_LEFT);

                    var nameCell = new PdfPCell
                    {
                        Border = Rectangle.BOX,
                        BorderWidth = 0.5f,
                        Padding = 5,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        VerticalAlignment = Element.ALIGN_TOP
                    };

                    nameCell.AddElement(new Paragraph(
                        item.ProductName ?? string.Empty,
                        tableFont));

                    if (!string.IsNullOrWhiteSpace(item.UnitOfMeasure))
                    {
                        nameCell.AddElement(new Paragraph(
                            $"{uom} {item.UnitOfMeasure}",
                            tableFont)
                        {
                            SpacingBefore = 2
                        });
                    }

                    table.AddCell(nameCell);

                    AddBodyCell(
                        table,
                        item.WarehouseName ?? string.Empty,
                        tableFont,
                        Element.ALIGN_LEFT);

                    AddBodyCell(
                        table,
                        item.UnitPriceExclTax ?? string.Empty,
                        tableFont,
                        Element.ALIGN_RIGHT);

                    AddBodyCell(
                        table,
                        item.Quantity.ToString(),
                        tableFont,
                        Element.ALIGN_RIGHT);

                    AddBodyCell(
                        table,
                        item.SubTotalExclTax ?? string.Empty,
                        tableFont,
                        Element.ALIGN_RIGHT);
                }
            }

            // Summary
            var summary = model?.OrderSummary;

            var subTotal =
                await localizationService.GetResourceAsync("SubTotal");

            var discountCode =
                await localizationService.GetResourceAsync("DiscountCode");

            var discountTotal =
                await localizationService.GetResourceAsync("DiscountTotal");

            var shippingEstimate =
                await localizationService.GetResourceAsync("Shippingestimate");

            var gstTax =
                await localizationService.GetResourceAsync("GSTTax");

            var total =
                await localizationService.GetResourceAsync("Total");

            var allPricesEntered =
                await localizationService.GetResourceAsync("AllPricesEntered");

            var orderOff =
                await localizationService.GetResourceAsync("orderoff");

            var fixOrEmail =
                await localizationService.GetResourceAsync("FixOrEmail");

            var signed =
                await localizationService.GetResourceAsync("Signed");

            AddSummaryRow(
                table,
                subTotal,
                summary?.SubTotalFormatted,
                tableFont,
                3);

            AddSummaryRow(
                table,
                discountCode,
                summary?.DiscountApplied == true
                    ? summary.DiscountCouponCode
                    : null,
                tableFont,
                3);

            AddSummaryRow(
                table,
                discountTotal,
                summary?.DiscountApplied == true
                    ? summary.DiscountAmountFormatted
                    : null,
                tableFont,
                3);

            AddSummaryRow(
                table,
                shippingEstimate,
                summary?.TotalShippingKnown == true
                    ? summary.TotalShippingFormatted
                    : null,
                tableFont,
                3);

            AddSummaryRow(
                table,
                gstTax,
                summary?.GstTaxFormatted,
                tableFont,
                3);

            AddSummaryRow(
                table,
                total,
                summary?.TotalFormatted,
                tableBoldFont,
                3);

            document.Add(table);

            // Footer / disclaimer
            document.Add(new Paragraph(
                " ",
                smallFont)
            {
                SpacingBefore = 10
            });

            document.Add(new Paragraph(
                allPricesEntered,
                italicFont)
            {
                SpacingAfter = 14
            });

            document.Add(new Paragraph(
                orderOff,
                normalFont));

            // Contact us - Call
            var callLine = !string.IsNullOrWhiteSpace(model?.CompanyPhone)
                ? string.Format(
                    await localizationService.GetResourceAsync(
                        "ContactUs.CallUsWithPhone"),
                    model.CompanyPhone)
                : await localizationService.GetResourceAsync(
                    "ContactUs.CallUsWithoutPhone");

            document.Add(new Paragraph(
                $"\u2022 {callLine}",
                smallFont));

            // Contact us - Email
            document.Add(new Paragraph(
                $"\u2022 {fixOrEmail}",
                smallFont)
            {
                SpacingAfter = 20
            });

            // Signed
            document.Add(new Paragraph(
                signed,
                smallFont));
        }
        finally
        {
            document.Close();
            writer.Close();
        }
    }

    // Header cell
    private static void AddHeader(
        PdfPTable table,
        string text,
        Font font,
        int alignment)
    {
        var cell = new PdfPCell(
            new Phrase(
                text ?? string.Empty,
                font))
        {
            Border = Rectangle.BOX,
            BorderWidth = 0.5f,
            Padding = 4,
            HorizontalAlignment = alignment,
            VerticalAlignment = Element.ALIGN_MIDDLE,
            BackgroundColor = new BaseColor(235, 235, 235)
        };

        table.AddCell(cell);
    }
     
    // Body cell
    private static void AddBodyCell(
        PdfPTable table,
        string text,
        Font font,
        int alignment)
    {
        var cell = new PdfPCell(
            new Phrase(
                text ?? string.Empty,
                font))
        {
            Border = Rectangle.BOX,
            BorderWidth = 0.5f,
            Padding = 5,
            HorizontalAlignment = alignment,
            VerticalAlignment = Element.ALIGN_TOP
        };

        table.AddCell(cell);
    }
     
    // Summary row 
    private static void AddSummaryRow(
        PdfPTable table,
        string label,
        string value,
        Font font,
        int blankColumns)
    {
        for (var i = 0; i < blankColumns; i++)
        {
            table.AddCell(new PdfPCell
            {
                Border = Rectangle.NO_BORDER,
                FixedHeight = 20
            });
        }

        var labelCell = new PdfPCell(
            new Phrase(
                label ?? string.Empty,
                font))
        {
            Colspan = 2,
            Border = Rectangle.BOX,
            BorderWidth = 0.5f,
            Padding = 4,
            HorizontalAlignment = Element.ALIGN_RIGHT,
            VerticalAlignment = Element.ALIGN_MIDDLE,
            BackgroundColor = new BaseColor(245, 245, 245)
        };

        table.AddCell(labelCell);

        var valueCell = new PdfPCell(
            new Phrase(
                string.IsNullOrWhiteSpace(value)
                    ? "-"
                    : value,
                font))
        {
            Border = Rectangle.BOX,
            BorderWidth = 0.5f,
            Padding = 4,
            HorizontalAlignment = Element.ALIGN_RIGHT,
            VerticalAlignment = Element.ALIGN_MIDDLE
        };

        table.AddCell(valueCell);
    }
}