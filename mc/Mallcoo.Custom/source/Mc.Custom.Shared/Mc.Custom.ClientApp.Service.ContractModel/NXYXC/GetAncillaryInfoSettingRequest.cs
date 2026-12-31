using Mc.Custom.Enum.YXC;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.NXYXC 
{
    /// <summary>
    /// 漕河泾 印象城 根据商户ID 获取 信息收集配置
    /// </summary>
    public class GetAncillaryInfoSettingRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID};uid:{UID}";
        }
    }

    /// <summary>
    /// 信息收集配置
    /// </summary>
    public class AncillaryInfoSettingResponse : ResponseModel<AncillaryInfoSettingModel>
    {

    }

    public class AncillaryInfoSettingModel
    {
        ///// <summary>
        ///// 是否打标签
        ///// </summary>
        //public bool IsAddTag { get; set; }
        ///// <summary>
        ///// 标签ID
        ///// </summary>
        //public long? MemberTagID { get; set; }
        ///// <summary>
        ///// 标签ID
        ///// </summary>
        //public long? CRMTagID { get; set; }

        ///// <summary>
        ///// 标签name
        ///// </summary>
        //public string MemberTagName { get; set; }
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
        ///// <summary>
        ///// 限制个数
        ///// </summary>
        //public long LimitCount { get; set; } = 0;
        /// <summary>
        /// 头图
        /// </summary>
        public string Image { get; set; }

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
        /// 当前值
        /// </summary>
        public string Value { get; set; }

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
        public string ShowName { get; set; }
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
        /// 选项
        /// </summary>
        public List<OptionsModel> OptionModels { get; set; }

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

    /// <summary>
    /// 选项
    /// </summary>

    public class OptionsModel
    {
        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// name
        /// </summary>
        public string Name { get; set; }

    }


    /// <summary>
    /// 提交信息
    /// </summary>
    public class SubmitInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户iD
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        public string Birthday { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public string Age { get; set; }

        /// <summary>
        /// 身份证
        /// </summary>
        public string IDNum { get; set; }
        /// <summary>
        ///邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        public string Education { get; set; }
        /// <summary>
        ///职业
        /// </summary>
        public string Occupation { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        public string CorporateName { get; set; }
        /// <summary>
        /// 备用字段1
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 备用字段4
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 备用字段5
        /// </summary>
        public string Remark5 { get; set; }

        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID};uid:{UID}";
        }
    }

}
