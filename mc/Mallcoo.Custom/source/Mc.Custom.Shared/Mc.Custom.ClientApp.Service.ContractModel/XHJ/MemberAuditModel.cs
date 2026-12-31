using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XHJ
{
    /// <summary>
    /// 会员卡配置返回体
    /// </summary>
    public class MallCardSettingResponse : ResponseModel<MallCardSettingCModel>
    {
    }
    /// <summary>
    /// 会员卡配置返回值
    /// </summary>
    public class MallCardSettingCModel 
    {
        /// <summary>
        /// 开卡字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> RequiredFieldsList { get; set; }

    }
    /// <summary>
    /// 选项
    /// </summary>
    public class OptionsRelationsCModel
    {
        /// <summary>
        /// ID 
        /// </summary>
        public string ID;
        /// <summary>
        /// 名称
        /// </summary>
        public string Name;
        /// <summary>
        /// 是否选中
        /// </summary>
        public int Status;
    }
    /// <summary>
    /// 字段配置
    /// </summary>
    public class MallCardFieldsSettingCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public MallCardFieldsCModel Field { get; set; }
        public List<OptionsRelationsCModel> OptionsRelationsCModel { get; set; }

        /// <summary>
        /// 显示的ID名称
        /// </summary>
        public OpenMallCardField OpenMallCardField { get; set; }

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 占位提示
        /// </summary>
        public string PlaceHolder { get; set; }

        /// <summary>
        /// 显示值
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 输入类型
        /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
        /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
        /// Number数字类型|9，图片类|10，密码|11，省市区|12，车牌号|13，多选类（CheckBox）|14
        /// </summary>
        public int Type { get; set; }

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

    }

    /// <summary>
    /// 提交用户信息
    /// </summary>
    public class PostUserInfoRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户字段信息
        /// </summary>
        public string mcSetting { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid},UID:{UID},mobile:{Mobile}";
        }
    }
    /// <summary>
    /// 验证是否可以提交
    /// </summary>
    public class CheckPostRequest : BaseMallIdUIDRequest
    {

        /// <summary>
        /// 会员类型   0:普通会员  1：特邀会员
        /// </summary>
        public int MemberType;
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile;
        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid},UID:{UID}";
        }
    }

    /// <summary>
    /// 修改用户remark字段
    /// </summary>
    public class UpdateUserRemarkRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// remark20
        /// </summary>
        public string UpdateRemark;
        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid},UID:{UID}";
        }
    }

}
