using Mc.Custom.ClientApp.Repository.CustomControl;
using Mc.Custom.ClientApp.Service.ContractModel.CustomControls;
using Mc.Custom.Entity.CustomControl;
using Mc.Mall.Enum;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CustomControlService
    {
        public static CustomControlSettingRepo customControlSettingRepo => RepositoryContainer.Resolve<CustomControlSettingRepo>();

        public async static Task<WYHomeControlResponse> WYHomeControl(WYHomeControlRequest request)
        {
            var result = new WYHomeControlResponse();
            var controlSetting = await customControlSettingRepo.GetAsync(o => o.MallID == request.MallID);
            if (controlSetting == null)
            {
                result.Code = 0;
                result.Message = "控件内容未配置";
                return result;
            }
            result.Data = new List<WYHomeControlModel>();
            try
            {
                foreach (var item in controlSetting.Items)
                {
                    var _item = new WYHomeControlModel()
                    {
                        Title = item.Title,
                        DataSource = item.DataSource,
                        ShowType = item.ShowType,

                    };
                    switch (item.DataSource)
                    {
                        case Enum.CustomControl.ControlDataSourceEnum.Tuan:
                            _item.Items = await WYHomeControlTuan(controlSetting.MallID, item);
                            break;
                        case Enum.CustomControl.ControlDataSourceEnum.BonusGift:
                            _item.Items = await WYHomeControlBonusGift(controlSetting.MallID, item);
                            break;
                        case Enum.CustomControl.ControlDataSourceEnum.Activity:
                            _item.Items = await WYHomeControlActivityPromotion(controlSetting.MallID, item, PromotionUsedForType.Activity);
                            break;
                        case Enum.CustomControl.ControlDataSourceEnum.Promotion:
                            _item.Items = await WYHomeControlActivityPromotion(controlSetting.MallID, item, PromotionUsedForType.Promotion);
                            break;
                    }
                    _item.Count = _item.Items.Count();
                    result.Data.Add(_item);
                }
            }
            catch (CustomControlDataException ex)
            {
                result.Code = ex.Code;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 吾悦首页控件-团购内容
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="controlSetting"></param>
        /// <returns></returns>
        public async static Task<IEnumerable<WYHomeControlDataItemModel>> WYHomeControlTuan(long mallid, CustomControlModel controlSetting)
        {
            var tuanSort = Tuan.Enum.TuanSort.Hot;
            if (controlSetting.Sort == Enum.CustomControl.SortEnum.New)
            {
                tuanSort = Tuan.Enum.TuanSort.Newest;
            }
            var res = await Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new Tuan.API.ContractModel.TuanList.GetTuanList()
            {
                MallID = mallid,
                pageIndex = 1,
                pageSize = controlSetting.Count,
                paging = true,
                TuanSort = tuanSort,
                ShowLimit = true,
            });
            if (res.Code != 1)
            {
                throw new CustomControlDataException(res.Code, res.Message);
            }
            if (res.Data == null)
            {
                return new List<WYHomeControlDataItemModel>();
            }
            return res.Data.Tuans.Select(o => new WYHomeControlDataItemModel()
            {
                ID = o.ID,
                Title = o.Name,
                Image = string.IsNullOrEmpty(o.SmallImage) ? o.BigImage : o.SmallImage,
                Price = o.Price,
                MarketPrice = o.MarketPrice,
                Type = (int)o.Type,
                BeginTime = o.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = o.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Status = (int)o.Status,
                Stock = o.Stock,
            });
        }
        /// <summary>
        /// 吾悦首页控件-活动优惠
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="controlSetting"></param>
        /// <param name="promotionUsedForType"></param>
        /// <returns></returns>
        public async static Task<IEnumerable<WYHomeControlDataItemModel>> WYHomeControlActivityPromotion(long mallid, CustomControlModel controlSetting, PromotionUsedForType promotionUsedForType)
        {
            var requestSort = 1;
            if (controlSetting.Sort == Enum.CustomControl.SortEnum.New)
            {
                requestSort = 7;
            };
            //var requestSort = "1";
            //if (controlSetting.Sort == Enum.CustomControl.SortEnum.New)
            //{
            //    requestSort = "2";
            //};

            ////从3rd调用
            //var trdRes = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.Any(1, "GetProIndexList", new List<string>()
            //{
            //    mallid+"",
            //    (int)promotionUsedForType+"",
            //    "1",
            //    controlSetting.Count+"",
            //    "0",
            //    requestSort
            //})).ConfigureAwait(false);

            //if (trdRes.m != 1)
            //{
            //    throw new CustomControlDataException(trdRes.m, trdRes._e);
            //}

            //var res = JsonConvert.DeserializeObject<ContractModel.Promotion.GetProIndexListResponse>(trdRes.d.Response);

            var res = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(new Promotion.Service.ContractModel.PromotionListRequest()
            {
                MallID = mallid,
                PageIndex = 1,
                PageSize = controlSetting.Count,
                SortField = requestSort,
                UsedForType = promotionUsedForType
            });

            if (res.Code != 1)
            {
                throw new CustomControlDataException(res.Code, res.Message);
            }
            if (res.Data == null)
            {
                return new List<WYHomeControlDataItemModel>();
            }

            Dictionary<long, string> categroys;
            var categroyRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetCategoryListAsync(new Promotion.Service.ContractModel.PromotionCategoryListRequest()
            {
                MallID = mallid,
                UsedForType = promotionUsedForType
            });

            if (categroyRes.Code != 1)
            {
                categroys = new Dictionary<long, string>();
            }
            else
            {
                categroys = categroyRes.Data.ToDictionary(o => o.ID, p => p.Name);
            }


            //var res2 = await Mc.Promotion.Service.Client.APIClient.GetInstance.get


            return res.Data.Select(o => new WYHomeControlDataItemModel()
            {
                ID = o.ID,
                Title = o.Name,
                Image = string.IsNullOrWhiteSpace(o.PhotoForList) ? o.Photo : o.PhotoForList,
                BeginTime = o.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = o.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                CategoryName = o.CategoryID.HasValue ? categroys.ContainsKey(o.CategoryID.Value) ? categroys[o.CategoryID.Value] : "" : "",
                Status = o.State,
            });
        }
        /// <summary>
        /// 吾悦首页控件-积分换礼
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="controlSetting"></param>
        /// <returns></returns>
        public async static Task<IEnumerable<WYHomeControlDataItemModel>> WYHomeControlBonusGift(long mallid, CustomControlModel controlSetting)
        {
            var requestSort = 2;
            if (controlSetting.Sort == Enum.CustomControl.SortEnum.New)
            {
                requestSort = 1;
            }
            var res = await Mc.Gift.Client.APIClient.GetInstance.GetListAsync(new Gift.ClientApp.Service.ContractModel.GiftInfoListRequest
            {
                MallID = mallid,
                PageIndex = 1,
                PageSize = controlSetting.Count,
                SearchType = requestSort
            });
            if (res.Code != 1)
            {
                throw new CustomControlDataException(res.Code, res.Message);
            }
            if (res.Data == null)
            {
                return new List<WYHomeControlDataItemModel>();
            }
            return res.Data.Select(o => new WYHomeControlDataItemModel()
            {
                ID = o.ID,
                Title = o.Name,
                Image = o.IsHaveThumbnail ? o.Thumbnail : o.Photo,
                Amount = o.PayMoney,
                Bonus = o.Bonus,
                MarketPrice = o.MarketPrice.HasValue ? (decimal)o.MarketPrice.Value : 0,
                BeginTime = o.OnlineTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = o.OfflineTime.ToString("yyyy-MM-dd HH:mm:ss"),
            });
        }
    }

    public class CustomControlDataException : Exception
    {
        public int Code { get; set; }
        public CustomControlDataException(int code, string message) : base(message)
        {
            Code = code;
        }
    }
}
