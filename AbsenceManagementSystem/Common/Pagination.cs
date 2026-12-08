using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace AbsenceManagementSystem.Common;

public static class Pagination
{
    public const int PageSize = 10;

    public static IReadOnlyList<T> Apply<T>(IEnumerable<T> source, string? search, int page,
        Func<T, string> searchable, ViewDataDictionary viewData)
    {
        search = search?.Trim();
        var filtered = (string.IsNullOrEmpty(search) ? source :
            source.Where(item => searchable(item).Contains(search, StringComparison.OrdinalIgnoreCase))).ToList();
        int totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);
        viewData["Search"] = search;
        viewData["Page"] = page;
        viewData["TotalPages"] = totalPages;
        viewData["TotalCount"] = filtered.Count;
        return filtered.Skip((page - 1) * PageSize).Take(PageSize).ToList();
    }
}
