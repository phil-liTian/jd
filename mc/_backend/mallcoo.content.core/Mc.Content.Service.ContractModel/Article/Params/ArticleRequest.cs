using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Article.Params
{
    public  class ArticleRequest : RequestModel
    { /// <summary>
      /// 商场ID
      /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第几页，从0开始
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        ///  每页查询数据的数量
        /// </summary>
        public int PageSize { get; set; }



    }
}
