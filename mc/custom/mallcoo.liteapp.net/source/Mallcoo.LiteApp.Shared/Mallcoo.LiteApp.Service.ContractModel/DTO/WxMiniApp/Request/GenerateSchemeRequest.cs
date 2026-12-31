using Mallcoo.LiteApp.Service.ContractModel.Converter;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 生成小程序url schema
    /// </summary>
    public class GenerateSchemeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 原始Id
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 商场的mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 是否长期
        /// </summary>
        public bool IsExpire { get; set; }

        /// <summary>
        /// H5的url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 获取小程序搜索key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return AppId;
        }
    }
}
