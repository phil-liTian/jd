using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    #region 菜系列表
    public class CuisineModel : RequestModel
    {
        /// <summary>
        /// 菜系名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }
        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int SubCommercialTypeID { get; set; }

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        public int Rank { get; set; }
    }

    public class GetCuisineListRequest : RequestModel
    {
        public long MallID { get; set; }

    }

    public class CuisineListResponse : ResponseModel<List<CuisineModel>>
    {

    }

    #endregion

    #region 领号

    public class GetTicketRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }

        public long ShopID { get; set; }

        public int PeopleNum { get; set; }

        public string UserName { get; set; }

        public string Mobile { get; set; }

        public Enum.GenderType GenderType { get; set; }

        /// <summary>
        ///经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        ///纬度
        /// </summary>
        public double Latitude { get; set; }
    }

    public class GetTicketResponse
    {
        public bool IsSuccess { get; set; }

        public string ShopTicketID { get; set; }
    }

    public class TicketResponse : ResponseModel<GetTicketResponse>
    {

    }
    #endregion

    #region 取消排号
    public class CancelTicketRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }

        public long ShopID { get; set; }

        public long ShopTicketID { get; set; }
    }
    #endregion

    #region 排号列表
    public class TicketModel
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public string ShopName { get; set; }
        /// <summary>
        /// 票号
        /// </summary>
        public string TicketDisplay { get; set; }
        /// <summary>
        /// 票据状态
        /// </summary>
        public TicketStatus TicketStatus { get; set; }
        /// <summary>
        /// 商户端票据id
        /// </summary>
        public string ShopTicketID { get; set; }
        /// <summary>
        /// 座位类型名称
        /// </summary>
        public string SitType { get; set; }
        /// <summary>
        /// 排号人姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 当前叫号
        /// </summary>
        public string CurrentTicketDisplayNum { get; set; }
        /// <summary>
        /// 总排号人数
        /// </summary>
        public int AllWaitCount { get; set; }
        /// <summary>
        /// 还需排号人数
        /// </summary>
        public int WaitCount { get; set; }
        /// <summary>
        /// 已等待时间(分钟)
        /// </summary>
        public int YesTicketMinute { get; set; }
        /// <summary>
        /// 领号时间
        /// </summary>
        public string TicketDate { get; set; }
        /// <summary>
        /// 还需等待（分钟）
        /// </summary>
        public int NoTicketMinute { get; set; }
        /// <summary>
        /// 人数
        /// </summary>
        public int PeopleNum { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }

    public class GetTicketListRequest : RequestModel
    {
        public long UserID { get; set; }

        public long MallID { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }

    public class TicketListResponse : ResponseModel<List<TicketModel>>
    {

    }
    #endregion

    #region 排号详情
    public class GetTicketDetailRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 票据id
        /// </summary>
        public string ShopTicketID { get; set; }

        public long ShopID { get; set; }
    }

    public class TicketDetailResponse : ResponseModel<TicketModel>
    {

    }
    #endregion

    #region 商户排号情况
    public class GetLineStatusRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID列表，以逗号隔开
        /// </summary>
        public List<long> ShopIDList { get; set; }
    }

    public class MallQueueStatusModel
    {
        public long MallID { get; set; }

        public bool IsQueue { get; set; }

        public List<ShopQueueStatusModel> ShopQueueStatusList { get; set; }

    }

    public class ShopQueueStatusModel
    {
        public long ShopID { get; set; }

        /// <summary>
        /// 排号状态
        /// </summary>
        public ShopQueueStatus ShopQueueStatus { get; set; }

        /// <summary>
        /// 座位信息
        /// </summary>
        public List<SeatModel> SeatModelList { get; set; }


    }

    public class SeatModel
    {
        /// <summary>
        /// 座位类型名称
        /// </summary>
        public string SeatName { get; set; }
        /// <summary>
        /// 每座几人
        /// </summary>
        public string PersonNum { get; set; }
        /// <summary>
        /// 等待数
        /// </summary>
        public int WaitNum { get; set; }
        /// <summary>
        /// 当前叫号
        /// </summary>
        public string CurrentNum { get; set; }
    }

    public class MallQueueStatusModelResponse : ResponseModel<MallQueueStatusModel>
    {

    }

    public class ShopQueueStatusModelResponse : ResponseModel<ShopQueueStatusModel>
    {

    }
    #endregion

}
