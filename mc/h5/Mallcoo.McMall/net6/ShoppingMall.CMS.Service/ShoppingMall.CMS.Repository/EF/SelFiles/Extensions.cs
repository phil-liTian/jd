using System;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Runtime.CompilerServices;
using System.Linq.Expressions;
using System.Linq;

namespace ShoppingMall.CMS.Repository
{
	/// <summary>Refer to http://www.albahari.com/nutshell/Only.Infrastructure.html and
	/// http://tomasp.net/blog/linq-expand.aspx for more information.</summary>
	public static class Extensions
	{
        //public static IQueryable<T> AsExpandable<T> (this IQueryable<T> query)
        //{
        //    if (query is ExpandableQuery<T>) return (ExpandableQuery<T>)query;
        //    return new ExpandableQuery<T> (query);
        //}

		public static Expression<TDelegate> Expand<TDelegate> (this Expression<TDelegate> expr)
		{
			return (Expression<TDelegate>)new Expression().Visit (expr);
		}

		public static System.Linq.Expressions.Expression Expand (this System.Linq.Expressions.Expression expr)
		{
			return new Expression ().Visit (expr);
		}

		public static TResult Invoke<TResult> (this Expression<Func<TResult>> expr)
		{
			return expr.Compile ().Invoke ();
		}

		public static TResult Invoke<T1, TResult> (this Expression<Func<T1, TResult>> expr, T1 arg1)
		{
			return expr.Compile ().Invoke (arg1);
		}

		public static TResult Invoke<T1, T2, TResult> (this Expression<Func<T1, T2, TResult>> expr, T1 arg1, T2 arg2)
		{
			return expr.Compile ().Invoke (arg1, arg2);
		}

		public static TResult Invoke<T1, T2, T3, TResult> (
			this Expression<Func<T1, T2, T3, TResult>> expr, T1 arg1, T2 arg2, T3 arg3)
		{
			return expr.Compile ().Invoke (arg1, arg2, arg3);
		}

		public static TResult Invoke<T1, T2, T3, T4, TResult> (
			this Expression<Func<T1, T2, T3, T4, TResult>> expr, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			return expr.Compile ().Invoke (arg1, arg2, arg3, arg4);
		}



		public static void ForEach<T> (this IEnumerable<T> source, Action<T> action)
		{
			foreach (var element in source)
				action (element);
		}
	}
}
