using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel.YDYun
{
    public class UserInfoRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        ///// <summary>
        ///// 手机号
        ///// </summary>
        //public string Mobile { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

    }


    public class UserInfoResponse : ResponseModel<UserInfoModel>
    {

    }

    public class UserInfoModel
    {
        //
        // 摘要:
        //     头像
        public string Avatar { get; set; }
        
        //
        // 摘要:
        //     积分(当前拥有的)
        public double Bonus { get; set; }
        //
        // 摘要:
        //     卡号 （会员卡卡号）
        public string CardNo { get; set; }
        //
        // 摘要:
        //     用户ID
        public long ID { get; set; }
        //
        // 摘要:
        //     身份证件号码
        public string IDNum { get; set; }

        public string Mobile { get; set; }

        public string UserName { get; set; }

        public string NickName { get; set; }

        public string CardTitle { get; set; }
        public long? CardTypeID { get; set; }

        public List<WeeklyReportModel> ReportList { get; set; }
    }



    public class WeeklyReportResponse : ResponseModel<List<WeeklyReportModel>>
    {

    }

    [XmlRoot(ElementName = "SalesRecord")]
    public class WeeklyReportModel
    {
        [XmlElement(ElementName = "ROWNUM")]
        public int RowNum { get; set; }

        [XmlElement(ElementName = "BONUS")]
        public string Bouns { get; set; }

        [XmlElement(ElementName = "SURNAME")]
        public string SurName { get; set; }

        [XmlElement(ElementName = "VIPACCOUNTNO")]
        public string VipCode { get; set; }

        [XmlElement(ElementName = "SOURCE")]
        public string Source { get; set; }

        [XmlElement(ElementName = "LASTMODTIME")]
        public string LastTime { get; set; }

        //GetMemberBonusLedgerCFResult
        [XmlElement(ElementName = "TXDATE")]
        public string TxDate { get; set; }

        [XmlElement(ElementName = "TXTIME")]
        public string TxTime { get; set; }

        [XmlElement(ElementName = "MALLID")]
        public string MallID { get; set; }

        [XmlElement(ElementName = "STORENAME")]
        public string StoreName { get; set; }

        [XmlElement(ElementName = "TILLID")]
        public string TillID { get; set; }

        [XmlElement(ElementName = "DOCNO")]
        public string DocNO { get; set; }

        [XmlElement(ElementName = "AMOUNT")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "REMARK")]
        public string Remark { get; set; }

        [XmlElement(ElementName = "ACTION")]
        public string Action { get; set; }

    }
    [XmlRoot(ElementName = "MemberSalesList")]
    public class WeeklyReportList
    {
        [XmlElement("SalesRecord")]
        public List<WeeklyReportModel> WeeklyReportArray { get; set; }

    }



    /// <summary>
    /// 查询用户积分列表
    /// </summary>
    public class BonusLedgerRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        //
        // 摘要:
        //     卡号 （会员卡卡号）
        public string CardNo { get; set; }

        /// <summary>
        /// 0  
        /// </summary>
        public int index { get; set; } = 0;

        public int pageSize { get; set; } = 10;
    }

    //运动云 积分列表
    public class BonusLedgerResponse : ResponseModel<BonusLedgerModel>
    {

    }

    public class BonusLedgerModel
    {

        public List<WeeklyReportModel> ReportList { get; set; }
    }

    
}
