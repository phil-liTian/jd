//using Mc.Mall.ClientApp.Service.ContractModel;
//using Mc.Mall.Service.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallCModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商场Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        /// 用户协议自定义文案
        /// </summary>
        public string UserAgreementDiyDesc { get; set; }
    }

    /// <summary>
    /// 用户协议
    /// </summary>
    public class MallCardSettingCModel
    {
        /// <summary>
        /// 用户协议内容
        /// </summary>
        public string UserAgreementContent { get; set; }
    }

    public class GetMallRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    public class GetMallResponse : ResponseModel<MallCModel>
    {

    }

    public class GetUserAgreementResponse : ResponseModel<MallCardSettingCModel>
    {

    }
}