using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Statistics_Calculator
{
    //Pabitra Shrestha
    //04/02/2016
    //HNC Computing Next generation
    // F251A-J7s247/3002
    public partial class frmStatistics : Form
    {
        public frmStatistics()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                //1. Data parsing and validation
                //Splits the input string by spaces, commas, or new lines and converts to a list doubles
                var numbers = txtDisplay.Text.Split(new[] { ' ', ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(double.Parse)
                    .OrderBy(n => n) //Sorting for Median, Min and Max
                     .ToList();

                if (numbers.Count == 0) return;

                //Basic Descriptive statistics
                int count = numbers.Count;
                double sum = numbers.Sum();
                double min = numbers.First();
                double max = numbers.Last();
                double mean = numbers.Average();
                double range = max - min;

                // Median Calculation
                //if count is even, the average the two middle numbers, if odd, take the middle one.
                double median = (count % 2 == 0)
                    ? (numbers[count / 2 - 1] + numbers[count / 2]) / 2.0
                    : numbers[count / 2];

                //Mode Calculation
                //Group numbers by value, find the highest frequency, and selected those values
                var groups = numbers.GroupBy(v => v);
                int maxCount = groups.Max(g => g.Count());
                var modes = groups.Where(g => g.Count() == maxCount).Select(g => g.Key).ToList();
                string modeDisplay = (modes.Count == count) ? "None" : string.Join(", ", modes);

                // Variance and Standard Deviation
                //Calculate the sum of squared differences from the mean: Σ(x - μ)

                double sumOfSquare = numbers.Select(val => Math.Pow(val - mean, 2)).Sum();

                // setup variables to hold results based on selection
                string resultType;
                string stdDevSymbol;
                string varSymbol;
                double variance;
                if (rdbSample.Checked)
                {
                    //Sample Logic
                    resultType = "Sample Statistics";
                    stdDevSymbol = "s";
                    varSymbol = "s²";

                    //Avoid dividion by zero if there is only 1 number
                    variance= (count > 1) ? sumOfSquare/(count - 1) : 0;
                }
                else
                {
                    //Population Logic
                    resultType = "Population Statistics";
                    stdDevSymbol= "σ";
                    varSymbol = "σ²";
                    variance = sumOfSquare / count;

                }
                    //Apply Bessel's Correction (n-1) if its a sample; use (n) if its's the full Population
                    //double variance = rdbSample.Checked ? sumOfSquares / (count - 1) : sumOfSquares / count;
                    double stdDev = Math.Sqrt(variance);




                // Display results
                //formatting to 2 decimal places (:F2) for readability
                lblResult.Text = $"Analysis: {resultType}\n" +
                                $"Count (n): {count}\n" +
                                $"Sum  (Σ): {sum}\n" +
                                $"Min : {min}\n" +
                                $"Max: {max}\n" +
                                $"Range (R): {range}\n" +
                                $"Mean (μ or x̄) : {mean:F2}\n" +
                                $"Median (M or x̃): {median}\n" +
                                $"Mode:{modeDisplay}\n" +
                                "----------\n" +
                                $"Std Dev ({stdDevSymbol}) : {stdDev:F2}\n" +
                                $"Variance({varSymbol}):{variance:F2}" ;

                                //"-------\n" +
                                //$"Sample std Dev (S):{stdDevSymbol:F2}\n" +
                                //$"Sample Variance (s²):{varSymbol:F2}\n";


            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input, please ensure enter number seperately");
            }
            catch(Exception ex) 
            {
                MessageBox.Show($"An error occured:{ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
            lblResult.Text = "Result will appear here..";
            rdbSample.Checked = true; //Default to sample

        }

        //exit the application 
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
