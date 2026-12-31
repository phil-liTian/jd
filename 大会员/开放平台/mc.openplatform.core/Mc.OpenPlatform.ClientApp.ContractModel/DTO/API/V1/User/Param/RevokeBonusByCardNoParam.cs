using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// 根据会员卡号回滚积分
    /// </summary>
    public class RevokeBonusByCardNoParam: BaseParam
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 需要回滚的积分(输入原单积分的相反数，不支持部分退)
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 事物ID（输入原单传入的TransID）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 回滚事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string ReturnTransID { get; set; }

        /// <summary>
        /// 积分事件(原单的积分类型)
        /// </summary>
        public ScoreEvent ScoreEvent { get; set; }

        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 其它
        /// </summary>
        public string Other { get; set; }
    }
}
