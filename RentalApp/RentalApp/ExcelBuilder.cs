using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace RentalApp
{
    internal class ExcelBuilder
    {
        private readonly string _filePath;
        private readonly SheetData _sheetData;
        private readonly MergeCells _mergeCells;
        private readonly Columns _columns;
        private uint _rowIndex = 1;

        public ExcelBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentNullException(nameof(filePath));
            if (File.Exists(filePath)) File.Delete(filePath);

            _filePath = filePath;
            _sheetData = new SheetData();
            _mergeCells = new MergeCells();
            _columns = new Columns();
        }

        public ExcelBuilder AddHeader(string header, int startIndex, int count)
        {
            CreateCell(startIndex, _rowIndex, header, StyleIndex.BoldTextWithoutBorder);
            for (int i = startIndex + 1; i < startIndex + count; ++i)
                CreateCell(i, _rowIndex, "", StyleIndex.BoldTextWithoutBorder);

            _mergeCells.Append(new MergeCell()
            {
                Reference = new StringValue($"{GetExcelColumnName(startIndex)}{_rowIndex}:{GetExcelColumnName(startIndex + count - 1)}{_rowIndex}")
            });
            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddParagraph(string text, int columnIndex)
        {
            CreateCell(columnIndex, _rowIndex++, text, StyleIndex.SimpleTextWithoutBorder);
            return this;
        }

        public ExcelBuilder AddTable(int[] columnsWidths, List<string[]> data)
        {
            if (columnsWidths == null || columnsWidths.Length == 0) throw new ArgumentNullException(nameof(columnsWidths));
            if (data == null || data.Count == 0) throw new ArgumentNullException(nameof(data));
            if (data.Any(x => x.Length != columnsWidths.Length)) throw new InvalidOperationException("widths.Length != data.Length");

            uint counter = 1;
            int coef = 2;
            _columns.Append(columnsWidths.Select(x => new Column
            {
                Min = counter,
                Max = counter++,
                Width = x * coef,
                CustomWidth = true
            }));

            // Шапка (жирная, с границами)
            for (var j = 0; j < data.First().Length; ++j)
                CreateCell(j, _rowIndex, data.First()[j], StyleIndex.BoldTextWithBorder);
            _rowIndex++;

            // Данные (обычные, с границами)
            for (var i = 1; i < data.Count - 1; ++i)
            {
                for (var j = 0; j < data[i].Length; ++j)
                    CreateCell(j, _rowIndex, data[i][j], StyleIndex.SimpleTextWithBorder);
                _rowIndex++;
            }

            // Последняя строка (жирная, с границами)
            for (var j = 0; j < data.Last().Length; ++j)
                CreateCell(j, _rowIndex, data.Last()[j], StyleIndex.BoldTextWithBorder);
            _rowIndex++;

            return this;
        }

        public void Build()
        {
            using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheetDocument.AddWorkbookPart();
            GenerateStyle(workbookPart);
            workbookPart.Workbook = new Workbook();
            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet();
            if (_columns.HasChildren) worksheetPart.Worksheet.Append(_columns);
            worksheetPart.Worksheet.Append(_sheetData);

            var sheets = spreadsheetDocument.WorkbookPart!.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet()
            {
                Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Лист 1"
            };
            sheets.Append(sheet);

            if (_mergeCells.HasChildren)
                worksheetPart.Worksheet.InsertAfter(_mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());
        }

        private static void GenerateStyle(WorkbookPart workbookPart)
        {
            var workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            workbookStylesPart.Stylesheet = new Stylesheet();

            var fonts = new Fonts() { Count = 2, KnownFonts = BooleanValue.FromBoolean(true) };
            // обычный
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font
            {
                FontSize = new FontSize() { Val = 11 },
                FontName = new FontName() { Val = "Calibri" },
                FontFamilyNumbering = new FontFamilyNumbering() { Val = 2 },
                FontScheme = new FontScheme() { Val = new EnumValue<FontSchemeValues>(FontSchemeValues.Minor) }
            });
            // жирный
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font
            {
                Bold = new Bold(),
                FontSize = new FontSize() { Val = 11 },
                FontName = new FontName() { Val = "Calibri" },
                FontFamilyNumbering = new FontFamilyNumbering() { Val = 2 },
                FontScheme = new FontScheme() { Val = new EnumValue<FontSchemeValues>(FontSchemeValues.Minor) }
            });
            workbookStylesPart.Stylesheet.Append(fonts);

            var fills = new Fills() { Count = 1 };
            fills.Append(new Fill { PatternFill = new PatternFill() { PatternType = new EnumValue<PatternValues>(PatternValues.None) } });
            workbookStylesPart.Stylesheet.Append(fills);

            var borders = new Borders() { Count = 2 };
            // без границ
            borders.Append(new Border
            {
                LeftBorder = new LeftBorder(),
                RightBorder = new RightBorder(),
                TopBorder = new TopBorder(),
                BottomBorder = new BottomBorder(),
                DiagonalBorder = new DiagonalBorder()
            });
            // с границами
            borders.Append(new Border
            {
                LeftBorder = new LeftBorder { Style = BorderStyleValues.Thin },
                RightBorder = new RightBorder { Style = BorderStyleValues.Thin },
                TopBorder = new TopBorder { Style = BorderStyleValues.Thin },
                BottomBorder = new BottomBorder { Style = BorderStyleValues.Thin },
                DiagonalBorder = new DiagonalBorder()
            });
            workbookStylesPart.Stylesheet.Append(borders);

            var cellFormats = new CellFormats() { Count = 4 };
            // 0: обычный без границ
            cellFormats.Append(new CellFormat
            {
                NumberFormatId = 0,
                FormatId = 0,
                FontId = 0,
                BorderId = 0,
                FillId = 0,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            // 1: обычный с границами
            cellFormats.Append(new CellFormat
            {
                NumberFormatId = 0,
                FormatId = 0,
                FontId = 0,
                BorderId = 1,
                FillId = 0,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            // 2: жирный с границами
            cellFormats.Append(new CellFormat
            {
                NumberFormatId = 0,
                FormatId = 0,
                FontId = 1,
                BorderId = 1,
                FillId = 0,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            // 3: жирный без границ
            cellFormats.Append(new CellFormat
            {
                NumberFormatId = 0,
                FormatId = 0,
                FontId = 1,
                BorderId = 0,
                FillId = 0,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            });
            workbookStylesPart.Stylesheet.Append(cellFormats);
        }

        private enum StyleIndex
        {
            SimpleTextWithoutBorder = 0,
            SimpleTextWithBorder = 1,
            BoldTextWithBorder = 2,
            BoldTextWithoutBorder = 3
        }

        private void CreateCell(int columnIndex, uint rowIndex, string text, StyleIndex styleIndex)
        {
            var columnName = GetExcelColumnName(columnIndex);
            var cellReference = columnName + rowIndex;
            var row = _sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex! == rowIndex);
            if (row == null)
            {
                row = new Row() { RowIndex = rowIndex };
                _sheetData.Append(row);
            }

            var newCell = row.Elements<Cell>().FirstOrDefault(c => c.CellReference != null && c.CellReference.Value == cellReference);
            if (newCell == null)
            {
                Cell? refCell = null;
                foreach (Cell cell in row.Elements<Cell>())
                {
                    if (cell.CellReference?.Value != null && cell.CellReference.Value.Length == cellReference.Length)
                    {
                        if (string.Compare(cell.CellReference.Value, cellReference, true) > 0)
                        {
                            refCell = cell;
                            break;
                        }
                    }
                }
                newCell = new Cell() { CellReference = cellReference };
                row.InsertBefore(newCell, refCell);
            }

            newCell.CellValue = new CellValue(text);
            newCell.DataType = CellValues.String;
            newCell.StyleIndex = (uint)styleIndex;
        }

        private static string GetExcelColumnName(int columnNumber)
        {
            columnNumber += 1;
            int dividend = columnNumber;
            string columnName = string.Empty;
            int modulo;
            while (dividend > 0)
            {
                modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }
    }
}