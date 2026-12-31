using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.ClientUser.MP.HostApi.Models
{
    /// <summary>
    /// 拍照积分设置中导入商户结果实体
    /// </summary>
    public class ImportPosTicketShopModel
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
        public List<ImportPosTicketShop_Out> Succ_PosTicketShopList { get; set; }

        /// <summary>
        /// 失败的商户结果集合
        /// </summary>
        public List<ImportPosTicketShop_Out> Fail_PosTicketShopList { get; set; }
    }

    /// <summary>
    /// 券模板中导入核销商户结果返回实体
    /// </summary>
    public class ImportPosTicketShop_Out
    {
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

    /// <summary>
    /// 导入商户实体
    /// </summary>
    public class ImportVerifyShop_In
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }
    }
}