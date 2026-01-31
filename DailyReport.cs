#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace WinFormsApp2
{
    public partial class DailyReport : Form
    {
        // Define the path to the transaction data
        const string TRANSACTION_FILE = "Transaction.txt";

        public DailyReport()
        {
            InitializeComponent();
            this.BtnGenerate.Click += BtnGenerate_Click;
            this.BtnExit.Click += BtnExit_Click;

            // Wire up the new Save button (Make sure you have BtnSave in your designer)
            if (this.BtnSave != null)
                this.BtnSave.Click += BtnSave_Click;
        }

        // Handle the report generation button click
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            string TargetDate = DtpReportDate.Value.ToString("yyyy-MM-dd");
            GenerateDailyReport(TargetDate);
        }

        // Generate the daily report based on the selected date
        private void GenerateDailyReport(string ReportDate)
        {
            RtbReportOutput.Clear();  // Clear the previous output

            if (!File.Exists(TRANSACTION_FILE))
            {
                MessageBox.Show("Transaction file not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal TotalRevenue = 0;
            int TransactionCount = 0;
            List<string> CurrentRecord = new List<string>();

            try
            {
                // Print report header
                RtbReportOutput.SelectionFont = new Font("Consolas", 12, FontStyle.Bold);
                RtbReportOutput.AppendText($"SALES REPORT FOR: {ReportDate}{Environment.NewLine}");
                RtbReportOutput.AppendText("============================================" + Environment.NewLine + Environment.NewLine);

                using (StreamReader Reader = new StreamReader(TRANSACTION_FILE))
                {
                    while (!Reader.EndOfStream)
                    {
                        string Line = Reader.ReadLine();

                        // Detect the separator used in Transaction.txt (for example, "---" to mark the end of a transaction)
                        if (Line.StartsWith("---"))
                        {
                            // Process the record block collected so far
                            if (CurrentRecord.Count >= 2)
                            {
                                // In the file, the date is the second Line of the transaction
                                string RecordDate = CurrentRecord[1].Trim();

                                if (RecordDate == ReportDate)
                                {
                                    TransactionCount++;
                                    RtbReportOutput.AppendText($"Transaction {TransactionCount}:" + Environment.NewLine);

                                    foreach (string RecordLine in CurrentRecord)
                                    {
                                        RtbReportOutput.AppendText("  " + RecordLine + Environment.NewLine);

                                        // Extract numeric total from lines like 'TOTAL|23.00' 
                                        if (RecordLine.Contains("TOTAL|"))
                                        {
                                            string[] parts = RecordLine.Split('|');
                                            if (parts.Length == 2 && decimal.TryParse(parts[1], out decimal Amount))
                                            {
                                                TotalRevenue += Amount;
                                            }
                                        }
                                    }

                                    RtbReportOutput.AppendText("--------------------------------------------" + Environment.NewLine);
                                }
                            }
                            CurrentRecord.Clear();
                        }
                        else if (!string.IsNullOrWhiteSpace(Line))
                        {
                            CurrentRecord.Add(Line);
                        }
                    }
                }

                // Final summary at the bottom of the report
                RtbReportOutput.AppendText(Environment.NewLine);
                RtbReportOutput.SelectionFont = new Font("Consolas", 12, FontStyle.Bold);
                RtbReportOutput.AppendText("SUMMARY" + Environment.NewLine);
                RtbReportOutput.AppendText($"Total Transactions: {TransactionCount}" + Environment.NewLine);
                RtbReportOutput.AppendText($"Total Revenue:      €{TotalRevenue:N2}" + Environment.NewLine);

                if (TransactionCount == 0)
                {
                    MessageBox.Show("No transactions found for the selected date.", "Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message);
            }
        }

        // Handle saving the generated report
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // 1. Check if there is actually a report to save
            if (string.IsNullOrWhiteSpace(RtbReportOutput.Text))
            {
                MessageBox.Show("Please generate a report first before saving.", "Empty Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Configure the Save File Dialog
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                sfd.Title = "Save Daily Sales Report";
                sfd.FileName = $"Daily_Report_{DtpReportDate.Value:yyyy-MM-dd}.txt";

                // 3. If user clicks "Save"
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Write the content of the RichTextBox to the selected file path
                    File.WriteAllText(sfd.FileName, RtbReportOutput.Text);

                    MessageBox.Show("Report saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Handle the exit button click
        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
