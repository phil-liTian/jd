using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.IContractModel;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class CheckUserByMobileForOBCCModel
    {
        /// <summary>
        /// 是否已存在会员卡
        /// </summary>
        public bool IsMallCard { get; set; }
        /// <summary>
        /// 是否选卡
        /// </summary>
        public bool IsChooseCard { get; set; }
        /// <summary>
        /// 是否开卡
        /// </summary>
        public bool IsOpenCard { get; set; }
        /// <summary>
        /// 是否有绑卡字段
        /// </summary>
        public bool HaveBindCardFieldsList { get; set; }
    }

    public class CheckUserByMobileForOBCRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    public class CheckUserByMobileForOBCResponse : ResponseModel<CheckUserByMobileForOBCCModel>
    {

    }
}