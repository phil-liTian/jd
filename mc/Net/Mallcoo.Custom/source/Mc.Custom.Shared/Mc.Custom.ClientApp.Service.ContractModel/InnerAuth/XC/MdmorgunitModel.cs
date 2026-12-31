using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth.XC
{
    /// <summary>
    /// 新城组织Model
    /// </summary>
    public class MdmorgunitModel
    {
        public string id { get; set; }
        public string name { get; set; }
        public string hid { get; set; }
        public string deptStatus { get; set; }
        public string dataStatus { get; set; }

        public string deptLevel { get; set; }
        public string superiorHid { get; set; }
        public string deptType { get; set; }

        public int displayNumber { get; set; }
    }


    public class XCUserModel
    {
        public int code { get; set; }
        public string message { get; set; }
        public string accountid { get; set; }
        public string username { get; set; }
        public string positionname { get; set; }
        public string orghid { get; set; }
    }

}
