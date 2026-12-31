using Mc.ClientUser.Service.MQSubscribe.CRM3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
{
    public class CRMMQSubscribeHelper
    {
        /// <summary>
        /// 启动订阅
        /// </summary>
        public static void Start()
        {
            //crm2.0 启动订阅
            BonusClearRemindSub.Sub();
            BonusClearInformSub.Sub();
            BonusChangeSub.Sub();
            MallCardAddSub.Sub();
            
            //crm3 启动订阅
            CRM3.BonusClearRemindSub.Sub();
            CRM3.BonusClearInformSub.Sub();
            CRM3.BonusChangeSub.Sub();
            CRM3.MallCardAddSub.Sub();
        }
    }
}
