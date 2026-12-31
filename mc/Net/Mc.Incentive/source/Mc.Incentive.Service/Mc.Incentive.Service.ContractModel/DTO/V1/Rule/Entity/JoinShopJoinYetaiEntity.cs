using System.Collections.Generic;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 前端页面显示的商户实体（与其对应的业态联结）
    /// </summary>
    public class JoinShopJoinYetaiEntity
    {
        /// <summary>
        /// 商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        
        /// <summary>
        /// 业态名
        /// </summary>
        public string YeTaiName { get; set; }

        /// <summary>
        /// 该业态下所有的商户名
        /// </summary>
        public List<string> ShopNameList { get; set; }
    }
}