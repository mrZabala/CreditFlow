using System;
using System.Collections.Generic;
using System.Linq;
using CreditFlow.Common.Models.Pagination.Abstract;

namespace CreditFlow.Common.Models.Pagination
{
    public class PagedList<T> : List<T>, IPagedList<T>
    {
        public int PageIndex { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPages { get; }
        public bool HasPreviousPage => PageIndex > 0;
        public bool HasNextPage => PageIndex + 1 < TotalPages;

        public PagedList(IQueryable<T> source, int pageIndex, int pageSize)
        {
            pageIndex = pageIndex < 0 ? 0 : pageIndex;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            TotalCount = source.Count();
            TotalPages = (int)Math.Ceiling(TotalCount / (double)pageSize);
            PageIndex = pageIndex;
            PageSize = pageSize;

            AddRange(source.Skip(pageIndex * pageSize).Take(pageSize).ToList());
        }
    }
}
