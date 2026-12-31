using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BI
{
    public class SaveBIConfigRequest : RequestModel
    {
        public long MallId { get; set; }
        public string ApiKey { get; set; }
        public string Action { get; set; }
        public string APIID { get; set; }
        public string APIType { get; set; }
        public string APIUrl { get; set; }
        public string MallName { get; set; }
        public string OtherData { get; set; }
        public long ProjectId { get; set; }
        public Dictionary<string, string> PropertiesMapperDic { get; set; }
        public Dictionary<string, string> RequestHeader { get; set; }
        public List<Entity.BI.BIRequestSelectGroupItemModel> SelectGroups { get; set; }
        public Entity.BI.SPLBIApp SPLBIApp { get; set; }
    }
}
