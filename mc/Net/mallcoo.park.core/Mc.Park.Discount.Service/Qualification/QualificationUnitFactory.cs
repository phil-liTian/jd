using Mc.Park.Entity;
using Mc.Park.Enum.QualificationDiscount;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{

    public class QualificationUnitFactory
    {
        public static string assemblyName = string.IsNullOrEmpty(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AssemblyName"]) ? "Mc.Park.Discount.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null" :    Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AssemblyName"];
        static ConcurrentDictionary<AdvancedType, IQualificationConditionHandle> serviceImplInstanceDictionary = new ConcurrentDictionary<AdvancedType, IQualificationConditionHandle>();

        public static BaseRepository.ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();

        /// <summary>
        /// 创建服务
        /// </summary>
        /// <param name="eventUnitType"></param>
        /// <returns></returns>
        public static async Task<IQualificationConditionHandle> CreateConditionHandle(AdvancedType advancedType)
        {
            try
            {
                IQualificationConditionHandle eventHandle = null;
                var resName = GetAssblyName(advancedType);
                if (string.IsNullOrWhiteSpace(assemblyName))
                {
                    return null;
                }
                if (serviceImplInstanceDictionary.ContainsKey(advancedType))
                    return serviceImplInstanceDictionary[advancedType];

                var instance = (IQualificationConditionHandle)Activator.CreateInstance(Type.GetType(string.Concat("Mc.Park.Discount.Service.", resName)), new object[] { });

                eventHandle = instance;
                serviceImplInstanceDictionary[advancedType] = instance;


                return eventHandle;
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
        private static string GetAssblyName(AdvancedType advancedType)
        {
            string resName = string.Empty;
            switch (advancedType)
            {
                case AdvancedType.Member:
                    resName = "MemberConditionHandle";
                    break;
                case AdvancedType.PaidMember:
                    resName = "PaidMemberConditionHandle";
                    break;
                case AdvancedType.UserTag:
                    resName = "UserTagConditionHandle";
                    break;
                case AdvancedType.Medal:
                    resName = "MedalConditionHandle";
                    break;
                case AdvancedType.Consumption:
                    resName = "ConsumptionConditionHandle";
                    break;
            }
            return resName;
        }
    }
}
