using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using NIRManagementSystem.Models.Entities;

namespace NIRManagementSystem
{
    public class DocumentReportGenerator
    {
        private readonly string _connectionString;
        private readonly string _reportsPath;

        public DocumentReportGenerator(string connectionString)
        {
            _connectionString = connectionString;
            _reportsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");

            if (!Directory.Exists(_reportsPath))
            {
                Directory.CreateDirectory(_reportsPath);
            }
        }

        /// <summary>
        /// Генерирует служебную записку (Report1)
        /// </summary>
        public void GenerateReport1(
            ResearchWorks selectedWork,
            string eventName,
            string articleLink,
            List<NIRParticipant> participants,
            DataGridView dgvParticipants)
        {
            try
            {
                string fileName = $"Report1_Служебная_записка_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.docx";
                string filePath = Path.Combine(_reportsPath, fileName);

                using (WordprocessingDocument doc = WordprocessingDocument.Create(
                    filePath, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = doc.AddMainDocumentPart();
                    mainPart.Document = new Document(new Body());

                    Body body = mainPart.Document.Body;

                    AddHeading(body, "Служебная записка");
                    AddParagraph(body, "");
                    AddParagraph(body, $"Прошу зачесть публикацию {eventName}");
                    AddParagraph(body, "в счёт показателей публикационной активности ФИИР и учёта студентов принимавших участие в научной деятельности.");
                    AddParagraph(body, "");
                    AddParagraph(body, $"eLIBRARY ID (обязательно): {(string.IsNullOrEmpty(articleLink) ? "Не указана" : articleLink)}");
                    AddParagraph(body, "следующих авторов:");
                    AddParagraph(body, "");

                    AddParticipantsTable(body, dgvParticipants);
                    AddParagraph(body, "");
                    AddSignatureSection(body);

                    mainPart.Document.Save();
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });

                MessageBox.Show($"Документ успешно создан:\n{filePath}", "Успех");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при генерации Report1:\n{ex.Message}", ex);
            }
        }

        /// <summary>
        /// Генерирует анкету научного руководителя (Report2)
        /// </summary>
        public void GenerateReport2(
            Teacher teacher,
            List<Report> reports,
            List<ReportAward> reportAwards,
            DataGridView dgvEvents,
            DataGridView dgvAwards)
        {
            try
            {
                string fileName = $"Report2_Анкета_{teacher.FullName?.Replace(" ", "_") ?? "Teacher"}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.docx";
                string filePath = Path.Combine(_reportsPath, fileName);

                using (WordprocessingDocument doc = WordprocessingDocument.Create(
                    filePath, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = doc.AddMainDocumentPart();
                    mainPart.Document = new Document(new Body());

                    Body body = mainPart.Document.Body;

                    AddHeading(body, "Анкета");
                    AddParagraph(body, "научного руководителя для учета достижения студента в качестве выполнения показателя");
                    AddParagraph(body, "\"Руководство обучающимися, получившими награды на научных олимпиадах, конкурсах, выставках, конференциях российского и международного уровня, стипендии, гранты\"");
                    AddParagraph(body, "");

                    AddHeading(body, "Личные сведения научного руководителя(-ей):");
                    AddPersonalInfoTable(body, teacher);
                    AddParagraph(body, "");

                    AddHeading(body, "Сведения о мероприятии:");
                    AddEventsTable(body, dgvEvents);
                    AddParagraph(body, "");

                    AddHeading(body, "Сведения о награждении:");
                    AddAwardsTable(body, dgvAwards);
                    AddParagraph(body, "");

                    AddSignatureSectionReport2(body, teacher);

                    mainPart.Document.Save();
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });

                MessageBox.Show($"Анкета успешно создана:\n{filePath}", "Успех");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при генерации Report2:\n{ex.Message}", ex);
            }
        }

