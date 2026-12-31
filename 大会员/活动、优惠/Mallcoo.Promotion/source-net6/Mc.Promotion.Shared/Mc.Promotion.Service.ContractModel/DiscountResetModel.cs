using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel
{
    // <summary>
    /// 活动接优惠核心回滚
    /// </summary>
    public class DiscountResetModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 优惠核心类型
        /// </summary>
        public int BusiType { get; set; }
        /// <summary>
        /// 优惠核心场景
        /// </summary>
        public int SceneType { get; set; }
        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 核销ID
        /// </summary>
        public string RightsID { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public DiscountResetModel()
        {
            BusiType = 5;
            SceneType = 101;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class DiscountModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一批次券数量
        /// </summary>
        public int RecieveCount { get; set; }
        /// <summary>
        /// 父类订单号
        /// </summary>
        public string ParentOrderNo { get; set; }
        /// <summary>
        /// 已经不通过次数
        /// </summary>
        public long ResetCount { get; set; }
        /// <summary>
        /// 优惠核心类型
        /// </summary>
        public int BusiType { get; set; }
        /// <summary>
        /// 优惠核心场景
        /// </summary>
        public int SceneType { get; set; }
        /// <summary>
        /// 核销ID
        /// </summary>
        public string RightsID { get; set; }
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }
    }
}
