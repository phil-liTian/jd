using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.MemberPro.Business;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.MP.Order;
using Mc.MemberPro.ContractModel.MP.OrderRefund;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Entity.Orders;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Repository.Orders;
using Mc.MemberPro.MP.Repository.OtherSys;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 退单service
    /// </summary>
    public class OrderRefundService
    {

        #region Init
        /// <summary>
        /// 订单仓储
        /// </summary>
        private readonly OrderRepo orderRep;

        /// <summary>
        /// 退单表仓储
        /// </summary>
        private readonly OrderRefundRepository orderRefundRep;

        /// <summary>
        /// 卡级仓储
        /// </summary>
        private readonly CardLevelRepo cardLevelRep;

        /// <summary>
        /// 会员发放权益表仓储
        /// </summary>
        private readonly MemberSendPrivilegeRepository memberSendPrivilegeRep;

        /// <summary>
        /// 会员发放权益作废任务表 仓储
        /// </summary>
        private readonly InvalidPrivilegeTaskRepository invalidPrivilegeTaskRep;

        /// <summary>
        /// 付费会员配置表仓储
        /// </summary>
        private readonly MemberPlusConfigRepo memberConfigRep;

        /// <summary>
        /// 付费会员表仓储
        /// </summary>
        private readonly MemberPlusRepo memberPlusRep;

        /// <summary>
        /// 下载中心 导出任务表
        /// </summary>
        private readonly ExportExcelRepositoryAsync exportExcelRep;

        /// <summary>
        /// 订单流水日志仓储
        /// </summary>
        private readonly OrderFlowLogRepo orderLogRep;

        /// <summary>
        /// 价格规格仓储
        /// </summary>
        private readonly PriceSpecRepo priceSpecRep;

        /// <summary>
        /// 退款任务表 仓储
        /// </summary>
        private readonly RefundTaskRepository refundTaskRep;

        private readonly LogService logService;

        private readonly ConfigService configService;

        private readonly ExportService exportService;

        private readonly UserService userService;

        public OrderRefundService(OrderRepo orderRepo, OrderRefundRepository orderRefundRepository, CardLevelRepo cardLevelRepo
            , MemberSendPrivilegeRepository memberSendPrivilegeRepository, InvalidPrivilegeTaskRepository invalidPrivilegeTaskRepository
            , MemberPlusConfigRepo memberPlusConfigRepo, MemberPlusRepo memberPlusRepo, ExportExcelRepositoryAsync exportExcelRepositoryAsync
            , OrderFlowLogRepo orderFlowLogRepo, PriceSpecRepo priceSpecRepo, RefundTaskRepository refundTaskRepository, LogService logService, ConfigService configService, ExportService exportService
            , UserService userService)
        {
            this.orderRep = orderRepo;
            this.orderRefundRep = orderRefundRepository;
            this.cardLevelRep = cardLevelRepo;
            this.memberSendPrivilegeRep = memberSendPrivilegeRepository;
            this.invalidPrivilegeTaskRep = invalidPrivilegeTaskRepository;
            this.memberConfigRep = memberPlusConfigRepo;
            this.memberPlusRep = memberPlusRepo;
            this.exportExcelRep = exportExcelRepositoryAsync;
            this.orderLogRep = orderFlowLogRepo;
            this.priceSpecRep = priceSpecRepo;
            this.refundTaskRep = refundTaskRepository;
            this.logService = logService;
            this.configService = configService;
            this.exportService = exportService;
            this.userService = userService;
        }
        #endregion

        #region 获取订单退款信息弹窗展示
        /// <summary>
        /// 获取订单退款信息弹窗展示
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<ResponseModel<RefundShowModel>> RefundShow(RefundShowRequest request)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || request.OrderID <= 0)
            {
                return new ResponseModel<RefundShowModel>() { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }
            //获取对应的订单，以及做相关校验
            Order order = await orderRep.GetByID(request.OrderID, request.MallID);
            if (order == null)
            {
                return new ResponseModel<RefundShowModel>() { Code = (int)CodeEnum.DataIsError, Message = "未找到对应订单信息" };
            }
            if (!CanRefund(order))
            {
                return new ResponseModel<RefundShowModel>() { Code = (int)CodeEnum.OrderCanNotRefund, Message = CodeEnum.OrderCanNotRefund.GetDesc() };
            }

            MemberPlus member = await memberPlusRep.GetByUser(request.MallID, order.UserID);
            if (member == null)
            {
                return new ResponseModel<RefundShowModel>() { Code = (int)CodeEnum.DataIsError, Message = "未找到对应付费会员信息" };
            }

            //获取其对应的权益
            List<MemberSendPrivilege> sendPrivilegeList = await memberSendPrivilegeRep.GetAllCanInvalidByOrder(order.MallID, order.UserID, member.EnableTime, member.ExpireTime);


            //返回值处理
            ResponseModel<RefundShowModel> response = new ResponseModel<RefundShowModel>();
            response.Data = await HandleRefundShowModel(order, sendPrivilegeList);
            return response;
        }

        /// <summary>
        /// 处理返回值
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="sendPrivilegeList">会员发放权益实体</param>
        /// <returns></returns>
        private async Task<RefundShowModel> HandleRefundShowModel(Order order, List<MemberSendPrivilege> sendPrivilegeList)
        {
            #region 订单数据拼接
            RefundShowModel model = ModelConverter.ConvertObject<Order, RefundShowModel>(order);
            model.OrderID = order.ID;
            model.BuyTheWayTypeDesc = order.BuyTheWayType.GetDesc();
            model.CardLevelName = await cardLevelRep.GetNameByID(order.CardLevelID);
            #endregion

            #region 权益发放数据拼接
            model.SendPrivilegeList = new List<SendPrivilegeModel>(sendPrivilegeList.Count);
            if (sendPrivilegeList.Count > 0)
            {
                #region 券权益拼接
                List<MemberSendPrivilege> couponPrivilegeList = sendPrivilegeList.Where(x => x.ResourceType == PrivilegeResourceType.Coupon).ToList();
                await HandleCouponPrivilegeData(order, couponPrivilegeList, model.SendPrivilegeList);
                #endregion

                #region 积分权益拼接
                List<MemberSendPrivilege> pointPrivilegeList = sendPrivilegeList.Where(x => x.ResourceType == PrivilegeResourceType.integral).ToList();
                HandlePointPrivilegeData(model, pointPrivilegeList);
                #endregion
            }
            #endregion

            return model;
        }

        /// <summary>
        /// 处理积分类型权益数据
        /// </summary>
        /// <param name="model">接口返回Model</param>
        /// <param name="pointPrivilegeList">恢复原发放权益实体</param>
        private static void HandlePointPrivilegeData(RefundShowModel model, List<MemberSendPrivilege> pointPrivilegeList)
        {
            if (pointPrivilegeList.Count == 0) { return; }

            foreach (var pointPrivilege in pointPrivilegeList)
            {
                SendPrivilegeModel sendModel = GetSendPrivilegeModel(pointPrivilege);
                sendModel.CanInvalid = true;
                model.SendPrivilegeList.Add(sendModel);
            }
        }

        /// <summary>
        /// 处理券类型权益数据
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="couponPrivilegeList">恢复原发放权益实体</param>
        /// <param name="sendPrivilegeList">发放权益Model</param>
        /// <returns></returns>
        private async Task HandleCouponPrivilegeData(Order order, List<MemberSendPrivilege> couponPrivilegeList, List<SendPrivilegeModel> sendPrivilegeList)
        {
            if (couponPrivilegeList.Count == 0) { return; }

            //获取对应的所有券信息
            List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out> allCouponList = await GetAllCoupon(order.MallID, order.UserID, couponPrivilegeList);

            ////拼接券的权益Model
            //foreach (var coupon in allCouponList)
            //{
            //    var couponPrivilege = couponPrivilegeList.FirstOrDefault(x => x.ThirdPartyID3 == coupon.BusinessID && x.ThirdPartyID2 == coupon.CouponRuleID.ToString());
            //    if (couponPrivilege == null) { continue; }

            //    SendPrivilegeModel sendModel = GetSendPrivilegeModel(couponPrivilege);
            //    sendPrivilegeList.Add(sendModel);

            //    sendModel.CouponVCode = MemberPlusBusiness.VCodeToAsterisk(coupon.VCode);
            //    sendModel.CouponUseState = coupon.UseState;
            //    sendModel.CouponUseStateDesc = ((Mc.CouponCenter.Enum.UseCouponState)coupon.UseState).GetDesc();
            //    sendModel.CouponState = coupon.State;
            //    sendModel.CouponStateDesc = ((Mc.CouponCenter.Enum.State)coupon.State).GetDesc();

            //    if ((coupon.UseState == Mc.CouponCenter.Enum.UseCouponState.Normal.GetValue() || coupon.UseState == CouponCenter.Enum.UseCouponState.Expire.GetValue())
            //        && coupon.State != CouponCenter.Enum.State.Deleted.GetValue())
            //    {
            //        sendModel.CanInvalid = true;
            //    }
            //}


            foreach (var couponPrivilege in couponPrivilegeList)
            {
                ////处理券信息
                //List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out> couponList = allCouponList.Where(x => x.BusinessID == couponPrivilege.ThirdPartyID3 && x.CouponRuleID == Convert.ToInt32(couponPrivilege.ThirdPartyID2)).ToList();
                //if (couponList.Count == 0)
                //{
                //    sendPrivilegeList.Add(GetSendPrivilegeModel(couponPrivilege));
                //    continue;
                //}

                //foreach (var coupon in couponList)
                //{
                //    SendPrivilegeModel sendModel = GetSendPrivilegeModel(couponPrivilege);
                //    sendPrivilegeList.Add(sendModel);

                //    sendModel.CouponVCode = MemberPlusBusiness.VCodeToAsterisk(coupon.VCode);
                //    sendModel.CouponUseState = coupon.UseState;
                //    sendModel.CouponUseStateDesc = ((Mc.CouponCenter.Enum.UseCouponState)coupon.UseState).GetDesc();
                //    sendModel.CouponState = coupon.State;
                //    sendModel.CouponStateDesc = ((Mc.CouponCenter.Enum.State)coupon.State).GetDesc();

                //    if ((coupon.UseState == Mc.CouponCenter.Enum.UseCouponState.Normal.GetValue() || coupon.UseState == CouponCenter.Enum.UseCouponState.Expire.GetValue())
                //        && coupon.State != CouponCenter.Enum.State.Deleted.GetValue())
                //    {
                //        sendModel.CanInvalid = true;
                //    }
                //}


                SendPrivilegeModel sendModel = GetSendPrivilegeModel(couponPrivilege);
                sendPrivilegeList.Add(sendModel);

                ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out coupon = null;
                //已经被权益占用的券码则不能再放到兄弟权益中
                if (!string.IsNullOrWhiteSpace(couponPrivilege.CouponVCode))
                {
                    coupon = allCouponList.FirstOrDefault(x => x.BusinessID == couponPrivilege.ThirdPartyID3 && x.CouponRuleID == Convert.ToInt32(couponPrivilege.ThirdPartyID2) && x.VCode == couponPrivilege.CouponVCode);
                }
                else
                {
                    List<string> couponVCodeList = couponPrivilegeList.Select(x => x.CouponVCode).ToList();
                    coupon = allCouponList.FirstOrDefault(x => x.BusinessID == couponPrivilege.ThirdPartyID3 && x.CouponRuleID == Convert.ToInt32(couponPrivilege.ThirdPartyID2) && !couponVCodeList.Contains(x.VCode));
                }
                if (coupon != null)
                {
                    //赋值券码，方便任意选中券码进行退款
                    if (string.IsNullOrWhiteSpace(couponPrivilege.CouponVCode))
                    {
                        couponPrivilege.CouponVCode = coupon.VCode;
                        memberSendPrivilegeRep.UpdateVCode(couponPrivilege.ID, couponPrivilege.CouponVCode);
                    }

                    sendModel.CouponVCode = MemberPlusBusiness.VCodeToAsterisk(coupon.VCode);
                    sendModel.CouponUseState = coupon.UseState;
                    sendModel.CouponUseStateDesc = ((Mc.CouponCenter.Enum.UseCouponState)coupon.UseState).GetDesc();
                    sendModel.CouponState = coupon.State;
                    sendModel.CouponStateDesc = ((Mc.CouponCenter.Enum.State)coupon.State).GetDesc();

                    if ((coupon.UseState == Mc.CouponCenter.Enum.UseCouponState.Normal.GetValue() || coupon.UseState == CouponCenter.Enum.UseCouponState.Expire.GetValue())
                        && coupon.State != CouponCenter.Enum.State.Deleted.GetValue())
                    {
                        sendModel.CanInvalid = true;
                    }
                }
            }
        }

        /// <summary>
        /// 获取对应的所有券信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="couponPrivilegeList">券类型权益集合</param>
        /// <returns></returns>
        private async Task<List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out>> GetAllCoupon(long mallID, long userID, List<MemberSendPrivilege> couponPrivilegeList)
        {
            List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out> allCouponList = new List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out>();
            List<string> businessIDList = new List<string>(5);
            List<string> allBusinessIDList = couponPrivilegeList.Select(x => x.ThirdPartyID3).Distinct().ToList();
            for (int i = 0; i < allBusinessIDList.Count; i++)
            {
                businessIDList.Add(allBusinessIDList[i]);
                if (businessIDList.Count >= 5 || i == allBusinessIDList.Count - 1)
                {
                    //获取对应的一批券信息
                    allCouponList.AddRange(await GetCouponListByBusinessIDs(mallID, userID, businessIDList));
                    businessIDList.Clear();
                }
            }

            return allCouponList;
        }

        /// <summary>
        /// 获取发放权益Model
        /// </summary>
        /// <param name="privilege">恢复原发放权益实体</param>
        /// <returns></returns>
        private static SendPrivilegeModel GetSendPrivilegeModel(MemberSendPrivilege privilege)
        {
            SendPrivilegeModel sendModel = ModelConverter.ConvertObject<MemberSendPrivilege, SendPrivilegeModel>(privilege);
            sendModel.BusinessTypeDesc = privilege.BusinessType.GetDesc();
            sendModel.ResourceTypeDesc = privilege.ResourceType.GetDesc();

            //默认值
            sendModel.CouponVCode = "--";
            sendModel.CouponUseStateDesc = "--";
            sendModel.CouponStateDesc = "--";

            return sendModel;
        }

        /// <summary>
        /// 获取对应券集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="businessIDList">三级渠道ID</param>
        /// <returns></returns>
        private async Task<List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out>> GetCouponListByBusinessIDs(long mallID, long userID, List<string> businessIDList)
        {
            var request = new GetCouponListByBusinessIDsParam()
            {
                MallID = mallID,
                UID = userID,
                BusinessIDList = businessIDList
            };
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(request);
            if (response == null || response.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out>();
            }
            if (response.Data == null || response.Data.GetCouponListByBusinessIDsDic == null)
            {
                return new List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out>();
            }

            //结果聚合成集合
            List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out> couponList = new List<ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out>();
            foreach (var item in response.Data.GetCouponListByBusinessIDsDic)
            {
                if (item.Value == null || item.Value.Count == 0) { continue; }

                foreach (var rawCouponModel in item.Value)
                {
                    ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out newCouponModel = ModelConverter.ConvertObject<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDs_Out, ContractModel.MP.OrderRefund.GetCouponListByBusinessIDs_Out>(rawCouponModel);
                    couponList.Add(newCouponModel);
                    newCouponModel.BusinessID = item.Key;
                }
            }
            return couponList;
        }
        #endregion

        #region 是否能退款
        /// <summary>
        /// 是否能退款
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns>true：可以退款，false：不能退款</returns>
        internal bool CanRefund(Order order)
        {
            if (order.Status != 1)
            {
                return false;
            }
            if (order.OrderStatus != OrderStatus.Payed)
            {
                return false;
            }
            if (order.ExpireTime <= DateTime.Now)
            {
                return false;
            }

            if (order.RefundState == RefundState.NeverRefund)
            {
                return true;
            }

            if (order.RefundState != RefundState.Success && order.AuditState == AuditState.Reject)
            {
                return true;
            }

            return false;
        }
        #endregion

        #region 是否能重新退款
        /// <summary>
        /// 是否能重新退款
        /// </summary>
        /// <param name="refund">退单实体</param>
        /// <returns>true：可以，false：不行</returns>
        internal bool CanReRefund(OrderRefund refund)
        {
            if (refund == null || refund.Status != 1)
            {
                return false;
            }

            if (refund.RefundState != RefundState.Fail)
            {
                return false;
            }

            if (refund.AuditState != AuditState.Pass)
            {
                return false;
            }

            return true;
        }
        #endregion

        #region 申请退款
        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        /// <returns></returns>
        public async Task<ResponseModel> ApplyRefund(ApplyRefundRequest request, long updateID, string updateName)
        {
            #region 基础数据校验
            ResponseModel checkResponse = await ApplyRefundRequestCheck(request);
            if (checkResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel() { Code = checkResponse.Code, Message = checkResponse.Message };
            }
            #endregion
            //商场配置
            MemberPlusConfig config = await memberConfigRep.GetByMall(request.MallID);
            if (config == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "未获取到对应商场配置" };
            }

            Order order = await orderRep.GetByID(request.OrderID, request.MallID);
            if (order == null || order.Del)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "未获取到对应订单信息" };
            }

            //对应付费会员状态校验
            MemberPlus member = await memberPlusRep.GetByUser(request.MallID, order.UserID);
            if (member == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "未获取到对应付费会员信息" };
            }
            if (member.MemberPlusStatus != MemberPlusStatus.Take_Effect && member.MemberPlusStatus != MemberPlusStatus.Un_Effect)
            {
                return new ResponseModel() { Code = (int)CodeEnum.MemberCanNotRefund, Message = $"当前付费会员处于 {member.MemberPlusStatus.GetDesc()} 状态，无法进行退款" };
            }

            //更新订单退款状态
            order = await orderRep.ApplyRefund(request.OrderID, GetAuditState(config), updateID, updateName);
            if (order == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.OrderCanNotRefund, Message = CodeEnum.OrderCanNotRefund.GetDesc() };
            }

            //添加退款单
            OrderRefund orderRefund = await AddOrderRefund(request, order, updateID, updateName);
            //如果无需审核，则直接去走自动退款逻辑
            if (!config.IsRefundAudit)
            {
                //添加退单相关任务
                await AddOrderRefundTask(orderRefund);
            }

            //添加对应日志
            await AddApplyRefundLog(config, order, orderRefund, updateID, updateName);

            //TODO 审核 冻结券（好像不冻结也问题不大）



            return new ResponseModel();
        }

        /// <summary>
        /// 添加退款申请操作日志
        /// </summary>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <param name="orderRefund"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        private async Task AddApplyRefundLog(MemberPlusConfig config, Order order, OrderRefund orderRefund, long updateID, string updateName)
        {
            await logService.AddRefund(order.MallID, order.ID, orderRefund.ID, OrderOperateType.Refund, null, "后台申请退款", updateID, updateName);
            if (!config.IsRefundAudit)
            {
                await logService.AddRefund(order.MallID, order.ID, orderRefund.ID, OrderOperateType.Refund, null, "无需审核，直接退款", updateID, updateName);
            }
        }

        /// <summary>
        /// 添加退单相关任务
        /// </summary>
        /// <param name="orderRefund"></param>
        /// <returns></returns>
        private async Task AddOrderRefundTask(OrderRefund orderRefund)
        {
            //添加到权益作废任务
            await AddInvalidPrivilegeTask(orderRefund);

            //添加自动退款任务
            await AddRefundTask(orderRefund);
        }

        /// <summary>
        /// 添加到权益作废任务表
        /// </summary>
        /// <param name="orderRefund">退单实体</param>
        private async Task AddInvalidPrivilegeTask(OrderRefund orderRefund)
        {
            //只有不审核的才会直接加任务，否则要等到审核通过再加
            if (orderRefund.AuditState != AuditState.Pass)
            {
                return;
            }
            if (orderRefund.PrivilegeIDList == null || orderRefund.PrivilegeIDList.Count == 0)
            {
                return;
            }

            InvalidPrivilegeTask task = new InvalidPrivilegeTask()
            {
                MallID = orderRefund.MallID,
                UserID = orderRefund.UserID,
                OrderID = orderRefund.OrderID,
                RefundNo = orderRefund.ID,
                ExecuteStatus = TaskExecuteStatus.Waiting,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            await invalidPrivilegeTaskRep.Add(task);
        }

        /// <summary>
        /// 添加自动退款任务
        /// </summary>
        /// <param name="refund"></param>
        /// <returns></returns>
        private async Task AddRefundTask(OrderRefund refund)
        {
            RefundTask task = new RefundTask()
            {
                MallID = refund.MallID,
                UserID = refund.UserID,
                OrderID = refund.OrderID,
                RefundNo = refund.ID,
                ExecuteStatus = TaskExecuteStatus.Waiting,
                Desc = "创建任务",
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
            };

            await refundTaskRep.Add(task);
        }

        /// <summary>
        /// 新增订单退单数据
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <param name="order">订单实体</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        /// <returns></returns>
        private async Task<OrderRefund> AddOrderRefund(ApplyRefundRequest request, Order order, long updateID, string updateName)
        {
            OrderRefund refund = new OrderRefund()
            {
                ID = MemberPlusBusiness.GetRefundNo(order.UserID),
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                UserID = order.UserID,
                RefundPrice = request.RefundPrice,
                RefundReason = request.RefundReason,
                PrivilegeIDList = request.PrivilegeIDList,
                RefundState = RefundState.Refunding,
                AuditState = order.AuditState,
                Status = 1,
                Del = false
            };

            if (refund.AuditState == AuditState.Pass)
            {
                refund.AuditTime = DateTime.Now;
            }

            refund.CreatorID = refund.UpdatorID = updateID;
            refund.Creator = refund.Updator = updateName;
            refund.CreateTime = refund.UpdateTime = DateTime.Now;

            await orderRefundRep.Add(refund);

            return refund;
        }

        /// <summary>
        /// 获取退单审核状态
        /// </summary>
        /// <param name="config">付费会员商场配置实体</param>
        /// <returns></returns>
        private AuditState GetAuditState(MemberPlusConfig config)
        {
            return config.IsRefundAudit ? AuditState.Waiting : AuditState.Pass;
        }

        /// <summary>
        /// 基础数据校验
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <returns></returns>
        private async Task<ResponseModel> ApplyRefundRequestCheck(ApplyRefundRequest request)
        {
            #region 基础入参校验
            if (request == null || request.MallID <= 0 || request.OrderID <= 0 || request.RefundPrice < 0)
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }
            if (request.RefundPrice > 0)
            {
                //小数控制
                string refundPriceStr = request.RefundPrice.ToString();
                if (refundPriceStr.Contains("."))
                {
                    string point = refundPriceStr.Split('.')[1];
                    if (point.Length > 2)
                    {
                        return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "退款金额最多只支持两位小数" };
                    }
                }
            }
            if (request.PrivilegeIDList != null && request.PrivilegeIDList.Count > 0)
            {
                if (request.PrivilegeIDList.Exists(x => x <= 0))
                {
                    return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "选中权益异常，有部分权益ID为0" };
                }
            }
            #endregion

            //获取对应的订单，以及做相关校验
            Order order = await orderRep.GetByID(request.OrderID, request.MallID);
            if (order == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "未找到对应订单信息" };
            }
            if (request.RefundPrice > order.TotalPrice)
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "退款金额不能大于实际支付金额" };
            }
            if (!CanRefund(order))
            {
                return new ResponseModel() { Code = (int)CodeEnum.OrderCanNotRefund, Message = CodeEnum.OrderCanNotRefund.GetDesc() };
            }

            //兑换码不支持输入退款金额
            if (order.BuyTheWayType == BuyTheWayType.CDKey)
            {
                request.RefundPrice = 0;
                request.RefundReason = string.Empty;
            }

            #region 只能从最后一笔订单往前退
            ResponseModel lastOrderCheckResponse = await LastOrderCheck(order);
            if (lastOrderCheckResponse.Code != (int)CodeEnum.Success)
            {
                return lastOrderCheckResponse;
            }
            #endregion

            return new ResponseModel();
        }

        /// <summary>
        /// 最后一笔订单校验
        /// </summary>
        /// <param name="order">当前订单实体</param>
        /// <returns></returns>
        private async Task<ResponseModel> LastOrderCheck(Order order)
        {
            Order lastOrder = await orderRep.GetLastPaydByUser(order.MallID, order.UserID);
            if (lastOrder == null)
            {
                return new ResponseModel();
            }
            if (lastOrder.ID != order.ID)
            {
                return new ResponseModel() { Code = (int)CodeEnum.OrderCanNotRefund, Message = "请从最后一笔订单开始退款，请等待退款完成后再进行操作" };
            }

            return new ResponseModel();
        }
        #endregion

        #region 重新退款
        /// <summary>
        /// 重新退款
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        /// <returns></returns>
        public async Task<ResponseModel> ReRefund(ReRefundRequest request, long updateID, string updateName)
        {
            #region 入参及基础数据校验
            //基础数据校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.RefundNo))
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            //获取相关基础数据并校验
            OrderRefund refund = await orderRefundRep.GetByID(request.MallID, request.RefundNo);
            if (refund == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "未获取到对应退单数据" };
            }
            Order order = await orderRep.GetByID(refund.OrderID, request.MallID);
            if (order == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "未获取到对应订单数据" };
            }
            #endregion

            if (refund.RefundState != RefundState.Fail)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "当前退款单不支持重新退款" };
            }

            //将退单状态改为 退款中
            Order updateOrder = await orderRep.ApplyRefundNoAudit(order.ID, updateID, updateName);
            if (updateOrder == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "订单退款状态变更失败" };
            }

            await orderRefundRep.ReRefund(refund.ID, updateID, updateName);

            //重置其对应的权益作废任务
            await invalidPrivilegeTaskRep.ReInvalidByRefund(request.MallID, order.ID, refund.ID);
            //重置对应的退款任务
            await refundTaskRep.ReRefund(request.MallID, order.ID, refund.ID);

            await logService.AddRefund(order.MallID, order.ID, refund.ID, OrderOperateType.Refund_Operate, null, "重新退款", updateID, updateName);

            return new ResponseModel() { Message = "申请成功" };
        }
        #endregion

        #region 退单列表分页查询
        /// <summary>
        /// 退单列表分页查询
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <returns></returns>
        public async Task<ResponseModel<GetRefundPageModel>> GetRefundPage(GetRefundPageRequest request, MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            #region 基础入参校验
            if (request == null || request.MallID <= 0 || request.PageIndex < 0 || request.PageSize < 0)
            {
                return new ResponseModel<GetRefundPageModel>() { Code = CodeEnum.ParamsError.GetValue(), Message = CodeEnum.ParamsError.Description() };
            }
            //根据用户其它信息，获取用户UID
            await GetUserIDByOtherInfo(request);
            #endregion

            List<OrderRefund> refundList = await orderRefundRep.GetPage(request);
            long totalCount = await orderRefundRep.GetTotalCount(request);

            //拼接结果集
            ResponseModel<GetRefundPageModel> response = new ResponseModel<GetRefundPageModel>()
            {
                Data = new GetRefundPageModel()
            };
            response.Data.TotalCount = totalCount;
            response.Data.OrderRefundList = await HandleRefundPageData(request.MallID, refundList, cmsUser, DataPermissionType.Query);
            response.Data.IsRefundAudit = await configService.IsRefundAudit(request.MallID);
            return response;
        }

        /// <summary>
        /// 退单列表分页的结果集拼接
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="refundList">退单实体集合</param>
        /// <returns></returns>
        private async Task<List<OrderRefundModel>> HandleRefundPageData(long mallID, List<OrderRefund> refundList
            , MPUserIdentity.ContractModel.CMSUserSModel cmsUser, DataPermissionType dataPermissionType)
        {
            if (refundList.Count == 0)
            {
                return new List<OrderRefundModel>();
            }

            //获取其对应的相关表数据
            List<Order> orderList = await orderRep.GetRefundListByIDs(mallID, refundList.Select(x => x.OrderID));
            await userService.MemberPlusOrderUserInfo(mallID, orderList);
            List<CardLevel> cardLevelList = await cardLevelRep.GetNamesByIDs(mallID, orderList.Select(x => x.CardLevelID));

            List<OrderRefundModel> refundModelList = new List<OrderRefundModel>(refundList.Count);
            foreach (OrderRefund refund in refundList)
            {
                OrderRefundModel model = ModelConverter.ConvertObject<OrderRefund, OrderRefundModel>(refund);
                refundModelList.Add(model);

                model.RefundStateDesc = refund.RefundState.GetDesc();
                model.AuditStateDesc = refund.AuditState.GetDesc();
                if (refund.RefundState == RefundState.Success)
                {
                    model.RefundTimeDesc = refund.RefundTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                //是否能重新退款
                model.CanReRefund = CanReRefund(refund);

                Order order = orderList.FirstOrDefault(x => x.ID == refund.OrderID);
                if (order != null)
                {
                    model.CardNo = order.CardNo;
                    model.Mobile = order.Mobile;
                    model.SkuID = order.SkuID;
                    model.TotalPrice = order.TotalPrice;

                    CardLevel cardLevel = cardLevelList.FirstOrDefault(x => x.ID == order.CardLevelID);
                    if (cardLevel != null)
                    {
                        model.CardLevelName = cardLevel.CardLevelName;
                    }
                }

                #region 敏感数据处理
                model.Mobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, model.Mobile, dataPermissionType);
                #endregion
            }

            return refundModelList;
        }

        /// <summary>
        /// 根据用户其它信息，获取用户UID
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <returns></returns>
        private async Task GetUserIDByOtherInfo(GetRefundPageRequest request)
        {
            if (request.UserID > 0)
            {
                return;
            }

            if (string.IsNullOrEmpty(request.CardNo) && string.IsNullOrEmpty(request.Mobile))
            {
                return;
            }

            request.UserID = await userService.GetUserIDByCardOrMobile(request.MallID, 0, request.Mobile, request.CardNo);
        }
        #endregion

        #region excel导出退单
        /// <summary>
        /// excel导出退单
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        /// <returns></returns>
        public async Task<ResponseModel> ExportRefund(GetRefundPageRequest request, MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            #region 基础入参校验
            if (request == null || request.MallID <= 0 || request.PageIndex < 0 || request.PageSize < 0)
            {
                return new ResponseModel() { };
            }
            //根据用户其它信息，获取用户UID
            await GetUserIDByOtherInfo(request);
            #endregion
            request.PageSize = 50000;

            //创建一条导出任务
            var exportExcel = await exportService.CreateExportTask(request.MallID, cmsUser.ID, Mall.Enum.ExportExcelType.VIP_RefundList);

            //处理需要导出的数量
            long totalCount = await orderRefundRep.GetTotalCount(request);
            if (totalCount <= 0)
            {
                //将导出任务置为失败
                await exportExcelRep.ExportFail(exportExcel.ID, "暂无数据，无法导出Excel", Mall.Enum.ExportExcelType.VIP_RefundList);
                return new ResponseModel() { Code = (int)CodeEnum.DataIsNull, Message = "暂无数据，无法导出Excel" };
            }
            if (totalCount > ServiceConfig.Export_AllMaxCount)
            {
                //将导出任务置为失败
                await exportExcelRep.ExportFail(exportExcel.ID, "导出数量超出限制（100w条），无法导出", Mall.Enum.ExportExcelType.VIP_RefundList);
                return new ResponseModel() { Code = (int)CodeEnum.DataIsNull, Message = "导出数量超出限制（100w条），无法导出" };
            }

            DateTime nowTime = DateTime.Now;

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/refundorder/" + nowTime.ToString("HH_mm_ss_fff") + "/" + cmsUser.ID + "/";

            #region 按批次循环导出
            try
            {
                //付费会员配置
                MemberPlusConfig config = await memberConfigRep.GetByMall(request.MallID);

                int batchCount = (int)totalCount / ServiceConfig.Export_MaxCount + 1;
                //开始导出
                for (int i = 1; i <= batchCount; i++)
                {
                    string fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);
                    request.PageIndex = i;

                    List<OrderRefund> refundList = await orderRefundRep.GetPage(request);
                    if (refundList.Count == 0) { continue; }
                    List<OrderRefundModel> refundModelList = await HandleRefundPageData(request.MallID, refundList, cmsUser, DataPermissionType.Export);

                    DataTable table = RefundExcelCreate(refundModelList, config);
                    Mc.Web.Util.ExcelHelper.ExportExcel(table, tempFilePath, fileName);
                }

                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = exportService.ZipAndUpload(cmsUser.ID, tempFilePath, "refundorder", nowTime);

                //将导出任务置为成功
                await exportExcelRep.ExportSuccess(exportExcel.ID, downloadUrl, Mall.Enum.ExportExcelType.VIP_RefundList);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await exportExcelRep.ExportFail(exportExcel.ID, ex.ToString(), Mall.Enum.ExportExcelType.VIP_RefundList);
                return new ResponseModel() { Code = (int)CodeEnum.Fail, Message = ex.Message };
            }
            #endregion

            return new ResponseModel() { Message = "文件导出中，请至下载中心查看" };
        }

        /// <summary>
        /// 退单Excel创建
        /// </summary>
        /// <param name="refundModelList">接口返回Model集合</param>
        /// <param name="config">付费会员配置</param>
        /// <returns></returns>
        private DataTable RefundExcelCreate(List<OrderRefundModel> refundModelList, MemberPlusConfig config)
        {
            DataTable table = new DataTable();

            table.Columns.Add("退单号", typeof(string));
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("用户ID", typeof(long));
            table.Columns.Add("卡级名称", typeof(string));
            table.Columns.Add("规格ID", typeof(long));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("申请时间", typeof(string));
            table.Columns.Add("退款时间", typeof(string));
            table.Columns.Add("退款状态", typeof(string));
            table.Columns.Add("退款失败原因", typeof(string));
            if (config.IsRefundAudit)
            {
                table.Columns.Add("审核状态", typeof(string));
                table.Columns.Add("审核驳回原因", typeof(string));
            }
            table.Columns.Add("实际支付", typeof(decimal));
            table.Columns.Add("退款金额", typeof(decimal));
            table.Columns.Add("退款原因", typeof(string));

            foreach (OrderRefundModel model in refundModelList)
            {
                DataRow row = table.NewRow();
                table.Rows.Add(row);

                row["退单号"] = model.ID;
                row["订单号"] = model.OrderNo;
                row["会员卡号"] = model.CardNo;
                row["用户ID"] = model.UserID;
                row["卡级名称"] = model.CardLevelName;
                row["规格ID"] = model.SkuID;
                row["手机号"] = model.Mobile;
                row["申请时间"] = model.CreateTime;
                row["退款时间"] = model.RefundTimeDesc;
                row["退款状态"] = model.RefundStateDesc;
                row["退款失败原因"] = model.RefundState == RefundState.Fail ? model.RefundFailReason : "";
                if (config.IsRefundAudit)
                {
                    row["审核状态"] = model.AuditStateDesc;
                    row["审核驳回原因"] = model.AuditState == AuditState.Reject ? model.RejectReason : "";
                }
                row["实际支付"] = model.TotalPrice;
                row["退款金额"] = model.RefundPrice;
                row["退款原因"] = model.RefundReason;
            }

            return table;
        }
        #endregion

        #region 获取退单详情
        /// <summary>
        /// 获取退单详情
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <returns></returns>
        public async Task<ResponseModel<GetRefundDetailModel>> GetRefundDetail(GetRefundDetailRequest request, MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || (request.OrderID <= 0 && string.IsNullOrWhiteSpace(request.RefundNo)))
            {
                return new ResponseModel<GetRefundDetailModel>() { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            //获取其相关的订单和退单信息并校验
            Tuple<Order, OrderRefund> orderAndRefundTup = await GetOrderAndRefund(request);
            Order order = orderAndRefundTup.Item1;
            OrderRefund refund = orderAndRefundTup.Item2;
            if (order == null || refund == null)
            {
                return new ResponseModel<GetRefundDetailModel>() { Code = (int)CodeEnum.ParamsError, Message = "未获取到对应订单或退单数据" };
            }

            //获取对应付费会员信息
            MemberPlus memberPlus = await memberPlusRep.GetByUser(request.MallID, order.UserID);
            if (memberPlus == null)
            {
                return new ResponseModel<GetRefundDetailModel>() { Code = (int)CodeEnum.ParamsError, Message = "未获取到对应付费会员数据" };
            }

            //结果处理
            ResponseModel<GetRefundDetailModel> response = new ResponseModel<GetRefundDetailModel>();
            response.Data = await HandleRefundDetail(order, refund, memberPlus, cmsUser);
            return response;
        }


        /// <summary>
        /// 获取对应订单和退单数据
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <returns></returns>
        private async Task<Tuple<Order, OrderRefund>> GetOrderAndRefund(GetRefundDetailRequest request)
        {
            OrderRefund refund = null;
            Order order = null;
            if (!string.IsNullOrWhiteSpace(request.RefundNo))
            {
                refund = await orderRefundRep.GetByID(request.MallID, request.RefundNo);
                if (refund != null)
                {
                    order = await orderRep.GetByID(refund.OrderID, request.MallID);
                }
            }
            else
            {
                order = await orderRep.GetByID(request.OrderID, request.MallID);
                if (order != null)
                {
                    refund = await orderRefundRep.GetNewByOrder(request.MallID, order.ID);
                }
            }

            return new Tuple<Order, OrderRefund>(order, refund);
        }

        /// <summary>
        /// 处理退款明细结果数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refund"></param>
        /// <param name="memberPlus"></param>
        /// <returns></returns>
        private async Task<GetRefundDetailModel> HandleRefundDetail(Order order, OrderRefund refund, MemberPlus memberPlus
            , MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            #region 拼接订单数据
            GetRefundDetailModel model = ModelConverter.ConvertObject<Order, GetRefundDetailModel>(order);
            model.OrderID = order.ID;
            model.BuyTheWayTypeDesc = order.BuyTheWayType.GetDesc();
            if (order.PaymentTime.HasValue)
            {
                model.BuyTime = order.PaymentTime.Value;
            }
            #endregion

            #region 拼接退单数据
            HandleRefundModel(refund, model);
            #endregion

            #region  拼接其它数据
            //卡级名称
            CardLevel cardLevel = await cardLevelRep.GetByID(order.MallID, memberPlus.CardLevelID);
            model.CardLevelName = cardLevel?.CardLevelName;

            //sku名称
            PriceSpec priceSpec = await priceSpecRep.GetByID(order.MallID, order.SkuID);
            model.SkuName = priceSpec?.PriceSpecName;

            //总状态描述
            model.RefundStateDesc = GetRefundStateDesc(refund);
            //状态步骤
            model.RefundActive = GetRefundActive(refund);

            //是否能重新退款
            model.CanReRefund = CanReRefund(refund);
            #endregion

            #region 处理权益作废信息
            model.PrivilegeResultList = await HandlePrivilegeInvalidDetail(refund);
            if (model.PrivilegeResultList.Count > 0)
            {
                model.CouponCount = model.PrivilegeResultList.Count(x => x.ResourceType == PrivilegeResourceType.Coupon);
                model.SumBonus = model.PrivilegeResultList.Where(x => x.ResourceType == PrivilegeResourceType.integral).Sum(x => (int)x.Quantity);
            }
            #endregion

            //获取对应操作记录
            List<OrderFlowLog> refundLogList = await orderLogRep.GetListByRefund(refund.MallID, refund.OrderID, refund.ID);
            model.RefundLogList = ModelConverter.ConvertObject<List<OrderFlowLog>, List<OrderFlowLogModel>>(refundLogList);

            #region 退款配置
            model.IsRefundAudit = await configService.IsRefundAudit(order.MallID);
            #endregion

            #region 敏感数据处理
            model.Mobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, model.Mobile, DataPermissionType.Query);
            model.NickName = PrivacyDataBusiness.ReplaceNickName(cmsUser, model.NickName, DataPermissionType.Query);
            #endregion

            return model;
        }

        /// <summary>
        /// 拼接退单数据
        /// </summary>
        /// <param name="refund">退单实体</param>
        /// <param name="model">返回Model</param>
        private GetRefundDetailModel HandleRefundModel(OrderRefund refund, GetRefundDetailModel model = null)
        {
            if (model == null) { model = new GetRefundDetailModel(); }

            model.RefundID = refund.ID;
            model.RefundPrice = refund.RefundPrice;
            model.RefundReason = refund.RefundReason;
            model.RefundFailReason = refund.RefundFailReason;
            model.RefundApplyTime = refund.CreateTime;
            model.RefundTime = refund.RefundTime;
            model.RefundState = refund.RefundState;
            model.RefundStateDesc = refund.RefundState.GetDesc();
            model.AuditState = refund.AuditState;
            model.AuditStateDesc = refund.AuditState.GetDesc();
            model.RejectReason = refund.RejectReason;

            return model;
        }

        #region 获取退款步骤
        /// <summary>
        /// 获取退款步骤
        /// </summary>
        /// <param name="refund">退单实体</param>
        /// <returns></returns>
        private int GetRefundActive(OrderRefund refund)
        {
            //1. 待处理
            if (refund.AuditState == AuditState.Waiting)
            {
                return 1;
            }

            //2. 待退款
            if (refund.RefundState == RefundState.Refunding)
            {
                return 2;
            }

            //3. 已处理
            if (refund.RefundState == RefundState.Success || refund.RefundState == RefundState.Fail)
            {
                return 3;
            }

            return 0;
        }
        #endregion

        /// <summary>
        /// 获取退款状态描述
        /// </summary>
        /// <param name="refund">退款单实体</param>
        /// <returns></returns>
        private string GetRefundStateDesc(OrderRefund refund)
        {
            if (refund.AuditState != AuditState.Pass)
            {
                return refund.AuditState.GetDesc();
            }

            return refund.RefundState.GetDesc();
        }

        /// <summary>
        /// 处理权益作废信息Model
        /// </summary>
        /// <param name="refund"></param>
        /// <returns></returns>
        private async Task<List<PrivilegeResultModel>> HandlePrivilegeInvalidDetail(OrderRefund refund)
        {
            if (refund.PrivilegeIDList == null || refund.PrivilegeIDList.Count == 0)
            {
                return new List<PrivilegeResultModel>();
            }

            List<MemberSendPrivilege> sendPrivilegeList = await memberSendPrivilegeRep.GetListByIDs(refund.MallID, refund.PrivilegeIDList);
            InvalidPrivilegeTask invalidTask = await invalidPrivilegeTaskRep.GetByRefund(refund.MallID, refund.OrderID, refund.ID);

            List<PrivilegeResultModel> privilegeResultList = new List<PrivilegeResultModel>(sendPrivilegeList.Count);
            foreach (MemberSendPrivilege sendPrivilege in sendPrivilegeList)
            {
                PrivilegeResultModel privilegeModel = ModelConverter.ConvertObject<MemberSendPrivilege, PrivilegeResultModel>(sendPrivilege);
                privilegeResultList.Add(privilegeModel);
                privilegeModel.BusinessTypeDesc = sendPrivilege.BusinessType.GetDesc();
                privilegeModel.ResourceTypeDesc = sendPrivilege.ResourceType.GetDesc();

                #region 权益作废结果处理
                HandleInvalidResult(invalidTask, sendPrivilege, privilegeModel);
                #endregion
            }

            return privilegeResultList;
        }

        /// <summary>
        /// 处理权益作废结果
        /// </summary>
        /// <param name="invalidTask"></param>
        /// <param name="sendPrivilege"></param>
        /// <param name="privilegeModel"></param>
        private static void HandleInvalidResult(InvalidPrivilegeTask invalidTask, MemberSendPrivilege sendPrivilege, PrivilegeResultModel privilegeModel)
        {
            if (invalidTask == null || invalidTask.InvalidDetailList == null || invalidTask.InvalidDetailList.Count == 0) { return; }

            InvalidPrivilegeDetail invalidDetail = invalidTask.InvalidDetailList.FirstOrDefault(x => x.MSPID == sendPrivilege.ID);
            if (invalidDetail == null)
            {
                privilegeModel.InvalidResult = 1;
                privilegeModel.InvalidResultDesc = "待作废";
            }
            else
            {
                if (invalidDetail.InvalidResult)
                {
                    privilegeModel.InvalidResult = 2;
                    privilegeModel.InvalidResultDesc = "已作废";
                    privilegeModel.BackQuantity = invalidDetail.BackQuantity;
                }
                else
                {
                    privilegeModel.InvalidResult = 3;
                    privilegeModel.InvalidResultDesc = "作废失败";
                    privilegeModel.InvalidFailDesc = invalidDetail.InvalidFailDesc;
                }
            }
        }
        #endregion

        #region 退款单审核
        /// <summary>
        /// 退款单审核
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task<ResponseModel> RefundAudit(RefundAuditRequest request, long updateID, string updateName)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || request.OrderID <= 0 || string.IsNullOrWhiteSpace(request.RefundNo))
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            //基础数据获取及校验
            //获取相关基础数据并校验
            OrderRefund refund = await orderRefundRep.GetByID(request.MallID, request.RefundNo, request.OrderID);
            if (refund == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "未获取到对应退单数据" };
            }
            if (refund.Del || refund.Status != 1)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "当前退单已删除或已被冻结，无法进行审核" };
            }
            if (refund.AuditState != AuditState.Waiting || refund.RefundState != RefundState.Refunding)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "当前退单不处于待审核或者退款中状态，无法进行审核" };
            }
            Order order = await orderRep.GetByID(request.OrderID, request.MallID);
            if (order == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "未获取到对应订单数据" };
            }

            //审核通过
            if (request.AuditPass)
            {
                #region 只能从最后一笔订单往前退（防止申请后用户又下单了，此种情况就不让审核通过）
                ResponseModel lastOrderCheckResponse = await LastOrderCheck(order);
                if (lastOrderCheckResponse.Code != (int)CodeEnum.Success)
                {
                    return lastOrderCheckResponse;
                }
                #endregion
            }

            return await CallAudit(request, order, refund, updateID, updateName);
        }

        /// <summary>
        /// 调用对应审核
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="order">订单实体</param>
        /// <param name="refund">退单实体</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        private async Task<ResponseModel> CallAudit(RefundAuditRequest request, Order order, OrderRefund refund, long updateID, string updateName)
        {
            ResponseModel response = null;
            if (request.AuditPass)
            {
                //审核通过
                response = await AuditPass(order, refund, updateID, updateName);
            }
            else
            {
                //审核驳回
                response = await AuditReject(request, refund, updateID, updateName);
            }

            return response;
        }

        /// <summary>
        /// 审核通过
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="refund">退单实体</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        private async Task<ResponseModel> AuditPass(Order order, OrderRefund refund, long updateID, string updateName)
        {
            //审核通过退款单
            OrderRefund passRefund = await orderRefundRep.AuditPass(refund.ID, updateID, updateName);
            if (passRefund == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "审核失败" };
            }

            //同步变更订单上的退款相关状态
            await orderRep.AuditPass(refund.OrderID, updateID, updateName);

            //添加退单相关任务
            await AddOrderRefundTask(passRefund);

            await logService.AddRefund(order.MallID, order.ID, refund.ID, OrderOperateType.Refund_Audit, null, "退款审核通过-手动", updateID, updateName);

            return new ResponseModel();
        }

        /// <summary>
        /// 审核驳回
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="refund">退单实体</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        private async Task<ResponseModel> AuditReject(RefundAuditRequest request, OrderRefund refund, long updateID, string updateName)
        {
            //驳回退款单
            OrderRefund rejectRefund = await orderRefundRep.AuditReject(refund.ID, request.AuditRejectReason, updateID, updateName);
            if (rejectRefund == null)
            {
                return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "审核失败" };
            }

            //同步变更订单上的退款相关状态
            await orderRep.AuditReject(refund.OrderID, updateID, updateName);

            await logService.AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Audit, null, "退款审核驳回-手动", updateID, updateName);

            return new ResponseModel();
        }
        #endregion

        #region 获取指定付费会员对应的退款单列表
        /// <summary>
        /// 获取指定付费会员对应的退款单列表
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetRefundDetailModel>>> GetRefundListByUser(GetRefundListByUserRequest request)
        {
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                return new ResponseModel<List<GetRefundDetailModel>>() { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            //获取其对应的退单集合
            List<OrderRefund> refundList = await orderRefundRep.GetListByUser(request.MallID, request.UserID);
            if (refundList.Count == 0)
            {
                return new ResponseModel<List<GetRefundDetailModel>>();
            }

            #region 拼接结果集
            ResponseModel<List<GetRefundDetailModel>> response = new ResponseModel<List<GetRefundDetailModel>>()
            {
                Data = new List<GetRefundDetailModel>(refundList.Count)
            };
            foreach (OrderRefund refund in refundList)
            {
                response.Data.Add(HandleRefundModel(refund));
            }
            #endregion
            return response;
        }
        #endregion

        #region 获取指定商场待审核的退单数量
        /// <summary>
        /// 获取指定商场待审核的退单数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<long> GetCountByWaitAudit(long mallID)
        {
            return await orderRefundRep.GetCountByWaitAudit(mallID);
        }
        #endregion
    }
}
