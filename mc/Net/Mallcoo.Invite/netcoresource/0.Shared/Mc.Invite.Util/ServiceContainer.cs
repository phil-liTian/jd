using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Invite.Util
{
    public static class ServiceContainer
    {
        /// <summary>
        /// 根服务
        /// </summary>
        public static IServiceProvider RootServiceProvider;

        /// <summary>
        /// 获取服务
        /// </summary>
        /// <returns></returns>
        public static T Resolve<T>()
        {
            return RootServiceProvider.GetService<T>();
        }
    }
}
