using System.Collections.Generic;
using System.Text;

namespace BassTeam.Editor
{
    /// <summary>Reads comma separated text, including quoted fields as written by Excel and Google Sheets.</summary>
    public static class CsvReader
    {
        public static List<string[]> Read(string text)
        {
            var rows = new List<string[]>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (quoted)
                {
                    if (c == '"' && i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else if (c == '"')
                    {
                        quoted = false;
                    }
                    else
                    {
                        field.Append(c);
                    }
                }
                else if (c == '"')
                {
                    quoted = true;
                }
                else if (c == ',')
                {
                    row.Add(field.ToString().Trim());
                    field.Clear();
                }
                else if (c == '\n')
                {
                    EndRow(rows, row, field);
                }
                else if (c != '\r' && c != '\uFEFF')
                {
                    field.Append(c);
                }
            }

            EndRow(rows, row, field);
            return rows;
        }

        private static void EndRow(List<string[]> rows, List<string> row, StringBuilder field)
        {
            row.Add(field.ToString().Trim());
            field.Clear();
            if (row.Count > 1 || row[0].Length > 0)
            {
                rows.Add(row.ToArray());
            }

            row.Clear();
        }
    }
}
