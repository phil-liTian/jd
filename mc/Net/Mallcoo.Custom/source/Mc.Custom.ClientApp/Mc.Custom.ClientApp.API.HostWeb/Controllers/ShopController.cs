using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel.Shop;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class ShopController : BaseApiController
    {
        /// <summary>
        /// 查询商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetShopListResponse> ZCGetShopList(ZCGetShopListRequest request)
        {

            //string keyword = "", string multiParams = "", string partnerId = "";
            //ZCGetShopListRequest request = new ZCGetShopListRequest() { keyword = keyword, multiparams = multiParams, partnerid = partnerId };
            var MultiParams = new ZCMultiParamsModel();
            #region 参数校验
            if (request == null)
            {
                return new GetShopListResponse()
                {
                    code = "1000",
                    msg = "参数错误",
                };
            }
            if (string.IsNullOrWhiteSpace(request.keyword))
            {
                return new GetShopListResponse()
                {
                    code = "1000",
                    msg = "参数错误",
                };
            }
            if (string.IsNullOrEmpty(request.multiparams))
            {
                return new GetShopListResponse()
                {
                    code = "1001",
                    msg = "multiparams参数错误",
                };
            }

            //转换MultiParams
            try
            {
                MultiParams = JsonConvert.DeserializeObject<ZCMultiParamsModel>(request.multiparams);
            }
            catch
            {
                return new GetShopListResponse()
                {
                    code = "1001",
                    msg = "multiparams参数错误",
                };
            }

            if (MultiParams == null)
            {
                return new GetShopListResponse()
                {
                    code = "1001",
                    msg = "multiparams参数错误",
                };
            }

            if (MultiParams.mallid < 1)
            {
                return new GetShopListResponse()
                {
                    code = "1000",
                    msg = "参数错误",
                };
            }
            #endregion
            if (MultiParams.count < 1)
            {
                MultiParams.count = 1;
            }
            //从10653商场获取智齿接口允许的MallID
            var exConfigKey = "ZC_MallIDs";
            long exConfigMallID = 10653;
            if (Util.Config.EnvironmentType == "0")
            {
                //测试环境用10228配置
                exConfigMallID = 10228;
            }
            //获取商场ID配置
            var exConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = exConfigMallID,
                ConfigKey = exConfigKey
            });
            if (exConfig.Code != 1)
            {
                return new GetShopListResponse()
                {
                    code = "-1"
                };
            }
            var mallIds = exConfig.Data.ConfigValue.Split(',');
            if (!mallIds.Contains(MultiParams.mallid.ToString()))
            {
                return new GetShopListResponse()
                {
                    code = "-1",
                };
            }

            var shopRes = await ShopService.GetShopList(new GetShopListRequest
            {
                MallID = MultiParams.mallid,
                Keyword = request.keyword,
                Count = MultiParams.count,
            });
            if (shopRes.Code != 1)
            {
                return new GetShopListResponse()
                {
                    code = shopRes.Code.ToString(),
                };
            }
            if (shopRes.Data == null)
            {
                return new GetShopListResponse();
            }
            var mapUrl = "https://m.mallcoo.cn/a/map/";
            if (Util.Config.EnvironmentType != "2")
            {
                mapUrl = "https://m-t.mallcoo.cn/a/map/";
            }
            return new GetShopListResponse()
            {
                list = shopRes.Data.ShopList.Select(o => new GetShopListItemModel()
                {
                    id = o.ID.ToString(),
                    title = o.Name,
                    summary = $"{o.CommercialTypeName} {o.SubCommercialTypeName}",
                    label = $"{o.FloorName} {o.DoorNo}",
                    //thumbnail = string.IsNullOrEmpty(o.Logo) ? "" : $"i1.mallcoo.cn/{ o.Logo.Substring(0, o.Logo.Length - 4).Replace("/", "")}_160x160_0_0_80.jpg",
                    thumbnail = GetImgUrl(o.Logo, 160, 160, 80),
                    tag = "导航",
                    anchor = $"{mapUrl}{MultiParams.mallid}/shop/P2#p=p1&mode=shop&fid={o.FloorID}&searchType=3&searchVal={o.ID}",
                    //testId = JsonConvert.SerializeObject(o)
                })
            };
        }

        private string GetImgUrl(string url, int width, int height, int quality)
        {
            var SiteDomain_Res = "https://res.mallcoo.net/";
            var DynamicImagePath = "https://i1.mallcoo.cn/";
            if (string.IsNullOrEmpty(url))
            {
                return SiteDomain_Res + "img/noimage1.png";
            }

            var arr = url.Split('/');
            var folders = arr[arr.Length - 1].Split('.');
            //var _folder = folders[folders.length - 1];
            folders[folders.Length - 1] = "";
            arr[arr.Length - 1] = string.Join("", folders);

            string _imgUrl = "";
            for (var i = arr.Length - 1; i >= 0; i--)
            {
                if (i >= arr.Length - 4)
                {
                    _imgUrl = arr[i] + _imgUrl;
                }
                else
                {
                    _imgUrl = arr[i] + "/" + _imgUrl;
                }
            }
            return $"{DynamicImagePath}{_imgUrl}_{width}x{height}_0_0_{quality}.jpg";
        }
        /// <summary>
        /// 获取商户活动优惠团购
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetActListResponse> GetActList(GetActListRequest request)
        {
            return await ShopService.GetActList(request);
        }

    }
}
