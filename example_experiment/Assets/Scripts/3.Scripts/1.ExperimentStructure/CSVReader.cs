using System.Collections.Generic;
using UnityEngine;
using System.Globalization;

/// <summary>
/// Reads CSV data from a TextAsset and converts it into a list of dictionaries.
/// Each dictionary represents a row in the CSV, with keys as column headers.
/// The values are parsed into appropriate types (int, float, string).
/// </summary>
public static class CSVReader
{
    /// <summary>
    /// Reads a CSV file from a TextAsset and returns a list of dictionaries.
    /// Each dictionary corresponds to a row in the CSV, with keys as column headers.
    /// Values are parsed into appropriate types: int, float, or string.
    /// Empty lines are ignored, and whitespace around headers and values is trimmed.
    /// </summary>
    /// <param name="csv"></param>
    /// <returns></returns>
    public static List<Dictionary<string, object>> ReadCSV(TextAsset csv)
    {
        // Create an empty list that will hold all parsed rows
        List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

        // Split CSV text into lines (rows) by carriage return \r or newline \n, ignoring empty lines
        string[] lines = csv.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

        // If there are fewer than 2 lines (header + at least one row), return empty result
        if (lines.Length < 2) return result;

        // Split the first line (header row) by commas → gives us column names
        string[] headers = lines[0].Split(',');

        // Trim whitespace from each header (removes accidental spaces)
        for (int h = 0; h < headers.Length; h++)
            headers[h] = headers[h].Trim();

        // Loop through each subsequent line (actual CSV rows)
        for (int i = 1; i < lines.Length; i++)
        {
            // Split the row into values by commas
            string[] values = lines[i].Split(',');

            // Create a dictionary for this row (key = column name, value = cell data)
            Dictionary<string, object> entry = new Dictionary<string, object>();

            // Loop through each column, but stop if values are fewer than headers
            for (int j = 0; j < headers.Length && j < values.Length; j++)
            {
                // Trim whitespace from the current value
                string value = values[j].Trim();

                // Try parsing the value into the correct type:
                // 1. If it looks like an integer, store it as int
                if (int.TryParse(value, out int intVal))
                    entry[headers[j]] = intVal;

                // 2. Else, if it looks like a floating-point number, store as float
                else if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatVal))
                    entry[headers[j]] = floatVal;

                // 3. Otherwise, just keep it as a string
                else
                    entry[headers[j]] = value;
            }

            // Add this row dictionary to the result list
            result.Add(entry);
        }

        // Return the fully parsed CSV as a list of row dictionaries
        return result;
    }
}
