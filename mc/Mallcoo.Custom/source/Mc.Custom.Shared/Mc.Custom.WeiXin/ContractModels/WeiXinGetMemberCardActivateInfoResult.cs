using Senparc.Weixin.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class WeiXinGetMemberCardActivateInfoResult : WxJsonResult
    {
        public WeiXinMemberCardActivateInfo info { get; set; }
    }
    public class WeiXinMemberCardActivateInfo
    {
        public IEnumerable<WeiXinMemberCardActivateInfoField> common_field_list { get; set; }
        public IEnumerable<WeiXinMemberCardActivateInfoField> custom_field_list { get; set; }
        public string GetCommonFieldValue(string name)
        {
            var target = common_field_list.FirstOrDefault(o => o.name == name);
            if (target != null)
            {
                return target.value;
            }
            return "";
        }
        public string GetCustomFieldValue(string name)
        {
            var target = custom_field_list.FirstOrDefault(o => o.name == name);
            if (target != null)
            {
                return target.value;
            }
            return "";
        }
    }
    public class WeiXinMemberCardActivateInfoField
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}
