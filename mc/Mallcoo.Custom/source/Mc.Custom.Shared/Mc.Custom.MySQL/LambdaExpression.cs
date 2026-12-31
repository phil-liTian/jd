using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MySQL
{
    public static class LambdaExpression
    {
        public static string ResolveWhereToSQL<T>(Expression<Func<T, bool>> expression, Dictionary<string, string> elementMappingDic)
        {
            List<string> conditions = new List<string>();
            var body = expression.Body;
            ResolveExpression(ref conditions, body, expression.Parameters, elementMappingDic);
            return string.Concat(conditions);
        }
        public static string ResolveElementToString<T>(Expression<Func<T, Object>> expression, Dictionary<string, string> elementMappingDic)
        {
            List<string> conditions = new List<string>();
            ResolveSingleExpression(ref conditions, expression.Body, expression.Parameters, elementMappingDic);
            return string.Concat(conditions);
        }
        static void ResolveExpression(ref List<string> conditions, Expression expression, ReadOnlyCollection<ParameterExpression> parameters, Dictionary<string, string> elementMappingDic, bool isNot = false)
        {
            switch (expression.NodeType)
            {
                case ExpressionType.MemberAccess:
                case ExpressionType.Constant:
                case ExpressionType.Convert:
                    ResolveSingleExpression(ref conditions, expression, parameters, elementMappingDic);
                    break;
                case ExpressionType.And:
                case ExpressionType.AndAlso:
                case ExpressionType.Or:
                case ExpressionType.OrElse:
                    if (isNot)
                    {
                        conditions.Add("(");
                        ResolveBinaryExpression(ref conditions, expression as BinaryExpression, parameters, elementMappingDic);
                        conditions.Add(")==FALSE");
                    }
                    else
                    {
                        ResolveBinaryExpression(ref conditions, expression as BinaryExpression, parameters, elementMappingDic);
                    }
                    break;
                case ExpressionType.Equal:
                    ResolveEndBinaryExpression(ref conditions, expression as BinaryExpression, "=", parameters, elementMappingDic);
                    break;
                case ExpressionType.GreaterThan:
                    ResolveEndBinaryExpression(ref conditions, expression as BinaryExpression, ">", parameters, elementMappingDic);
                    break;
                case ExpressionType.GreaterThanOrEqual:
                    ResolveEndBinaryExpression(ref conditions, expression as BinaryExpression, ">=", parameters, elementMappingDic);
                    break;
                case ExpressionType.LessThan:
                    ResolveEndBinaryExpression(ref conditions, expression as BinaryExpression, "<", parameters, elementMappingDic);
                    break;
                case ExpressionType.LessThanOrEqual:
                    ResolveEndBinaryExpression(ref conditions, expression as BinaryExpression, "<=", parameters, elementMappingDic);
                    break;
                case ExpressionType.Call:
                    ResolveCallExpression(ref conditions, expression as MethodCallExpression, isNot: isNot);
                    break;
                case ExpressionType.Not:
                    ResolveExpression(ref conditions, (expression as UnaryExpression).Operand, parameters, elementMappingDic, isNot: true);
                    break;
                default: throw new NotSupportedException($"{expression.ToString()}的解析不支持");

            }
        }
        static ExpressionType[] NeedParentheses = new ExpressionType[] { ExpressionType.And, ExpressionType.AndAlso, ExpressionType.Or, ExpressionType.OrElse };
        static void ResolveBinaryExpression(ref List<string> conditions, BinaryExpression binaryExpression, ReadOnlyCollection<ParameterExpression> parameters, Dictionary<string, string> elementMappingDic)
        {
            List<string> _conditions = new List<string>();
            var left = binaryExpression.Left;
            var right = binaryExpression.Right;
            if (NeedParentheses.Contains(left.NodeType))
            {
                _conditions.Add("(");
                ResolveExpression(ref _conditions, left, parameters, elementMappingDic);
                _conditions.Add(")");
            }
            else
            {
                ResolveExpression(ref _conditions, left, parameters, elementMappingDic);
            }
            switch (binaryExpression.NodeType)
            {
                case ExpressionType.AndAlso:
                    _conditions.Add(" AND ");

                    break;
                case ExpressionType.OrElse:
                    _conditions.Add(" OR ");
                    break;
                default:
                    throw new NotSupportedException($"{binaryExpression}的解析不支持");
            }
            if (NeedParentheses.Contains(right.NodeType))
            {
                _conditions.Add("(");
                ResolveExpression(ref _conditions, right, parameters, elementMappingDic);
                _conditions.Add(")");
            }
            else
            {
                ResolveExpression(ref _conditions, right, parameters, elementMappingDic);
            }
            foreach (var o in _conditions)
            {
                conditions.Add(o);
            }
        }
        static string ResolveExpressionTypeConstant(Expression expression)
        {
            var constant = expression as ConstantExpression;
            if (constant.Type == typeof(string))
            {
                return $"'{constant.Value}'";
            }
            return constant.Value.ToString();
        }
        static void ResolveEndBinaryExpression(ref List<string> conditions, BinaryExpression expression, string operation, ReadOnlyCollection<ParameterExpression> parameters, Dictionary<string, string> elementMappingDic)
        {
            ResolveSingleExpression(ref conditions, expression.Left, parameters, elementMappingDic);
            conditions.Add(operation);
            ResolveSingleExpression(ref conditions, expression.Right, parameters, elementMappingDic);
            if (conditions.Last() == "NULL" || conditions.Last() == "'NULL'")
            {
                switch (operation)
                {
                    case "==":
                        conditions.RemoveRange(conditions.Count - 2, 2);
                        conditions.Add(" IS NULL");
                        break;
                    case "!=":
                    case "<>":
                        conditions.RemoveRange(conditions.Count - 2, 2);
                        conditions.Add(" IS NOT NULL");
                        break;
                }
            }
        }
        static void ResolveSingleExpression(ref List<string> conditional, Expression expression, ReadOnlyCollection<ParameterExpression> parameters, Dictionary<string, string> elementMappingDic)
        {
            switch (expression.NodeType)
            {
                case ExpressionType.MemberAccess:

                    var memberExpression = expression as MemberExpression;
                    if (parameters.Contains(memberExpression.Expression))
                    {
                        var name = (expression as MemberExpression).Member.Name;
                        if (elementMappingDic != null && elementMappingDic.ContainsKey(name))
                        {
                            name = elementMappingDic[name];
                        }
                        conditional.Add(name);
                    }
                    else
                    {
                        var _value = GetValue(expression);
                        conditional.Add(ConvertToSQLValueString(_value));
                    }
                    break;
                case ExpressionType.Constant:
                    conditional.Add(ResolveExpressionTypeConstant(expression));
                    break;
                case ExpressionType.Convert:
                    ResolveSingleExpression(ref conditional, (expression as UnaryExpression).Operand, parameters, elementMappingDic);
                    break;
                default:
                    throw new NotSupportedException($"{expression}的解析不支持");
            }
        }

        static void ResolveCallExpression(ref List<string> conditions, MethodCallExpression expression, bool isNot = false)
        {
            if (expression.Method.Name == "Contains")
            {
                Expression collection;
                Expression property;
                if (expression.Method.IsDefined(typeof(ExtensionAttribute)) && expression.Arguments.Count == 2)
                {
                    collection = expression.Arguments[0];
                    property = expression.Arguments[1];
                }
                else if (!expression.Method.IsDefined(typeof(ExtensionAttribute)) && expression.Arguments.Count == 1)
                {
                    collection = expression.Object;
                    property = expression.Arguments[0];
                }
                else
                {
                    throw new Exception("Unsupported method call: " + expression.Method.Name);
                }

                var memberExpression = (property as MemberExpression);
                var values = (IEnumerable)GetValue(collection);
                List<string> valueList = new List<string>();
                foreach (var item in values)
                {
                    valueList.Add(ConvertToSQLValueString(item));
                }
                //conditions.Add($" {memberExpression.Member.Name} IN ({string.Join(",", valueList)}) ");
                conditions.Add($"{memberExpression.Member.Name} {(isNot ? "NOT IN" : "IN")} ({string.Join(",", valueList)})");
            }
        }
        static object GetValue(Expression member)
        {
            var objectMember = Expression.Convert(member, typeof(object));
            var getterLambda = Expression.Lambda<Func<object>>(objectMember);
            var getter = getterLambda.Compile();
            return getter();
        }

        static string ConvertToSQLValueString(object obj)
        {
            if (obj == null)
            {
                return "NULL";
            }
            switch (Type.GetTypeCode(obj.GetType()))
            {
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                    return obj.ToString();
                case TypeCode.DateTime:
                    return $"'{((DateTime)obj).ToString("yyyy-MM-dd HH:mm:ss")}'";
                case TypeCode.Boolean:
                    return (bool)obj ? "1" : "0";
                case TypeCode.String:
                default:
                    return $"'{obj.ToString()}'";
            }
        }
    }

    public class LambdaBody
    {

    }
}
