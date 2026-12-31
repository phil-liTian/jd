using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取小程序基本信息返回值
    /// </summary>
    public class GetBasicAppMessageModel
    {
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 注意此昵称为小程序的真实昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 原始id
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 小程序介绍
        /// </summary>
        public string Signature { get; set; }
    }
}
