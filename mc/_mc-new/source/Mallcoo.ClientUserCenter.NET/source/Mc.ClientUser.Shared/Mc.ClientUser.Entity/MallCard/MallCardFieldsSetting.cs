#if Mc_ClientUser_Entity
using Mc.ClientUser.Enum;
#else
using Mc.Mall.Enum;
#endif

using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

#if Mc_ClientUser_Entity
namespace Mc.ClientUser.Entity
#else
namespace Mc.Mall.Entity
#endif
{
    /// <summary>
    /// 字段设置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCardFieldsSetting : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 字段(开卡字段配置模块出来后 废弃)
        /// </summary>
        #if Mc_ClientUser_Entity
        [Obsolete]
        public MallCardFields Field { get; set; }
        #endif

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        public OpenMallCardField OpenMallCardField { get; set; }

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
        public Mc.Mall.Enum.MallCardFieldsType Type { get; set; }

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
        /// 是否为开卡字段
        /// </summary>
        public bool IsCard { get; set; }

        /// <summary>
        /// 是否必选字段
        /// </summary>
        public bool IsMust { get; set; }

        /// <summary>
        /// 是否可修改
        /// </summary>
        public bool IsModify { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 是否预留
        /// </summary>
        public bool IsPre { get; set; }

        /// <summary>
        /// 选项
        /// </summary>
        public string Options { get; set; }
        /// <summary>
        /// 是否在C端显示
        /// </summary>
        public bool IsDisplay { get; set; }
        /// <summary>
        /// 是否有默认值
        /// </summary>
        public bool IsDefaultValue { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        public string DefaultValue { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public MallCardFieldsSetting()
        {
            IsDisplay = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <param name="type"></param>
        /// <param name="length"></param>
        public MallCardFieldsSetting(Mc.Mall.Enum.MallCardFieldsType type, string placeHolder = "", int minLength = 0, int maxLength = 0)
        {
            Type = type;
            PlaceHolder = placeHolder;
            MinLength = minLength;
            MaxLength = maxLength;
        }
    }
}
