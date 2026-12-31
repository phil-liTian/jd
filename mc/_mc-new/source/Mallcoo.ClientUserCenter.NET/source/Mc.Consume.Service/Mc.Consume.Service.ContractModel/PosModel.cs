using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.Consume.Service.ContractModel
{
    public class PosModel
    { }

    #region 获取拍照积分信息
    public class GetPosTicketListRequestForOpen : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 创建开始时间
        /// </summary>
        public DateTime? CreateStartTime { get; set; }
        /// <summary>
        /// 创建结束时间
        /// </summary>
        public DateTime? CreateEndTime { get; set; }

        /// <summary>
        /// 积分审核状态
        /// </summary>
        public List<int> StatusList { get; set; }
     
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class GetPosTicketListResponseForOpen : ResponseModel<PosTicketCModelForOpen>
    {

    }

    public class PosTicketCModelForOpen
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 分页标识ID
        /// </summary>
        public long PagingID { get; set; }

        public List<PosTicketModelForOpen> List { get; set; }
    }

    public class PosTicketModelForOpen
    {
        /// <summary>
        /// 消费ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }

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
        /// 服务端处理时间
        /// </summary>
        public DateTime? VerifyTime { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }


    }
    #endregion

}
