using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Manager.LiteApp2
{
    /// <summary>
    /// 获取隐私协议，如果没有提供默认值
    /// </summary>
    public class GetPrivacySettingDefaultResponse
    {
        public long MallId { get; set; }
        public long? MiniAppId { get; set; }
        public int? MiniAppType { get; set; }
        public string AppId { get; set; }
        public int Version { get; set; }
        public List<Contract> ContractList { get; set; }
        public List<PrivacyField> PrivacyFieldList { get; set; }
        public CustomPrivacyContext CustomPrivacyContext { get; set; }
    }

    public class Contract
    {
        /// <summary>
        /// 1：邮箱，2：手机号码，3：QQ，4：微信
        /// </summary>
        public int? ContractType { get; set; }
        public string ContractAddress { get; set; }
    }

    public class PrivacyField
    {
        public int? PrivacyFieldType { get; set; }
        public string FieldValue { get; set; }
        public string FieldDesc { get; set; }
        public string FieldKey { get; set; }
    }

    public class CustomPrivacyContext
    {
        public int? CustomPrivacyType { get; set; }
        public string PrivacyContent { get; set; }
    }

}
