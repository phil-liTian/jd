using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 扫码返回结果
    /// </summary>
    public class WXCallbackToCatManagerModel
    {
        /// <summary>
        /// 冻结表
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户昵称(真实姓名)用于前端显示
        /// </summary>
        public string UserName { get; set; }
        
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 会员等级描述
        /// </summary>
        public string UserCardTitle { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string UserCard { get; set; }

        /// <summary>
        /// 选择的券记录
        /// </summary>
        public List<SelCouponRecord> CouponRecordList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public WXCallbackToCatManagerModel()
        {
            CouponRecordList = new List<SelCouponRecord>();
        }

    }

    /// <summary>
    /// 选择的券记录
    /// </summary>
    public class SelCouponRecord
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 券选择张数量
        /// </summary>
        public int PutCount { get; set; }

        /// <summary>
        /// 券有效期
        /// </summary>
        public string CouponDesc { get; set; }
    }

}
