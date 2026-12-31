using EmitMapper;
using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.Service.ContractModel.Advers.Model;
using Mc.Content.Service.ContractModel.Advers.Params;
using Mc.Content.Service.Repository;
using Mc.Mall.Code;
using Mc.Mall.Service.ContractModel;
using Mc.ZGDiscount.Service.Client;
using Mc.ZGDiscount.Service.ContractModel.DiscountCore;
using Mc.ZGDiscount.Service.ContractModel.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.Advers
{
    public class PageLocationService
    {
        private PageLocationRepo pageLocationRepo = new PageLocationRepo();
        private SPMallConfigRepo mallConfigRepo = new SPMallConfigRepo();
        private AdsMaskRepo adsMaskRepo = new AdsMaskRepo();

        /// <summary>
        /// 查询是否开启以及位置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PageLocationListResponse> GetList(GetAdsMaskListRequest request)
        {
            var res = new PageLocationListResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //判断总开关
            var mallConfig = await mallConfigRepo.GetConfigAsync(request.MallID);
            if (mallConfig == null || !mallConfig.IsOpenAdsMask)
            {
                res.Data = new PageLocationListRes { Enable = false, List = null };
            }
            else
            {
                var list = await pageLocationRepo.GetList();
                var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<Entity.PageLocation>, List<PageLocationModel>>().Map(list);

                res.Data = new PageLocationListRes { Enable = true, List = ret };
            }

            return res;
        }

        /// <summary>
        /// 查询显示的遮罩广告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AdsMaskResponse> GetAdsMask(GetAdsMaskDetailRequest request)
        {
            var result = new AdsMaskResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            AdsMask adsMask = null;
            //获取有效的广告配置列表（时间）
            var adsList = await adsMaskRepo.GetList(request);
            if (!adsList.Any())//not exist
            {
                result.Message = "该页面没有遮罩广告";

                return result;
            }
            // 高级配置
            var highAds = adsList.Where(it => it.DisPlayType == Enum.Ads.DisplayType.High).OrderByDescending(it => it.Rank).ToList();
            if (highAds != null && highAds.Count > 0)
            {
                for (int i = 0; i < highAds.Count; i++)
                {
                    adsMask = highAds[i];
                    var commPageRequest = new QueryRequest()
                    {
                        MallID = adsMask.MallID,
                        BusiType = BusiType.PageManage,
                        SceneID = SceneType.MaskAD,
                        BusinessID = adsMask.ID.ToString(),
                        UID = request.UserID ?? 0,
                        SerialNo = Guid.NewGuid().ToString(),
                    };
                    var commPageResult = await ServiceClient.GetInstance.DiscountQuery(commPageRequest);
                    if (commPageResult != null && commPageResult.Code == 1)
                    {
                        var isCanDeducDiscount = true;
                        // 优惠设置 领取一批也只算一次领取
                        if (!commPageResult.Data.CanUse)
                        {
                            if (commPageResult.Data.IsEnabled) //开启了限制才判断，不开启则直接通过
                            {
                                continue;
                            }
                            isCanDeducDiscount = false;
                        }
                        else if (commPageResult.Data.CanUse && commPageResult.Data.Count.HasValue && commPageResult.Data.Count.Value < 1)
                        {
                            continue;
                        }
                        if (!isCanDeducDiscount) {
                            continue;
                        }
                        //使用优惠核心
                        var commPageOffRequest = new DeductRequest
                        {
                            MallID = adsMask.MallID,
                            BusiType = BusiType.PageManage,
                            SceneID = SceneType.MaskAD,
                            BusinessID = adsMask.ID.ToString(),
                            UID = request.UserID ?? 0,
                            SerialNo = Guid.NewGuid().ToString(),
                        };
                        var commPageOffResult = await ServiceClient.GetInstance.DiscountDeduct(commPageOffRequest);

                        return await GetAdsMaskByUserGroup(request, adsMask, result);
                    }
                    else
                    {
                        continue;
                    }
                }
            }
            adsList = adsList.Where(it => it.DisPlayType == 0 || it.DisPlayType == Enum.Ads.DisplayType.Normal).ToList();
            if (!adsList.Any())//not exist
            {
                result.Message = "该页面没有遮罩广告";
                return result;
            }
            if (!request.UserID.HasValue || (request.UserID.HasValue && request.UserID.Value == 0))
            {
                adsMask = FirstOrDefault(adsList, UserGroupType.LogoutUser);//非登录用户
            }
            else if (request.UserID.HasValue && request.UserID.Value > 0)//登录用户
            {
                var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID.Value
                });
                if (resCard.Code == 1 && resCard.Data.CardTypeID.HasValue && resCard.Data.CardTypeID.Value > 0)
                {
                    adsMask = FirstOrDefault(adsList, UserGroupType.IsMember, resCard.Data.CardTypeID.Value);//会员
                }
                else
                {
                    adsMask = FirstOrDefault(adsList, UserGroupType.NotIsMember);//非会员
                }
            }

            return await GetAdsMaskByUserGroup(request, adsMask, result);
        }

        /// <summary>
        /// 高级设置时
        /// </summary>
        /// <param name="request"></param>
        /// <param name="adsMask"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private async Task<AdsMaskResponse> GetAdsMaskByUserGroup(GetAdsMaskDetailRequest request, AdsMask adsMask, AdsMaskResponse result)
        {
            if (adsMask != null)
            {
                var ret = ObjectMapperManager.DefaultInstance.GetMapper<AdsMask, MaskDataModel>().Map(adsMask);
                var page = await pageLocationRepo.GetAsync(o => o.ID == request.MaskID);//获取页面
                if (page != null)
                {
                    var scrollPicList = new List<ScrollImage>();
                    ret.PageName = page.PageName;
                    ret.Url = string.IsNullOrWhiteSpace(page.Url) ? string.Empty : page.Url;
                    ret.DisPlayType = (int)adsMask.DisPlayType;
                    ret.UserGroup = (int)adsMask.UserGroup;
                    ret.Trigger = (int)adsMask.Trigger;
                    if (adsMask.ScrollPictureList != null && adsMask.ScrollPictureList.Count > 0)
                    {
                        foreach (var item in adsMask.ScrollPictureList)
                        {
                            var jumpUrl = "";
                            if (item.SysfunctionResID > 0)
                            {
                                //解析跳转Url(兼容H5,默认取第一张图片)
                                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                                {
                                    MallID = request.MallID,
                                    SysfunctionResID = item.SysfunctionResID
                                });
                                if (res.Code == 1 && res.Data != null)
                                {
                                    jumpUrl = string.IsNullOrWhiteSpace(res.Data.Url) ? string.Empty : res.Data.Url;
                                }
                            }
                            scrollPicList.Add(new ScrollImage()
                            {
                                Picture = item.Picture,
                                Title = item.Title,
                                SysfunctionResID = item.SysfunctionResID,
                                ResUrl = jumpUrl,
                                ResDesc = item.ResDesc,
                                Sort = item.Sort
                            });

                        }
                    }
                    else
                    {
                        var jumpUrl = "";
                        if (adsMask.SysfunctionResID > 0)
                        {
                            //解析跳转Url(兼容H5,默认取第一张图片)
                            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                            {
                                MallID = request.MallID,
                                SysfunctionResID = adsMask.SysfunctionResID
                            });
                            if (res.Code == 1 && res.Data != null)
                            {
                                jumpUrl = string.IsNullOrWhiteSpace(res.Data.Url) ? string.Empty : res.Data.Url;
                            }
                        }
                        scrollPicList.Add(new ScrollImage()
                        {
                            Picture = adsMask.Photo,
                            ResUrl = jumpUrl,
                            SysfunctionResID = adsMask.SysfunctionResID,
                            ResDesc = adsMask.ResDesc,
                            Sort = 1
                        });
                    }
                    ret.ScrollPicList = scrollPicList;
                }
                else
                {
                    result.Message = "没有找到相应页面";
                }
                result.Data = ret;
            }
            else
            {
                result.Message = "没有找到相应广告";
            }
            return result;
        }

        /// <summary>
        /// 一般设置时
        /// </summary>
        /// <param name="adsList"></param>
        /// <param name="userGroup"></param>
        /// <param name="cardTypeId"></param>
        /// <returns></returns>
        private AdsMask FirstOrDefault(List<AdsMask> adsList, UserGroupType userGroup, long cardTypeId = 0)
        {
            AdsMask adsMask = null;
            if (userGroup == UserGroupType.IsMember)
            {
                if (cardTypeId > 0)
                {
                    adsMask = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.IsMember && x.CardID.HasValue && x.CardID == cardTypeId);
                    if (adsMask == null)
                    {
                        adsMask = adsList.FirstOrDefault(x => (x.UserGroup == UserGroupType.IsMember && x.CardID.HasValue == false) || x.UserGroup == UserGroupType.LoginUser || x.UserGroup == UserGroupType.All);
                    }
                }
                else
                {
                    adsMask = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.IsMember || x.UserGroup == UserGroupType.LoginUser || x.UserGroup == UserGroupType.All);
                }
            }
            else if (userGroup == UserGroupType.NotIsMember)
            {
                adsMask = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.NotIsMember || x.UserGroup == UserGroupType.LoginUser || x.UserGroup == UserGroupType.All);
            }
            else if (userGroup == UserGroupType.LoginUser)
            {
                adsMask = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.LoginUser || x.UserGroup == UserGroupType.All);
            }
            else if (userGroup == UserGroupType.LogoutUser)
            {
                adsMask = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.LogoutUser || x.UserGroup == UserGroupType.All);
            }
            else if (userGroup == UserGroupType.All)
            {
                adsMask = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.All);
            }

            return adsMask;
        }

    }
}
