using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 积分同步请求体
    /// </summary>
    public class PointsSyncRequest
    {
        /// <summary>
        /// 商圈商户ID	
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 微信订单号	
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 小程序appid	
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// 顾客openid
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 是否获得积分，true为获得积分，false为未获得
        /// </summary>
        public bool EarnPoints { get; set; }
        /// <summary>
        /// 订单新增积分值,顾客此笔交易新增的积分值 
        /// </summary>
        public int IncreasedPoints { get; set; }
        /// <summary>
        /// 积分更新时间，为顾客此笔交易成功积分的时间 
        /// </summary>
        public string PointsUpdateTime { get; set; }
        /// <summary>
        /// 未获得积分的备注信息
        /// </summary>
        public string NoPointsRemarks { get; set; }
        /// <summary>
        /// 顾客积分总额 
        /// </summary>
        public string TotalPoints { get; set; }
    }
}
