using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 信息采集表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XTDAncillaryInfoSetting : LBaseMPEntity
    {
        /// <summary>
        /// 类型
        /// </summary>
        public AncillaryInfoType Type { get; set; }
        #region  宠物管理额外字段
        /// <summary>
        ///宠物类型
        /// </summary>
        public string PetType { get; set; }
        /// <summary>
        /// 是否默认
        /// </summary>
        public bool IsDefault { get; set; }
        #endregion
        /// <summary>
        /// 是否打标签
        /// </summary>
        public bool IsAddTag { get; set; }
        /// <summary>
        /// 标签ID
        /// </summary>
        public long? MemberTagID { get; set; }
        /// <summary>
        /// 标签name
        /// </summary>
        public string MemberTagName { get; set; }
        /// <summary>
        /// 页面标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 主标题
        /// </summary>
        public string MainTitle { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 限制个数
        /// </summary>
        public long LimitCount { get; set; } = 0;
        /// <summary>
        /// 开卡字段列表
        /// </summary>
        public List<InfoFieldsSetting> InfoFieldsSetting { get; set; }

    }
    /// <summary>
    /// 字段配置
    /// </summary>
    public class InfoFieldsSetting
    {

        /// <summary>
        /// 输入类型
        /// Text单行文本输入框|1,Radiobutton单选钮|5,
        /// Datepicker日期类型|10,图片|15
        /// Number数字类型|20
        /// </summary>
        public InfoFieldsType Type { get; set; }

        /// <summary>
        /// 字段英文名称对应信息收集的字段名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 前端显示的名称
        /// </summary>
        public string  ShowName { get; set; }
        /// <summary>
        /// 占位提示
        /// </summary>
        public string PlaceHolder { get; set; }
        /// <summary>
        /// 是否可修改
        /// </summary>
        public bool IsModify { get; set; }
        /// <summary>
        /// 是否必选字段
        /// </summary>
        public bool IsMust { get; set; }
        /// <summary>
        /// 选项
        /// </summary>
        public string Options { get; set; }
        /// <summary>
        /// 是否有默认值
        /// </summary>
        public bool IsDefaultValue { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        public string DefaultValue { get; set; }
        /// <summary>
        /// 字段最小长度，默认为0的时候不做判断
        /// 如果选择的是图片，则表示图片的宽度
        /// </summary>
        public int MinLength { get; set; }

        /// <summary>
        /// 字段最大长度，默认为0的时候不做判断
        /// 如果选择的是图片，则表示图片的高度
        /// </summary>
        public int MaxLength { get; set; }
    }
}