        private void AddHeading(Body body, string text)
        {
            Paragraph heading = new Paragraph();
            ParagraphProperties pPr = new ParagraphProperties();
            pPr.Append(new Justification { Val = JustificationValues.Center });
            heading.Append(pPr);

            Run run = new Run();
            RunProperties rPr = new RunProperties();
            rPr.Append(new Bold());
            rPr.Append(new FontSize { Val = "24" });
            run.Append(rPr);
            run.Append(new Text(text));

            heading.Append(run);
            body.Append(heading);
        }

        private void AddParagraph(Body body, string text)
        {
            Paragraph paragraph = new Paragraph();
            ParagraphProperties pPr = new ParagraphProperties();
            pPr.Append(new Justification { Val = JustificationValues.Left });
            paragraph.Append(pPr);

            if (!string.IsNullOrEmpty(text))
            {
                Run run = new Run();
                RunProperties rPr = new RunProperties();
                rPr.Append(new FontSize { Val = "22" });
                run.Append(rPr);
                run.Append(new Text(text));
                paragraph.Append(run);
            }

            body.Append(paragraph);
        }

        private void AddParticipantsTable(Body body, DataGridView dgv)
        {
            Table table = new Table();
            TableProperties tblPr = new TableProperties();
            SetTableBorders(tblPr);
            table.Append(tblPr);

            string[] headers = {
                "№ п/п",
                "Автор",
                "Должность в КуЗГТУ или статус",
                "Структурное подразделение",
                "Коэффициент участия (0,1-1)",
                "Подпись"
            };

            TableRow headerRow = new TableRow();
            foreach (var header in headers)
            {
                TableCell cell = new TableCell();
                cell.Append(CreateParagraphWithText(header, true));
                headerRow.Append(cell);
            }
            table.Append(headerRow);

            if (dgv.Rows.Count > 0)
            {
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (dgv.Rows[i].IsNewRow)
                        continue;

                    TableRow dataRow = new TableRow();
                    for (int j = 0; j < dgv.Columns.Count; j++)
                    {
                        object cellValue = dgv.Rows[i].Cells[j].Value;
                        string text = cellValue?.ToString() ?? "";
                        dataRow.Append(CreateTableCell(text));
                    }
                    table.Append(dataRow);
                }
            }

            body.Append(table);
        }

        private void AddPersonalInfoTable(Body body, Teacher teacher)
        {
            Table table = new Table();
            TableProperties tblPr = new TableProperties();
            SetTableBorders(tblPr);
            table.Append(tblPr);

            string[] headers = { "ФИО", "Должность, кафедра, институт", "Коэффициент участия руководителя, %" };
            TableRow headerRow = new TableRow();
            foreach (var header in headers)
            {
                TableCell cell = new TableCell();
                cell.Append(CreateParagraphWithText(header, true));
                headerRow.Append(cell);
            }
            table.Append(headerRow);

            TableRow dataRow = new TableRow();
            dataRow.Append(CreateTableCell(teacher.FullName ?? ""));
            dataRow.Append(CreateTableCell($"{teacher.Position?.PositionName ?? ""}, {teacher.Department?.Name ?? ""}, Филиал КузГТУ в г. Прокопьевск"));
            dataRow.Append(CreateTableCell("100"));
            table.Append(dataRow);

            body.Append(table);
        }

        private void AddEventsTable(Body body, DataGridView dgv)
        {
            Table table = new Table();
            TableProperties tblPr = new TableProperties();
            SetTableBorders(tblPr);
            table.Append(tblPr);

            string[] headers = {
                "Тип мероприятия",
                "Масштаб",
                "Организатор",
                "Название",
                "Дата",
                "Место",
                "Ссылка"
            };

            TableRow headerRow = new TableRow();
            foreach (var header in headers)
            {
                TableCell cell = new TableCell();
                cell.Append(CreateParagraphWithText(header, true));
                headerRow.Append(cell);
            }
            table.Append(headerRow);

            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                if (dgv.Rows[i].IsNewRow)
                    continue;

                bool isEmpty = true;
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    if (!string.IsNullOrWhiteSpace(dgv.Rows[i].Cells[j].Value?.ToString()))
                    {
                        isEmpty = false;
                        break;
                    }
                }

