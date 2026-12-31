using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using System.Threading;

namespace Mc.CardVoucher.TaskService.ExpiredNotice
{
    public class Tuan : ExpiredNoticeBase, IExpiredNotice
    {
        #region 通知业务系统
        /// <summary>
        /// 通知业务系统
        /// </summary>
        /// <param name="task"></param>
        /// <param name="pic"></param>
        /// <returns></returns>
        public async Task CallBusiness(CouponExpiredNoticeTask task, PutInChannel pic)
        {
            //如果是团购且已经通知成功了，则不需要再次通知
            if(pic.ChannelEnumValue != Enum.CouponChangeChannelV2.Groupbuy || !CallCheck(task, pic.ChannelEnumValue))
            {
                return;
            }
            string request = string.Empty;
            string response = string.Empty;
            int code = 0;
            try
            {
                var tuanRequest = new Mc.Tuan.API.ContractModel.Refund.CouponExpiredNotify()
                {
                    BussinessId = task.BussinessID,
                    CouponId = task.CVIID,
                    ExpiredTime = task.OverdueTime
                };
                request = Newtonsoft.Json.JsonConvert.SerializeObject(tuanRequest);
                var tuanResponse = await Mc.Tuan.Service.Client.APIClient.GetInstance.CouponExpiredNotify(tuanRequest);
                code = tuanResponse.Code;
                response = Newtonsoft.Json.JsonConvert.SerializeObject(tuanResponse);
            }
            catch (Exception ex)
            {
                request = string.Format("Error：{0}", ex.ToString());
            }
            #region 业务系统通知结果处理
            ResultHandle(task, pic.ChannelEnumValue, code, request, response);
            #endregion
        }
        #endregion
    }
}
