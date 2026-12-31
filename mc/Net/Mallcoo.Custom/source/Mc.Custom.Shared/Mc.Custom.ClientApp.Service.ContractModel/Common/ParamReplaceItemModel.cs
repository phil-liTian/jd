using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Common
{
    /// <summary>
    /// 参数替换用Model
    /// </summary>
    public class ParamReplaceItemModel
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public ParamReplaceItemModel() { }
        public ParamReplaceItemModel(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }

    public class WeChatTemplateMessageParamReplaceItemModel : ParamReplaceItemModel
    {
        public WeChatTemplateMessageParamReplaceItemModel() : base() { }
        public WeChatTemplateMessageParamReplaceItemModel(string key, string value) : base(key, value)
        {
            Key = $"{{{{{key}}}}}";
        }
    }
}
