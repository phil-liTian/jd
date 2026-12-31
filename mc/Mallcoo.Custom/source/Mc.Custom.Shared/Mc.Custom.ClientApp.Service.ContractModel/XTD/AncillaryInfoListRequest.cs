using Mc.Custom.Enum.XTD;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    ///获取信息的请求体
    /// </summary>
    public class AncillaryInfoListRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; } = 0;
        /// <summary>
        /// 配置ID
        /// </summary>
        public long SID { get; set; } = 0;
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
            return $"mid:{MallID};sid:{SID}";
        }
    }
    /// <summary>
    /// 获取信息的返回体
    /// </summary>
    public class AncillaryInfoListResponse : ResponseModel<AncillaryInfoModel>
    {


    }
    /// <summary>
    /// 编辑信息请求体
    /// </summary>
    public class EditAncillaryInfoRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; } = 0;
        /// <summary>
        /// 配置ID
        /// </summary>
        public long SID { get; set; } = 0;
        /// <summary>
        /// 对应的信息ID
        /// </summary>
        public long InfoID { get; set; }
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
            return $"mid:{MallID};sid:{SID}";
        }
    }
    /// <summary>
    /// 编辑信息返回体
    /// </summary>
    public class EditAncillaryInfoResponse : ResponseModel<EditAncillaryInfoModel>
    {

    }
    /// <summary>
    /// 编辑信息实体
    /// </summary>
    public class EditAncillaryInfoModel
    {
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
        /// 数据表ID
        /// </summary>
        public long InfoID { get; set; }
        /// <summary>
        /// 配置表ID 
        /// </summary>
        public long SID { get; set; }
        /// <summary>
        /// 宠物类型
        /// </summary>
        public List<PetTypeModel> PetType { get; set; }
        /// <summary>
        /// 页面类型
        /// </summary>
        public AncillaryInfoType Type { get; set; }
        /// <summary>
        /// 字段列表
        /// </summary>
        public List<InfoFieldsSettingItem> InfoFieldsSettings { get; set; }
    }

    /// <summary>
    /// 宠物类型
    /// </summary>
    public class PetTypeModel 
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public long  ID { get; set; }
        /// <summary>
        /// 类型名称
        /// </summary>
        public string Name { get; set; }
    }
    /// <summary>
    /// 信息实体
    /// </summary>
    public class AncillaryInfoModel
    {
        /// <summary>
        /// 页面标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 是否填写过
        /// </summary>
        public bool IsWrite { get; set; }
        /// <summary>
        /// 限制个数
        /// </summary>
        public long LimitCount { get; set; }
        /// <summary>
        ///信息列表
        /// </summary>
        public List<AncillaryInfoItemModel> AncillaryInfos { get; set; }
    }
    /// <summary>
    /// 信息详情
    /// </summary>
    public class AncillaryInfoItemModel 
    {
        /// <summary>
        /// id
        /// </summary>
        public long  ID { get; set; }
        /// <summary>
        /// 配置ID
        /// </summary>
        public long SID { get; set; }
        /// <summary>
        ///信息列表
        /// </summary>
        public List<InfoFieldsItem> AncillaryFields { get; set; }

    }
    /// <summary>
    /// 信息详情
    /// </summary>
    public class InfoFieldsItem
    {
        /// <summary>
        /// 字段英文名称对应信息收集的字段名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 前端显示的名称
        /// </summary>
        public string ShowName { get; set; }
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
    }
    /// <summary>
    /// 信息详情
    /// </summary>
    public class InfoFieldsSettingItem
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
        public List<OptionsModel> Options { get; set; }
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
        /// <summary>
        /// 当前值
        /// </summary>
        public string Value { get; set; }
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
        /// ID
        /// </summary>
        public long ID { get; set; } = 0;
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 配置ID
        /// </summary>
        public long SID { get; set; }
        /// <summary>
        /// 子女姓名
        /// </summary>
        public string ChildName { get; set; }
        /// <summary>
        /// 子女性别
        /// </summary>
        public string ChildGender { get; set; }
        /// <summary>
        /// 子女年龄
        /// </summary>
        public string ChildAge { get; set; }
        /// <summary>
        /// 子女生日
        /// </summary>
        public string ChildBirthday { get; set; }
        /// <summary>
        /// 子女头像
        /// </summary>
        public string ChildHeadImg { get; set; }
        /// <summary>
        ///宠物昵称
        /// </summary>
        public string PetName { get; set; }
        /// <summary>
        /// 宠物性别
        /// </summary>
        public string PetGender { get; set; }
        /// <summary>
        ///宠物头像
        /// </summary>
        public string PetHeadImg { get; set; }
        /// <summary>
        /// 宠物生日
        /// </summary>
        public string PetBirthday { get; set; }
        /// <summary>
        /// 宠物品种
        /// </summary>
        public string PetBreed { get; set; }
        /// <summary>
        /// 宠物体重
        /// </summary>
        public string PetWeight { get; set; }
        /// <summary>
        /// 宠物是否绝育
        /// </summary>
        public string PetIsSterilization { get; set; }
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
        /// 
        /// </summary>
        public string Remark5 { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID};id:{ID}";
        }
    }
    /// <summary>
    /// 删除
    /// </summary>
    public class DelAncillaryInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户iD
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; } = 0;
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID};id:{ID}";
        }
    }
    /// <summary>
    /// 获取收集信息配置
    /// </summary>
    public class AncillaryInfoSettingRequest : BaseMallIdRequest
    { 
        /// <summary>
        /// 配置ID
        /// </summary>
        public long SID { get; set; }
    }

}
