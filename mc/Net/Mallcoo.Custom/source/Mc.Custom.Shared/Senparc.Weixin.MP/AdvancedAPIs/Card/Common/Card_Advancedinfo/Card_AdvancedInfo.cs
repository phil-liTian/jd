/*----------------------------------------------------------------
    卡券高级信息 add by liangjuntang 20160229，原类库缺少高级信息
----------------------------------------------------------------*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Senparc.Weixin.MP.AdvancedAPIs.Card
{
    /// <summary>
    /// 卡券高级信息
    /// 高级字段为商户额外展示信息字段，非必填；
    /// </summary>
    public class Card_AdvancedInfo
    {
        /// <summary>
        /// abstract封面摘要结构体名称
        /// </summary>
        public Card_abstract @abstract { get; set; }

        /// <summary>
        /// 图文列表，显示在详情内页，优惠券券开发者须至少传入一组图文列表
        /// </summary>
        public List<Card_TextImage> text_image_list { get; set; }

        /// <summary>
        /// BIZ_SERVICE_DELIVER 外卖服务；BIZ_SERVICE_FREE_PARK 停车位；BIZ_SERVICE_WITH_PET 可带宠物；BIZ_SERVICE_FREE_WIFI 免费wifi，可多选
        /// 可用Card_BusinessServiceEnum的枚举值ToString得到
        /// </summary>
        public List<string> business_service { get; set; }

        /// <summary>
        /// 使用时段限制
        /// 填入时间限制字段（time_limit）,只控制显示，不控制实际使用逻辑，不填默认不显示
        /// </summary>
        public List<Card_TimeLimit> time_limit { get; set; }
    }


    public class Card_abstract
    {
        /// <summary>
        /// abstract封面摘要简介。
        /// </summary>
        public string @abstract { get; set; }

        /// <summary>
        /// 封面图片列表，仅支持填入一个封面图片链接，上传图片接口上传获取图片获得链接，填写非CDN链接会报错，并在此填入。建议图片尺寸像素850*350
        /// </summary>
        public List<string> icon_url_list { get; set; }
    }

    public class Card_TextImage
    {
        /// <summary>
        /// 图片链接，必须调用上传图片接口上传图片获得链接，并在此填入，否则报错
        /// </summary>
        public string image_url { get; set; }
        /// <summary>
        /// 图文描述，5000字以内
        /// </summary>
        public string text { get; set; }
    }

    /// <summary>
    /// BIZ_SERVICE_DELIVER 外卖服务；BIZ_SERVICE_FREE_PARK 停车位；BIZ_SERVICE_WITH_PET 可带宠物；BIZ_SERVICE_FREE_WIFI 免费wifi，可多选
    /// </summary>
    public enum Card_BusinessServiceEnum
    {
        /// <summary>
        /// 外卖服务
        /// </summary>
        BIZ_SERVICE_DELIVER,
        /// <summary>
        /// 停车位
        /// </summary>
        BIZ_SERVICE_FREE_PARK,
        /// <summary>
        /// 可带宠物
        /// </summary>
        BIZ_SERVICE_WITH_PET,
        /// <summary>
        /// 免费wifi
        /// </summary>
        BIZ_SERVICE_FREE_WIFI
    }

    public class Card_TimeLimit
    {
        /// <summary>
        /// MONDAY 周一 TUESDAY 周二 WEDNESDAY 周三 THURSDAY 周四 FRIDAY 周五 SATURDAY 周六 SUNDAY 周日 此处只控制显示，不控制实际使用逻辑，不填默认不显示
        /// 可用Card_DayType的枚举值ToString得到
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// 当前type类型下的起始时间（小时），如当前结构体内填写了MONDAY，此处填写了10，则此处表示周一 10:00可用
        /// </summary>
        public int begin_hour { get; set; }
        /// <summary>
        /// 当前type类型下的起始时间（分钟），如当前结构体内填写了MONDAY，begin_hour填写10，此处填写了59，则此处表示周一 10:59可用
        /// </summary>
        public int begin_minute { get; set; }
        /// <summary>
        /// 当前type类型下的结束时间（小时），如当前结构体内填写了MONDAY，此处填写了20，则此处表示周一 10:00-20:00可用
        /// </summary>
        public int end_hour { get; set; }
        /// <summary>
        /// 当前type类型下的结束时间（分钟），如当前结构体内填写了MONDAY，begin_hour填写10，此处填写了59，则此处表示周一 10:59-00:59可用
        /// </summary>
        public int end_minute { get; set; }
    }

    /// <summary>
    /// MONDAY 周一 TUESDAY 周二 WEDNESDAY 周三 THURSDAY 周四 FRIDAY 周五 SATURDAY 周六 SUNDAY 周日
    /// </summary>
    public enum Card_DayType
    {
        MONDAY,
        TUESDAY,
        WEDNESDAY,
        THURSDAY,
        FRIDAY,
        SATURDAY,
        SUNDAY
    }
}
