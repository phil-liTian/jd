using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
   public class ShopMessageConfigRepository : ShoppingMallBaseRepository_Mongo<ShopMessageConfig, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public ShopMessageConfig GetInfoByShopId(long mallId,long shopId) {
            return base.Get(o=>o.MallID==mallId&&o.ShopID==shopId);
        }
        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public long Save(ShopMessageConfig m) {
            if (m.ID == 0)
            {
                base.Insert(m);
                return m.ID;
            }
            else {
                var info= base.Get(o => o.MallID == m.MallID && o.ShopID == m.ShopID);
                if (info == null) {
                    throw new Exception("参数有误");
                }
                else {
                    info.IsRemind = m.IsRemind;
                    info.Phone = m.Phone;
                    info.SmsTemplate = m.SmsTemplate;
                    info.IsReturnRemind = m.IsReturnRemind;
                    info.ReturnRemindPhone = m.ReturnRemindPhone;
                    info.ReturnSmsTemplate = m.ReturnSmsTemplate;
                    info.IsWaitSendRemind = m.IsWaitSendRemind;
                    info.WaitSendRemindPhone = m.WaitSendRemindPhone;
                    info.WaitSendSmsTemplate = m.WaitSendSmsTemplate;
                    info.UpdateTime = m.UpdateTime;
                    info.Updator = m.Updator;
                    info.UpdatorID = m.UpdatorID;
                    base.UpdateOne(o => o.ID == info.ID, info);
                    return info.ID;
                }
            }
        }
    }
}
