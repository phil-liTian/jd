using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class ShopConfigModel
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
        /// 核销口令(不可重复,字母加数字，最多12个)
        /// </summary>
        public string PasswordForVerify { get; set; }

        /// <summary>
        /// 是否开启评论
        /// </summary>
        public bool IsComment { get; set; }

        public ShopConfigModel()
        {
            IsComment = true;
        }
    }

    #region 获取详情
    /// <summary>
    /// 商户详情参数
    /// </summary>
    public class GetShopConfigRequest : RequestModel
    {
        public long ShopID { get; set; }

        public long MallID { get; set; }
    }

    /// <summary>
    /// 商户详情结果
    /// </summary>
    public class GetShopConfigResponse : ResponseModel<ShopConfigModel>
    {

    }
    #endregion
}
