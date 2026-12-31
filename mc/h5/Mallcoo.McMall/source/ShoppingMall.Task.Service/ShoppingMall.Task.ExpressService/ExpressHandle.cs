using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.ExpressService
{
    public class ExpressHandle : Handle
    {
        #region GetInstance

        private static Lazy<ExpressHandle> _instance = new Lazy<ExpressHandle>(() => new ExpressHandle("Express"));

        public static ExpressHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private ExpressHandle(string serverName)
            : base(serverName)
        {

        }


        /// <summary>
        /// 8小时轮询一次
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMinutes(ConfigHelper.TaskTimes);
        }

        protected override Action ProcessWorkAction
        {
            get { return Subscribe; }
        }


        public void Subscribe()
        {
            try
            {
                var service = new ExpressService();
                var subscribeExpresss = service.GetSubscribes();
                foreach (Express express in subscribeExpresss)
                {
                    try
                    {
                        Helper.SubscribeKuaidi100(express);
                        service.Success(express);
                    }
                    catch (Exception ex)
                    {
                        service.Fail(express, ex);
                        var json = JsonConvert.SerializeObject(express);
                        Loger.GetInstance.LogError(ex.Message, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }
    }
}
