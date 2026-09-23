using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUD.Api.Filters;

public class SkipFilter : Attribute, IFilterMetadata
{
}