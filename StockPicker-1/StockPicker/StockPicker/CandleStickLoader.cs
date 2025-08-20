using System.Globalization;

namespace StockPicker
{
    ///creates a CandleStickLoader class that reads the file and loads the candlesticks to the DataGridView
    public static class CandleStickLoader
    {
        ///creates a list of candlesticks that loads from the selected csv
        public static List<CandleStick> LoadFromCsv(string filePath)
        {
            var candlesticks = new List<CandleStick>();

            ///creates an instance of StreamReader that reads from the filepath named above (user selectilon)
            using (var reader = new StreamReader(filePath))
            {
                char[] delimiters = { ',', '"' }; ///sets the delmiiteres that separate the varaibles read from the csv
                string line = reader.ReadLine(); ///reads the line
                while ((line = reader.ReadLine()) != null) ///while the line is empty, do the follwowing:
                {
                    var values = line.Split(delimiters, StringSplitOptions.RemoveEmptyEntries); ///uses the delimiters to split the entire string into substrings

                    DateTime date = DateTime.ParseExact(values[0], "yyyy-MM-dd", CultureInfo.InvariantCulture); ///parses the date provided using the given format
                    var open = Math.Round(100 * decimal.Parse(values[1], CultureInfo.InvariantCulture)) / 100; ///parses the open (rounded)
                    var high = Math.Round(100 * decimal.Parse(values[2], CultureInfo.InvariantCulture)) / 100; ///parses the high (rounded)
                    var low = Math.Round(100 * decimal.Parse(values[3], CultureInfo.InvariantCulture)) / 100; ///parses the low (rounded)
                    var close = Math.Round(100 * decimal.Parse(values[4], CultureInfo.InvariantCulture)) / 100; ///parses the close (rounded)
                    var volume = ulong.Parse(values[5], CultureInfo.InvariantCulture); ///parses the volume (later used in a different chart)

                    var candlestick = new CandleStick(date, open, high, low, close, volume); ///creates a candlestick with the given variables
                    candlesticks.Add(candlestick); ///adds the candlestick to the list of candlesticks
                }
            }

            return candlesticks; ///returns the lists of candlesticks
        }
    }
}
