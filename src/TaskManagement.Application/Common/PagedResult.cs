using System;
using System.Collections.Generic;

namespace TaskManagement.Application.Common;

public record PagedResult<T>(List<T> Items, int Page, int Limit, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)Limit);
}
