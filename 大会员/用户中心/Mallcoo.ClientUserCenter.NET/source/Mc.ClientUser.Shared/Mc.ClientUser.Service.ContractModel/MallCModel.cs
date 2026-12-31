using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class MallCModel
    {

        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }
        // <summary>
        ///商城图片
        /// </summary>        
        public string Photo { get; set; }
        /// <summary>
        /// APP用户协议
        /// </summary>
        public string APPAgreement{get;set;}



    }

    #region GET
    public class MallGetRequest : RequestModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
    }

    public class MallGetResponse : ResponseModel<MallCModel>
    {

    }
    #endregion
}
