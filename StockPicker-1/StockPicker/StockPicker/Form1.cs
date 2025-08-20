using Microsoft.VisualBasic.Logging;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System.Globalization;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Forms;

namespace StockPicker
{
    public partial class frmStockData : Form ///creates a frmStockData class
    {
        public static List<CandleStick> candlesticks = new List<CandleStick>(); ///creates a list of new candlesticks

        public frmStockData()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker_startDate.Value = new DateTime(2023, 01, 01); ///sets a start date with the given datetimepicker value
            dateTimePicker_endDate.Value = new DateTime(2024, 10, 31); ///sets an end date with the given datetimepicker value
        }

        private void btnPickStock_Click(object sender, EventArgs e)
        {
            //string filePath = "";
            OpenFileDialog fdlg = new() ///creates an openfiledialog file
            {
                Title = "Select file",
                InitialDirectory = @"c:\",
                //FileName = filePath,
                Filter = "Text and CSV Files(*.txt, *.csv)|*.txt;*.csv|Text Files(*.txt)|*.txt|CSV Files(*.csv)|*.csv|All Files(*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true
            };

            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                string filePath = fdlg.FileName;

                candlesticks = LoadData(filePath); ///candlesticks variable is loaded with the data from the file

                //Get the start and end dates from the DateTimePickers
                DateTime startDate = dateTimePicker_startDate.Value; ///sets datetime startdate to the datetimepicker value
                DateTime endDate = dateTimePicker_endDate.Value; ///sets the datetime enddate to the datetimepicker value

                //Now we need to filter the candlesticks based on the start and end times
                List<CandleStick> filteredCandlesticks = FilterCandlesticks(candlesticks, startDate, endDate);

                LoadChartData(filteredCandlesticks); ///loads the chart with given candlesticks
            }
        }

        public List<CandleStick> LoadData(string filePath)
        {
            List<CandleStick> candlesticks = CandleStickLoader.LoadFromCsv(filePath); ///loads the candlesticks
            candlesticks.Reverse(); ///reverses the candlesticks

            return candlesticks;
        }

        public static List<CandleStick> FilterCandlesticks(List<CandleStick> candlesticks, DateTime startDate, DateTime endDate)
        {
            var filteredCandlesticks = new List<CandleStick>(); ///creates a filtered candlesticks calss

            foreach (var candlestick in candlesticks) ///loop for each candlestick in the list of candlesticks
            {
                if (candlestick.Date >= startDate && candlestick.Date <= endDate) ///determines if the start date is needed to be filtered
                {
                    filteredCandlesticks.Add(candlestick); ///adds the filtered candlestick
                }
                if (candlestick.Date >= endDate) ///stops the loop at the last candlestick
                    break;
            }

            return filteredCandlesticks; ///returns the list of candlesticks.
        }

        public void LoadChartData(List<CandleStick> candlesticks) ///creates a loadchartdata function
        {
            try
            {
                // Clear any previous series
                chart_stockData.Series.Clear();
                chart_stockData.ChartAreas.Clear();

                // Create Chart Areas
                ChartArea chartAreaCandlestick = new ChartArea("CandlestickArea");
                ChartArea chartAreaVolume = new ChartArea("VolumeArea");

                // Set properties for candlestick chart area
                chartAreaCandlestick.Position = new ElementPosition((float) 0.05, 0, 100, 60); ///adds 0.05 to the axis
                chartAreaCandlestick.AxisX.IsMarginVisible = true;
                chartAreaCandlestick.AxisY.IsStartedFromZero = false;

                // Set properties for volume chart area
                chartAreaVolume.Position = new ElementPosition((float) 0.05, 65, 100, 35); ///adds 0.05 to the axis
                chartAreaVolume.AxisX.IsMarginVisible = true;
                chartAreaVolume.AxisY.IsStartedFromZero = false;

                chart_stockData.ChartAreas.Add(chartAreaCandlestick);
                chart_stockData.ChartAreas.Add(chartAreaVolume);

                // Create candlestick series for OHLC data
                Series seriesCandlestick = new Series("Candlestick");
                seriesCandlestick.ChartArea = "CandlestickArea"; // Assign chart area
                seriesCandlestick.ChartType = SeriesChartType.Candlestick; // Set series type to candlestick
                seriesCandlestick.XValueType = ChartValueType.Date; // Set X value type to Date
                seriesCandlestick.YValuesPerPoint = 4; // Candlestick requires 4 Y values (High, Low, Open, Close)

                // Create volume column series
                Series seriesVolume = new Series("Volume");
                seriesVolume.ChartArea = "VolumeArea"; // Assign chart area
                seriesVolume.ChartType = SeriesChartType.Column; // Set series type to column
                seriesVolume.XValueType = ChartValueType.Date; // Set X value type to date

                seriesCandlestick["PriceUpColor"] = "Lime"; // Set color for up candlesticks (Close > Open)
                seriesCandlestick["PriceDownColor"] = "Red"; // Set color for down candlesticks (Close < Open)

                // Loop through filtered data and add points to the series
                foreach (CandleStick candlestick in candlesticks)
                {
                    DateTime date = candlestick.Date;
                    double open = double.Parse(candlestick.Open.ToString()); // Parse open price
                    double high = double.Parse(candlestick.High.ToString()); // Parse high price
                    double low = double.Parse(candlestick.Low.ToString()); // Parse low price
                    double close = double.Parse(candlestick.Close.ToString()); // Parse close price
                    double volume = double.Parse(candlestick.Volume.ToString()); // Parse volume

                    // Add OHLC data to the candlestick series
                    seriesCandlestick.Points.AddXY(date, high, low, open, close);

                    // Add volume data to the volume series
                    seriesVolume.Points.AddXY(date, volume);
                }

                // Add series to chart control
                chart_stockData.Series.Add(seriesCandlestick);
                chart_stockData.Series.Add(seriesVolume);

                // Configure chart axis formatting
                chart_stockData.ChartAreas[0].AxisX.LabelStyle.Format = "M/dd/yyyy"; // Set date format for X-axis labels
                chart_stockData.ChartAreas[0].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount; // Set interval mode for X-axis

                chart_stockData.ChartAreas[1].AxisX.LabelStyle.Format = "M/dd/yyyy"; // Set date format for X-axis labels
                chart_stockData.ChartAreas[1].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount; // Set interval mode for X-axis

                chart_stockData.Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while displaying chart data: {ex.Message}", "Chart Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Show error message if exception occurs
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //Get the start and end dates from the DateTimePickers
            DateTime startDate = dateTimePicker_startDate.Value;
            DateTime endDate = dateTimePicker_endDate.Value;

            //Now we need to filter the candlesticks based on the start and end times
            List<CandleStick> filteredCandlesticks = FilterCandlesticks(candlesticks, startDate, endDate);

            LoadChartData(filteredCandlesticks);
        }
    }
}
