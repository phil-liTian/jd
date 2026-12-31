using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 商品评论接口入参
    /// </summary>
    public class CommentRequest : RequestModel
    {
        /// <summary>
        /// 评论集合
        /// </summary>
        public List<CommentSModel> CommentList { get; set; }

    }
}
