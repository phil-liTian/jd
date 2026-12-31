using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppCode.Request
{
    public  class GetMallShortUrlRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 原始内容
        /// </summary>
        public string OrignText { get; set; }

        /// <summary>
        /// 搜索key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
