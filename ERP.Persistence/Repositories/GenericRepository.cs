using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Interfaces;
using ERP.Persistence.Context;
using ERP.Shared.Models;

namespace ERP.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ERPDbContext _dbContext;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(ERPDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public IQueryable<T> GetQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Attach(entity);
            _dbContext.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<PaginatedResult<T>> GetPaginatedListAsync(QueryParameters queryParams, Expression<Func<T, bool>>? filter = null)
        {
            IQueryable<T> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            // Search filtering across string columns
            if (!string.IsNullOrEmpty(queryParams.SearchTerm))
            {
                var stringProperties = typeof(T).GetProperties().Where(p => p.PropertyType == typeof(string));
                if (stringProperties.Any())
                {
                    Expression searchExpr = null;
                    var parameter = Expression.Parameter(typeof(T), "x");
                    foreach (var prop in stringProperties)
                    {
                        var propAccess = Expression.Property(parameter, prop);
                        
                        // Handle potential null string properties by doing: prop != null && prop.Contains(Term)
                        var notNullExp = Expression.NotEqual(propAccess, Expression.Constant(null, typeof(string)));
                        var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                        var searchVal = Expression.Constant(queryParams.SearchTerm);
                        var containsCall = Expression.Call(propAccess, containsMethod, searchVal);
                        var checkCondition = Expression.AndAlso(notNullExp, containsCall);

                        if (searchExpr == null)
                        {
                            searchExpr = checkCondition;
                        }
                        else
                        {
                            searchExpr = Expression.OrElse(searchExpr, checkCondition);
                        }
                    }

                    if (searchExpr != null)
                    {
                        var lambda = Expression.Lambda<Func<T, bool>>(searchExpr, parameter);
                        query = query.Where(lambda);
                    }
                }
            }

            int totalCount = await query.CountAsync();

            // Dynamic sorting
            if (!string.IsNullOrEmpty(queryParams.SortColumn))
            {
                query = ApplySorting(query, queryParams.SortColumn, queryParams.SortOrder);
            }

            // Paging
            var items = await query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToListAsync();

            return new PaginatedResult<T>(items, totalCount, queryParams.PageNumber, queryParams.PageSize);
        }

        private IQueryable<T> ApplySorting(IQueryable<T> query, string sortColumn, string sortOrder)
        {
            var propertyInfo = typeof(T).GetProperty(sortColumn, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (propertyInfo == null) return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            var propertyAccess = Expression.MakeMemberAccess(parameter, propertyInfo);
            var orderByExp = Expression.Lambda(propertyAccess, parameter);

            string methodName = sortOrder.ToLower() == "desc" ? "OrderByDescending" : "OrderBy";
            var resultExp = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { typeof(T), propertyInfo.PropertyType },
                query.Expression,
                Expression.Quote(orderByExp)
            );

            return query.Provider.CreateQuery<T>(resultExp);
        }
    }
}
