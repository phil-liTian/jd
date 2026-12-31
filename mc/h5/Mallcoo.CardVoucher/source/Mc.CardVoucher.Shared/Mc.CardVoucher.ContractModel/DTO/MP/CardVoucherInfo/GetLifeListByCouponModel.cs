using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 获取券对应的生命周期列表 回参Model
    /// </summary>
    public class GetLifeListByCouponModel
    {
        /// <summary>
        /// 操作人类型描述
        /// </summary>
        public string ChangePeopleTypeDesc { get; set; }

        /// <summary>
        /// 商户Name
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 变更类型描述
        /// </summary>
        public string ChangeTypeDesc { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        public DateTime ChangeTime { get; set; }

        /// <summary>
        /// 变更渠道描述
        /// </summary>
        public string ChangeChannelDesc { get; set; }

        /// <summary>
        /// 变更人名称
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 操作商场ID【变更券生命的商场ID】
        /// </summary>
        public long OperatMallID { get; set; }

        /// <summary>
        /// 操作商场名称【变更券生命的商场名称】
        /// 注：核销时此列一定要传值
        /// </summary>
        public string OperatMallName { get; set; }
    }
}
