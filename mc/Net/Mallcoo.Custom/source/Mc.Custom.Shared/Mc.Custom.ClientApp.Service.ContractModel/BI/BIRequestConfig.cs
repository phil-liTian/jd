using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BI
{
    public class BIRequestConfigRequest : RequestModel
    {
        public long MallID { get; set; }
        public List<string> APIKeys { get; set; }
    }
    public class BIRequestConfigResponse : ResponseModel<List<BIRequestConfigModel>>
    {
    }
    public class BIRequestConfigModel
    {
        public string Action { get; set; }
        public long ProjectId { get; set; }
        public long MallId { get; set; }
        /// <summary>
        /// 接口地址 - 私有化bi支持
        /// </summary>
        public string APIUrl { get; set; }
        /// <summary>
        /// 私有化BI - 应用信息
        /// </summary>
        public SPLBIApp SPLBIApp { get; set; }
        public string APIKey { get; set; }
        public string APIType { get; set; }
        public string APIId { get; set; }
        //public string StartDate { get; set; }
        //public string EndDate { get; set; }
        public List<BISelectedGroupsModel> SelectedGroups { get; set; }
        public bool HasBIWebData { get; set; } = false;
        public string ContrastType { get; set; } = "nocontrast";
        public string OtherData { get; set; }
        public BIRequestConfigModel()
        {
            SelectedGroups = new List<BISelectedGroupsModel>();
        }

        public class BISelectedGroupsModel
        {
            public long? Category { get; set; }
            public string Code { get; set; }
            public string Type { get; set; }
            public string Value { get; set; }
        }

    }
    public class SPLBIApp
    {
        public string AppId { get; set; }
        public string Secret { get; set; }
        public string IV { get; set; }
        public string Version { get; set; }
    }
}
