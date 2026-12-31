using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class PromotionSignInfoModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 默认选项值
        /// </summary>
        public List<OptionsRelationsCModel> OptionsRelationsCModel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Enum.PromotionSignFieldType PromotionSignFieldType { get; set; }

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
        /// 是否必选字段
        /// </summary>
        public bool IsMust { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 是否单选
        /// </summary>
        public bool IsSingleSelected { get; set; }

        /// <summary>
        /// 关联BasicData->ID
        /// </summary>
        public long RefID { get; set; }
    }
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

    public class PromotionSignInfoRequest : Raven.Rpc.IContractModel.RequestModel
    {
        public long MallID { get; set; }

        public long PromotionID { get; set; }
    }

    public class PromotionConfigRequest : Raven.Rpc.IContractModel.RequestModel
    {
        public long MallID { get; set; }
    }



    public class PromotionSignInfoResponse : ResponseModel<List<PromotionSignInfoModel>>
    {

    }

    public class SubmitSignInfoModel
    {
        public bool SignResult { get; set; }

        public bool IsNeedAudit { get; set; }

        public bool IsNeedDeduBonus { get; set; }
    }

    public class SubmitSignInfoRequest : Raven.Rpc.IContractModel.RequestModel
    {
        public long MallID { get; set; }

        public long PromotionID { get; set; }

        /// <summary>
        /// 报名信息
        /// </summary>
        public string SignUpInfo { get; set; }
    }

    public class SubmitSignInfoResponse : ResponseModel<SubmitSignInfoModel>
    {

    }
}
