using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XYTGH
{
    /// <summary>
    /// 获取用户标签请求
    /// </summary>
    public class UserTagRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Uid
        /// </summary>
        public long UID { get; set; }
    }
    /// <summary>
    /// 获取用户标签返回
    /// </summary>
    public class UserTagResponse : ResponseModel<UserTagModel>
    {


    }
    /// <summary>
    /// 获取用户标签data
    /// </summary>
    public class UserTagModel
    {
        /// <summary>
        /// 个人中心头部组件背景图
        /// </summary>
        public string CardBg { get; set; }
        /// <summary>
        /// 标签背景图
        /// </summary>
        public string TagBg { get; set; }

        /// <summary>
        /// 配置的标签名
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 该用户的标签
        /// </summary>
        public List<string> UserTags { get; set; }
        /// <summary>
        /// 显示的标签名
        /// </summary>
        public string UserTagName { get; set; }

    }

}
