using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class AddTemplateRequest : BaseRequest
    {
        //public string access_token { get; set; }

        /// <summary>
        /// 草稿ID，本字段可通过“ 获取草稿箱内的所有临时代码草稿 ”接口获得
        /// </summary>
        public long draft_id { get; set; }
    }
}
