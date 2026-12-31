using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq.Expressions;
using System.Collections.ObjectModel;
using System.Reflection;

namespace ShoppingMall.CMS.Repository
{
	/// <summary>
	/// Custom expresssion visitor for ExpandableQuery. This expands calls to Expression.Compile() and
	/// collapses captured lambda references in subqueries which LINQ to SQL can't otherwise handle.
	/// </summary>
	class Expression : ExpressionVisitor
	{
		// Replacement parameters - for when invoking a lambda expression.
		readonly Dictionary<ParameterExpression, System.Linq.Expressions.Expression> _replaceVars = null;

		internal Expression () { }

		private Expression (Dictionary<ParameterExpression, System.Linq.Expressions.Expression> replaceVars)
		{
			_replaceVars = replaceVars;
		}

		protected override System.Linq.Expressions.Expression VisitParameter (ParameterExpression p)
		{
			return (_replaceVars != null) && (_replaceVars.ContainsKey(p)) ? _replaceVars[p] : base.VisitParameter(p);
		}

		/// <summary>
		/// Flatten calls to Invoke so that Entity Framework can understand it. Calls to Invoke are generated
		/// by PredicateBuilder.
		/// </summary>
		protected override System.Linq.Expressions.Expression VisitInvocation (InvocationExpression iv)
		{
			var target = iv.Expression;
			if (target is MemberExpression) target = TransformExpr ((MemberExpression)target);
			if (target is ConstantExpression) target = ((ConstantExpression)target).Value as System.Linq.Expressions.Expression;

			var lambda = (LambdaExpression)target;

			var replaceVars = _replaceVars == null ? 
				new Dictionary<ParameterExpression, System.Linq.Expressions.Expression>() 
				: new Dictionary<ParameterExpression, System.Linq.Expressions.Expression>(_replaceVars);

			try
			{
				for (int i = 0; i < lambda.Parameters.Count; i++)
					replaceVars.Add (lambda.Parameters[i], iv.Arguments[i]);
			}
			catch (ArgumentException ex)
			{
				throw new InvalidOperationException ("Invoke cannot be called recursively - try using a temporary variable.", ex);
			}

			return new Expression(replaceVars).Visit (lambda.Body);
		}

		protected override System.Linq.Expressions.Expression VisitMethodCall (MethodCallExpression m)
		{
			if (m.Method.Name == "Invoke" && m.Method.DeclaringType == typeof (Extensions))
			{
				var target = m.Arguments[0];
				if (target is MemberExpression) target = TransformExpr ((MemberExpression)target);
				if (target is ConstantExpression) target = ((ConstantExpression)target).Value as System.Linq.Expressions.Expression;

				var lambda = (LambdaExpression)target;

				var replaceVars = _replaceVars == null ? 
					new Dictionary<ParameterExpression, System.Linq.Expressions.Expression>() 
					: new Dictionary<ParameterExpression, System.Linq.Expressions.Expression>(_replaceVars);

				try
				{
					for (int i = 0; i < lambda.Parameters.Count; i++)
						replaceVars.Add (lambda.Parameters[i], m.Arguments[i + 1]);
				}
				catch (ArgumentException ex)
				{
					throw new InvalidOperationException ("Invoke cannot be called recursively - try using a temporary variable.", ex);
				}

				return new Expression(replaceVars).Visit (lambda.Body);
			}

			// Expand calls to an expression's Compile() method:
			if (m.Method.Name == "Compile" && m.Object is MemberExpression)
			{
				var me = (MemberExpression)m.Object;
				var newExpr = TransformExpr (me);
				if (newExpr != me) return newExpr;
			}

			// Strip out any nested calls to AsExpandable():
			if (m.Method.Name == "AsExpandable" && m.Method.DeclaringType == typeof (Extensions))
				return m.Arguments[0];

			return base.VisitMethodCall (m);
		}

		protected override System.Linq.Expressions.Expression VisitMemberAccess (MemberExpression m)
		{
			// Strip out any references to expressions captured by outer variables - LINQ to SQL can't handle these:
			return m.Member.DeclaringType.Name.StartsWith ("<>") ? 
				TransformExpr (m) 
				: base.VisitMemberAccess (m);
		}

        System.Linq.Expressions.Expression TransformExpr (MemberExpression input)
		{
			if (input == null)
				return null;

			var field = input.Member as FieldInfo;

			if (field == null) return input;

			// Collapse captured outer variables
			if (!input.Member.ReflectedType.IsNestedPrivate
				|| !input.Member.ReflectedType.Name.StartsWith("<>")) // captured outer variable
			{
				return TryVisitExpressionFunc(input, field);
			}

			var expression = input.Expression as ConstantExpression;
			if (expression != null)
			{
				var obj = expression.Value;
				if (obj == null) return input;
				var t = obj.GetType();
				if (!t.IsNestedPrivate || !t.Name.StartsWith("<>")) return input;
				var fi = (FieldInfo)input.Member;
				var result = fi.GetValue(obj);
				var exp = result as System.Linq.Expressions.Expression;
				if (exp != null) return Visit(exp);
			}

			return TryVisitExpressionFunc(input, field);

		}

		private System.Linq.Expressions.Expression TryVisitExpressionFunc(MemberExpression input, FieldInfo field)
		{
			var prope = input.Member as PropertyInfo;
			if ((field.FieldType.IsSubclassOf(typeof (System.Linq.Expressions.Expression))) ||
				(prope != null && prope.PropertyType.IsSubclassOf(typeof (System.Linq.Expressions.Expression))))
				return base.Visit(System.Linq.Expressions.Expression.Lambda<Func<System.Linq.Expressions.Expression>>(input).Compile()());

			return input;
		}
	}
}
