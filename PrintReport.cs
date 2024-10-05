using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public class PrintReport
    {
        private PrintDocument printDocument; // Instance of PrintDocument
        private DataGridView dataToPrint; // DataGridView to print
        private string[] columnHeaders; // Column headers to print

        // Constructor
        public PrintReport()
        {
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }

        // Method to print DataGridView
        public void PrintReceipt(DataGridView dataGridView, string[] headers = null)
        {
            dataToPrint = dataGridView; // Store the DataGridView to print
            columnHeaders = headers ?? GetColumnHeaders(dataGridView); // Use custom headers or extract from DataGridView

            PrintDialog printDialog = new PrintDialog
            {
                Document = printDocument // Assign the PrintDocument to the dialog
            };

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print(); // Start the print process
            }
        }

        // Event handler for printing the document
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float yPos = e.MarginBounds.Top; // Starting position for printing
            float leftMargin = e.MarginBounds.Left;

            // Print header
            Font headerFont = new Font("Arial", 12, FontStyle.Bold);
            e.Graphics.DrawString("Receipt\n\n", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += e.Graphics.MeasureString("Receipt\n\n", headerFont).Height;

            // Print column headers
            if (columnHeaders != null && columnHeaders.Length > 0)
            {
                Font bodyFont = new Font("Arial", 10, FontStyle.Bold);
                string headerLine = string.Join(" ", columnHeaders);
                e.Graphics.DrawString(headerLine, bodyFont, Brushes.Black, leftMargin, yPos);
                yPos += e.Graphics.MeasureString(headerLine, bodyFont).Height;
            }

            // Print DataGridView rows
            if (dataToPrint != null)
            {
                Font bodyFont = new Font("Arial", 10, FontStyle.Regular);
                foreach (DataGridViewRow row in dataToPrint.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string rowText = "";
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            rowText += $"{cell.Value?.ToString() ?? ""} "; // Append cell value to the row text
                        }

                        e.Graphics.DrawString(rowText, bodyFont, Brushes.Black, leftMargin, yPos);
                        yPos += e.Graphics.MeasureString(rowText, bodyFont).Height;
                    }
                }
            }

            // Print footer
            Font footerFont = new Font("Arial", 10, FontStyle.Italic);
            e.Graphics.DrawString("\nThank you for your payment!", footerFont, Brushes.Black, leftMargin, yPos);
        }

        // Helper method to get default column headers from DataGridView
        private string[] GetColumnHeaders(DataGridView dgv)
        {
            string[] headers = new string[dgv.ColumnCount];
            for (int i = 0; i < dgv.ColumnCount; i++)
            {
                headers[i] = dgv.Columns[i].HeaderText; // Store header text
            }
            return headers; // Return headers array
        }
    }
}
