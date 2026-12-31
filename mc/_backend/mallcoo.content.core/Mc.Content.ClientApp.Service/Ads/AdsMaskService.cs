using EmitMapper;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.ZGDiscount.Service.ContractModel.QualificationDiscount;
using Mc.ZGDiscount.Service.ContractModel.DiscountCore;
using Mc.ZGDiscount.Service.Client;

namespace Mc.Content.ClientApp.Service
{
    public class AdsMaskService
    {
        private PageLocationRepo pageLocationRepo = new PageLocationRepo();
        private AdsMaskRepo adsMaskRepo = new AdsMaskRepo();


        /// <summary>
        /// 获取遮罩广告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AdsMaskResponse> GetAdsMask(AdsMaskRequest request)
        {
            var result = new AdsMaskResponse();
            AdsMask adsMask = null;

            //获取有效的广告配置列表（时间）
            var adsList = await adsMaskRepo.GetList(request);
            if (!adsList.Any())//not exist
            {
                result.Message = "该页面没有遮罩广告";

                return result;
            }
            var highAds = adsList.Where(it => it.DisPlayType == Enum.Ads.DisplayType.High).OrderByDescending(it=>it.Rank).ToList();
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
                        UID = request.UID ?? 0,
                        SerialNo = Guid.NewGuid().ToString(),
                    };
                    var commPageResult = await ServiceClient.GetInstance.DiscountQuery(commPageRequest);
                    if (commPageResult != null && commPageResult.Code == 1)
                    {
                        // 优惠设置 领取一批也只算一次领取
                        if (!commPageResult.Data.CanUse)
                        {
                            if (commPageResult.Data.IsEnabled) //开启了限制才判断，不开启则直接通过
                            {
                                continue;
                            }
                        }
                        else if (commPageResult.Data.CanUse && commPageResult.Data.Count.HasValue && commPageResult.Data.Count.Value < 1)
                        {
                            continue;
                        }
                        //使用优惠核心
                        var commPageOffRequest = new DeductRequest
                        {
                            MallID = adsMask.MallID,
                            BusiType = BusiType.PageManage,
                            SceneID = SceneType.MaskAD,
                            BusinessID = adsMask.ID.ToString(),
                            UID = request.UID ?? 0,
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
            if (!request.UID.HasValue || (request.UID.HasValue && request.UID.Value == 0))
            {
                adsMask = FirstOrDefault(adsList, UserGroupType.LogoutUser);//非登录用户
            }
            else if (request.UID.HasValue && request.UID.Value > 0)//登录用户
            {
                //会员
                //var memberReq = new GetMemberStateRequest() { MallID = request.Mid, Token = request.Token };
                //var memberRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberStateAsync(memberReq);
                var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Mid,
                    UserID = request.UID.Value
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

        private async Task<AdsMaskResponse> GetAdsMaskByUserGroup(AdsMaskRequest request, AdsMask adsMask, AdsMaskResponse result)
        {
            if (adsMask != null)
            {
                var ret = ObjectMapperManager.DefaultInstance.GetMapper<AdsMask, AdsMaskModel>().Map(adsMask);
                var page = await pageLocationRepo.GetAsync(o => o.ID == request.Pid);//获取页面
                if (page != null)
                {
                    ret.PageName = page.PageName;
                    ret.Url = string.IsNullOrWhiteSpace(page.Url) ? string.Empty : page.Url;

                    if (adsMask.ScrollPictureList != null && adsMask.ScrollPictureList.Count > 0)
                    {

                        ret.Photo = ret.ScrollPictureList[0].Picture;
                        ret.SysfunctionResID = ret.ScrollPictureList[0].SysfunctionResID;
                        ret.ResDesc = ret.ScrollPictureList[0].ResDesc;
                        //解析跳转Url(兼容H5,默认取第一张图片)
                        /*var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                        {
                            MallID = request.Mid,
                            SysfunctionResID = ret.ScrollPictureList[0].SysfunctionResID
                        });

                        if (res.Code == 1 && res.Data != null)
                        {
                            ret.ResUrl = string.IsNullOrWhiteSpace(res.Data.Url) ? string.Empty : res.Data.Url;
                        }

                        foreach (var item in ret.ScrollPictureList)
                        {
                            //解析跳转Url
                            var sysRes = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                            {
                                MallID = request.Mid,
                                SysfunctionResID = item.SysfunctionResID
                            });

                            if (sysRes.Code == 1 && sysRes.Data != null)
                            {
                                item.ResUrl = string.IsNullOrWhiteSpace(sysRes.Data.Url) ? string.Empty : sysRes.Data.Url;
                            }
                        }*/

                        var sysFunctionRes = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new GetSysfunctionResListRequest()
                        {
                            ResIDList = adsMask.ScrollPictureList.Select(o => o.SysfunctionResID).ToList()
                        });
                        if (sysFunctionRes.Code == 1 && sysFunctionRes.Data != null && sysFunctionRes.Data.Count > 0)
                        {
                            var firstEn = sysFunctionRes.Data.Find(x => x.ID == ret.ScrollPictureList[0].SysfunctionResID);
                            if (firstEn != null)
                            {
                                ret.CmsType = firstEn.CmsType.GetValue();
                                if (firstEn.CmsType == Mall.Enum.CmsType.Miniprogram && firstEn.Miniprogram != null)
                                {
                                    ret.MiniProgramItem = new MiniProgram()
                                    {
                                        AppID = firstEn.Miniprogram.AppID,
                                        ExtraData = firstEn.Miniprogram.ExtraData,
                                        Path = firstEn.Miniprogram.Path
                                    };
                                }
                                ret.ResUrl = string.IsNullOrWhiteSpace(firstEn.Url) ? string.Empty : firstEn.Url;
                            }
                            foreach (var item in ret.ScrollPictureList)
                            {
                                var itemEn = sysFunctionRes.Data.Find(x => x.ID == item.SysfunctionResID);
                                if (itemEn != null)
                                {
                                    item.CmsType = itemEn.CmsType.GetValue();
                                    item.ResUrl = itemEn.Url;
                                    if (itemEn.CmsType == Mall.Enum.CmsType.Miniprogram && itemEn.Miniprogram != null)
                                    {
                                        item.MiniProgramItem = new MiniProgram()
                                        {
                                            AppID = itemEn.Miniprogram.AppID,
                                            Path = itemEn.Miniprogram.Path,
                                            ExtraData = itemEn.Miniprogram.ExtraData
                                        };
                                    }
                                }
                            }
                        }
                    }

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


    }
}
