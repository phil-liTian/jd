using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    public class DeductionPointsResponse
    {
        /// <summary>
        /// 会员卡id
        /// </summary>
        public long CardId { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardName { get; set; }
        /// <summary>
        /// 会员卡编号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public int CardLevel { get; set; }
        /// <summary>
        /// 当前用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 扣除积分操作时间
        /// </summary>
        public DateTime OperationTime { get; set; }
        /// <summary>
        /// 扣除积分值
        /// </summary>
        public int Points { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }
    }
}
