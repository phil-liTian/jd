using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 确认发券参数
    /// </summary>
    public class SendCatCouponParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 冻结表
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 是否是商场用户:默认是
        /// </summary>
        public bool IsSPMallUser { get; set; }

        /// <summary>
        /// 商家名称(商家用户时传递)
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商家ID(商家用户时传递)
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNumber { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 标识
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SendCatCouponParam()
        {
            IsSPMallUser = true;
        }
    }
}
