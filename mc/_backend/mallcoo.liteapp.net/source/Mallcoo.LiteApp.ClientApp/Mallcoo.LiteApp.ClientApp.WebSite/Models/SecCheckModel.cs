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
    /// 
    /// </summary>
    public class SecCheckModel
    {
        
    }

    public class SecCheckImgRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string AppId { get; set; }

        public string ImageUrl { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    public class SecCheckMsgRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string AppId { get; set; }
        public string MsgContent { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    public class SecCheckModelResponse : ResponseModel<SecCheckModel>
    {

    }

}