using System;
using System.Linq;
using System.Linq.Expressions;
using CreditFlow.Common.Models.Pagination;

namespace CreditFlow.Common.Extensions
{
    public static class IQueryableExtensions
    {
        public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate)
        {
            return condition ? query.Where(predicate) : query;
        }

        public static PagedResponse<T> ToPagedResponse<T>(this IQueryable<T> query, PagedRequest request)
        {
            var totalCount = query.Count();
            var items = query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToList();
            return new PagedResponse<T> { Items = items, TotalCount = totalCount, PageNumber = request.PageNumber, PageSize = request.PageSize };
        }
    }
}
