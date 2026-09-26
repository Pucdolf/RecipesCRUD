namespace Cookbook.UI.Models;

/// <summary>
///     View model for a sortable column header in the Recipes index table
/// </summary>
public class SortableColumnViewModel
{
    public required string Label { get; set; }
    public required string SortByField { get; set; }
}