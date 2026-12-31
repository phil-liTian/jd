using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum

{
    /// <summary>
    /// 会员卡字段输入类型
    /// add by fmf@20141226
    /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
    /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
    /// Number数字类型|9
    /// </summary>
    public enum MallCardFieldsType
    {
        /// <summary>
        /// Text单行文本输入框|1
        /// </summary>
        [Description("文本类")]
        Text = 1,

        /// <summary>
        /// Area多行文本输入框|2
        /// </summary>
        [Description("文本类（多行）")]
        Area = 2,

        /// <summary>
        /// Suggest输入框|3
        /// </summary>
        Suggest = 3,

        /// <summary>
        /// Radiobutton单选钮|4
        /// </summary>
        [Description("单选类（Radio button）")]
        Radiobutton = 4,

        /// <summary>
        /// Checkbox复选框|5
        /// </summary>
        [Description("多选类")]
        Checkbox = 5,

        /// <summary>
        /// Datepicker日期类型|6
        /// </summary>
        [Description("日期类")]
        Datepicker = 6,

        /// <summary>
        /// Dropdownbox下拉框|7
        /// </summary>
        [Description("单选类")]
        Dropdownbox = 7,

        /// <summary>
        /// Linkeddropdownbox联动下拉框|8
        /// </summary>
        Linkeddropdownbox = 8,

        /// <summary>
        /// Number数字类型|9
        /// </summary>
        [Description("数字类")]
        Number = 9,

        /// <summary>
        /// 图片类|10
        /// </summary>
        [Description("图片类")]
        Photo = 10,

        /// <summary>
        /// 密码|11
        /// </summary>
        [Description("密码类")]
        Password = 11,

        /// <summary>
        /// 省市区|12
        /// </summary>
        [Description("省市区")]
        ProCityArea = 12,

        /// <summary>
        /// 车牌号|13
        /// </summary>
        [Description("车牌号")]
        VehicleNumber = 13,
        /// <summary>
        /// 多选类（CheckBox）|14
        /// </summary>
        [Description("多选类（CheckBox）")]
        ManyCheckBox=14,
        /// <summary>
        /// 多级下拉选择
        /// </summary>
        [Description("多级下拉选择")]
        MultiLevelLinkage=15,
        /// <summary>
        /// 证件类
        /// </summary>
        [Description("证件类")]
        Credentials =16
    }
}
