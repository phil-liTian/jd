using Mc.Custom.Entity;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.Common;
using Mc.Custom.MP.WebSite.Models.Common;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    [RoutePrefix("Common")]
    public class CommonController : BaseController
    {

        Lazy<CommercialTypeBusiness> CommercialTypeBusiness => new Lazy<CommercialTypeBusiness>();

        [HttpPost]
        public async Task<string> MessageCenter(string path, string param)
        {
            //消息中心后台(msg.mp.mallcoo.cn)已下线，代理转发注释，直接返回失败提示但不阻断页面
            //var url = WebConfig.SiteDomain_MessageCenter_MP + path;
            //return param;
            //var respose = await CorsMPData(url, param);
            //return respose;
            await Task.CompletedTask;
            return JsonConvert.SerializeObject(new { s = 0, m = "消息中心服务已下线" });
        }

        private async Task<string> CorsMPData(string url, string param, string method = "POST", string contentType = "application/x-www-form-urlencoded")
        {
            string result;
            WebRequest webRequest = HttpWebRequest.Create(url);
            webRequest.Method = method;
            webRequest.Timeout = 30000;
            webRequest.ContentType = contentType;
            webRequest.Headers.Add("cookie", Request.Headers.Get("cookie"));
            using (var requestStream = await webRequest.GetRequestStreamAsync())
            {
                byte[] requestBytes = Encoding.UTF8.GetBytes(param);
                await requestStream.WriteAsync(requestBytes, 0, requestBytes.Length);
            }
            using (var responseStream = (await webRequest.GetResponseAsync()).GetResponseStream())
            {
                using (var reader = new StreamReader(responseStream))
                {

                    result = await reader.ReadToEndAsync();
                }
            }
            return result;
        }


        #region 选择商场组件
        /// <summary>
        /// 选择商场
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SelectMall(List<long> selectMallIDList, bool multiple = false, long groupid = 0, bool isSelect = true)
        {
            ViewBag.multiple = multiple;
            ViewBag.groupid = groupid;
            ViewBag.isSelect = isSelect;//是否是选择
            ViewBag.selectMallIDList = selectMallIDList ?? new List<long>();
            return View();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetGroupMallList(long groupid = 0)
        {
            var subGroupList = new List<GroupModel>();
            var groupMallList = new List<MallModel>();
            var mallres = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new Mall.Service.ContractModel.GetGroupMallRequest() { GroupID = groupid });
            if (mallres.Code == 1)
            {
                var resultMallList = mallres.Data.List;
                foreach (IGrouping<long, Mall.Service.ContractModel.MallInfoSimpleModel> group in resultMallList.GroupBy(x => x.SubGroupID))
                {
                    subGroupList.Add(new GroupModel()
                    {
                        ID = group.Key,
                        Name = group.FirstOrDefault().SubGroupName
                    });

                }
                groupMallList = resultMallList.Select(item => new MallModel()
                {
                    ID = item.MallID,
                    Name = item.MallName,
                    SubGroupID = item.SubGroupID,
                    SubGroupName = item.SubGroupName
                }).ToList();
                return Json(new { success = true, data = new { data1 = subGroupList, data2 = groupMallList } });
            }
            else
            {
                return Json(new { success = true, data = new { data1 = subGroupList, data2 = groupMallList } });
            }

        }
        #endregion

        #region 商户搜索
        /// <summary>
        /// 营销产品搜索
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopList(long mallId, string name, int maxSelectSize = 10)
        {
            var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
            {
                MallID = mallId,
                Keyword = name,
                Count = 10,
                IsGetPromtion = false,
            });

            var retList = new List<ItemModel> { new ItemModel { id = "", name = "" } };
            if (shopListRes != null && shopListRes.Code == 1 && shopListRes.Data != null)
            {
                foreach (var shop in shopListRes.Data)
                {
                    retList.Add(new ItemModel
                    {
                        id = shop.ShopID.ToString(),
                        name = shop.ShopName,
                    });
                }
            }
            return Json(new
            {
                code = 1,
                data = retList
            });
        }
        #endregion

        #region 用户信息
        public async Task<ActionResult> CheckUserBonusAdd(string cardNoMobile, long mallId)
        {
            bool flag = false;
            string msg = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(cardNoMobile))
                {
                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = mallId,
                        CardNO = cardNoMobile,
                    });
                    if (mallcardRes.Code != 1)
                    {
                        mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                        {
                            MallID = mallId,
                            Mobile = cardNoMobile,
                        });
                    }
                    if (mallcardRes.Code != 1)
                    {
                        return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                    }
                    else
                    {
                        var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                        {
                            MallID = mallId,
                            UID = mallcardRes.Data.UID,
                        });
                        return Json(new
                        {
                            success = true,
                            cardID = mallcardRes.Data.ID,
                            bonus = mallcardRes.Data.Bonus,
                            userID = mallcardRes.Data.UID,
                            mallcardRes.Data.CardTitle,
                            mallcardRes.Data.Mobile,
                            mallCardID = mallcardRes.Data.ID,
                            mallcardRes.Data.CardNo,
                            CreateTime = mallcardRes.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            //ApplyTime = mallcardRes.Data.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            mallcardRes.Data.MallID,
                            UserName = userRes.Data != null ? userRes.Data.UserName : ""
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 业态
        /// <summary>
        /// 获取全部业态
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetAllCommercialTypeListAsync(long mallId)
        {
            var list = await CommercialTypeBusiness.Value.GetAllCommercialTypeListAsync(mallId);
            return JsonByJSONNET(list);
        }
        #endregion
    }

}