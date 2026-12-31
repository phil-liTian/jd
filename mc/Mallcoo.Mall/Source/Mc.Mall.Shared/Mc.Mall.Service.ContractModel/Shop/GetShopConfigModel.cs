using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 商户配置 返回Model
    /// </summary>
    public class GetShopConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        #region 核销口令
        /// <summary>
        /// 核销口令(不可重复,字母加数字，最多12个)
        /// </summary>
        public string PasswordForVerify { get; set; }

        #endregion

        #region 是否开启评论
        /// <summary>
        /// 是否开启评论
        /// </summary>
        public bool IsComment { get; set; }

        #endregion

        #region 商户分享
        /// <summary>
        /// 微信转发
        /// </summary>
        public int WeixinRelay { get; set; }
        #endregion
    }
}
