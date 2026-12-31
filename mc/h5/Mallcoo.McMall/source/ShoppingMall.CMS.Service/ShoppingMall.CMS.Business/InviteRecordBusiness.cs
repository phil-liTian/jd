using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.other;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 邀请记录
    /// </summary>
    public class InviteRecordBusiness
    {
        #region GetInstance

        private static Lazy<InviteRecordBusiness> _instance = new Lazy<InviteRecordBusiness>(() => new InviteRecordBusiness());
        public static InviteRecordBusiness GetInstance => _instance.Value;
        private InviteRecordBusiness()
        { }
        #endregion

        #region repo


        /// <summary>
        /// 邀请记录
        /// </summary>
        InviteRecordRepository inviteRecordRep => RepositoryContainer.Resolve<InviteRecordRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();


        #endregion

        /// <summary>
        /// 获取邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<PageResult<List<GetInviteListModel>>> GetList(GetInviteListRequest request, InviteTypeEnum inviteType = InviteTypeEnum.OpenCard)
        {

            var result = new Result<PageResult<List<GetInviteListModel>>>();
            result.Data = new PageResult<List<GetInviteListModel>>();
            if (request.MallID < 1000 || request.PageIndex <= 0 || request.PageSize <= 0)
            {
                return result;
            }
            FilterDefinition<InviteRecord> filter = GetFilter(request, new List<InviteTypeEnum> { InviteTypeEnum.OpenCard,InviteTypeEnum.UserOpen});
            var project = InviteRecordRepository.Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            var sort = InviteRecordRepository.Sort.Descending(x => x.ID);
            result.Data.Count = (int)inviteRecordRep.Count(filter: filter);
            var list = inviteRecordRep.GetList(filter: filter, projection: project, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            result.Data.Data = ModelConverter.ConvertObject<List<InviteRecord>, List<GetInviteListModel>>(list);
            return result;
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private FilterDefinition<InviteRecord> GetFilter(GetInviteListRequest request, List<InviteTypeEnum> inviteTypes)
        {
            var filter = InviteRecordRepository.Filter.Where(x => x.MallID == request.MallID && inviteTypes.Contains( x.InviteType) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (request.InviterID > 0)
            {
                filter = InviteRecordRepository.Filter.And(filter, InviteRecordRepository.Filter.Where(x => x.UID == request.InviterID));
            }
            if (request.InviteeID > 0)
            {
                filter = InviteRecordRepository.Filter.And(filter, InviteRecordRepository.Filter.Where(x => x.InviteeUID == request.InviteeID));
            }
            if (!string.IsNullOrWhiteSpace(request.InviterMoblie))
            {
                filter = InviteRecordRepository.Filter.And(filter, InviteRecordRepository.Filter.Where(x => x.Moblie == request.InviterMoblie));
            }
            if (!string.IsNullOrWhiteSpace(request.InviteeMoblie))
            {
                filter = InviteRecordRepository.Filter.And(filter, InviteRecordRepository.Filter.Where(x => x.InviteeMoblie == request.InviteeMoblie));
            }
            return filter;
        }

        /// <summary>
        /// 获取被邀请人 订单明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="inviteeID"></param>
        public Result<List<GetInviteDetailsModel>> GetInviteDetails(GetInviteDetailsRequest request)
        {
            var result = new Result<List<GetInviteDetailsModel>>();
            result.Data = new List<GetInviteDetailsModel>();
            List<Order> orders = new List<Order>();
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            List<ReturnOrder> returnOrders = new List<ReturnOrder>();
            var inviteeID = inviteRecordRep.Get(x => x.MallID == request.MallID && x.ID == request.ID)?.InviteeUID ?? 0;
            if (inviteeID == 0)
            {
                return result;
            }
            var orderStatus = new List<OrderStatus>() { OrderStatus.SystemClose, OrderStatus.AuditClose, OrderStatus.Unpay, OrderStatus.Payed};
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetList(x => x.UID == inviteeID && x.MallID == request.MallID && !orderStatus.Contains(x.OrderStatus), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                if (orders.Count == 0) { return result; }
                var orderIds = orders.Select(x => x.ID).ToList();
                orderDetails = work.OrderDetailRep.GetList(x => x.MallID == request.MallID && orderIds.Contains(x.OrderID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                returnOrders = work.ReturnOrderRep.GetList(x => x.MallID == request.MallID && orderIds.Contains(x.OrderID)).ToList();
            }
            var _orderDetails = orderDetails.Where(x => x.OrderMode == OrderMode.Order).ToList();
            var _returnOrders = returnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnAmount).ToList();
            var _returnOrderDetails = orderDetails.Where(x => x.OrderMode == OrderMode.ReplenishOrder).ToList();
            var returnList = (from a in _returnOrders
                              join b in _returnOrderDetails on a.ReturnOrderDetailID equals b.ID
                              select new
                              {
                                  a.OrderDetailID,
                                  a,
                                  b
                              }).ToList();
            var query = (from a in _orderDetails
                         join b in orders on a.OrderID equals b.ID
                         join c in returnList on a.ID equals c.OrderDetailID into d
                         from e in d.DefaultIfEmpty()
                         select new GetInviteDetailsModel
                         {
                             OrderNo = b.OrderNo,
                             OrderTime = b.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                             ProductName = a.ProductName+"("+a.PropertyValueNames+")",
                             RefundAmount = e == null ? 0 : e.a.ReturnAmount,
                             IsRefund = e != null,
                             Quantity = e == null ? a.Quantity : (a.Quantity - e.b.BackQuantity),
                             TotalAmount = e == null ? a.SubTotalPrice : (a.SubTotalPrice - e.a.ReturnAmount),
                             SkuID=a.PropertyValueIds
                         }).ToList();
            query = (from a in query
                     group a by a.SkuID into gp
                     select new GetInviteDetailsModel
                     {
                         OrderNo = gp.FirstOrDefault().OrderNo,
                         OrderTime = gp.FirstOrDefault().OrderTime,
                         ProductName = gp.FirstOrDefault().ProductName,
                         RefundAmount = gp.Sum(x=>x.RefundAmount),
                         IsRefund = gp.Count(x=>x.IsRefund)>0,
                         Quantity = gp.Sum(x => x.Quantity),
                         TotalAmount = gp.Sum(x => x.TotalAmount),
                         SkuID = gp.Key
                     }).ToList();
            result.Data.AddRange(query);
            return result;


        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <param name="inviteType"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<Result> Export(GetInviteListRequest request,int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user, InviteTypeEnum inviteType = InviteTypeEnum.OpenCard) {

            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.InviteRecord;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/inviteRecord/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            int totalCount = GetList(request, inviteType).Data.Count;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;
            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data.Data, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;
        }

        private void ToExcel(List<GetInviteListModel> data, string tempFilePath, string fileName)
        {
            List<InviteRecordExclModel> table = new List<InviteRecordExclModel>();
            foreach (var item in data)
            {
                InviteRecordExclModel m = new InviteRecordExclModel();

                m.UID = item.UID;
                m.Name = item.Name;
                m.Moblie = item.Moblie;
                m.Invitee = item.Invitee;
                m.InviteeMoblie = item.InviteeMoblie;
                m.InviteeUID = item.InviteeUID;
                m.InviteTime = item.InviteTime.ToString("yyyy-MM-dd HH:mm:ss");
                m.OrderNum = item.OrderNum;
                m.TotalAmount = item.TotalAmount;
                table.Add(m);
            }
            new ExcelUtils<InviteRecordExclModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }
    }
}
