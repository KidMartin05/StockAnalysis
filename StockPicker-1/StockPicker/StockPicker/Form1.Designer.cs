namespace StockPicker ///DONT COMMENT THIS ONE - I HAVE NOT TOUCHED IT
{
    partial class frmStockData
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dateTimePicker_startDate = new DateTimePicker();
            dateTimePicker_endDate = new DateTimePicker();
            btnPickStock = new Button();
            btnUpdate = new Button();
            chart_stockData = new System.Windows.Forms.DataVisualization.Charting.Chart();
            candleStickBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)chart_stockData).BeginInit();
            ((System.ComponentModel.ISupportInitialize)candleStickBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dateTimePicker_startDate
            // 
            dateTimePicker_startDate.Location = new Point(14, 584);
            dateTimePicker_startDate.Name = "dateTimePicker_startDate";
            dateTimePicker_startDate.Size = new Size(200, 23);
            dateTimePicker_startDate.TabIndex = 0;
            // 
            // dateTimePicker_endDate
            // 
            dateTimePicker_endDate.Location = new Point(535, 584);
            dateTimePicker_endDate.Name = "dateTimePicker_endDate";
            dateTimePicker_endDate.Size = new Size(200, 23);
            dateTimePicker_endDate.TabIndex = 1;
            // 
            // btnPickStock
            // 
            btnPickStock.Location = new Point(269, 584);
            btnPickStock.Name = "btnPickStock";
            btnPickStock.Size = new Size(93, 23);
            btnPickStock.TabIndex = 2;
            btnPickStock.Text = "Pick a Stock";
            btnPickStock.UseVisualStyleBackColor = true;
            btnPickStock.Click += btnPickStock_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(387, 584);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(93, 23);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // chart_stockData
            // 
            chart_stockData.Dock = DockStyle.Top;
            chart_stockData.Location = new Point(0, 0);
            chart_stockData.Name = "chart_stockData";
            chart_stockData.Padding = new Padding(5);
            series1.IsXValueIndexed = true;
            series1.Name = "Series1";
            series1.XValueMember = "Date";
            series1.YValueMembers = "High,Low,Open,Close";
            series1.YValuesPerPoint = 6;
            chart_stockData.Series.Add(series1);
            chart_stockData.Size = new Size(1376, 483);
            chart_stockData.TabIndex = 6;
            chart_stockData.Text = "chart1";
            // 
            // candleStickBindingSource
            // 
            candleStickBindingSource.DataSource = typeof(CandleStick);
            // 
            // frmStockData
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1376, 614);
            Controls.Add(chart_stockData);
            Controls.Add(btnUpdate);
            Controls.Add(btnPickStock);
            Controls.Add(dateTimePicker_endDate);
            Controls.Add(dateTimePicker_startDate);
            Name = "frmStockData";
            Text = "Stock Data";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)chart_stockData).EndInit();
            ((System.ComponentModel.ISupportInitialize)candleStickBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dateTimePicker_startDate;
        private DateTimePicker dateTimePicker_endDate;
        private Button btnPickStock;
        private Button btnUpdate;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_stockData;
        private BindingSource candleStickBindingSource;
    }
}
