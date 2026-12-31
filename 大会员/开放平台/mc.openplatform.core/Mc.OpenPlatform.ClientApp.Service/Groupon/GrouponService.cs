using EmitMapper;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Entity;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/3/27 13:53:36
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.Service.Groupon
{
    public class GrouponService
    {

        #region 实例化

        private static readonly Lazy<GrouponService> lazy = new Lazy<GrouponService>(() => { return new GrouponService(); });
        public static GrouponService Instance
        {
            get
            {
                return lazy.Value;
            }
        }
        #endregion

        #region 团购分类 单日300
        public async Task<APIResponse<List<GrouponCategoryModel>>> GetCategoryList(long mallID)    //  public async Task<APIResponse<PosOrderModel>> OrderAdd(PosOrderParam request)
        {
            try
            {
                var res = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new GetCategoryList()
                {
                    MallID = mallID
                });
                if (res.Code == 1 && res.Data!=null)
                {
                   var d=res.Data.Select(x => new GrouponCategoryModel()
                    {
                        CategoryID = x.Id,
                        Name = x.Name,
                        Weight = x.Weight
                    }).ToList();

                    return ResponseBuilder.Create<List<GrouponCategoryModel>>(ClientCode.Success, d);
                }
                else
                {
                    return ResponseBuilder.Create<List<GrouponCategoryModel>>(ClientCode.Error);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
          
        }


        #endregion

        #region 团购列表 单日3000

        public async Task<APIResponse<List<GrouponModel>>> GetList(GrouponParam request,long mallID)    //  public async Task<APIResponse<PosOrderModel>> OrderAdd(PosOrderParam request)
        {

            if ( mallID <= 0)
            {
                return ResponseBuilder.Create<List<GrouponModel>>(ClientCode.Error);
            }
            GetTuanList res = new GetTuanList();

            if (request.CategoryID == null)
            {
                res.CategoryID = null;
            }
            else
            {
                res.CategoryID = request.CategoryID;
            }

            res.MallID = mallID;
            res.pageIndex = request.PageIndex;
            res.pageSize = request.PageSize;
            if (request.TuanType == null)
            {
                res.TuanType = null;
            }
            else
            {
                res.TuanType = request.TuanType.ToString();
            }
            var result = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetListAsync(res);
            if (result.Code == 1 && result.Data != null)
            {
                var d = result.Data.Tuans.Select(x => new GrouponModel()
                {
                    GrouponID = x.ID,
                    Name = x.Name,
                   // CategoryName = "",
                    CategoryID = x.CategoryId,
                    Type = (int)x.Type,
                    Showable = x.Showable,
                    StartTime = x.BeginTime,
                    EndTime = x.EndTime,
                    ShowStartTime = x.ShowBeginTime,
                    ShowEndTime = x.ShowEndTime,
                    BigImage = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.BigImage),
                    Price = Convert.ToDouble(x.Price),
                    MarketPrice = Convert.ToDouble(x.MarketPrice),
                    Saled = x.Saled,
                    Refundable = x.Refundable,
                    ShelfStatus = (int)x.ShelfStatus,
                    SmallImage= Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.SmallImage),
                    Stock = x.Stock,

                });

                return ResponseBuilder.Create<List<GrouponModel>>(ClientCode.Success,d.ToList());
            }
            else
            {
                return ResponseBuilder.Create<List<GrouponModel>>(ClientCode.Error);
            }
        }

        #endregion

        #region 团购详情 单日60000
        public async Task<APIResponse<GrouponDetailModel>> GetDetail(GrouponDetailParam request,long mallID)
        {
        
            if (request.GrouponID <= 0)
            {
                return ResponseBuilder.Create<GrouponDetailModel>(ClientCode.ParamsError);
            }
            var d = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetTuan(new Tuan.API.ContractModel.TuanDetail.TuanDetailRequest() {
                 MallId= mallID,
                TuanId=request.GrouponID
            });
            if (d.Code == 1 && d.Data != null)
            {
                var x = d.Data;
                GrouponDetailModel model = new GrouponDetailModel() {
                    GrouponID = x.ID,
                    Name = x.Name,
                   // CategoryName =  "",
                    CategoryID = x.CategoryId,
                    Type = (int)x.Type,
                    Showable = x.Showable,
                    StartTime = x.BeginTime,
                    EndTime = x.EndTime,
                    ShowStartTime = x.ShowBeginTime,
                    ShowEndTime = x.ShowEndTime,
                    BigImage = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.BigImage),
                    Price = Convert.ToDouble(x.Price),
                    MarketPrice = Convert.ToDouble(x.MarketPrice),
                    BuyLimit=x.BuyLimit,
                    BuyMinLimit=x.BuyMinLimit,
                    Saled = x.Saled,
                    Refundable = x.Refundable,
                    NeedMallCard= x.NeedMallCard,
                    MallCardIDs= x.MallCardIDs,
                    ShelfStatus = (int)x.ShelfStatus,
                    TuanDetail=x.TuanDetail,
                    TuanReadme=x.TuanReadme,
                    TuanUrl=x.TuanUrl,
                    Stock=x.Stock,
                };
                return ResponseBuilder.Create<GrouponDetailModel>(ClientCode.Success, model);
            }
            return ResponseBuilder.Create<GrouponDetailModel>(ClientCode.Fail);
        }
        #endregion

        #region 增加团购机会 1年没有访问量
        public async Task<APIResponse> AddTuanChance(AddTuanChanceParam request,long userID, long mallID)
        {

            if (request.ActivityID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            ResponseModel result;
            try
            {
                result = await Mc.Tuan.Service.Client.APIClient.GetInstance.AddUserExtraBuyChance(new AddUserBuyChanceRequest()
                {
                    MallID = mallID,
                    ActivityId = request.ActivityID,
                    UserId = userID,
                    BusinessOrderId = request.BusinessOrderID,
                    BusinessType = BuyChanceBusinessType.OpenPlatform,
                    Count = request.Count,
                    BusinessCode = "openapi10"
                });
            }
            catch (Exception e) {
                return ResponseBuilder.Create(ClientCode.Error, e.Message);
            }
            if (result.Code!=1) {
                return ResponseBuilder.Create(ClientCode.Fail, result.Message);
            }
    
            return ResponseBuilder.Create(ClientCode.Success);
        }
        #endregion

    }
}
