using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Users.Queries.GetUsers;

public class GetUsersHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<GetUsersQuery> _validator;

    public GetUsersHandler(IUserRepository userRepository, IValidator<GetUsersQuery> validator)
    {
        _userRepository = userRepository;
        _validator = validator;
    }

    public async Task<PagedResult<UserListItem>> Handle(GetUsersQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var (users, totalCount) = await _userRepository.GetPagedAsync(query.Page, query.Limit, query.Search, cancellationToken);

        var items = users
            .Select(u => new UserListItem(u.Id, u.Username, u.Name, u.LastName, u.Email))
            .ToList();

        return new PagedResult<UserListItem>(items, query.Page, query.Limit, totalCount);
    }
}
