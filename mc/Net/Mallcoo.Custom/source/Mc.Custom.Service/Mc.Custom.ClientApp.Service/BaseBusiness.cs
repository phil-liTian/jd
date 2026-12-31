using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Mall.Code;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public  class BaseBusiness
    {
        private Task<UserGetResponse> userResponse;
        private Task<MallCardGetResponse> mallCardResponse;
        public long Mallid, UID;
        public Task<UserGetResponse> TUserResponse
        {
            get
            {
                if (userResponse == null && Mallid > 0 && UID > 0)
                {
                    try
                    {
                        userResponse = ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = Mallid, UID = UID });
                    }
                    catch
                    {

                    }
                }
                return userResponse;
            }
        }

        public Task<MallCardGetResponse> TMallCardResponse
        {
            get
            {
                if (mallCardResponse == null && Mallid > 0 && UID > 0)
                {
                    try
                    {
                        mallCardResponse = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = Mallid, UserID = UID });
                    }
                    catch
                    {

                    }
                }
                return mallCardResponse;
            }
        }


        private static Dictionary<string, RpcHttpClient> tempRpcHttpClient = new Dictionary<string, RpcHttpClient>();
        public static async Task<TResult> CustomDoRequest<TResult, TRequest>(string ClientKey, string url, TRequest postData) where TResult : class
        {
            RpcHttpClient client;
            if (tempRpcHttpClient.ContainsKey(ClientKey))
            {
                client = tempRpcHttpClient[ClientKey];
            }
            else
            {
                var configStr = ConfigurationManager.AppSettings[ClientKey];
                if (string.IsNullOrEmpty(configStr))
                {
                    throw new Exception("未获取到RPC链接配置");
                }
                client = new RpcHttpClient(configStr);
                client.RegistTracing(Help.Config.SystemID, Help.Config.SystemName, Help.Config.EnvironmentType);
                tempRpcHttpClient.Add(ClientKey, client);
            }
            return await client.PostAsync<TRequest, TResult>(url, postData, null, null);
        }

        protected async Task doService(Task task)
        {
            try
            {
                await task;
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TV"></typeparam>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="fname"></param>
        /// <returns></returns>
        protected TV GetTVforObj<TV,T>(T t,string fname)
        {
          var value= typeof(T).GetProperty(fname).GetValue(t);
            return (TV)value;
        }

    }
    public static class Help
    {
        public static bool IsNumericType(this Type o)
        {
            return !o.IsClass && !o.IsInterface && o.GetInterfaces().Any(q => q == typeof(IFormattable));
        }
        public static bool IsNullableNumericType(this Type o)
        {
            if (!o.Name.StartsWith("Nullable")) return false;
            return o.GetGenericArguments()[0].IsNumericType();
        }
        //public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        //{
        //    return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(expr1.Body, expr2.Body), expr1.Parameters);
        //}
        //public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        //{
        //    return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, expr2.Body), expr1.Parameters);
        //}

        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> lambd0, Expression<Func<T, bool>> lambd1)
        {

            ParameterExpression parameter = Expression.Parameter(typeof(T), "item");//这里第二个参数可以是任意字符值
            ExpressionVisitorMy visitor = new ExpressionVisitorMy(parameter);
            Expression left = visitor.Modify(lambd0.Body);//left = {(item.Length > 2)}
            Expression right = visitor.Modify(lambd1.Body);//right = {(item.Length < 4)}
            BinaryExpression expression = Expression.AndAlso(left, right);//expression = {((item.Length > 2) AndAlso (item.Length < 4))}
            lambd0 = Expression.Lambda<Func<T, bool>>(expression, parameter);//lambda = {item => ((item.Length > 2) AndAlso (item.Length < 4))}
            return lambd0;
        }

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> lambd0, Expression<Func<T, bool>> lambd1)
        {

            ParameterExpression parameter = Expression.Parameter(typeof(T), "item");//这里第二个参数可以是任意字符值
            ExpressionVisitorMy visitor = new ExpressionVisitorMy(parameter);
            Expression left = visitor.Modify(lambd0.Body);//left = {(item.Length > 2)}
            Expression right = visitor.Modify(lambd1.Body);//right = {(item.Length < 4)}
            BinaryExpression expression = Expression.OrElse(left, right);//expression = {((item.Length > 2) AndAlso (item.Length < 4))}
            lambd0 = Expression.Lambda<Func<T, bool>>(expression, parameter);//lambda = {item => ((item.Length > 2) AndAlso (item.Length < 4))}
            return lambd0;
        }
        public class ExpressionVisitorMy : ExpressionVisitor
        {
            private ParameterExpression _Parameter
            {
                get;
                set;
            }

            public ExpressionVisitorMy(ParameterExpression ParameterT)
            {
                _Parameter = ParameterT;
            }

            public System.Linq.Expressions.Expression Modify(System.Linq.Expressions.Expression exp)
            {
                Expression e = this.Visit(exp);//这个Visit会根据VisitParameter返回的Expression修改这里的exp变量
                return e;
            }

            protected override Expression VisitParameter(ParameterExpression p)
            {
                //不管传入的是什么参数，都会返回我的参数
                return _Parameter;
            }
        }

        public static string GetGradeConditionText(this GradeCondition value)
        {
            string result = string.Empty;
            string unit = "元";
            switch (value.UpGradeTimeCondition)
            {
                case ClientUser.Enum.UpGradeTimeCondition.CurrentDay:
                    result += "今日";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.CurrentMonth:
                    result += "当月";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.CurrentTotalYear:
                    result += "等级变更${time}内";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.FiscalYear:
                    result += "本财年";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.ForThreeMonth:
                    result += "三个月内";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.RecentlyOneNinetyDays:
                    result += "90天内";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.RecentlyOneThirtyDays:
                    result += "30天内";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.RecentlyOneYear:
                    result += "一年内";
                    break;
                case ClientUser.Enum.UpGradeTimeCondition.TotalYear:
                    result += "办卡${time}年内";
                    break;
            }
            switch (value.GradeTimeYearCondition)
            {
                case ClientUser.Enum.GradeYearCondition.FiveYear:
                    result = result.Replace("${time}", "5年内");
                    break;
                case ClientUser.Enum.GradeYearCondition.FourYear:
                    result = result.Replace("${time}", "4年内");
                    break;
                case ClientUser.Enum.GradeYearCondition.NineMonth:
                    result = result.Replace("${time}", "9个月内");
                    break;
                case ClientUser.Enum.GradeYearCondition.OneYear:
                    result = result.Replace("${time}", "1年内");
                    break;
                case ClientUser.Enum.GradeYearCondition.SixMonth:
                    result = result.Replace("${time}", "6个月内");
                    break;
                case ClientUser.Enum.GradeYearCondition.ThreeMonth:
                    result = result.Replace("${time}", "3个月内");
                    break;
                case ClientUser.Enum.GradeYearCondition.ThreeYear:
                    result = result.Replace("${time}", "3年内");
                    break;
                case ClientUser.Enum.GradeYearCondition.TwoYear:
                    result = result.Replace("${time}", "2年内");
                    break;

            }
            switch (value.UpGradeCondition)
            {
                case ClientUser.Enum.UpGradeCondition.BonusGreater:
                    result += "增加";
                    unit = "积分";
                    break;
                case ClientUser.Enum.UpGradeCondition.MoneyGreater:
                    result += "消费";
                    break;
            }
            return result + value.ConditionValue+ unit;
        }

        public static class Config
        {
            public const string SystemID = "Custom_ClientApp_API";
            public const string SystemName = "定制站点客户端应用API";

            /// <summary>
            /// 配置环境
            /// </summary>
            public static string EnvironmentType
            {
                get
                {
                    return ConfigurationManager.AppSettings["EnvironmentType"];
                }
            }

            public static string ApiSiteUrl
            {
                get
                {
                    return ConfigurationManager.AppSettings["ApiSiteUrl"];
                }
            }

            public static string TracingLogKafkaBroker
            {
                get
                {
                    return ConfigurationManager.AppSettings["TracingLogKafkaBroker"];
                }
            }

            public static string Custom_SiteDomain
            {
                get
                {
                    return ConfigurationManager.AppSettings["Custom_SiteDomain"];
                }
            }

            public static string Mallcoo_SiteDomain
            {
                get
                {
                    return ConfigurationManager.AppSettings["Mallcoo_SiteDomain"];
                }
            }
        }
    }
}
