
using Repository.IEntity;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Linq
{
    public static class SortBuilder
    {
        public static IQueryable<T> OrderBy<T>(this IQueryable<T> source, string sortName, string asc = "asc") where T : IAutoIncr
        {
            Type type = source.ElementType;
            Expression resultExp = source.Expression;
            //int times = 0;
            //for (int i = 0; i < g.SortNames.Length; i++)
            //{
            PropertyInfo property = type.GetProperty(sortName);
            if (property != null)
            {
                //times += 1;
                ParameterExpression param = Expression.Parameter(type, "p");
                Expression propertyAccessExpression = Expression.MakeMemberAccess(param, property);
                LambdaExpression orderByExpression = Expression.Lambda(propertyAccessExpression, param);
                string methodName = (asc == "asc" ? "OrderBy" : "OrderByDescending");
                resultExp = (Expression)Expression.Call(typeof(Queryable), methodName, new Type[] { type, property.PropertyType }, source.Expression, Expression.Quote(orderByExpression));
            }
            //}           
            return source.Provider.CreateQuery<T>(resultExp);
        }

    }
}
