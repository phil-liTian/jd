using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong
{
    /// <summary>
    /// 保存集团券分配设置 入参DTO
    /// </summary>
    public class RuleDistribSaveView
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 商场增加库存集合
        /// </summary>
        public List<MallStoreAddModel> MallStoreAddList { get; set; }
    }

    /// <summary>
    /// 商场增加库存Model
    /// </summary>
    public class MallStoreAddModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 给商场增加的库存数量
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo { get; set; }
    }
}
