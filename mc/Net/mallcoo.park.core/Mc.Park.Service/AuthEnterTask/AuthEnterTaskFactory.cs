using Mc.Park.Entity;
using Mc.Park.Enum;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.AuthEnterTask
{
    /// <summary>
    /// 
    /// </summary>
    public class AuthEnterTaskFactory
    {
        public static string assemblyName = string.IsNullOrEmpty(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AssemblyName"]) ? "Mc.Park.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null" : Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AssemblyName"];
        static ConcurrentDictionary<AuthChannel, IAuthEnterTaskHandle> serviceImplInstanceDictionary = new ConcurrentDictionary<AuthChannel, IAuthEnterTaskHandle>();

        public static BaseRepository.ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();

        /// <summary>
        /// 创建服务
        /// </summary>
        /// <param name="eventUnitType"></param>
        /// <returns></returns>
        public static async Task<IAuthEnterTaskHandle> CreateAuthEnterHandle(AuthChannel itemType)
        {
            try
            {
                IAuthEnterTaskHandle itemHandle = null;
                var resName = GetAssblyName(itemType);
                if (string.IsNullOrWhiteSpace(assemblyName))
                {
                    return null;
                }
                if (serviceImplInstanceDictionary.ContainsKey(itemType))
                    return serviceImplInstanceDictionary[itemType];

                var instance = (IAuthEnterTaskHandle)Activator.CreateInstance(Type.GetType(string.Concat("Mc.Park.Service.AuthEnterTask.", resName)), new object[] { });

                itemHandle = instance;
                serviceImplInstanceDictionary[itemType] = instance;


                return itemHandle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventUnitType"></param>
        /// <returns></returns>
        private static string GetAssblyName(AuthChannel itemType)
        {
            string resName = string.Empty;
            switch (itemType)
            {
                case AuthChannel.AliPay:
                    resName = "AliPayAuthEnterHandle";
                    break;
                case AuthChannel.WeiXinPay:
                    resName = "WeiXinPayAuthEnterHandle";
                    break;
                case AuthChannel.WXPayPointPark:
                    resName = "WXPayPointParkAuthEnterHandle";
                    break;
            }
            return resName;
        }

    }
}
