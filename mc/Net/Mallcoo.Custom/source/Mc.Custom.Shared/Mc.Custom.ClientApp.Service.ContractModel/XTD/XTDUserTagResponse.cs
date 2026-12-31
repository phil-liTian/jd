using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{

    public class XTDUserTagResponse : ResponseModel<List<XTDUserTagModel>>
    {

    }

    public class XTDUserTag
    {
        public int status { get; set; }
        public string msg { get; set; }
        public List<XTDUserTagModel> tags { get; set; }
    }

    public class XTDUserTagModel
    {
        //
        // 摘要:
        //     标签描述
        //public string Content { get; set; }
        //public long ID { get; set; }
        ////
        //// 摘要:
        ////     商场ID
        //public long MallID { get; set; }
        ////
        //// 摘要:
        ////     标签名称
        //public string TagName { get; set; }

        //获取BI 标签
        public string tag_name { get; set; }
        public string tag_group { get; set; }

    }

}
