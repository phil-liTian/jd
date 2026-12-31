using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.Util
{
    public class ServiceFactory
    {
        static ConcurrentDictionary<string, object> ServiceImplInstanceDictionary = new ConcurrentDictionary<string, object>();
        static ConcurrentDictionary<string, bool> CheckBoolDictionary = new ConcurrentDictionary<string, bool>();
        static ConcurrentDictionary<string, List<string>> CheckListDictionary = new ConcurrentDictionary<string, List<string>>();

        const string AssemblyName = "Mc.Park.Discount.Service";

        //public static T CreateService<T>(long mallID) where T : class
        //{
        //    if (mallID == 9999) { ServiceImplInstanceDictionary.Clear(); return null; }

        //    if (ServiceImplInstanceDictionary.Count == 0)
        //    {
        //        InitServiceInstance(mallID);
        //    }
        //    if (ServiceImplInstanceDictionary.ContainsKey(mallID))
        //        return ServiceImplInstanceDictionary[mallID] as T;

        //    return null;
        //}
        private static bool Check<S>(S val, bool IsCheck, List<string> CheckItemList) where S : class
        {
            bool isRight = true;

            #region 检查
            try
            {
                if (IsCheck)
                {
                    if (val != null)
                    {
                        var valType = val.GetType();
                        if (CheckItemList.Count > 0)
                        {
                            foreach (var item in CheckItemList)
                            {
                                var pro = valType.GetProperty(item);
                                if (pro != null)
                                {
                                    object value = pro.GetValue(val);
                                    if ((pro.PropertyType.IsValueType && (decimal.Parse(value.ToString()) == 0)) ||
                                        (pro.PropertyType.IsClass && (value == null || (pro.PropertyType.Name.ToLower() == "string" && string.IsNullOrWhiteSpace(value.ToString())))))
                                    {
                                        isRight = false;
                                        break;
                                    }
                                }
                                else
                                {
                                    isRight = false;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isRight = false;
            }
            #endregion
            return isRight;
        }


        public static T CreateService<T, S>(string serviceName, long mid, S val, out bool isRight) where T : class where S : class
        {
            //serviceName = "Wxc";
            isRight = true;
            var date = DateTime.Now.ToString("yyyyMMdd");
            string key = mid + "_" + (serviceName.Contains(".Update") ? serviceName.Substring(0, serviceName.IndexOf(".Update")) : serviceName);//不同pid下如果配置的优惠核心不同，key需要带上pid
            string sn = (serviceName.Contains(".Update") ? serviceName.Substring(0, serviceName.IndexOf(".Update")) : serviceName);
            if (serviceName.Contains(".Update" + date))
            {
                //不走else           
            }
            else if (ServiceImplInstanceDictionary.ContainsKey(key))
            {
                var resultT = ServiceImplInstanceDictionary[key] as T;
                if (CheckBoolDictionary.ContainsKey(key))
                {
                    var IsCheck = CheckBoolDictionary[key];
                    var CheckItem = CheckListDictionary.ContainsKey(key) ? CheckListDictionary[key] : new List<string>();
                    isRight = Check<S>(val, IsCheck, CheckItem);
                }
                return resultT;
            }
            try
            {
                Assembly serviceAssembly = Assembly.Load(AssemblyName);
                Type type = serviceAssembly.GetType(string.Format("{0}.{1}DiscountService", AssemblyName, sn));
                T serviceInstance = (T)Activator.CreateInstance(type, new object[] { mid });
                ServiceImplInstanceDictionary[key] = serviceInstance;

                ParameterCheckAttribute attr = (ParameterCheckAttribute)(type.GetCustomAttribute(typeof(ParameterCheckAttribute)));
                if (attr != null && attr.IsCheck)
                {
                    CheckBoolDictionary[key] = attr.IsCheck;
                    CheckListDictionary[key] = attr.CheckItem;
                    isRight = Check<S>(val, attr.IsCheck, attr.CheckItem);
                }
                return serviceInstance;

            }
            catch (Exception e)
            {
                return null;
            }
        }

        //private static void InitServiceInstance(long mallID)
        //{
        //    try
        //    {
        //        ConcurrentDictionary<long, object> tempServiceWarehouse = new ConcurrentDictionary<long, object>();
        //        Assembly serviceAssembly = Assembly.Load(AssemblyName);
        //        Type[] types = serviceAssembly.GetTypes();
        //        for (int i = 0; i < types.Length; i++)
        //        {
        //            try
        //            {
        //                Type type = types[i];
        //                if (type.IsInterface)
        //                {
        //                    continue;
        //                }
        //                if (!typeof(IDiscountService).IsAssignableFrom(type))
        //                {
        //                    continue;
        //                }
        //                //if (!type.IsInterface)
        //                //{
        //                //    continue;
        //                //}

        //                //Type[] interfaces = type.GetInterfaces();
        //                //if (interfaces.FirstOrDefault(c=>c.FullName == "Mc.Park.Discount.Service.IDiscountService") != null)
        //                //{
        //                if (tempServiceWarehouse.ContainsKey(mallID))
        //                {
        //                    continue;
        //                }

        //                object obj = serviceAssembly.CreateInstance(type.FullName);

        //                long[] mids = type.GetProperty("MallID").GetValue(obj, null) as long[];
        //                for (int j = 0; j < mids.Length; j++)
        //                {
        //                    tempServiceWarehouse[mids[j]] = obj;
        //                }
        //                //}
        //            }
        //            catch (Exception e)
        //            {
        //            }
        //        }
        //        ServiceImplInstanceDictionary = tempServiceWarehouse;
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}
    }
}