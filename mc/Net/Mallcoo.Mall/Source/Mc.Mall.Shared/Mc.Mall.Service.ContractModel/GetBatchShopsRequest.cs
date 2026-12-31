using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 根据Mall IDs，Shop IDs获取其对应的商户基本信息 入参
    /// </summary>
    public class GetBatchShopsRequest : RequestModel
    {
        /// <summary>
        /// 根据Mall IDs，Shop IDs获取其对应的商户基本信息
        /// </summary>
        public List<GetBatchShopsReqModel> GetBatchShopsReqModel;

    }

    /// <summary>
    /// 根据Mall IDs，Shop IDs获取其对应的商户基本信息 Model
    /// </summary>
    public class GetBatchShopsReqModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> shopIds;
    }
}
