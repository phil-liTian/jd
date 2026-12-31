using Mc.Custom.ClientApp.Service.ContractModel.GHHL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class GHHLController : BaseController
    {
        // GET: GHHL
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MemberTypeUp()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> UpdateMemberInfo()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            //获取用户信息
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = MallID,
                UID = uid
            });
            if (userInfo.Code != 1)
            {
                return RedirectLogin();
            }
            else
            {
                bool isLevel2 = false;
                var memberInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = MallID,
                    UserID = uid
                });
                if (memberInfo.Code == 1)
                {
                    isLevel2 = memberInfo.Data.CardLevel == ClientUser.Enum.CardLevel.Level2;
                    //if (memberInfo.Data.CardLevel == ClientUser.Enum.CardLevel.Level2)
                    //{
                    //    return RedirectToAction("MemberTypeUpSuccess");
                    //}
                }
                //查询是否有待审核申请
                var getResult = await Mc.Custom.Client.APIClient.GetInstance.GHHLMemberCardTypeUpGet(new MemberTypeUpRequest()
                {
                    MallID = MallID,
                    UID = uid
                });
                if (getResult.Code == 1 && getResult.Data != null)
                {
                    switch (getResult.Data.Status)
                    {
                        case MemberTypeUpStatus.WaitApprove:
                            return RedirectToAction("MemberTypeUpReceiptSuccess");
                        case MemberTypeUpStatus.Approving:
                            return RedirectToAction("MemberTypeUpReceiptSuccess");
                        case MemberTypeUpStatus.Approved:
                            return RedirectToAction("MemberTypeUpSuccess", new { isByReceipt = isLevel2 });
                    }
                }
                else if (isLevel2 == true)
                {
                    return RedirectToAction("MemberTypeUpSuccess");
                }

                //var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                //{
                //    MallID = MallID,
                //    UID = uid
                //});
                var userRequest = new UpdateMemberInfoRequest();

                userRequest.name = userInfo.Data.UserName;
                if (userInfo.Data.Gender_New.HasValue)
                {
                    switch (userInfo.Data.Gender_New.Value)
                    {
                        case Mall.Enum.GenderType.Female:
                            userRequest.gender = "女";
                            break;
                        case Mall.Enum.GenderType.Male:
                            userRequest.gender = "男";
                            break;
                        case Mall.Enum.GenderType.Unknown:
                            break;
                    }
                }
                userRequest.idtype = userInfo.Data.Remark6;
                userRequest.idno = userInfo.Data.Remark7;
                //if (userInfo.Data.Birthday.HasValue)
                //{
                //    userRequest.birthday = userInfo.Data.Birthday.Value.ToString("yyyy-MM-dd");
                //    userRequest.birthdayyear = userInfo.Data.Birthday.Value.Year.ToString();
                //    userRequest.birthdaymonth = userInfo.Data.Birthday.Value.Month.ToString();
                //}
                //使用单独生日年月
                userRequest.birthdayyear = userInfo.Data.Remark5;
                userRequest.birthdaymonth = userInfo.Data.Remark6;
                string _provincialAreas = userInfo.Data.ProvincialAreas + "";
                if (!string.IsNullOrWhiteSpace(_provincialAreas))
                {
                    dynamic cityInfo = JsonConvert.DeserializeObject(_provincialAreas);
                    userRequest.city = $"{cityInfo.Province} {cityInfo.City} {cityInfo.Districts}";
                    userRequest.cityCodes = $"{cityInfo.ProvinceID},{cityInfo.CityID},{cityInfo.DistrictsID}";
                }
                userRequest.email = userInfo.Data.Email;
                //if (userInfo.Data.Marital.HasValue)
                //{
                //    userRequest.marital = userInfo.Data.Marital == ClientUser.Enum.Marital.Married ? "已婚" : "未婚";
                //}
                switch (userInfo.Data.Marital)
                {
                    case ClientUser.Enum.Marital.Unmarried:
                        userRequest.marital = "未婚";
                        break;
                    case ClientUser.Enum.Marital.Married:
                        userRequest.marital = "已婚";
                        break;
                    case ClientUser.Enum.Marital.Secret:
                        userRequest.marital = "保密";
                        break;
                }
                //userRequest.marital = userInfo.Data.Remark3;
                //if (!string.IsNullOrWhiteSpace(userInfo.Data.Remark10) && !string.IsNullOrWhiteSpace(userInfo.Data.Remark9))
                //{
                //    if (userInfo.Data.Remark9 != "不适用" && userInfo.Data.Remark10 != "不适用")
                //    {
                //        userRequest.childbirthday = $"{userInfo.Data.Remark10.Substring(0, 4)}-{userInfo.Data.Remark9.TrimEnd(new[] { '月' })}";
                //    }
                //}
                userRequest.childbirthdayyear = userInfo.Data.Remark10;
                userRequest.childbirthdaymonth = userInfo.Data.Remark9;
                userRequest.likeevent = userInfo.Data.Remark2;
                userRequest.childparent = userInfo.Data.Remark8;

                //debug
                ViewBag.UID = uid;
                return View(userRequest);
            }
        }
        [HttpPost]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> UpdateMemberInfo(UpdateMemberInfoRequest request)
        {
            var uid = await GetUID();
            if ((uid) == 0)
            {
                return RedirectLogin();
            }
            var gender = request.gender == "女" ? Mall.Enum.GenderType.Female : Mall.Enum.GenderType.Male;
            var citys = request.city.Split(' ');
            var cityCodes = request.cityCodes.Split(',').Select(o => long.Parse(o)).ToArray();
            var cityObj = JsonConvert.SerializeObject(new { ProvinceID = cityCodes[0], CityID = cityCodes[1], DistrictsID = cityCodes[2], Province = citys[0], City = citys[1], Districts = citys[2] });
            if (!string.IsNullOrEmpty(request.birthdayyear) && !string.IsNullOrEmpty(request.birthdaymonth))
            {
                request.birthday = request.birthdayyear.Substring(0, 4) + "-" +
                    request.birthdaymonth.TrimEnd(new[] { '月' }).PadLeft(2, '0') + "-" + "01";
            }
            string childBirthdayYear = "不适用";
            string childBirthdayMonth = "不适用";
            //DateTime childBirthday;
            //if (DateTime.TryParse(request.childbirthday, out childBirthday))
            //{
            //    childBirthdayYear = childBirthday.Year + "年";
            //    if (childBirthday.Year <= 2006)
            //    {
            //        childBirthdayYear = "2006年及以前";
            //    }
            //    childBirthdayMonth = childBirthday.Month + "月";
            //}
            switch (request.marital)
            {
                case "未婚":
                    request.marital = "0";
                    break;
                case "已婚":
                    request.marital = "1";
                    break;
                case "保密":
                    request.marital = "2";
                    break;
            }
            int? hasChild = null;
            if (!string.IsNullOrWhiteSpace(request.childparent))
            {
                hasChild = 1;
            }
            var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
            {
                UserInfo = $"{{\"UserName\":\"{request.name}\",\"Gender\":\"{gender}\",\"Birthday\":\"{request.birthday}\",\"HasChildren\":\"{hasChild}\",\"Remark8\":\"{request.childparent}\",\"Remark5\":\"{request.birthdayyear}\",\"Remark6\":\"{request.birthdaymonth}\",\"Remark10\":\"{request.childbirthdayyear}\",\"ProvincialAreas\":{cityObj},\"Remark9\":\"{request.childbirthdaymonth}\",\"Remark11\":\"{request.childgender}\",\"Remark2\":\"{request.likeevent}\",\"Marital\":\"{request.marital}\",\"UpdateTime\":\"{DateTime.Now}\"}}",
                UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                {
                    MallID = MallID,
                    ID = uid,
                    BusinessSourceData = request.BusinessSourceData,
                     BusinessSourceID=request.BusinessSourceID
                }
            };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);
            if (userResponse.Code == 1)
            {
                return RedirectToAction("MemberTypeUpReceipt");
            }
            ViewBag.Msg = userResponse.Message;
            return View(request);
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MemberTypeUpReceipt()
        {
            return View();
        }
        [HttpPost]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> MemberTypeUpReceipt(string photos)
        {
            string msg = "";
            var uid = await GetUID();
            if ((uid) == 0)
            {
                return RedirectLogin();
            }
            var memberInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = MallID,
                UserID = uid
            });
            if (memberInfo.Code == 1)
            {
                if (!string.IsNullOrEmpty(photos))
                {
                    //var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                    //{
                    //    MallID = MallID,
                    //    UID = uid
                    //});
                    //var userRequest = new UpdateMemberInfoRequest();
                    //if (userInfo.Code == 1)
                    //{
                    //}
                    var result = await Mc.Custom.Client.APIClient.GetInstance.GHHLMemberCardTypeUpCreate(new MemberTypeUpCreateRequest() { MallID = MallID, UID = uid, CardNO = memberInfo.Data.CardNo, photos = photos.Split(',') });
                    if (result.Code == 1)
                    {
                        return RedirectToAction("MemberTypeUpReceiptSuccess");
                    }
                    else
                    {
                        msg = result.Message;
                    }
                }
                else
                {
                    msg = "请选择图片!";
                }
            }
            else
            {
                return RedirectLogin();
            }
            ViewBag.ErrMSG = msg;
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MemberTypeUpReceiptSuccess()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MemberTypeUpSuccess(bool isByReceipt = false)
        {
            ViewBag.IsByReceipt = isByReceipt;
            return View();
        }
    }
}