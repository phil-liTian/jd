using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mc.ClientUser.Util.AliPay
{
    public class AliPayTemplateLevelInput
    {
        public string Level { get; set; }
        public string LevelShowName { get; set; }
        public string LevelIcon { get; set; }
        public string LevelDesc { get; set; }
    }

    public class AliPayTemplateBuildInput
    {
        public bool IsCreate { get; set; }
        public string TemplateId { get; set; }
        public string SpiAppId { get; set; }
        public string BrandName { get; set; }
        public string CardShowName { get; set; }
        public string BackgroundId { get; set; }
        public string LogoId { get; set; }
        public string WriteOffType { get; set; }
        public List<AliPayTemplateLevelInput> Levels { get; set; }
        public List<object> ColumnInfoList { get; set; }
        public List<object> CardActionList { get; set; }
        public List<string> ShopIds { get; set; }
    }

    public static class AliPayTemplateBizContentBuilder
    {
        public static string Build(AliPayTemplateBuildInput input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }
            if (string.IsNullOrEmpty(input.CardShowName) || input.CardShowName.Length > 10)
            {
                throw new ArgumentException("card_show_name 最长 10", nameof(input));
            }
            if (input.Levels == null || input.Levels.Count == 0)
            {
                throw new ArgumentException("card_level_conf 不能为空", nameof(input));
            }

            var root = new Dictionary<string, object>();
            if (input.IsCreate)
            {
                root["card_type"] = "OUT_MEMBER_CARD";
            }
            else
            {
                root["template_id"] = input.TemplateId;
            }

            root["spi_app_id"] = input.SpiAppId;
            root["biz_no_suffix_len"] = "30";
            root["write_off_type"] = input.WriteOffType;
            root["template_style_info"] = new Dictionary<string, object>
            {
                ["brand_name"] = input.BrandName,
                ["card_show_name"] = input.CardShowName,
                ["logo_id"] = input.LogoId,
                ["background_id"] = input.BackgroundId,
                ["bg_color"] = "rgb(55,112,179)"
            };

            var levels = new List<Dictionary<string, string>>();
            foreach (var level in input.Levels)
            {
                levels.Add(new Dictionary<string, string>
                {
                    ["level"] = level.Level,
                    ["level_show_name"] = level.LevelShowName,
                    ["level_icon"] = string.IsNullOrWhiteSpace(level.LevelIcon) ? input.LogoId : level.LevelIcon,
                    ["level_desc"] = level.LevelDesc
                });
            }
            root["card_level_conf"] = levels;

            if (input.ColumnInfoList != null && input.ColumnInfoList.Count > 0)
            {
                root["column_info_list"] = input.ColumnInfoList;
            }
            if (input.CardActionList != null && input.CardActionList.Count > 0)
            {
                root["card_action_list"] = input.CardActionList;
            }

            root["field_rule_list"] = new List<Dictionary<string, string>>
            {
                new Dictionary<string, string>
                {
                    ["field_name"] = "Balance",
                    ["rule_name"] = "ASSIGN_FROM_REQUEST",
                    ["rule_value"] = "Balance"
                }
            };
            if (input.ShopIds != null && input.ShopIds.Count > 0)
            {
                root["shop_ids"] = input.ShopIds;
            }

            return JsonConvert.SerializeObject(root);
        }
    }
}
