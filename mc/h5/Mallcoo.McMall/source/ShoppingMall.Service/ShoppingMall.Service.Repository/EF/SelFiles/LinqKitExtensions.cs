
using Repository.IEntity;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace ShoppingMall.Service.Repository
{
    public static class LinqKitExtensions
    {
        public static IQueryable<T> AsExpandable<T>(this IQueryable<T> query)
        {
            if (query is ExpandableQuery<T>) return (ExpandableQuery<T>)query;
            return new ExpandableQuery<T>(query);
        }
    }
}
