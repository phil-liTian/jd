using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class ParkingSpaceRequest : BaseRequest, ISearchKey, IUserinfoRequest, IMallIdRequest
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallID { get; set; }//
        public long Mallid { get => MallID; set => MallID=value; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        public override string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
        public override string verify()
        {
            if (MallID <= 0)
            {
                return "商场ID错误";
            }
            return base.verify();
        }

    }
    #region 小程序-呼叫下单 CallToOrderByGarageNo 
    public class CallToOrderByGarageNoRequest : ParkingSpaceRequest
    {
        /// <summary>
        /// 车库号
        /// </summary>
        public string GarageNo { get; set; }
        public override string verify()
        {
            if (string.IsNullOrEmpty(GarageNo))
            {
                return "车库号不能为空";
            }
            return base.verify();
        }
    }
    #endregion



    #region 小程序-车位工单状态  
    public class GetParkingSpaceOrderStatusRequest : ParkingSpaceRequest
    {

        /// <summary>
        /// 车库号
        /// </summary>
        public string GarageNo { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        public override string verify()
        {
            if (string.IsNullOrEmpty(OrderNo))
            {
                return "订单编号不能为空";
            }
            return base.verify();
        }
    }

    public class ParkingSpaceOrderStatus
    {
        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 车库号
        /// </summary>
        public string GarageNo { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单状态
        /// 0:未安排操作员
        /// 1:已安排操作员
        /// 2:操作员已接单
        /// 3:操作员已到场
        /// 4:操作员操作结单
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string txtOrderStatus
        {
            get
            {
                switch (OrderStatus)
                {
                    case 0: return "未安排操作员";
                    case 1: return "已安排操作员";
                    case 2: return "操作员已接单";
                    case 3: return "操作员已到场";
                    case 4: return "操作员操作结单";
                }
                return string.Empty;
            }
        }



    }
    #endregion

    #region 车位工单列表
    public class ParkingSpaceOrderModel
    {
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// 订单时间
        /// </summary>
        public string txtOrderTime
        {
            get
            {
                return OrderTime.ToString("yyyy年MM月dd日 HH:mm:ss");
            }
        }

        /// <summary>
        /// 订单状态
        /// 0:未安排操作员
        /// 1:已安排操作员
        /// 2:操作员已接单
        /// 3:操作员已到场
        /// 4:操作员操作结单
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string txtOrderStatus
        {
            get
            {
                switch (OrderStatus)
                {
                    case 0: return "未安排操作员";
                    case 1: return "已安排操作员";
                    case 2: return "操作员已接单";
                    case 3: return "操作员已到场";
                    case 4: return "操作员操作结单";
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 车库编号
        /// </summary>
        public string ParkingNo { get; set; }
        /// <summary>
        /// 会员姓名
        /// </summary>
        public string MenberName { get; set; }
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                string temp = string.Empty;
                for(var i=0;i<mobile.Length;i++)
                {
                    if (i > 2&&i<8)
                    {
                        temp += "*";
                    }
                    else
                    {
                        temp += mobile[i];
                    }
                }
                return temp;
            }
            set { mobile = value; }
        }
        private string mobile;
    }

    #endregion

    #region 分配工单
    public class OAAdminAssignOrderRequest : ParkingSpaceRequest
    {

        /// <summary>
        /// 车库号
        /// </summary>
        public string GarageNo { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 操作员ID
        /// </summary>
        public long OperatorID { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        public override string verify()
        {
            if (OrderIDs == null || OrderIDs.Count == 0)
            {
                return "订单ID集合不能为空";
            }
            if (OperatorID<=0)
            {
                return "操作员ID错误";
            }
            if (string.IsNullOrEmpty(UserName))
            {
                return "用户姓名不能为空";
            }
            return base.verify();
        }
    }
    #endregion

    #region 获取操作员列表
    public class ParkingSpaceOperatorModel
    {
        /// <summary>
        /// 操作员账号
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作员头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 操作员名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 操作员电话
        /// </summary>
        public string Tel { get; set; }
    }
    #endregion

    #region 猫管家-操作员 

    /// <summary>
    /// 工单列表
    /// </summary>
    public class GetOperatorOrderListRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 操作员账号
        /// </summary>
        public string EmployeeNo { get; set; }
        /// <summary>
        /// 分页信息
        /// </summary>
        public PageModel PageInfo { get
            {
                if (pageInfo == null)
                {
                    return new PageModel() { PageIndex = 1, PageSize = 10 };
                }
                return pageInfo;
            }
            set
            {
                pageInfo = value;
            }
        }

        private PageModel pageInfo= new PageModel() { PageIndex = 1, PageSize = 10 };
    }

    /// <summary>
    /// 操作员修改工单状态
    /// </summary>
    public class OperatorChangeOrderStatusRequest : ParkingSpaceRequest
    {

        /// <summary>
        /// 操作员账号
        /// </summary>
        public string EmployeeNo { get; set; }

        /// <summary>
        /// 操作员姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderID { get; set; }


        /// <summary>
        /// 订单状态
        /// 0:未安排操作员
        /// 1:已安排操作员
        /// 2:操作员已接单
        /// 3:操作员已到场
        /// 4:操作员操作结单
        /// </summary>
        public int OrderStatus { get; set; }

        public override string verify()
        {
            if (string.IsNullOrEmpty(EmployeeNo))
            {
                return "操作人不能为空";
            }
            if (string.IsNullOrEmpty(OperatorName))
            {
                return "操作人姓名不能为空";
            }

            if (string.IsNullOrEmpty(OrderID))
            {
                return "订单编号不能为空";
            }

            return base.verify();
        }
    }
    #endregion

    #region 工单评价
    /// <summary>
    /// 
    /// </summary>
    public class ParkingSpaceAppraiseRequest : BaseRequest, ISearchKey, IUserinfoRequest
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallID { get; set; }//

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 评价内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class ParkingSpaceAppraiseModel
    {
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// 订单时间
        /// </summary>
        public string txtOrderTime
        {
            get
            {
                return OrderTime.ToString("yyyy-MM-dd HH:mm");
            }
        }
        /// <summary>
        /// 结单时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string txtEndTime
        {
            get
            {
                if (EndTime.HasValue)
                {
                    return EndTime.Value.ToString("yyyy-MM-dd HH:mm");
                }
                return null;
            }
        }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 车库编号
        /// </summary>
        public string ParkingNo { get; set; }

        /// <summary>
        /// 会员姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 评价内容
        /// </summary>
        public string AppraiseContent { get; set; }

    }

    #endregion 


}
