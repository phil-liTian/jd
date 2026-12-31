using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel.HX
{
    public class ModifyPayPwdRequest : RequestModel
    {
        public string OldPwd { get; set; }
        public string NewPwd { get; set; }
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public string VCode { get; set; }
    }

    public class VipUpgradeRequest : BaseRequestModel
    {
        public long MallID { get; set; }
        public string UserName { get; set; }
        public string IDNum { get; set; }
        public string Birthday { get; set; }
        public string Address { get; set; }
    }

    public class GetListRequest : BaseRequestModel
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public DateTime Date { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class GetContactRequest : BaseRequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
    }

    public class GetContactModel
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
    }

    public class GetContactResponse : ResponseModel<GetContactModel>
    {
    }

    public class QueryBonusRequest : BaseRequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }

        public int Type { get; set; }
    }

    public class ChildrenCardRequest : BaseRequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
    }

    public class ChildrenCardModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string VipName { get; set; }
        /// <summary>
        /// 卡面号
        /// </summary>
        public string CardFaceNo { get; set; }
        /// <summary>
        /// 过期日期
        /// </summary>
        public string EndDate { get; set; }
        /// <summary>
        /// 会员卡样
        /// </summary>
        public string Photo { get; set; }
    }

    public class SavingCardRequest : BaseRequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
    }
    public class SavingCardModel
    {
        public string CardTypeCode { get; set; }

        public string CardFaceNo { get; set; }

        public string CardStatus { get; set; }

        public string ParValue { get; set; }

        public string UseTotal { get; set; }

        public string VipCardNo { get; set; }

        public string EndDate { get; set; }
    }

    public class BindSavingsCardRequest : BaseRequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string ChargeCardNo { get; set; }
        public string BindingCode { get; set; }

    }

    public class SavingCardResponse : ResponseModel<List<SavingCardModel>>
    {

    }
    public class BaseRequestModel : BusinessSourceModel
    {
        public int _debug { get; set; } = 0;
    }

    public class VipUpgradeCheckRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
    }

    public class QueryEchelonRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
    }

    public class QueryEchelonModel
    {
        public string CardGrade { get; set; }
        public string Message { get; set; }
    }

    public class PlateNoRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string PlateNo { get; set; }
    }

    public class GetCardRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string Type { get; set; }
    }

    /// <summary>
    /// 清零积分列表
    /// </summary>
    //public class QueryResetResponse : ResponseModel<WeeklyReportList>
    public class QueryResetResponse : ResponseModel<List<QueryResetModel>>
    {
    }
    public class QueryResetModel
    {
        public long OrgCode { get; set; }

        public long PrjCode { get; set; }

        public double QlTotal { get; set; }

    }
    public class QueryResetList
    {
        public List<QueryResetModel> QueryResetArray { get; set; }

    }




}
