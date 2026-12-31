using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取推荐圈子
    /// </summary>
    public class RecommendCircleRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// UId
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
    /// 推荐圈子返回值
    /// </summary>
    public class RecommendCircleResponse : ResponseModel<List<RecommendCircleModel>>
    {


    }
    /// <summary>
    /// 推荐圈子
    /// </summary>
    public class RecommendCircleModel: BaseCircleModel
    {
        /// <summary>
        /// 圈子小图
        /// </summary>
        public string SmallImage { get; set; }
    }
}
