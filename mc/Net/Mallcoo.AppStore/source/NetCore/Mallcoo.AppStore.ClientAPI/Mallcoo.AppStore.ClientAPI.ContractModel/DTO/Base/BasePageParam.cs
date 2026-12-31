using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.AppStore.ClientAPI.ContractModel.DTO.Base
{
    public class BasePageParam : BaseParam
    {
        /// <summary>
        /// 条数
        /// </summary>
        public int PageSize { get; set; } = 20;
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;
    }
}
