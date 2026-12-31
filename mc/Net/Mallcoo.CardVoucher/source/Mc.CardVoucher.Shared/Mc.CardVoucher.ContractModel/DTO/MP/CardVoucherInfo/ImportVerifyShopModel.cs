using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 券模板中导入核销商户结果实体
    /// </summary>
    public class ImportVerifyShopModel
    {
        /// <summary>
        /// 总数量
        /// </summary>
        public int SumCount { get; set; }

        /// <summary>
        /// 成功数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 失败数量
        /// </summary>
        public int FailCount { get; set; }

        /// <summary>
        /// 成功的商户结果集合
        /// </summary>
        public List<ImportVerifyShop_Out> Succ_VerifyShopList { get; set; }

        /// <summary>
        /// 失败的商户结果集合
        /// </summary>
        public List<ImportVerifyShop_Out> Fail_VerifyShopList { get; set; }
    }

    /// <summary>
    /// 券模板中导入核销商户结果返回实体
    /// </summary>
    public class ImportVerifyShop_Out
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 导入结果描述（成功/失败 描述）
        /// </summary>
        public string Message { get; set; }
    }
}
