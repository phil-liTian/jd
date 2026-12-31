using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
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
        public static async Task<IParkService> CreateParkService(long mid,long pid = 0 )
        {
            //mid =  10477;
            try
            {
                var config = await interfaceConfigRepo.GetConfig(mid, pid: pid);
                if (config == null)
                    return new BaseParkService();

                //config.AssemblyName = "LhfMgParkService.Update";
                var date = DateTime.Now.ToString("yyyyMMdd");
                if (config.AssemblyName.EndsWith($".Update{date}"))
                {
                    config.AssemblyName = config.AssemblyName.Replace($".Update{date}", "");
                }
                else if (serviceImplInstanceDictionary.ContainsKey(mid))
                {
                    return serviceImplInstanceDictionary[mid];
                }
                if (config.AssemblyName.Contains(".Update"))
                {
                    config.AssemblyName = config.AssemblyName.Substring(0, config.AssemblyName.IndexOf(".Update"));
                }
                var isProduct = (ConfigUtil.EnvironmentType == 2);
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
            catch (Exception e)
            {
                return new BaseParkService();
            }
        }
    }
}
