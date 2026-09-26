using Microsoft.AspNetCore.Mvc.Filters;

namespace Cookbook.UI.Filters;

public class SkipFilter : Attribute, IFilterMetadata
{
}