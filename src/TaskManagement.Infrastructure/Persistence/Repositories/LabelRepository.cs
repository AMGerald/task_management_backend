using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class LabelRepository : Repository<Label>, ILabelRepository
{
    public LabelRepository(AppDbContext context) : base(context)
    {
    }
}
