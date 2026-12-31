using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request.Solution
{
    /// <summary>
    /// 配置开放能力接口
    /// </summary>
    public class SetTemplateRequest
    {
        /// <summary>
        /// 当次请求操作人
        /// </summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }

        /// <summary>
        /// 发布原因 140字以内
        /// </summary>
        [JsonProperty("release_reason")]
        public string ReleaseReason { get; set; }

        /// <summary>
        /// 各行业的实现数据
        /// </summary>
        [JsonProperty("industry_impl_list")]
        public List<IndustryImplModel> IndustryImplList { get; set; }

        /// <summary>
        /// 各行业的实现数据,不设置时传 [ ]
        /// </summary>
        [JsonProperty("app_config_item_list")]
        public List<AppConfigItem> AppConfigItemList { get; set; }

        public SetTemplateRequest()
        {
            IndustryImplList=new List<IndustryImplModel>();
            AppConfigItemList = new List<AppConfigItem>();
        }
    }
    public class AppConfigItem {

        /// <summary>
        /// 配置项唯一标识
        /// </summary>
        [JsonProperty("identity")]
        public string Identity { get; set; }

        /// <summary>
        /// 配置项对应值
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }


    }
    public class IndustryImplModel
    {

        /// <summary>
        /// 解决方案ID  实现配置界面进入解决方案详情页获取
        /// </summary>
        [JsonProperty("solution_id")]
        public string SolutionId { get; set; }

        /// <summary>
        /// 当前模板内包含的开放能力的具体实现列表
        /// </summary>
        [JsonProperty("open_ability_impl_list")]
        public List<OpenAbilityImplModel> OpenAbilityImplList { get; set; }

        public IndustryImplModel()
        {
            OpenAbilityImplList = new List<OpenAbilityImplModel>();
        }
    }

    public class OpenAbilityImplModel
    {
        public OpenAbilityImplModel()
        {
        }

        public OpenAbilityImplModel(string abilityIdentity, string prodUrl, long abilityType, string implName)
        {
            AbilityIdentity = abilityIdentity;
            ProdUrl=TestUrl = prodUrl;
            AbilityType = abilityType;
            ImplName = implName;
        }





        /// <summary>
        /// 开放能力唯一标识  实现配置界面进入模板详情页获取
        /// </summary>
        [JsonProperty("ability_identity")]
        public string AbilityIdentity { get; set; }

        /// <summary>
        /// 是否删除当前生效的实现地址
        /// </summary>
        [JsonProperty("is_delete")]
        public bool IsDelete { get; set; }

        /// <summary>
        /// 测试地址 256字符以内
        /// </summary>
        [JsonProperty("test_url")]
        public string TestUrl { get; set; }

        /// <summary>
        /// 正式地址 256字符以内
        /// </summary>
        [JsonProperty("prod_url")]
        public string ProdUrl { get; set; }

        /// <summary>
        /// 开放能力类型  扩展点=1 消息=2
        /// </summary>
        [JsonProperty("ability_type")]
        public long AbilityType { get; set; }


        /// <summary>
        /// 实现名称，随意填写，128字符以内
        /// </summary>
        [JsonProperty("impl_name")]
        public string ImplName { get; set; }

    }
}
