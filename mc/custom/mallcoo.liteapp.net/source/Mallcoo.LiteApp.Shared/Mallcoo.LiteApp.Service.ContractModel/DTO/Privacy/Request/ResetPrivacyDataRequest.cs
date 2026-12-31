using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO.Privacy.Request
{
    /// <summary>
    /// 重置隐私协议
    /// </summary>
    public class ResetPrivacyDataRequest : BaseParam
    {
        public long MallId { get; set; }
        public string AppId { get; set; }
        public MiniAppType MiniAppType { get; set; }
    }
}
