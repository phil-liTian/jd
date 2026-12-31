using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.PutIn
{
    /// <summary>
    /// [更新券模板投放信息接口]参数
    /// </summary>
    public class UpdateCouponRulePutInParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放渠道ID【必填】【找券系统负责人获取渠道ID】
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，则有一个券模板投放信息修改失败则全部投放信息的修改都将失败）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 投放信息集合
        /// </summary>
        public List<PutInInfo_UpdateCouponRulePutIn> PutInInfoList { get; set; }

        /// <summary>
        /// 变更人ID【必填】
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人【必填】
        /// </summary>
        public string ChangePeople { get; set; }
    }
}
