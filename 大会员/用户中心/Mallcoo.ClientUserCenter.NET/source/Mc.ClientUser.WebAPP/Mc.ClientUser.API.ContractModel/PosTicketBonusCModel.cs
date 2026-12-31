using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.API.ContractModel
{
    public class PosTicketBonusCModel
    {
        public long ID { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 积分结果
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 回复客户
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态，0：待审核，1：已审核，-1：驳回
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? ApprovedTime { get; set; }

        /// <summary>
        /// 第三个CRM系统，是否拍照积分只使用审批功能
        /// </summary>
        public bool IsOnlyMark { get; set; }
    }

    public class PosTicketBonusListCModel
    {
        public List<PosTicketBonusCModel> GetPosTicketBonusList { get; set; }
    }
    /// <summary>
    /// 拍照积分Request
    /// </summary>
    public class PosTicketBonusRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    /// <summary>
    /// 拍照积分Response
    /// </summary>
    public class PosTicketBonusResponse : ResponseModel<PosTicketBonusListCModel>
    {

    }

    public class GetPosTicketBonusByIDRequest : RequestModel
    {
        /// <summary>
        /// 拍照积分单ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetPosTicketBonusByIDResponse : ResponseModel<PosTicketBonusCModel>
    {

    }

    public class GetPosTicketImageRequest : RequestModel
    {
        /// <summary>
        /// 拍照积分单ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 图片宽
        /// </summary>
        public double PhotoWidth { get; set; }
        /// <summary>
        /// 图片高
        /// </summary>
        public double PhotoHeight { get; set; }
    }
}
