using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取圈子的请求体
    /// </summary>
    public class CircleListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; } = 0;
        /// <summary>
        /// 页码
        /// </summary>
        /// <returns></returns>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 一页返回多少条
        /// </summary>
        public int PageSize { get; set; } = 5;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    /// <summary>
    /// 选择圈子的请求体
    /// </summary>
    public class SelectCircleRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; } = 0;
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 一页返回的数量
        /// </summary>
        public int  PageSize { get; set; }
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
    /// 选择圈子的返回值
    /// </summary>
    public class SelectCircleResponse : ResponseModel<List<SelectCircleListModel>>
    {


    }
    /// <summary>
    /// 获取圈子的返回值
    /// </summary>
    public class CircleListResponse : ResponseModel<List<CircleListModel>>
    {


    }
    /// <summary>
    /// 获取圈子详情
    /// </summary>
    public class CircleRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; } = 0;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    /// <summary>
    /// 圈子返回值
    /// </summary>
    public class CircleResponse : ResponseModel<CircleModel>
    {


    }
}
