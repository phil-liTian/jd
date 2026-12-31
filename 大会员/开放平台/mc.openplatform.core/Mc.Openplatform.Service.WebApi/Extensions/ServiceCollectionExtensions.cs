using MallCoo.Framework.MongoDB;
using Mc.OpenPlatform.Service.WebApi.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Mc.OpenPlatform.Service.WebApi
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {

            //注入数仓Repo
            var repoDic = GetClassName(new List<string> { "Mc.OpenPlatform.Service.Repository" , "Mc.OpenPlatform.MP.Repository" }, new List<string> { "Repository", "RepositoryAsync" });
            foreach (var item in repoDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }
            WebConfig.Init();

            #region 用户中心
            var userRpc = new RpcHttpClient(WebConfig.Service_User);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);
            #endregion

            #region 标准版商场基础信息服务接口
            var mallRpc = new RpcHttpClient(WebConfig.Service_Mall);
            mallRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Mall.Client.APIClient.Init(mallRpc);
            #endregion

            //初始化【卡券系统2.0接口】
            var coupon_rpc2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Coupon2);
            coupon_rpc2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(coupon_rpc2);

            return services;

        }

        /// <summary>
        /// 获取程序集中的类
        /// </summary>
        /// <param name="assemblyName">程序集名</param>
        /// <param name="endWith">类名结尾字符串，符合该条件的才会被注入</param>
        /// <returns></returns>
        private static Dictionary<Type, Type> GetClassName(List<string> assemblyNames, List<string> endWiths)
        {
            var result = new Dictionary<Type, Type>();
            if (assemblyNames.Count > 0)
            {
                foreach (var assemblyName in assemblyNames)
                {
                    //排除程序程序集中的接口、私有类、抽象类
                    Assembly assembly = Assembly.Load(assemblyName);
                    var typeList = assembly.GetTypes().Where(t => !t.IsInterface && !t.IsSealed && !t.IsAbstract).ToList();
                    //历遍程序集中的类
                    foreach (var item in typeList)
                    {
                        //返回以 ‘Service’ 结尾的类
                        if (endWiths.Count == 0)
                        {
                            result.Add(item, item);
                        }
                        else
                        {
                            foreach (var endWith in endWiths)
                            {
                                if (item.FullName.EndsWith(endWith, StringComparison.CurrentCultureIgnoreCase))
                                {
                                    result.Add(item, item);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
    }
}
