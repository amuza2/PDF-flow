using System.Collections.Generic;

namespace PdfToolbox.Models;

public class PageRange
{
    public int Start { get; set; }
    public int End { get; set; }

    public PageRange(int start, int end)
    {
        Start = start;
        End = end;
    }

    public int PageCount => End - Start + 1;

    public static PageRange? Parse(string input)
    {
        var parts = input.Trim().Split('-');
        if (parts.Length == 1 && int.TryParse(parts[0].Trim(), out var single))
            return new PageRange(single, single);

        if (parts.Length == 2 &&
            int.TryParse(parts[0].Trim(), out var start) &&
            int.TryParse(parts[1].Trim(), out var end) &&
            start <= end)
            return new PageRange(start, end);

        return null;
    }

    public static List<PageRange> ParseMultiple(string input)
    {
        var ranges = new List<PageRange>();
        var segments = input.Split(',');
        foreach (var segment in segments)
        {
            var range = Parse(segment);
            if (range != null)
                ranges.Add(range);
        }
        return ranges;
    }

    public List<int> ToPageNumbers()
    {
        var pages = new List<int>();
        for (int i = Start; i <= End; i++)
            pages.Add(i);
        return pages;
    }
}
