using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Gift;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Gift
{
    public class GiftService
    {
        #region 礼品
        /// <summary>
        /// 礼品分类列表   单日16182
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<GiftCategoryModel>>> GetGiftCategoryList(long mallID)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<List<GiftCategoryModel>>(ClientCode.ParamsError);

            try
            {
                var listRes = await Mc.Gift.Client.APIClient.GetInstance.GetCategoryListAsync(new Mc.Gift.ClientApp.Service.ContractModel.GiftCategoryRequest { MallID = mallID });

                if (listRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<List<GiftCategoryModel>>(ClientCode.Fail);
                if (listRes.Data == null)
                    return ResponseBuilder.Create<List<GiftCategoryModel>>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<List<GiftCategoryModel>>(ClientCode.Success);
                result.Data = listRes.Data.Where(x => x.ID > 0).Select(x => new GiftCategoryModel
                {
                    GiftCategoryID = x.ID,
                    Name = x.Name,
                    Rank = x.Sort,
                }).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<List<GiftCategoryModel>>(ClientCode.Error);
            }
        }

        /// <summary>
        /// 礼品列表  单日8000
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<GiftModel>>> GetGiftList(long mallID, long? categoryID = null, int pageIndex = 1, int pageSize = 10)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<List<GiftModel>>(ClientCode.ParamsError);

            try
            {
                var listRes = await Mc.Gift.Client.APIClient.GetInstance.GetListAsync(new Mc.Gift.ClientApp.Service.ContractModel.GiftInfoListRequest
                {
                    MallID = mallID,
                    CategoryID = categoryID,
                    PageIndex=pageIndex,
                    PageSize=pageSize
                });

                if (listRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<List<GiftModel>>(ClientCode.Fail);
                if (listRes.Data == null)
                    return ResponseBuilder.Create<List<GiftModel>>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<List<GiftModel>>(ClientCode.Success);
                result.Data = new List<GiftModel>();
                foreach (var x in listRes.Data)
                {
                    var model = new GiftModel();
                    model.GiftID = x.ID;
                    model.Name = x.Name;
                    model.GiftCategoryID = x.GiftCategoryID;
                    model.Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.Photo);
                    model.Thumbnail = x.IsHaveThumbnail ? Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.Thumbnail) : "";
                    model.Rank = x.OrderRank;
                    model.CurrencyType = (int)x.CurrencyType;
                    model.CurrencyValue = x.CurrencyValue;
                    model.Stock = x.StockCount;
                    model.OnlineTime = x.OnlineTime;
                    model.OfflineTime = x.OfflineTime;
                    model.PayType = x.PayType;
                    model.PayMoney = x.PayMoney;
                    result.Data.Add(model);
                }
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<List<GiftModel>>(ClientCode.Error);
            }
        }

        /// <summary>
        /// 礼品详情  单日30000
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GiftDetailModel>> GetGift(long id, long mallID)
        {
            if (id <= 0 || mallID <= 0)
                return ResponseBuilder.Create<GiftDetailModel>(ClientCode.ParamsError);

            try
            {
                var detailRes = await Mc.Gift.Client.APIClient.GetInstance.GetAsync(new Mc.Gift.ClientApp.Service.ContractModel.GiftInfoDetailRequest
                {
                    GID = id,
                    MallID = mallID,
                });

                if (detailRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<GiftDetailModel>(ClientCode.Fail);
                if (detailRes.Data == null)
                    return ResponseBuilder.Create<GiftDetailModel>(ClientCode.DataIsNull);

                var gift = detailRes.Data;
                var result = ResponseBuilder.Create<GiftDetailModel>(ClientCode.Success);
                result.Data = new GiftDetailModel
                {
                    GiftID = gift.ID,
                    Name = gift.Name,
                    GiftCategoryID = gift.GiftCategoryID,
                    Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(gift.Photo),
                    Rank = gift.OrderRank,
                    CurrencyType = (int)gift.CurrencyType,
                    CurrencyValue = gift.CurrencyValue,
                    Stock = gift.StockCount,
                    OnlineTime = gift.OnlineTime,
                    OfflineTime = gift.OfflineTime,
                    IsNeedCard = gift.IsNeedCard.HasValue ? gift.IsNeedCard.Value : false,
                    MallCardTypes = gift.MallCardTypeList != null ? string.Join(",", gift.MallCardTypeList.Select(x => x.Name).ToList()) : "",
                    Content = gift.Content,
                    PayType = gift.PayType,
                    PayMoney = gift.PayMoney,
                };
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<GiftDetailModel>(ClientCode.Error);
            }
        }

        /// <summary>
        /// 新增套餐大礼包机会 1年1次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> AddGiftBagChance(long mallID, long userID, AddGiftBagChanceParam request)
        {
            try
            {
                var res = await Mc.PackageSpree.Client.APIClient.GetInstance.AddUserPackageLimt(new Mc.PackageSpree.ClientApp.Service.ContractModel.Coupons.CouponPackage.addUserPackageLimtRequest()
                {
                    UserId = userID,
                    Count = request.Count,
                    PackageRuleId = request.PackageRuleID,
                    Mallid = mallID
                });

                if (res.Code != 1)
                {
                    return ResponseBuilder.Create(ClientCode.Fail, res.Message);
                }
                return ResponseBuilder.Create(ClientCode.Success);

            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion
    }
}
