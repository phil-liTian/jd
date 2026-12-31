using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 保存后台发券
    /// </summary>
    public class SaveMPSendCouponParam
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MPPICRID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 投放对象信息
        /// </summary>
        public List<PutInUserInfo> UserInfoList { get; set; }

        /// <summary>
        /// 券投放信息
        /// </summary>
        public List<PutInCouponInfo> CouponInfoList { get; set; }
    }

    /// <summary>
    /// 投放对象信息
    /// </summary>
    public class PutInUserInfo
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string UserPhone { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string UserCard { get; set; }

    }

    /// <summary>
    /// 券投放信息
    /// </summary>
    public class PutInCouponInfo
    {
        /// <summary>
        /// 是否新增
        /// </summary>
        public bool IsNewAdd { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 每人最多领取
        /// </summary>
        public int EPMaxGet { get; set; }
    } 

}
