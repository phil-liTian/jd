using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.Promotion.Service.ContractModel
{
    /// <summary>
    /// 根据父级ID取列表 入参
    /// </summary>
    public class GetBasicDataListRequest: RequestModel
    {
        /// <summary>
        /// 基础数据类型
        /// </summary>
        public BasicDataType code;

    }

    /// <summary>
    /// 
    /// </summary>
    public class BasicDataListResponse : ResponseModel<List<BasicData>>
    {

    }
   
}
