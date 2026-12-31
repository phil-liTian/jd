using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    public class SalesV2Controller : BaseApiController
    {

        #region 实例化
        //private static SalesShopGroupService salesShopGroupService => RepositoryContainer.Resolve<SalesShopGroupService>();
        #endregion

        #region V2

        [HttpPost]
        public async Task<ResponseModel<List<SalesCashTypeModel>>> GetSalesCashType(GetSalesCashTypeRequest request)
        {
            var types = await SalesService.GetInstance.GetSalesCashTypeV2(request);
            return new ResponseModel<List<SalesCashTypeModel>> { Data = types };
        }

        [HttpPost]
        public async Task<ResponseModel<List<GetSalesDataModel>>> GetSalesData(GetSalesDataRequest request)
        {
            return await SalesService.GetInstance.GetSalesDataV2(request);
        }

        [HttpPost]
        public async Task<ResponseModel<Dictionary<string, List<int>>>> GetReportedStatus(GetReportedStatusRequest request)
        {
            return await SalesService.GetInstance.GetReportedStatusV2(request);
        }

        /// <summary>
        /// 数据上报
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<ResponseModel> AddSalesData(AddSalesDataRequest request)
        {
            return await SalesService.GetInstance.AddSalesDataV2(request);
        }

        /// <summary>
        /// 所有商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<ShopInfo>> GetShopListByMallId(MallIDReq request)
        {
            return  SalesService.GetInstance.GetShopListByMallId(request.MallID);
        }
        [HttpPost]
        public ResponseModel<ShopInfo> GetShopById(GetSalesDataWhere request)
        {
            return SalesService.GetInstance.GetShopById(request);
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<MallSalesConfig>> GetMallConfig(MallIDReq request)
        {
            return await SalesService.GetInstance.GetMallConfig(request.MallID);

        }

        /// <summary>
        /// 天统计
        /// </summary>
        /// <param name="t"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<GetDaySalesDataRes>>> GetDaySales(GetDaySalesData request)
        {
            return  await SalesService.GetInstance.GetDaySalesData(request);
        }

        /// <summary>
        /// 详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public async Task<ResponseModel<SalesDetails>> GetSalesDataDetails(long mallId, long ShopId, int Status, DateTime IncomeDate)
        //{
        //    var request = new GetSalesDetails();
        //    request.IncomeDate = IncomeDate;
        //    request.MallId = mallId;
        //    request.ShopId = ShopId;
        //    request.Status = Status;
        [HttpPost]
        public async Task<ResponseModel<SalesDetails>> GetSalesDataDetails(GetSalesDetails request)
        { 
            return await SalesService.GetInstance.GetSalesDataDetails(request);
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteByDayAsync(GetSalesDataWhere request)
        {
            return await SalesService.GetInstance.DeleteByDayAsync(request);
        }
        /// <summary>
        /// 商户月 日 周数据统计
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public async Task<ResponseModel<SalesDataMonth>> GetSalesDataMonth(long MallId,DateTime IncomeDate, long ShopId) {
        //GetSalesDataWhere request = new GetSalesDataWhere();
        //    request.IncomeDate = IncomeDate;
        //    request.MallId = MallId;
        //    request.ShopId = ShopId;
        [HttpPost]
        public async Task<ResponseModel<SalesDataMonth>> GetSalesDataMonth(GetSalesDataWhere request)
        {
            return await SalesService.GetInstance.GetSalesDataMonth(request);
        }

        /// <summary>
        /// 获取未上报商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<UnFinishedShop>>> GetUnFinishedShopList(GetDaySalesData request)
        {
            return await SalesService.GetInstance.GetUnFinishedShopList(request);
        }

        /// <summary>
        /// 获取未上报商户(商户组别分组展示) 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<UnFinishedShopGroup>>> GetUnFinishedShopGroupList(GetDaySalesData request)
        {
            return await SalesService.GetInstance.GetUnFinishedShopGroupList(request);
        }

        /// <summary>
        /// 通过商户组别ID获取未上报用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<string>>> GetUnFinishedShopListByShopGroupID(UnFinishedShopByShopGroup request)
        {
            return await SalesService.GetInstance.GetUnFinishedShopListByShopGroupID(request);
        }

        /// <summary>
        /// 搜索商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<SearchDataPageRes>> SearchData(GetSearchData request)
        {
            return await SalesService.GetInstance.SearchData(request);
        }

        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SalesReviewed(SalesReviewedReq request)
        {
            return await SalesService.GetInstance.SalesReviewed(request);
        }

        /// <summary>
        /// 获取商户组别
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<SalesShopGroupResponse>>> GetShopGroupList(MallIDReq request)
        {
            //return await salesShopGroupService.GetSalesShopGroupListAsync(request.MallID);
            return await SalesShopGroupService.GetInstance.GetSalesShopGroupListAsync(request.MallID);
        }

        #endregion
    }
}
