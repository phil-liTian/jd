using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ZGDiscount.Service.ContractModel.QualificationDiscount;
using Mc.ZGDiscount.Service.Client;
using Mc.ZGDiscount.Service.ContractModel.DiscountCore;

namespace Mc.Content.ClientApp.Service
{
    public class AdsFloatService
    {
        private PageLocationRepo pageLocationRepo = new PageLocationRepo();
        private AdsFloatRepo adsFloatRepo = new AdsFloatRepo();


        /// <summary>
        /// 获取浮动广告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AdsFloatResponse> GetAdsFloat(AdsFloatRequest request)
        {
            var result = new AdsFloatResponse();
            AdsFloat adsFloat = null;

            //获取有效的广告配置列表（时间）
            var adsList = await adsFloatRepo.GetList(request);
            if (!adsList.Any())//not exist
            {
                result.Message = "该页面没有浮动广告";
                return result;
            }
            var highAds = adsList.Where(it => it.DisPlayType == Enum.Ads.DisplayType.High).OrderByDescending(it => it.Rank).ToList();
            if (highAds != null && highAds.Count > 0)
            {

                for (int i = 0; i < highAds.Count; i++)
                {

                    adsFloat = highAds[i];
                    var commPageRequest = new QueryRequest()
                    {
                        MallID = adsFloat.MallID,
                        BusiType = BusiType.PageManage,
                        SceneID = SceneType.FloatAD,
                        BusinessID = adsFloat.ID.ToString(),
                        UID = request.UID ?? 0,
                        UUID = request.uuid,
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
                            MallID = adsFloat.MallID,
                            BusiType = BusiType.PageManage,
                            SceneID = SceneType.FloatAD,
                            BusinessID = adsFloat.ID.ToString(),
                            UID = request.UID ?? 0,
                            UUID = request.uuid,
                            SerialNo = Guid.NewGuid().ToString(),
                        };
                        var commPageOffResult = await ServiceClient.GetInstance.DiscountDeduct(commPageOffRequest);

                        return await GetAdsFloat(request, adsFloat, result);
                    }
                    else
                    {
                        continue;
                    }
                }
            }
            adsList = adsList.Where(it => it.DisPlayType == 0 || it.DisPlayType == Enum.Ads.DisplayType.Normal).ToList();
            if (!request.UID.HasValue || (request.UID.HasValue && request.UID.Value == 0))
            {
                adsFloat = FirstOrDefault(adsList, UserGroupType.LogoutUser);//非登录用户
            }
            else if (request.UID.HasValue && request.UID.Value > 0)//登录用户
            {
                var memberReq = new GetMallCardStatusRequest() { MallID = request.MallID, UserID = request.UID.Value };
                var memberRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardStatusAsync(memberReq);
                if (memberRes.Code == 1 && memberRes.Data == true)
                {
                    adsFloat = FirstOrDefault(adsList, UserGroupType.IsMember);//会员
                }
                else
                {
                    adsFloat = FirstOrDefault(adsList, UserGroupType.NotIsMember);//非会员
                }
            }

            return await GetAdsFloat(request, adsFloat, result);
        }

        private AdsFloat FirstOrDefault(List<AdsFloat> adsList, UserGroupType userGroup)
        {
            AdsFloat adsFloat = null;

            if (userGroup == UserGroupType.IsMember)
            {
                adsFloat = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.IsMember || x.UserGroup == UserGroupType.LoginUser || x.UserGroup == UserGroupType.All);
            }
            else if (userGroup == UserGroupType.NotIsMember)
            {
                adsFloat = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.NotIsMember || x.UserGroup == UserGroupType.LoginUser || x.UserGroup == UserGroupType.All);
            }
            else if (userGroup == UserGroupType.LoginUser)
            {
                adsFloat = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.LoginUser || x.UserGroup == UserGroupType.All);
            }
            else if (userGroup == UserGroupType.LogoutUser)
            {
                adsFloat = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.LogoutUser || x.UserGroup == UserGroupType.All);
            }
            else if (userGroup == UserGroupType.All)
            {
                adsFloat = adsList.FirstOrDefault(x => x.UserGroup == UserGroupType.All);
            }

            return adsFloat;
        }

        private async Task<AdsFloatResponse> GetAdsFloat(AdsFloatRequest request, AdsFloat adsFloat, AdsFloatResponse result)
        {
            if (adsFloat != null)
            {
                var ret = ObjectMapperManager.DefaultInstance.GetMapper<AdsFloat, AdsFloatModel>().Map(adsFloat);
                var page = await pageLocationRepo.GetAsync(o => o.ID == request.Pid);
                if (page != null)
                {
                    ret.PageName = page.PageName;
                    ret.Url = string.IsNullOrWhiteSpace(page.Url) ? string.Empty : page.Url;

                    //解析跳转Url
                    var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                    {
                        MallID = request.MallID,
                        SysfunctionResID = ret.SysfunctionResID
                    });

                    if (res.Code == 1 && res.Data != null)
                    {
                        ret.ResUrl = string.IsNullOrWhiteSpace(res.Data.Url) ? string.Empty : res.Data.Url;
                    }
                }
                else
                {
                    result.Message = "没有找到相应页面";
                }

                if (ret.Environment == null)
                    ret.Environment = "1,2,3";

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
