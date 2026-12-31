using Mallcoo.Extensions.AlarmCenter;
using Mc.AlarmCenter.Net;
using System;
using System.Configuration;

namespace ShoppingMall.Task.OrderService.AlarmCenter
{
    /// <summary>
    /// 告警中心
    /// </summary>
    public class AlarmService
    {
        #region GetInstance
        private static Lazy<AlarmService> _instance = new Lazy<AlarmService>(() => new AlarmService());
        public static AlarmService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 推送告警信息
        /// </summary>
        /// <param name="content"></param>
        /// <param name="routeKey"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SendAsync(int code, string content, string routeKey, AlarmCenterLevel level = AlarmCenterLevel.ERROR)
        {
            if (string.IsNullOrWhiteSpace(content)) { return; }
            var request = AlarmCenterRequest.Of(code, content, routeKey, level);
            var result = await AlarmCenterServiceFactory.Instance.SendAsync(request, (ex) => { return true; });
        }

        /// <summary>
        /// 第三方订单创建失败 告警
        /// </summary>
        /// <param name="content"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ThirdOrderAlarm(string content, AlarmCenterLevel level = AlarmCenterLevel.ERROR)
        {
            try
            {
                string code = ConfigurationManager.AppSettings["AlarmCenter.AuthCode"];
                await SendAsync(int.Parse(code), content, "alarm.shopping.thirdorder", level);
            }
            catch (Exception ex)
            {

            }
           
        }
    }
}
