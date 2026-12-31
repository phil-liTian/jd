using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 报名字段
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionSignField : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 字段名称 废弃 (由于要添加自定义字段)
        /// </summary>
        [Obsolete]
        public PromotionSignFieldType PromotionSignFieldType { get; set; }

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 输入类型
        /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
        /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
        /// Number数字类型|9
        /// </summary>
        public MallCardFieldsType Type { get; set; }

        /// <summary>
        /// 字段来源 1|预置，2|自定义
        /// </summary>
        public int FieldSource { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 占位提示
        /// </summary>
        public string PlaceHolder { get; set; }

        /// <summary>
        /// 字段最小长度，默认为0的时候不做判断
        /// </summary>
        public int MinLength { get; set; }

        /// <summary>
        /// 字段最大长度，默认为0的时候不做判断
        /// </summary>
        public int MaxLength { get; set; }

        /// <summary>
        /// 是否必选字段
        /// </summary>
        public bool IsMust { get; set; }

        /// <summary>
        /// 排序 废弃
        /// </summary>
        [Obsolete]
        public int Sort { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 是否单选
        /// </summary>
        public bool IsSingleSelected { get; set; }

        /// <summary>
        /// 关联BasicData->ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 是否默认勾选
        /// </summary>
        public bool IsChecked { get; set; }

        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        public PromotionSignField()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
