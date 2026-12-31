using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.MemberPlus
{
    /// <summary>
    /// 获取某个用户的付费会员信息 出参DTO
    /// </summary>
    public class GetInfoByUIDModel
    {
        #region 用户信息
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }

        /// <summary>
        /// 真实姓名（与“身份证号”对应）
        /// </summary>
        public string RealName { get; set; }
        #endregion

        /// <summary>
        /// 生效时间，也是最近一次购买，激活，变更卡级的时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 首次购买时间
        /// </summary>
        public DateTime FirstBuyTime { get; set; }
        
        /// <summary>
        /// 付费会员状态
        /// </summary>
        public Code.Common.MemberPlusStatusC MemberPlusStatus { get; set; }

        /// <summary>
        /// 当前（或过期前）卡级id
        /// </summary>
        public long CardLevelID { get; set; }

        /// <summary>
        /// 当前（或过期前）卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 一年预计可省金额
        /// </summary>
        public double EstSavedMoney { get; set; }

        /// <summary>
        /// 卡杨图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 当前生效中周期的开始时间
        /// </summary>
        public DateTime CurrentPeriodEnableTime { get; set; }

        /// <summary>
        /// 当前生效中周期的结束时间
        /// </summary>
        public DateTime CurrentPeriodExpireTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public GetInfoByUIDModel()
        {
            MemberPlusStatus = Code.Common.MemberPlusStatusC.Never;
        }
    }
}
