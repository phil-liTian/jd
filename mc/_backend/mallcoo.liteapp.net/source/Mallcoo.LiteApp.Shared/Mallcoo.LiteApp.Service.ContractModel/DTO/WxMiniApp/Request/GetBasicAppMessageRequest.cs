using Mallcoo.LiteApp.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取小程序基本信息
    /// </summary>
    public class GetBasicAppMessageRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 小程序appid，AppId和（MallId+CommonCodeBussiness）两者必填一个
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 当前商场，AppId和（MallId+CommonCodeBussiness）两者必填一个
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 业务 AppId和（MallId+CommonCodeBussiness）两者必填一个
        /// </summary>
        public CommonCodeBussiness CommonCodeBussiness { get; set; }

        /// <summary>
        /// 查询key值
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return AppId;
        }
    }
}
