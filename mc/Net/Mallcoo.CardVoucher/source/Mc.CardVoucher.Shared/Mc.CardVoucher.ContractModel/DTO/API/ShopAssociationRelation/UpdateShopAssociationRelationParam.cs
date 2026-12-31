using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.API.ShopAssociationRelation
{
    /// <summary>
    /// 更新商户关联关系接口参数
    /// </summary>
    public class UpdateShopAssociationRelationParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 更新数据类型 1：优惠 2：团购【必传】【查询值】 3:活动
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 商场ID【必传】【查询值】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第三方ID[例如：优惠ID、团购ID]【必传】【查询值】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 业务有效期开始时间【必传】【修改值】
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 业务有效期结束时间【必传】【修改值】
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 业务状态[删除|-1 冻结或禁用|0  正常或启用|1  过期|-2]【必传】【修改值】
        /// </summary>
        public int Status { get; set; }
    }
}
