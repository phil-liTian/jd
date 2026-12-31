using Mc.MemberPro.Business;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.MP.Order;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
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
    /// 订单导出service
    /// </summary>
    public class OrderExportService
    {

        #region Init
        /// <summary>
        /// 付费会员购买订单表
        /// </summary>
        private readonly OrderRepo OrderRepo;
        /// <summary>
        /// 下载中心 导出任务表
        /// </summary>
        private readonly ExportExcelRepositoryAsync ExportExcelRep;
        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        private readonly ExportService exportService;

        private readonly ConfigService configService;

        private readonly OrderService orderService;

        private readonly UserService userService;

        public OrderExportService(OrderRepo orderRepo, ExportExcelRepositoryAsync exportExcelRepositoryAsync, CardLevelRepo cardLevelRepo
            , ExportService exportService, ConfigService configService, OrderService orderService, UserService userService)
        {
            this.OrderRepo = orderRepo;
            this.ExportExcelRep = exportExcelRepositoryAsync;
            this.cardLevelRepo = cardLevelRepo;
            this.exportService = exportService;
            this.configService = configService;            this.orderService = orderService;
            this.userService = userService;
        }
        #endregion

        #region 订单列表导出
        /// <summary>
        /// 订单列表导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="cardNo"></param>
        /// <param name="keyword"></param>
        /// <param name="startExpireTime"></param>
        /// <param name="endExpireTime"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <param name="orderStatus"></param>
        /// <param name="buyTheWayType"></param>
        /// <param name="status"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <param name="exportMaxCount">每批次最大导出数量</param>
        /// <returns></returns>
        public async Task<ResponseModel> OrderExport(long mallID, MPUserIdentity.ContractModel.CMSUserSModel cmsUser, string cardNo, string mobile, string orderUserID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startCreateTime, DateTime? endCreateTime, OrderStatus? orderStatus, BuyTheWayType? buyTheWayType, MemberPlusOperateType? memberPlusOperateType
            , RefundState refundState, AuditState auditState, int? status, string sf, string sd, string orderNo, long skuID, long cardLevelID, int exportMaxCount)
        {
            ResponseModel response = new ResponseModel();

            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var exportExcel = await exportService.CreateExportTask(mallID, cmsUser.ID, Mall.Enum.ExportExcelType.VIP_OrderList);

            #region 获取需要导出的数量
            bool closedOrderStatus = orderStatus.HasValue && (orderStatus.Value == OrderStatus.User_Close || orderStatus.Value == OrderStatus.System_Close);
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            long count = await OrderRepo.GetCount(mallID, cardNo, mobile, orderUserID, keyword, startExpireTime, endExpireTime, startCreateTime, endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, closedOrderStatus);
            if (count <= 0)
            {
                response.Code = (int)Mc.MemberPro.Code.CodeEnum.Fail;
                response.Message = "暂无数据，无法导出Excel";

                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, response.Message, Mall.Enum.ExportExcelType.VIP_OrderList);

                return response;
            }
            #endregion

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/order/" + nowTime.ToString("HH_mm_ss_fff") + "/" + cmsUser.ID + "/";
            //文件名动态生成，
            string fileName = string.Empty;

            #region 按批次循环导出
            int batchCount = (int)count / exportMaxCount + 1;
            //开始导出
            try
            {
                bool isRefundAudit = await configService.IsRefundAudit(mallID);
                for (int i = 1; i <= batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    var list = await OrderRepo.GetList(mallID, cardNo, mobile, orderUserID, keyword, startExpireTime, endExpireTime, startCreateTime, endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, closedOrderStatus, sf, sd, orderNo, skuID, cardLevelID, i, exportMaxCount);
                    if (list == null || list.Count == 0) { continue; }
                    List<OrderModel> orderModelList = await orderService.HandleOrderList(mallID, list, cmsUser, DataPermissionType.Export, mobile, keyword);

                    DataTable table = await OrderExcelCreate(mallID, orderModelList, isRefundAudit);
                    Mc.Web.Util.ExcelHelper.ExportExcel(table, tempFilePath, fileName);
                }

                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = exportService.ZipAndUpload(cmsUser.ID, tempFilePath, "order", nowTime);

                //将导出任务置为成功
                await ExportExcelRep.ExportSuccess(exportExcel.ID, downloadUrl, Mall.Enum.ExportExcelType.VIP_OrderList);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, ex.ToString(), Mall.Enum.ExportExcelType.VIP_OrderList);

                response.Code = (int)Mc.MemberPro.Code.CodeEnum.Fail;
                response.Message = ex.Message;
                return response;
            }
            #endregion

            response.Message = "文件导出中，请至下载中心查看";
            return response;
        }

        /// <summary>
        /// 将集合转化为对应格式的DataTable
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderList">需要存储的集合</param>
        /// <param name="isRefundAudit">是否开启退款审核</param>
        /// <returns></returns>
        private async Task<DataTable> OrderExcelCreate(long mallID, List<OrderModel> orderList, bool isRefundAudit)
        {
            DataTable table = new DataTable();

            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("用户ID", typeof(long));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("卡级名称", typeof(string));
            table.Columns.Add("订单类型", typeof(string));
            table.Columns.Add("规格ID", typeof(string));
            table.Columns.Add("时长", typeof(string));
            table.Columns.Add("价格", typeof(decimal));
            table.Columns.Add("购买方式", typeof(string));
            table.Columns.Add("兑换码", typeof(string));
            table.Columns.Add("券优惠", typeof(string));
            table.Columns.Add("实际支付", typeof(decimal));
            table.Columns.Add("姓名", typeof(string));
            table.Columns.Add("身份证号", typeof(string));
            table.Columns.Add("生效时间", typeof(string));
            table.Columns.Add("过期时间", typeof(string));
            table.Columns.Add("购买时间", typeof(string));
            table.Columns.Add("订单状态", typeof(string));
            table.Columns.Add("退款状态", typeof(string));
            if (isRefundAudit)
            {
                table.Columns.Add("审核状态", typeof(string));
            }
            table.Columns.Add("退款金额", typeof(decimal));

            List<long> cardLevelIDs = orderList.Select(A => A.CardLevelID).Distinct().ToList();
            List<CardLevel> cardLevels = await cardLevelRepo.GetByIDs(mallID, cardLevelIDs);

            foreach (var order in orderList)
            {
                var cardLevel = (cardLevels == null || cardLevels.Count < 1) ? null : cardLevels.Where(A => A.ID == order.CardLevelID).FirstOrDefault();
                var CardLevelName = cardLevel == null ? "" : cardLevel.CardLevelName;

                DataRow row = table.NewRow();
                table.Rows.Add(row);

                row["订单号"] = order.OrderNo;
                row["会员卡号"] = order.CardNo;
                row["用户ID"] = order.UserID;
                row["手机号"] = order.Mobile;
                row["卡级名称"] = CardLevelName;
                row["订单类型"] = order.OperateType.Description();
                row["规格ID"] = order.SkuID;
                ValidDate validDate = ModelConverter.ConvertObject<ContractModel.ClientApp.Public.ValidDate, ValidDate>(order.ValidDate);
                row["时长"] = MemberProConfigBusiness.GetInstance.GetValidDateDesc(order.IndateType, validDate, order.FixedDateBegin, order.FixedDateEnd);
                row["价格"] = order.MarketPrice;
                row["购买方式"] = order.BuyTheWayType.Description();
                row["兑换码"] = order.RedeemCode;
                row["券优惠"] = order.CouponDiscountPrice;
                row["实际支付"] = order.TotalPrice;
                row["姓名"] = order.RealName;
                row["身份证号"] = order.IDNumber;
                row["生效时间"] = order.EnableTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["过期时间"] = order.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["购买时间"] = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["订单状态"] = order.OrderStatus.Description();

                row["退款状态"] = order.RefundState.Description();
                if (isRefundAudit)
                {
                    row["审核状态"] = order.AuditState.Description();
                }
                row["退款金额"] = order.RefundPrice;
            }

            return table;
        }
        #endregion
    }
}
