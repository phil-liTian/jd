using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeiXin
{
    public class WeiXinMemberCardConfigCreateRequest : WeiXinMemberCardConfig
    {
        [BsonIgnore]
        public List<string> custom_cell_name { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_tips { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_url { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_sysfuncRes { get; set; }
        [BsonIgnore]
        public List<string> custom_cell_sysfuncRes_name { get; set; }
        [BsonIgnore]
        public string custom_field1_url { get; set; }
        [BsonIgnore]
        public string custom_field1_name { get; set; }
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
        public string date_info_type { get; set; }
        [BsonIgnore]
        public string date_info_begin_timestamp { get; set; }
        [BsonIgnore]
        public string date_info_end_timestamp { get; set; }
        [BsonIgnore]
        public int date_info_fixed_begin_term { get; set; }
        [BsonIgnore]
        public int date_info_fix_term { get; set; }
        [BsonIgnore]
        public bool is_swipe_card { get; set; }

        /// <summary>
        /// 获取保存到数据库的配置
        /// </summary>
        /// <returns></returns>
        public WeiXinMemberCardConfig GetMemberCardConfig()
        {
            var model = new WeiXinMemberCardConfig();

            foreach (var item in typeof(WeiXinMemberCardConfig).GetProperties())
            {
                item.SetValue(model, item.GetValue(this));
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
                            sysfuncRes = custom_cell_sysfuncRes[2],
                            sysfuncResName = custom_cell_sysfuncRes_name[2]
                        };
                    }
                }
            }
            var custom_fields = new List<Custom_Field>();
            custom_fields.Add(new Custom_Field()
            {
                enable = custom_field1_enable,
                name = custom_field1_name,
                url = custom_field1_url,
                sysfuncRes = custom_field1_sysfuncRes,
                sysfuncResName = custom_field1_sysfuncRes_name
            });
            custom_fields.Add(new Custom_Field()
            {
                enable = custom_field2_enable,
                name = custom_field2_name,
                url = custom_field2_url,
                sysfuncRes = custom_field2_sysfuncRes,
                sysfuncResName = custom_field2_sysfuncRes_name
            });
            custom_fields.Add(new Custom_Field()
            {
                enable = custom_field2_enable,
                name = custom_field3_name,
                url = custom_field3_url,
                sysfuncRes = custom_field3_sysfuncRes,
                sysfuncResName = custom_field3_sysfuncRes_name
            });
            if (custom_fields.Count > 0)
            {
                model.custom_field1 = custom_fields[0];
                if (custom_fields.Count > 1)
                {
                    model.custom_field2 = custom_fields[1];
                    if (custom_fields.Count > 2)
                    {
                        model.custom_field3 = custom_fields[2];
                    }
                }
            }


            model.pay_info = new Pay_Info()
            {
                swipe_card = new Swipe_Card()
                {
                    is_swipe_card = is_swipe_card
                }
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

            //有效期处理
            model.date_info = new Date_Info()
            {
                type = date_info_type,
                begin_timestamp = date_info_begin_timestamp,
                end_timestamp = date_info_end_timestamp,
                fixed_begin_term = date_info_fixed_begin_term,
                fixed_term = date_info_fix_term
            };

            model.activate_app_brand_user_name = activate_app_brand_user_name_app + "@app";
            return model;
        }

        /// <summary>
        /// 从数据库配置加载
        /// </summary>
        /// <param name="model"></param>
        public void SetMemberCardConfig(WeiXinMemberCardConfig model)
        {
            foreach (var item in typeof(WeiXinMemberCardConfig).GetProperties())
            {
                item.SetValue(this, item.GetValue(model));
            }
            custom_cell_name = new List<string>();
            custom_cell_tips = new List<string>();
            custom_cell_url = new List<string>();
            custom_cell_sysfuncRes = new List<string>();
            custom_cell_sysfuncRes_name = new List<string>();
            if (model.custom_cell1 != null)
            {
                custom_cell_name.Add(model.custom_cell1.name);
                custom_cell_tips.Add(model.custom_cell1.tips);
                custom_cell_url.Add(model.custom_cell1.url);
                custom_cell_sysfuncRes.Add(model.custom_cell1.sysfuncRes);
                custom_cell_sysfuncRes_name.Add(model.custom_cell1.sysfuncResName);
            }
            if (model.custom_cell2 != null)
            {
                custom_cell_name.Add(model.custom_cell2.name);
                custom_cell_tips.Add(model.custom_cell2.tips);
                custom_cell_url.Add(model.custom_cell2.url);
                custom_cell_sysfuncRes.Add(model.custom_cell2.sysfuncRes);
                custom_cell_sysfuncRes_name.Add(model.custom_cell2.sysfuncResName);
            }
            if (model.custom_cell3 != null)
            {
                custom_cell_name.Add(model.custom_cell3.name);
                custom_cell_tips.Add(model.custom_cell3.tips);
                custom_cell_url.Add(model.custom_cell3.url);
                custom_cell_sysfuncRes.Add(model.custom_cell3.sysfuncRes);
                custom_cell_sysfuncRes_name.Add(model.custom_cell3.sysfuncResName);
            }
            if (model.custom_field1 != null)
            {
                custom_field1_url = model.custom_field1.url;
                custom_field1_name = model.custom_field1.name;
                custom_field1_enable = model.custom_field1.enable;
                custom_field1_sysfuncRes = model.custom_field1.sysfuncRes;
                custom_field1_sysfuncRes_name = model.custom_field1.sysfuncResName;
            }
            if (model.custom_field2 != null)
            {
                custom_field2_url = model.custom_field2.url;
                custom_field2_name = model.custom_field2.name;
                custom_field2_enable = model.custom_field2.enable;
                custom_field2_sysfuncRes = model.custom_field2.sysfuncRes;
                custom_field2_sysfuncRes_name = model.custom_field2.sysfuncResName;
            }
            if (model.custom_field3 != null)
            {
                custom_field3_url = model.custom_field3.url;
                custom_field3_name = model.custom_field3.name;
                custom_field3_enable = model.custom_field3.enable;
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

            //有效期处理
            if (model.date_info != null)
            {
                date_info_type = model.date_info.type;
                date_info_begin_timestamp = model.date_info.begin_timestamp;
                date_info_end_timestamp = model.date_info.end_timestamp;
                date_info_fixed_begin_term = model.date_info.fixed_begin_term;
                date_info_fix_term = model.date_info.fixed_term;
            }

            if (model.pay_info != null && model.pay_info.swipe_card != null)
            {
                is_swipe_card = model.pay_info.swipe_card.is_swipe_card;
            }
        }
    }
}
