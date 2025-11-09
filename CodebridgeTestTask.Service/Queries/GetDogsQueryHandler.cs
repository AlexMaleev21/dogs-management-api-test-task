using CodebridgeTestTask.Contract.Responses;
using CodebridgeTestTask.Data.Context;
using CodebridgeTestTask.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodebridgeTestTask.Service.Queries
{
    public class GetDogsQueryHandler : IRequestHandler<GetDogsQuery, IList<DogResponse>>
    {
        private readonly CodebridgeTestTaskContext _context;

        public GetDogsQueryHandler(CodebridgeTestTaskContext context)
        {
            _context = context;
        }

        public async Task<IList<DogResponse>> Handle(GetDogsQuery request, CancellationToken cancellationToken = default)
        {
            var query = _context.Dogs.AsNoTracking();

            query = ApplySorting(query, request.Attribute, request.Order);

            query = ApplyPagination(query, request.PageNumber, request.PageSize);
            
            return await query
                .Select(x => new DogResponse
                {
                    Name = x.Name,
                    Color = x.Color,
                    TailLength = x.TailLength,
                    Weight = x.Weight
                })
                .ToListAsync();
        }

        private IQueryable<Dog> ApplySorting(IQueryable<Dog> query, string? attribute, string? order)
        {
            return (attribute?.ToLower(), order?.ToLower()) switch
            {
                ("name", "desc") => query.OrderByDescending(x => x.Name),
                ("name", "asc") => query.OrderBy(x => x.Name),

                ("color", "desc") => query.OrderByDescending(x => x.Color),
                ("color", "asc") => query.OrderBy(x => x.Color),

                ("taillength", "desc") => query.OrderByDescending(x => x.TailLength),
                ("taillength", "asc") => query.OrderBy(x => x.TailLength),

                ("weight", "desc") => query.OrderByDescending(x => x.Weight),
                ("weight", "asc") => query.OrderBy(x => x.Weight),

                (_, "desc") => query.OrderByDescending(x => x.DogId),
                _ => query.OrderBy(x => x.DogId)
            };
        }

        private IQueryable<Dog> ApplyPagination(IQueryable<Dog> query, int pageNumber, int pageSize)
        {
            if(pageNumber <= 0 || pageSize <= 0)
            {
                return query;
            }

            var validPageNumber = Math.Max(1, pageNumber);
            var validPageSize = Math.Clamp(pageSize, 1, 50);

            return query
                .Skip((validPageNumber - 1) * validPageSize)
                .Take(validPageSize);
        }
    }
}
