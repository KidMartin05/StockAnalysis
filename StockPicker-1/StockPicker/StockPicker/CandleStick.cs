using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StockPicker
{
    ///creates a manually predisposed candlestick class that sets infomration provided from the csv file as variables to be used in the DataGrid
    public class CandleStick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
    {
        ///manually sets each variable given the data from the csv
        public DateTime Date { get; set; } = date; //sets date using datetime
        public decimal Open { get; set; } = open; //sets open
        public decimal High { get; set; } = high; //sets high
        public decimal Low { get; set; } = low; //sets low
        public decimal Close { get; set; } = close; //sets close
        public ulong Volume { get; set; } = volume; //sets volume

        public override string ToString()
        {
            return $"Date: {Date}, Open: {Open}, High: {High}, Low: {Low}, Close: {Close}, Volume {Volume}"; //returns the variable with the definition
        }
    }
}
