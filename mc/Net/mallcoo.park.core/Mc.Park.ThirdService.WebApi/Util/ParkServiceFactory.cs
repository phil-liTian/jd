using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty;
using System.Collections.Concurrent;
using System.Reflection;

namespace Mc.Park.ThirdService.WebApi.Util
{
    /// <summary>
    /// 车场服务工厂
    /// </summary>
    public class ParkServiceFactory
    {
        static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        static ConcurrentDictionary<long, IParkService> serviceImplInstanceDictionary = new ConcurrentDictionary<long, IParkService>();

        const string assemblyName = "Mc.Park.ThirdParty";

        /// <summary>
        /// 创建车场服务
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public static async Task<IParkService> CreateParkService(long mid, long pid = 0)
        {
            try
            {
                var config = await interfaceConfigRepo.GetConfig(mid, pid: pid);
                if (config == null)
                    return new BaseParkService();
                //把缓存拿掉,因为1、如果要加缓存也要加上Pid，逻辑有点复杂2、这是内存级的缓存，意义不是太大 3、通过测试发现其实反射不会消耗性能。
                //    var date = DateTime.Now.ToString("yyyyMMdd");
                //    if (config.AssemblyName.EndsWith($".Update{date}"))
                //    {
                //        config.AssemblyName = config.AssemblyName.Replace($".Update{date}", "");
                //    }
                //    else if (serviceImplInstanceDictionary.ContainsKey(mid))
                //    {
                //        return serviceImplInstanceDictionary[mid];
                //    }
                //目前线上基本上都配置了Update了，所以要加上这行
                if (config.AssemblyName.Contains(".Update"))
                {
                    config.AssemblyName = config.AssemblyName.Substring(0, config.AssemblyName.IndexOf(".Update"));
                }
                var isProduct = ((string.IsNullOrEmpty(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"]) ? 0 :
            int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"])) == 2);
                Assembly serviceAssembly = Assembly.Load(assemblyName);
                Type type = serviceAssembly.GetType(assemblyName + "." + config.AssemblyName);
                //Type type = serviceAssembly.GetType(assemblyName + "." + "McTestParkService");
                IParkService serviceInstance = (IParkService)Activator.CreateInstance(type, new object[] { mid, isProduct, pid });
                if (!isProduct)
                {
                    serviceInstance.MallID = mid;
                    serviceInstance.IsProduct = isProduct;
                    serviceInstance.ParkEncryptKey = config.PreConfig.ParkEncryptKey;
                    serviceInstance.ParkFeeEncryptKey = config.PreConfig.ParkFeeEncryptKey;
                    serviceInstance.MerchantId = config.PreConfig.MerchantId;
                    serviceInstance.Token = config.PreConfig.Token;
                }
                else
                {
                    serviceInstance.MallID = mid;
                    serviceInstance.IsProduct = isProduct;
                    serviceInstance.ParkEncryptKey = config.ProConfig.ParkEncryptKey;
                    serviceInstance.ParkFeeEncryptKey = config.ProConfig.ParkFeeEncryptKey;
                    serviceInstance.MerchantId = config.ProConfig.MerchantId;
                    serviceInstance.Token = config.ProConfig.Token;
                }

                serviceInstance.Config = config;
                serviceImplInstanceDictionary[mid] = serviceInstance;
                return serviceInstance;
            }
            catch
            {
                return new BaseParkService();
            }
        }
    }
}