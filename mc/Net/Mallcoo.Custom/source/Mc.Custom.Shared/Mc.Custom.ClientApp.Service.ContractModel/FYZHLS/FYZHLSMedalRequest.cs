using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.FYZHLS
{
    public class FYZHLSMedalRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        public long UID { get; set; }
        public long ID { get; set; }
    }

    public class FYZHLSMedalResponse: ResponseModel<List<FYZHLSMedalModel>>
    { 
    
    }
    public class FYZHLSMedalDetailResponse : ResponseModel<FYZHLSMedalModel>
    {

    }
    public class FYZHLSMedalModel
    { 
        public long ID { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Content { get; set; }
    }

    public class FYZHLSUserTag
    {
        public int status { get; set; }
        public string msg { get; set; }
        public List<FYZHLSUserTagModel> tags { get; set; }
    }

    public class FYZHLSUserTagModel
    {
   
        public string tag_name { get; set; }
        public string tag_group { get; set; }

    }
}
