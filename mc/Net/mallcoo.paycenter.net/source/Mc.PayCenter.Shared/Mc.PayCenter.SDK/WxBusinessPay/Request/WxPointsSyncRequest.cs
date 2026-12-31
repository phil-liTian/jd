using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessPay
{
    /// <summary>
    /// 微信商圈积分同步
    /// </summary>
    public class WxPointsSyncRequest
    {
        /// <summary>
        /// 商圈商户ID	
        /// </summary>
        [HttpParam("sub_mchid")]
        public string sub_mchid { get; set; }
        /// <summary>
        /// 微信订单号	
        /// </summary>
        [HttpParam("transaction_id")]
        public string transaction_id { get; set; }
        /// <summary>
        /// 小程序appid	
        /// </summary>
        [HttpParam("appid")]
        public string appid { get; set; }
        /// <summary>
        /// 顾客openid	
        /// </summary>
        [HttpParam("openid")]
        public string openid { get; set; }
        /// <summary>
        /// 是否获得积分，true为获得积分，false为未获得
        /// </summary>
        [HttpParam("earn_points")]
        public bool earn_points { get; set; }
        /// <summary>
        /// 订单新增积分值,顾客此笔交易新增的积分值 
        /// </summary>
        [HttpParam("increased_points")]
        public int increased_points { get; set; }
        /// <summary>
        /// 积分更新时间，为顾客此笔交易成功积分的时间 
        /// </summary>
        [HttpParam("points_update_time")]
        public string points_update_time { get; set; }
        /// <summary>
        /// 未获得积分的备注信息
        /// </summary>
        [HttpParam("no_points_remarks")]
        public string no_points_remarks { get; set; }
        /// <summary>
        /// 顾客积分总额 
        /// </summary>
        [HttpParam("total_points")]
        public string total_points { get; set; }
    }
}
