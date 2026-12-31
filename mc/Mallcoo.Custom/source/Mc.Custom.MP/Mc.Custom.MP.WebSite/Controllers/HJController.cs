using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Discount;
using Mc.Custom.Entity.HJ;
using Mc.Custom.Entity.XC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository.HJ;
using Mc.Custom.MP.WebSite.Filters;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 荟聚定制
    /// </summary>
    public class HJController : BaseController<HJBusiness>
    {
        private static HJComponentsCustomRepository _ComponentsRepository => RepositoryContainer.Resolve<HJComponentsCustomRepository>();
        private static MLong_CustomRepostory<YJHJUnbindMallcard> YJHJUnbindMallcardResp => RepositoryContainer.Resolve<MLong_CustomRepostory<YJHJUnbindMallcard>>();

        [CheckPermission(Util.PermissionList.HJComponentsConfig)]
        public async Task<ActionResult> ComponentsConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var entity = await _ComponentsRepository.GetAsync(x => x.MallID == mallid);
            if (entity == null)
            {
                entity = new HJComponentsConfig();
                entity.MallID = mallid;
            }
            return View(entity);
        }
        #region 保存组件内容
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveComponentConfig(HJComponentsConfig sumbited)
        {
            var result = await SaveComponentConfigEntity(sumbited);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        public async Task<Tuple<bool, string>> SaveComponentConfigEntity(HJComponentsConfig entity)
        {
            try
            {
                if (entity.ID > 0)
                {
                    var fiter = HJComponentsCustomRepository.Filter.Where(d => d.ID == entity.ID);
                    var updateFilter = HJComponentsCustomRepository.Update
                        .Set(d => d.UpdateTime, DateTime.Now)
                        .Set(d => d.UpdatorID, Identity.CMSUser.ID)
                        .Set(d => d.Updator, Identity.CMSUser.Name)
                        .Set(d => d.MemberActivityList, entity.MemberActivityList)
                        .Set(d => d.WeekGoodChoiceList, entity.WeekGoodChoiceList);
                    await _ComponentsRepository.UpdateOneAsync(filter: fiter, update: updateFilter);
                }
                else
                {
                    entity.CreateTime = DateTime.Now;
                    entity.CreatorID = Identity.CMSUser.ID;
                    entity.Creator = Identity.CMSUser.Name;
                    await _ComponentsRepository.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }
        #endregion



        #region  荟聚服务组件
        [CheckPermission(Util.PermissionList.HJServiceConfig)]
        public async Task<ActionResult> HJServiceConfig(long mallid)
        {
            ViewBag.MallID = mallid;
            var entity = await _ComponentsRepository.GetAsync(x => x.MallID == mallid);
            if (entity == null)
            {
                entity = new HJComponentsConfig();
                entity.MallID = mallid;
            }
            return View(entity);
        }
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveHJServiceConfig(HJComponentsConfig sumbited)
        {
            if (sumbited.ID > 0)
            {
                var fiter = HJComponentsCustomRepository.Filter.Where(d => d.ID == sumbited.ID);
                var updateFilter = HJComponentsCustomRepository.Update
                    .Set(d => d.UpdateTime, DateTime.Now)
                    .Set(d => d.UpdatorID, Identity.CMSUser.ID)
                    .Set(d => d.Updator, Identity.CMSUser.Name)
                    .Set(d => d.HJServiceModule1, sumbited.HJServiceModule1)
                    .Set(d => d.HJServiceModule2, sumbited.HJServiceModule2)
                    .Set(d => d.HJServiceModule3, sumbited.HJServiceModule3)
                    .Set(d => d.HJServiceModule4, sumbited.HJServiceModule4)
                    .Set(d => d.HJServiceModule5, sumbited.HJServiceModule5)
                    .Set(d => d.HJServiceModule6, sumbited.HJServiceModule6);
                await _ComponentsRepository.UpdateOneAsync(filter: fiter, update: updateFilter);
            }
            else
            {
                sumbited.CreateTime = DateTime.Now;
                sumbited.CreatorID = Identity.CMSUser.ID;
                sumbited.Creator = Identity.CMSUser.Name;
                await _ComponentsRepository.InsertAsync(sumbited);
            }
            return Json(new { success = 1, err = string.Empty });
        }
        #endregion

        [CheckPermission(Util.PermissionList.UnbindMallcard)]
        public async Task<ActionResult> UnbindMallcard(long mallid = 10232)
        {
            ViewBag.Mallid = mallid;
            return View();
        }

        [CheckPermission(Util.PermissionList.UnbindMallcard)]
        public async Task<JsonResult> getUnbindCode(string mobile, long MallId)
        {
            if (MallId == 0)
            {
                MallId = Identity.MallID;
            }
            if (string.IsNullOrEmpty(mobile))
            {
                return Json(new { success = false, message = "手机号码不能为空" });
            }
            var mallcardData = await Mc.ClientUser.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                Mobile = mobile,
                MallID = MallId
            });
            if (mallcardData.Code == 1)
            {
                var userdata = await Mc.ClientUser.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = MallId,
                    Mobile = mobile
                });
                if (userdata.Code == 1)
                {
                    if (string.IsNullOrEmpty(userdata.Data.Remark20))
                    {
                        return Json(new { success = false, message = "该会员不是双会员" });
                    }
                    Random random = new Random();
                    char[] Numbers = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
                    string VCode = string.Empty;
                    var length = 5;
                    for (; length > 0; length--)
                    {
                        VCode += random.Next(Numbers.Length);
                    }
                    var parameters = new Dictionary<string, string>
                        {
                            { "VCode",VCode},
                        };

                    var entity = new YJHJUnbindMallcard()
                    {
                        MallCardNo = mallcardData.Data.CardNo,
                        MallID = MallId,
                        Mobile = mobile,
                        VCode = VCode,
                        YJCardNo = userdata.Data.Remark20,
                        CreateTime = DateTime.Now,
                        Creator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        Status = -1

                    };
                    var smsRes = SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
                    {
                        MallID = MallId,
                        Message = $"尊敬的会员您好，该验证码用于解绑宜家会员。请确保你同意解绑并在5分钟内将验证码提供给工作人员。您的验证码为：{VCode}",
                        Mobile = mobile,
                        SmsSendType = SmsHelper.SmsSendType.CheckCode,
                        Source = "宜家会员解绑"
                    });
                    //var smsRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    //{
                    //    MallId = (int)MallId,
                    //    Mobile = mobile,
                    //    Channel = MessageCenter.Protocol.MessageChannel.Mobile,
                    //    // 业务模块编号
                    //    BusinessModuleId = "YJHJUnBindMallcard",
                    //    // 节点编号
                    //    BusinessNodeId = "UnbindMallcard",
                    //    // 参数
                    //    Parameters = parameters,
                    //});
                    if (smsRes.Code ==1)
                    {
                        entity.Status = 0;
                        await YJHJUnbindMallcardResp.InsertAsync(entity);
                        return Json(new { success = true, message = "验证码发送成功" });
                    }
                    else
                    {
                        entity.Status = 2;
                        await YJHJUnbindMallcardResp.InsertAsync(entity);
                        return Json(new { success = false, message = smsRes.Message });
                    }
                }
                else
                {
                    return Json(new { success = false, message = userdata.Message });
                }
            }
            else
            {
                return Json(new { success = false, message = mallcardData .Message});
            }
        }

        [CheckPermission(Util.PermissionList.UnbindMallcard)]
        public async Task<JsonResult> UnbindMallCardOK(string mobile, long MallId, string VCode)
        {
            if (string.IsNullOrEmpty(mobile))
            {
                return Json(new { success = false, message = "手机号码不能为空" });
            }
            if (string.IsNullOrEmpty(VCode))
            {
                return Json(new { success = false, message = "验证码不能为空" });
            }
            var entity = await YJHJUnbindMallcardResp.GetAsync(x => x.MallID == MallId && x.Mobile == mobile && x.VCode == VCode && (x.Status == 0||x.Status==2));
            if (entity.CreateTime.AddMinutes(5) < DateTime.Now)
            {
                return Json(new { success = false, message = "验证码已过期" });
            }
            var result=await Mc.Custom.Client.APIClient.GetInstance.UnBingYJMemberCardOpen(new ClientApp.Service.ContractModel.YJHJ.BindUnBindYJMemberCardRequest
            {
                CardNo = entity.MallCardNo,
                Mallid = MallId
            });
            if (result.Code == 1)
            {
                entity.Status = 1;
                await YJHJUnbindMallcardResp.FindOneAndUpdateAsync(x => x.ID == entity.ID, entity);
                return Json(new { success = result.Data, message = result.Message });
            }
            return Json(new { success = false, message = result.Message });
        }
    }
}