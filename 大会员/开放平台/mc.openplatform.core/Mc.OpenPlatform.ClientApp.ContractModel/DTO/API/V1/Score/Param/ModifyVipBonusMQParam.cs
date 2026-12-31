using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Param
{
    public class ModifyVipBonusMQParam : BaseParam
    {
        /// <summary>
        /// CRM用户ID
        /// </summary>
        public string CardRefID { get; set; }

        /// <summary>
        /// 变更积分
        /// </summary>
        public double? GetBonus { get; set; }

		/// <summary>
		/// 变更后积分
		/// </summary>
		public double? AfterBonus { get; set; }

		/// <summary>
		/// 积分动作
		/// </summary>
		public ScoreEvent BonusAction { get; set; }

		/// <summary>
		/// 业务单号
		/// </summary>
		public string RefID { get; set; }

		/// <summary>
		/// 积分变更备注
		/// </summary>
		public string Desc { get; set; }

		/// <summary>
		/// 积分变动时间
		/// </summary>
		public DateTime? CreateTime { get; set; }

		/// <summary>
		/// 会员卡当前卡级ID
		/// </summary>
		public string CardTypeID { get; set; }

		/// <summary>
		///  业务来源ID
		/// </summary>
		public int BusinessSourceID { get; set; }


		/// <summary>
		//  业务来源自定义数据
		/// </summary>
		public string BusinessSourceData { get; set; }
	}
}
