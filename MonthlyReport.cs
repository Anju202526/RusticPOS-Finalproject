#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace WinFormsApp2
{
    public partial class MonthlyReport : Form
    {
        const string TRANSACTION_FILE = "Transaction.txt";

        public MonthlyReport()
        {
            InitializeComponent();
            this.BtnGenerate.Click += BtnGenerate_Click;
            this.BtnSave.Click += BtnSave_Click;
            this.BtnExit.Click += BtnExit_Click;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            DateTime selectedMonth = DtpReportMonth.Value;
            GenerateTabularMonthlyReport(selectedMonth.Year, selectedMonth.Month);
        }

        private void GenerateTabularMonthlyReport(int year, int month)
        {
            RtbReportOutput.Clear();
            if (!File.Exists(TRANSACTION_FILE))
            {
                MessageBox.Show("Transaction file not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Data storage: Week 1 (1-7), Week 2 (8-14), Week 3 (15-21), Week 4 (22-28), Week 5 (29+)
            decimal[] weeklyTotals = new decimal[5];
            int totalItemsSold = 0;
            decimal grandTotal = 0;
            List<string> currentRecord = new List<string>();

            try
            {
                using (StreamReader reader = new StreamReader(TRANSACTION_FILE))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (line.StartsWith("---"))
                        {
                            // Validate record has enough lines (ID, Date, etc.)
                            if (currentRecord.Count >= 2)
                            {
                                // Date is typically the 2nd line in the block
                                if (DateTime.TryParse(currentRecord[1].Trim(), out DateTime date))
                                {
                                    // Filter for chosen year and month
                                    if (date.Year == year && date.Month == month)
                                    {
                                        // Determine which week of the month the day falls into
                                        int weekIndex = (date.Day - 1) / 7;
                                        if (weekIndex > 4) weekIndex = 4;

                                        foreach (string recordLine in currentRecord)
                                        {
                                            // 1. Calculate Items: Search for ' x ' pattern (e.g., "2 x Croissant")
                                            if (recordLine.Contains(" x "))
                                            {
                                                string[] qtyPart = recordLine.Split('x');
                                                if (int.TryParse(qtyPart[0].Trim(), out int qty))
                                                {
                                                    totalItemsSold += qty;
                                                }
                                            }

                                            // 2. Calculate Revenue: Search for 'TOTAL|'
                                            if (recordLine.Contains("TOTAL|"))
                                            {
                                                string[] parts = recordLine.Split('|');
                                                if (parts.Length == 2 && decimal.TryParse(parts[1], out decimal amount))
                                                {
                                                    weeklyTotals[weekIndex] += amount;
                                                    grandTotal += amount;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            currentRecord.Clear();
                        }
                        else if (!string.IsNullOrWhiteSpace(line))
                        {
                            currentRecord.Add(line);
                        }
                    }
                }

                // Display the report in a tabular format
                DisplayTabularData(year, month, totalItemsSold, weeklyTotals, grandTotal);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DisplayTabularData(int year, int month, int items, decimal[] weeks, decimal total)
        {
            string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==========================================================");
            sb.AppendLine($"           MONTHLY PERFORMANCE: {monthName.ToUpper()}");
            sb.AppendLine("==========================================================");
            sb.AppendLine(string.Format("{0,-25} | {1,15}", "DESCRIPTION", "VALUE"));
            sb.AppendLine("----------------------------------------------------------");
            sb.AppendLine(string.Format("{0,-25} | {1,15}", "Total Number of Items", items));
            sb.AppendLine("----------------------------------------------------------");
            sb.AppendLine(string.Format("{0,-25} | {1,15:C2}", "Week 1 Sales (1st-7th)", weeks[0]));
            sb.AppendLine(string.Format("{0,-25} | {1,15:C2}", "Week 2 Sales (8th-14th)", weeks[1]));
            sb.AppendLine(string.Format("{0,-25} | {1,15:C2}", "Week 3 Sales (15th-21st)", weeks[2]));
            sb.AppendLine(string.Format("{0,-25} | {1,15:C2}", "Week 4 Sales (22nd-28th)", weeks[3]));
            if (weeks[4] > 0)
                sb.AppendLine(string.Format("{0,-25} | {1,15:C2}", "Week 5 Sales (29th+)", weeks[4]));

            sb.AppendLine("----------------------------------------------------------");
            sb.AppendLine(string.Format("{0,-25} | {1,15:C2}", "TOTAL MONTH REVENUE", total));
            sb.AppendLine("==========================================================");

            // Display the generated report
            RtbReportOutput.Text = sb.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Save the report logic here
            if (string.IsNullOrWhiteSpace(RtbReportOutput.Text))
            {
                MessageBox.Show("Please generate a report first.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt";
                sfd.FileName = $"Monthly_Report_{DtpReportMonth.Value:yyyy-MM}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, RtbReportOutput.Text);
                    MessageBox.Show("Report saved successfully!", "Download Complete");
                }
            }
        }

        private void BtnExit_Click(object sender, EventArgs e) { this.Close(); }
    }
}