                if (isEmpty)
                    continue;

                TableRow dataRow = new TableRow();
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    object value = dgv.Rows[i].Cells[j].Value;
                    dataRow.Append(CreateTableCell(value?.ToString() ?? ""));
                }
                table.Append(dataRow);
            }

            body.Append(table);
        }

        private void AddAwardsTable(Body body, DataGridView dgv)
        {
            Table table = new Table();
            TableProperties tblPr = new TableProperties();
            SetTableBorders(tblPr);
            table.Append(tblPr);

            string[] headers = {
                "Вид награды",
                "ФИО, номер группы",
                "Институт"
            };

            TableRow headerRow = new TableRow();
            foreach (var header in headers)
            {
                TableCell cell = new TableCell();
                cell.Append(CreateParagraphWithText(header, true));
                headerRow.Append(cell);
            }
            table.Append(headerRow);

            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                if (dgv.Rows[i].IsNewRow)
                    continue;

                bool isEmpty = true;
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    if (!string.IsNullOrWhiteSpace(dgv.Rows[i].Cells[j].Value?.ToString()))
                    {
                        isEmpty = false;
                        break;
                    }
                }

                if (isEmpty)
                    continue;

                TableRow dataRow = new TableRow();
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    object value = dgv.Rows[i].Cells[j].Value;
                    dataRow.Append(CreateTableCell(value?.ToString() ?? ""));
                }
                table.Append(dataRow);
            }

            body.Append(table);
        }

        private void AddSignatureSection(Body body)
        {
            AddParagraph(body, "");
            AddParagraph(body, "Согласовано:");
            AddParagraph(body, "Начальник отдела НТР                                          Подпись.                    Кузин Е. Г.");
            AddParagraph(body, "");
            AddParagraph(body, "Руководитель структурного подразделения              Подпись.                    Мамаева М.С.");
        }

        private void AddSignatureSectionReport2(Body body, Teacher teacher)
        {
            AddParagraph(body, "");
            AddParagraph(body, "Научный руководитель");
            AddParagraph(body, $"Преподаватель _____________________ {teacher.FullName}");
            AddParagraph(body, "");
            AddParagraph(body, "ПОДТВЕРЖДАЮ");
            AddParagraph(body, "Заведующий кафедрой _____________________ Мамаева М.С.");
        }

        private TableCell CreateTableCell(string text)
        {
            TableCell cell = new TableCell();
            cell.Append(CreateParagraphWithText(text, false));
            return cell;
        }

        private Paragraph CreateParagraphWithText(string text, bool isBold = false)
        {
            Paragraph paragraph = new Paragraph();
            ParagraphProperties pPr = new ParagraphProperties();
            pPr.Append(new Justification { Val = JustificationValues.Left });
            paragraph.Append(pPr);

            Run run = new Run();
            RunProperties rPr = new RunProperties();

            if (isBold)
                rPr.Append(new Bold());

            rPr.Append(new FontSize { Val = "20" });
            run.Append(rPr);
            run.Append(new Text(text ?? ""));

            paragraph.Append(run);
            return paragraph;
        }

        private void SetTableBorders(TableProperties tblPr)
        {
            TableBorders borders = new TableBorders();
            borders.Append(new TopBorder { Val = BorderValues.Single, Size = 24 });
            borders.Append(new BottomBorder { Val = BorderValues.Single, Size = 24 });
            borders.Append(new LeftBorder { Val = BorderValues.Single, Size = 24 });
            borders.Append(new RightBorder { Val = BorderValues.Single, Size = 24 });
            borders.Append(new InsideHorizontalBorder { Val = BorderValues.Single, Size = 24 });
            borders.Append(new InsideVerticalBorder { Val = BorderValues.Single, Size = 24 });
            tblPr.Append(borders);
        }
    }
}