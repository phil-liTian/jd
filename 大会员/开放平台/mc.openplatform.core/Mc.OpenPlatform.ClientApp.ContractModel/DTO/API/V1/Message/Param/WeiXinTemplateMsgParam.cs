using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/12/18 14:37:55
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message.Param
{
    public  class WeiXinTemplateMsgParam
    {

        /// <summary>
        /// mall卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        public string Data { get; set; }
        /// <summary>
        /// 消息模版id
        /// </summary>
        public string TemplateID { get; set; }
        /// <summary>
        /// 消息 跳转url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 所需跳转到的小程序appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 所需跳转到小程序的具体页面路径
        /// </summary>
        public string PagePath { get; set; }

    }
}
