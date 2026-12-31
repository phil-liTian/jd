using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeiXin
{
    public class WeiXinMemberCardConfigUpdateRequest : WeiXinMemberCardConfig
    {
        [BsonIgnore]
        public List<string> custom_cell_name { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_tips { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_url { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_appId { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_appPath { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_sysfuncRes { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_sysfuncRes_name { get; set; }
        [BsonIgnore]
        public List<string> custom_field_enable { get; set; }
        [BsonIgnore]
        public string custom_field1_url { get; set; }
        [BsonIgnore]
        public string custom_field1_name { get; set; }
        [BsonIgnore]
        public string custom_field1_appId { get; set; }
        [BsonIgnore]
        public string custom_field1_appPath { get; set; }
        [BsonIgnore]
        public bool custom_field1_enable { get; set; }
        [BsonIgnore]
        public string custom_field1_sysfuncRes { get; set; }
        [BsonIgnore]
        public string custom_field1_sysfuncRes_name { get; set; }
        [BsonIgnore]
        public string custom_field2_url { get; set; }
        [BsonIgnore]
        public string custom_field2_name { get; set; }
        [BsonIgnore]
        public string custom_field2_appId { get; set; }
        [BsonIgnore]
        public string custom_field2_appPath { get; set; }
        [BsonIgnore]
        public bool custom_field2_enable { get; set; }
        [BsonIgnore]
        public string custom_field2_sysfuncRes { get; set; }
        [BsonIgnore]
        public string custom_field2_sysfuncRes_name { get; set; }
        [BsonIgnore]
        public string custom_field3_url { get; set; }
        [BsonIgnore]
        public string custom_field3_name { get; set; }
        [BsonIgnore]
        public string custom_field3_appId { get; set; }
        [BsonIgnore]
        public string custom_field3_appPath { get; set; }
        [BsonIgnore]
        public bool custom_field3_enable { get; set; }
        [BsonIgnore]
        public string custom_field3_sysfuncRes { get; set; }
        [BsonIgnore]
        public string custom_field3_sysfuncRes_name { get; set; }
        /// <summary>
        /// 会员卡卡样信息
        /// </summary>
        [BsonIgnore]
        public string[] background_pic_urls_value { get; set; }

        /// <summary>
        /// 微信小程序原始ID
        /// </summary>
        [BsonIgnore]
        public string activate_app_brand_user_name_app { get; set; }

        [BsonIgnore]
        public bool is_swipe_card { get; set; }

        public WeiXinMemberCardConfig GetMemberCardConfig(WeiXinMemberCardConfig oldCardConfig)
        {
            var model = oldCardConfig;
            var noSets = new string[] { "CreateTime", "ID", "card_id", "ActivateUrl", "brand_name", "supply_bonus", "date_info" };
            foreach (var item in typeof(WeiXinMemberCardConfig).GetProperties())
            {
                if (noSets.Contains(item.Name))
                {
                    continue;
                }
                item.SetValue(model, item.GetValue(this));
            }
            if (!model.supply_bonus)
            {
                model.supply_bonus = this.supply_bonus;
            }
            if (custom_cell_name == null)
            {
                custom_cell_name = new List<string>();
            }
            if (custom_cell_tips == null)
            {
                custom_cell_tips = new List<string>();
            }
            if (custom_cell_url == null)
            {
                custom_cell_url = new List<string>();
            }
            if (custom_cell_appId == null)
            {
                custom_cell_appId = new List<string>();
            }
            if (custom_cell_sysfuncRes == null)
            {
                custom_cell_sysfuncRes = new List<string>();
            }
            if (custom_cell_sysfuncRes_name == null)
            {
                custom_cell_sysfuncRes_name = new List<string>();
            }
            if (custom_cell_name.Count > 0)
            {
                model.custom_cell1 = new Custom_Cell()
                {
                    name = custom_cell_name[0],
                    tips = custom_cell_tips[0],
                    url = custom_cell_url[0],
                    app_brand_user_name = custom_cell_appId[0],
                    app_brand_pass = custom_cell_appPath[0],
                    sysfuncRes = custom_cell_sysfuncRes[0],
                    sysfuncResName = custom_cell_sysfuncRes_name[0]
                };
                if (custom_cell_name.Count > 1)
                {
                    model.custom_cell2 = new Custom_Cell()
                    {
                        name = custom_cell_name[1],
                        tips = custom_cell_tips[1],
                        url = custom_cell_url[1],
                        app_brand_user_name = custom_cell_appId[1],
                        app_brand_pass = custom_cell_appPath[1],
                        sysfuncRes = custom_cell_sysfuncRes[1],
                        sysfuncResName = custom_cell_sysfuncRes_name[1]
                    };
                    if (custom_cell_name.Count > 2)
                    {
                        model.custom_cell3 = new Custom_Cell()
                        {
                            name = custom_cell_name[2],
                            tips = custom_cell_tips[2],
                            url = custom_cell_url[2],
                            app_brand_user_name = custom_cell_appId[2],
                            app_brand_pass = custom_cell_appPath[2],
                            sysfuncRes = custom_cell_sysfuncRes[2],
                            sysfuncResName = custom_cell_sysfuncRes_name[2]
                        };
                    }
                }
            }
            var custom_fields = new List<Custom_Field>();
            if (custom_field_enable == null)
            {
                custom_field_enable = new List<string>();
            }
            foreach (var item in custom_field_enable)
            {
                switch (item)
                {
                    case "supply_bonus":
                        model.supply_bonus = true;
                        break;
                    case "custom_field_level":
                        model.custom_field_level = true;
                        break;
                    case "custom_field_coupon":
                        model.custom_field_coupon = true;
                        break;
                    case "custom_field_1":
                        custom_field1_enable = true;
                        break;
                    case "custom_field_2":
                        custom_field2_enable = true;
                        break;
                    case "custom_field_3":
                        custom_field3_enable = true;
                        break;
                }
            }
            model.custom_field1 = new Custom_Field()
            {
                enable = custom_field1_enable,
                name = custom_field1_name,
                url = custom_field1_url,
                app_brand_user_name = custom_field1_appId,
                app_brand_pass = custom_field1_appPath,
                sysfuncRes = custom_field1_sysfuncRes,
                sysfuncResName = custom_field1_sysfuncRes_name
            };
            model.custom_field2 = new Custom_Field()
            {
                enable = custom_field2_enable,
                name = custom_field2_name,
                url = custom_field2_url,
                app_brand_user_name = custom_field2_appId,
                app_brand_pass = custom_field2_appPath,
                sysfuncRes = custom_field2_sysfuncRes,
                sysfuncResName = custom_field2_sysfuncRes_name
            };
            model.custom_field3 = new Custom_Field()
            {
                enable = custom_field3_enable,
                name = custom_field3_name,
                url = custom_field3_url,
                app_brand_user_name = custom_field3_appId,
                app_brand_pass = custom_field3_appPath,
                sysfuncRes = custom_field3_sysfuncRes,
                sysfuncResName = custom_field3_sysfuncRes_name
            };

            model.background_pic_urls = new List<Background_Pic_Url>();
            foreach (var item in background_pic_urls_value)
            {
                var cardTypeData = item.Split(new string[] { "##" }, StringSplitOptions.RemoveEmptyEntries);
                if (cardTypeData.Length == 3)
                {
                    model.background_pic_urls.Add(new Background_Pic_Url()
                    {
                        CardTypeID = long.Parse(cardTypeData[0]),
                        CardTypeName = cardTypeData[1],
                        Photo = cardTypeData[2]
                    });
                }
            }
            model.activate_app_brand_user_name = activate_app_brand_user_name_app + "@app";


            model.pay_info = new Pay_Info
            {
                swipe_card = new Swipe_Card()
                {
                    is_swipe_card = is_swipe_card
                }
            };

            return model;
        }
        public void SetMemberCardConfig(WeiXinMemberCardConfig model)
        {
            foreach (var item in typeof(WeiXinMemberCardConfig).GetProperties())
            {
                item.SetValue(this, item.GetValue(model));
            }
            custom_cell_name = new List<string>();
            custom_cell_tips = new List<string>();
            custom_cell_url = new List<string>();
            custom_cell_appId = new List<string>();
            custom_cell_appPath = new List<string>();
            custom_cell_sysfuncRes = new List<string>();
            custom_cell_sysfuncRes_name = new List<string>();
            custom_field_enable = new List<string>();
            if (model.custom_cell1 != null)
            {
                custom_cell_name.Add(model.custom_cell1.name);
                custom_cell_tips.Add(model.custom_cell1.tips);
                custom_cell_url.Add(model.custom_cell1.url);
                custom_cell_appId.Add(model.custom_cell1.app_brand_user_name);
                custom_cell_appPath.Add(model.custom_cell1.app_brand_pass);
                custom_cell_sysfuncRes.Add(model.custom_cell1.sysfuncRes);
                custom_cell_sysfuncRes_name.Add(model.custom_cell1.sysfuncResName);
            }
            if (model.custom_cell2 != null)
            {
                custom_cell_name.Add(model.custom_cell2.name);
                custom_cell_tips.Add(model.custom_cell2.tips);
                custom_cell_url.Add(model.custom_cell2.url);
                custom_cell_appId.Add(model.custom_cell2.app_brand_user_name);
                custom_cell_appPath.Add(model.custom_cell2.app_brand_pass);
                custom_cell_sysfuncRes.Add(model.custom_cell2.sysfuncRes);
                custom_cell_sysfuncRes_name.Add(model.custom_cell2.sysfuncResName);
            }
            if (model.custom_cell3 != null)
            {
                custom_cell_name.Add(model.custom_cell3.name);
                custom_cell_tips.Add(model.custom_cell3.tips);
                custom_cell_url.Add(model.custom_cell3.url);
                custom_cell_appId.Add(model.custom_cell3.app_brand_user_name);
                custom_cell_appPath.Add(model.custom_cell3.app_brand_pass);
                custom_cell_sysfuncRes.Add(model.custom_cell3.sysfuncRes);
                custom_cell_sysfuncRes_name.Add(model.custom_cell3.sysfuncResName);
            }
            if (model.custom_field1 != null)
            {
                custom_field1_url = model.custom_field1.url;
                custom_field1_name = model.custom_field1.name;
                custom_field1_enable = model.custom_field1.enable;
                custom_field1_appId = model.custom_field1.app_brand_user_name;
                custom_field1_appPath = model.custom_field1.app_brand_pass;
                custom_field1_sysfuncRes = model.custom_field1.sysfuncRes;
                custom_field1_sysfuncRes_name = model.custom_field1.sysfuncResName;
            }
            if (model.custom_field2 != null)
            {
                custom_field2_url = model.custom_field2.url;
                custom_field2_name = model.custom_field2.name;
                custom_field2_enable = model.custom_field2.enable;
                custom_field2_appId = model.custom_field2.app_brand_user_name;
                custom_field2_appPath = model.custom_field2.app_brand_pass;
                custom_field2_sysfuncRes = model.custom_field2.sysfuncRes;
                custom_field2_sysfuncRes_name = model.custom_field2.sysfuncResName;
            }
            if (model.custom_field3 != null)
            {
                custom_field3_url = model.custom_field3.url;
                custom_field3_name = model.custom_field3.name;
                custom_field3_enable = model.custom_field3.enable;
                custom_field3_appId = model.custom_field3.app_brand_user_name;
                custom_field3_appPath = model.custom_field3.app_brand_pass;
                custom_field3_sysfuncRes = model.custom_field3.sysfuncRes;
                custom_field3_sysfuncRes_name = model.custom_field3.sysfuncResName;
            }
            if (!string.IsNullOrEmpty(model.activate_app_brand_user_name))
            {
                var i = model.activate_app_brand_user_name.IndexOf("@app");
                if (i > 0)
                {
                    activate_app_brand_user_name_app = model.activate_app_brand_user_name.Substring(0, i);
                }
            }
            if (model.pay_info != null && model.pay_info.swipe_card != null)
            {
                is_swipe_card = model.pay_info.swipe_card.is_swipe_card;
            }
            if (model.supply_bonus)
            {
                custom_field_enable.Add("supply_bonus");
            }
            if (model.custom_field_level)
            {
                custom_field_enable.Add("custom_field_level");
            }
            if (model.custom_field_coupon)
            {
                custom_field_enable.Add("custom_field_coupon");
            }
        }
    }
}
