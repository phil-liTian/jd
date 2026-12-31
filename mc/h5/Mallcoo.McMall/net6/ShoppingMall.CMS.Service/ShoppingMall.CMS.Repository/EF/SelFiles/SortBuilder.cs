using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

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
                if (source.ContainsOrderBy())
                {
                    methodName = (asc == "asc" ? "ThenBy" : "ThenByDescending");
                }

                resultExp = (Expression)Expression.Call(typeof(Queryable), methodName, new Type[] { type, property.PropertyType }, source.Expression, Expression.Quote(orderByExpression));
            }
            //}           
            return source.Provider.CreateQuery<T>(resultExp);
        }
        
        /// <summary>
        /// 判断里面是否已经调用过 OrderBy、OrderByDescending 这两个函数否，
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool ContainsOrderBy<T>(this IQueryable<T> source)
        {
            bool result = false;
            
            var expression = source.Expression;

            if (expression.NodeType == ExpressionType.Call)
            {
                result = FindIOrderedQueryable(expression as MethodCallExpression);
            }

            return result;
        }

        /// <summary>
        /// 递归子项找到 OrderBy、OrderByDescending 这两个函数的调用，
        /// 其中一个子项有，就返回 True，都没有的话，就返回 False
        /// </summary>
        /// <param name="Expression"></param>
        /// <returns></returns>
        private static bool FindIOrderedQueryable(MethodCallExpression Expression)
        {
            bool result = false;

            if (Expression.Method.Name == "OrderBy" || Expression.Method.Name == "OrderByDescending")
            {
                result = true;
            }
            else
            {
                foreach (var item in Expression.Arguments)
                {
                    if (item.NodeType == ExpressionType.Call)
                    {
                        result = FindIOrderedQueryable(item as MethodCallExpression);
                        if (result) break;
                    }
                }
            }

            return result;
        }


    }
}
