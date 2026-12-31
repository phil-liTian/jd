using Mc.Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.OrderCouon;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Coupon
{
    public class OrderCouponBusiness
    {
        #region GetInstance

        private static Lazy<OrderCouponBusiness> _instance = new Lazy<OrderCouponBusiness>(() => new OrderCouponBusiness());
        public static OrderCouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        /// <summary>
        /// 规格券 仓储
        /// </summary>
        private static SpecCouponRepository specCouponRep => RepositoryContainer.Resolve<SpecCouponRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();
        #endregion


        /// <summary>
        /// 券冻结
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="busIds"></param>
        public List<string> FreezeCouponByBusinesIds(long mallID, long uid, string uName, int dateSource, List<string> busIds)
        {
            var busIdList = new List<string>();
            foreach (var busId in busIds)
            {

                var request = new Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = true,//要求全部冻结成功，否则认为失败
                    MallID = mallID,
                    UserID = uid,
                    BussinessID = busId,
                    IsFreeze = true,//冻结
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商申请售后" : uName,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {

                    //冻结成功后，需要同步冻结CouponOrderDetail的状态
                    couponOrderDetailRep.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Freezed));
                    busIdList.Add(busId);
                }
                else
                {
                    break;
                }
            }
            return busIdList;
        }

        /// <summary>
        /// 冻结解冻
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dataSource"></param>
        /// <param name="freezedBusIds"></param>
        public void ThawCouponByBusinesIds(long mallID, long uid, string uName, int dataSource, List<string> freezedBusIds)
        {
            foreach (var busId in freezedBusIds)
            {
                var request = new Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = false,//不要求全部成功
                    MallID = mallID,
                    UserID = uid,
                    BussinessID = busId,
                    IsFreeze = false,//解冻
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商解冻" : uName,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dataSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {

                    //解冻成功后，需要同步解冻CouponOrderDetail的状态
                    couponOrderDetailRep.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Sent));
                }
                else
                {
                    //解冻失败，暂时不处理
                }

            }

        }

        /// <summary>
        /// 更新券明细信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        public string UpdCouponDetail(long mallId, string orderNo)
        {
            Order order = null;
            OrderDetail orderDetail = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.MallID == mallId && x.OrderNo == orderNo);
                orderDetail = work.OrderDetailRep.Get(x => x.OrderNo == orderNo && x.OrderMode == OrderMode.Order);
                if (order == null)
                {
                    return "未查询到订单信息";
                }
                order.OrderStatus = OrderStatus.Accepted;
                work.OrderRep.Update(order);
                work.Save();
            }


            var couponOrderDetailList = couponOrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID);
            var specCoupon = specCouponRep.Get(x => x.ProductID == orderDetail.ProductID && x.PropertyValueIds == orderDetail.PropertyValueIds);

            for (int i = 0; i < orderDetail.Quantity; i++)
            {
                var busID = order.OrderNo + orderDetail.ID + i.ToString();// 事务ID OrderNo_OrderDetailID_(+1)
                var couponOrderDetail = couponOrderDetailList[i];
                couponOrderDetail.BusinessID = busID;
                couponOrderDetail.PutInID = specCoupon.PutInID;
                couponOrderDetail.CVRID = specCoupon.CVRID;
                couponOrderDetail.CODetailStatus = CODetailStatus.None;
                couponOrderDetail.PutInChannelID = specCoupon.PutInChannelID;
                couponOrderDetail.TraceID = Guid.NewGuid().ToString();
                couponOrderDetailRep.UpdateOne(x => x.ID == couponOrderDetail.ID, couponOrderDetail);
            }

            return "ok";
        }


        /// <summary>
        /// 获取券明细列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<PageResult<List<GetCouponListModel>>> GetList(GetCouponListRequest request)
        {
            var result = new PageResult<List<GetCouponListModel>>();
            var data = new List<GetCouponListModel>();
            long orderId = 0;
            Order order = null;
            if (!string.IsNullOrWhiteSpace(request.OrderNo))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    order = work.OrderRep.Get(x => x.OrderNo == request.OrderNo);
                }
                if (order == null)
                {
                    result.Data = data;
                    return result;
                }
                orderId = order.ID;
            }
            var tup = await couponOrderDetailRep.GetListAsync(request.MallID, request.ShopID, orderId, request.VCode, request.StartTime, request.EndTime, request.VerifyShopID, request.VerifyStartTime, request.VerifyEndTime, request.Status, request.PageIndex, request.PageSize);
            if (tup.Item1 == 0)
            {
                result.Data = data;
                return result;
            }
            result.Count = (int)tup.Item1;
            var orderDetailIds = tup.Item2.Select(x => x.OrderDetailID).Distinct().ToList();
            var orderDetails = new List<OrderDetail>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetails = await work.OrderDetailRep.GetReadOnlyDbSet().Where(x => orderDetailIds.Contains(x.ID)).ToListAsync();
            }
            foreach (var item in tup.Item2)
            {
                var model = new GetCouponListModel();
                var orderDetail = orderDetails.FirstOrDefault(x => x.ID == item.OrderDetailID);
                model.OrderNo = orderDetail.OrderNo;
                model.VerifyStatus = item.CODetailStatus.GetDescription();
                model.VerifyUser = item.VerifyUser;
                model.VerifyTime = item.VerifyTime;
                model.VCode = item.VCode;
                if (!string.IsNullOrWhiteSpace(item.VCode) && item.CODetailStatus == CODetailStatus.Sent)
                {
                    item.VCode = StringUtility.ReplaceWithSpecialChars(item.VCode);
                }
                model.CreateTime = item.CreateTime;
                model.VerifyShopID = item.VerifyShopID;
                model.VerifyShopName = item.VerifyShopName;
                model.ProductName = orderDetail.ProductName;
                data.Add(model);
            }
            result.Data = data;
            return result;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="search_Minute"></param>
        /// <returns></returns>
        public async Task<Result> Export(GetCouponListRequest request, Mc.MPUserIdentity.ContractModel.CMSUserSModel user, int search_Minute)
        {
            var result = new Result();
            //创建一条导出任务
            var downloadType = DownLoadType.CouponDetailForDouyin;

            #region 刚刚是否已经导出过
            bool exportFlag = await DownLoadBusiness.GetInstance.GetByTimeSlot(user.ID, DownLoadBusiness.GetInstance.GetDownLoadTaskFilterExp(request), search_Minute, downloadType);
            if (exportFlag)
            {
                result.SetError(search_Minute + "分钟内已导出过");
                return result;
            }
            #endregion

            //添加一条排队中的导出任务
            await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, request.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.Queue, request, 0);

            return new Result() { Code = CodeEnum.Success, Message = "请等待一段时间后去下载页面下载" };
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result> CouponDetailExportExcel(DownLoadTask exportExcel)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            GetCouponListRequest search = Newtonsoft.Json.JsonConvert.DeserializeObject<GetCouponListRequest>(exportExcel.FilterExp);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/accountstatement/" + exportExcel.UID + "/" + Guid.NewGuid().ToString("N") + "/";
            try
            {
                CMSUserSModel user = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(exportExcel.UID);

                var query = await this.GetList(search);

                int totalCount = query.Count;

                if (totalCount <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "暂无数据，无法导出Excel";
                    await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, DownLoadType.CouponDetailForDouyin);
                    return result;
                }


                //临时目录，导出完成后会删除
                //文件名动态生成，
                string fileName = string.Empty;

                #region 按批次循环导出
                int batchCount = (totalCount - 1) / BusinessConfig.Export_MaxCount + 1;

                List<long> DupOrderIds = new List<long>();//用于记录因合单自动补全的订单ID，不再继续查询
                for (int i = 0; i < batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    search.PageIndex = i + 1;
                    search.PageSize = BusinessConfig.Export_MaxCount;

                    var searchResult =await this.GetList(search);

                    if (searchResult.Code != CodeEnum.Success)
                    {
                        throw new Exception("获取订单数据异常");
                    }

                    if (searchResult == null || searchResult.Data.Count == 0)
                    {
                        continue;
                    }

                    CouponDetailToExcel(searchResult, tempFilePath, fileName);

                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(BusinessConfig.UploadUrl, exportExcel.UID, tempFilePath, BusinessConfig.UploadBaseKey, nowTime, "accountstatement");

                    //将导出任务置为成功
                    await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, exportExcel.DownLoadType);

                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), exportExcel.DownLoadType);
                result.SetException(ex);
                //删除临时目录
                Core.FileUtil.Delete(tempFilePath);
                return result;
            }

            #endregion

            return result;
        }

        /// <summary>
        /// 导出数据进excel
        /// </summary>
        /// <param name="searchResult"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void CouponDetailToExcel(PageResult<List<GetCouponListModel>> searchResult, string tempFilePath, string fileName)
        {
            var excelUtils = new ExcelUtils<CouponDetailExcelModel>();
            excelUtils.SetHeaderForAuto();
            var rowIndex = 1;
            for (int i = 0; i < searchResult.Data.Count(); i++)
            {
                var item = searchResult.Data[i];
                CouponDetailExcelModel m = new CouponDetailExcelModel();
                m.OrderNo = item.OrderNo;
                m.VCode=item.VCode;
                m.ProductName = item.ProductName;
                m.VerifyShopID = item.VerifyShopID;
                m.VerifyShopName = item.VerifyShopName;
                m.VerifyStatus = item.VerifyStatus;
                m.VerifyTime = item.VerifyTime?.ToString("yyyy-MM-dd HH:mm:ss");
                m.VerifyUser = item.VerifyUser;
                m.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                excelUtils.SetRowForAuto(rowIndex, m);
                rowIndex++;
            }
            excelUtils.WriteToFile(tempFilePath, fileName);
        }
    }
}
