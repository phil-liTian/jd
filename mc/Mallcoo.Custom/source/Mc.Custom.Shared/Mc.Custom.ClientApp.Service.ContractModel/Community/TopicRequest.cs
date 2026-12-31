using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 话题详情请求体
    /// </summary>
    public class TopicRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 话题ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 话题详情返回体
    /// </summary>
    public class TopicResponse : ResponseModel<TopicModel>
    {


    }
    /// <summary>
    /// 选择话题列表的请求体
    /// </summary>
    public class SelectTopicRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 一页返回的数量
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 选择话题列表的返回体
    /// </summary>
    public class SelectTopicResponse : ResponseModel<List<BaseTopicModel>>
    {


    }
    /// <summary>
    /// 话题基础实体
    /// </summary>
    public class BaseTopicModel {

        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 话题缩略图
        /// </summary>
        public string SmallImage { get; set; }
    }
    /// <summary>
    /// 话题实体
    /// </summary>
    public class TopicModel: BaseTopicModel
    {
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackGroundImage { get; set; }
        /// <summary>
        /// 话题参与数
        /// </summary>
        public long JoinCount { get; set; }
        /// <summary>
        /// 参与话题的用户头像
        /// </summary>
        public List<string> UserAvatars { get; set; }
    }
}
