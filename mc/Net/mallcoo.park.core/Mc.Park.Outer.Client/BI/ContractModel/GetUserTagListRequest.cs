using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.BIPark.Service.ContractModel
{
    /// <summary>
    /// 用户标签请求
    /// </summary>
    public class GetUserTagListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long uid { get; set; }

        /// <summary>
        /// 是否集团
        /// </summary>
        public bool isGroup { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{mallID}_{uid}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetUserTagListResponse
    {
        /// <summary>
        /// 返回标识
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 信息描述
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 标签数据
        /// </summary>
        public List<userTag> tags { get; set; }
    }

    #region

    /// <summary>
    /// 标签数据
    /// </summary>
    public class userTag
    {
        /// <summary>
        /// 标签名称 
        /// </summary>
        public string tag_name { get; set; }
        /// <summary>
        /// 标签组名称 
        /// </summary>
        public string tag_group { get; set; }
        /// <summary>
        /// 标签分类
        /// </summary>
        public string tag_category { get; set; }

    }

    #endregion
}
