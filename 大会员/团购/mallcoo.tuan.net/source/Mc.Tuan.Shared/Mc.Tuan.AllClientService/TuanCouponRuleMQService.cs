using Mc.Tuan.AllClientService.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.AllClientService
{
    public class TuanCouponRuleMQService
    {
        #region 仓储与构造
        public TuanCouponRuleMQService() { }
        #endregion

        #region 券模板变更事件订阅
        private static string QUNEUE_NAME = "CouponCenter.RuleChange.ActivityCouponRuleChange";
        private static string RouteKey = "CouponCenter.RuleChange";
        private static string Exchange = "CouponCenter";
        #endregion

        private Func<string, bool> onRecived = json =>
        {
            try
            {
                if (!string.IsNullOrEmpty(json))
                {
                    RuleChangeNotifyMqModel model = JsonConvert.DeserializeObject<RuleChangeNotifyMqModel>(json);
                    //团购4
                    if(model.PICIDList != null && model.PICIDList.Count > 0 && model.PICIDList.Contains(4))
                    {
                        //已在MQTuanCouponRuleJob 任务处理
                    }
                }
            }
            catch
            {

            }
            return true;
        };

        #region 订阅数据
        /// <summary>
        /// 订阅--推送数据
        /// </summary>
        public void SubScribeRuleEngine()
        {
            RabbitMQClient.GetInstance.Subscribe(QUNEUE_NAME, Exchange, RouteKey, onRecived);
        }
        #endregion

    }
}