using Mallcoo.AspNetCore;
using Mc.Park.Entity;
using Mc.Park.Enum.EventUnit;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class EventUnitFactory
    {
        public static string assemblyName = string.IsNullOrEmpty(ConfigurationManager.AppSettings["AssemblyName"]) ? "Mc.Park.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null" : Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AssemblyName"];
        static ConcurrentDictionary<EventUnitType, IEventHandle> serviceImplInstanceDictionary = new ConcurrentDictionary<EventUnitType, IEventHandle>();

        public static BaseRepository.ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();
        
        /// <summary>
        /// 创建服务
        /// </summary>
        /// <param name="eventUnitType"></param>
        /// <returns></returns>
        public static async Task<IEventHandle> CreateEventHandle(EventUnitType eventUnitType)
        {
            try
            {
                IEventHandle eventHandle = null;
                //var assembly = Assembly.Load(assemblyName);
                //var types = assembly.GetTypes();
                //var assemblies = types.Where(t => t.GetInterfaces().Contains(typeof(IEventHandle))).ToArray();
                var resName = GetAssblyName(eventUnitType);
                if (string.IsNullOrWhiteSpace(assemblyName))
                {
                    return null;
                }
                if (serviceImplInstanceDictionary.ContainsKey(eventUnitType))
                    return serviceImplInstanceDictionary[eventUnitType];

                var instance = (IEventHandle)Activator.CreateInstance(Type.GetType(string.Concat("Mc.Park.Service.", resName)), new object[] { });
                
                eventHandle = instance;
                serviceImplInstanceDictionary[eventUnitType] = instance;
                

                return eventHandle;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventUnitType"></param>
        /// <returns></returns>
        private static string GetAssblyName(EventUnitType eventUnitType)
        {
            string resName = string.Empty;
            switch(eventUnitType)
            {
                case EventUnitType.BindCar:
                    resName = "BindCarEnventHandle";
                    break;
                case EventUnitType.UnbindCar:
                    resName = "UnbindCarEnventHandle";
                    break;
                case EventUnitType.OrderSuccess:
                    resName = "OrderSuccessEnventHandle";
                    break;
                case EventUnitType.CarIn:
                    resName = "CarInEnventHandle";
                    break;
                case EventUnitType.CarOut:
                    resName = "CarOutEnventHandle";
                    break;
            }
            return resName;
        }
    }
}
