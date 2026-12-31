using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class YunShanFuController : BaseController
    {
        #region 仓储
        
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 云闪付SNS卡模板配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AliPayMemberCardConfig)]
        public async Task<ActionResult> YSFMemberCardConfig(long mallId)
        {
            var memberConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallId && t.Status == Status.Normal,sortExp:t=>t.CardLevel,sortType:SortType.Ascending);
            if (memberConfigList != null && memberConfigList.Count > 0)
            {
                var memberConfigIDList= memberConfigList.Select(t => t.ID).ToList();
                var msnsList = await memberCardConfigSNSRepo.GetListAsync(x => x.MallID == mallId && memberConfigIDList.Contains(x.MemberCardConfigID)&& x.SNSType == SNSType.Yunshanfu);

                ViewBag.MemberCardConfigList = memberConfigList;
                ViewBag.MemberCardConfigSNSList = msnsList;
            }
            return View();
        }

        /// <summary>
        /// 云闪付SNS会员卡模板编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mccSnsDataList"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.AliPayMemberCardConfigEdit)]
        public async Task<JsonResult> DoEditYSFMemberCardConfig(long mallID, string mccSnsDataList)
        {
            try
            {
                if (string.IsNullOrEmpty(mccSnsDataList) || mccSnsDataList == "[]")
                {
                    return Json(new { success = true });
                }
                var mccSnsList = JsonConvert.DeserializeObject<List<Entity.MemberCardConfigSNS>>(mccSnsDataList, settings);
                if (mccSnsList == null || mccSnsList.Count == 0)
                {
                    return Json(new { success = true });
                }

                var mccList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (mccList == null || mccList.Count == 0)
                {
                    return Json(new { success = true });
                }

                List<Entity.MemberCardConfigSNS> newMccSnsList = new List<Entity.MemberCardConfigSNS>();
                foreach (var item in mccSnsList)
                {
                    if (item.ID == 0)
                    {
                        var mcc = mccList.FirstOrDefault(t => t.ID == item.MemberCardConfigID);
                        if (mcc == null)
                        {
                            continue;
                        }

                        newMccSnsList.Add(new Entity.MemberCardConfigSNS()
                        {
                            MallID = mallID,
                            SNSType = SNSType.Yunshanfu,
                            RefID = item.RefID,
                            MemberCardConfigID = mcc.ID,
                            BackgroundPictureUrl=item.BackgroundPictureUrl
                        });

                        continue;
                    }

                    await memberCardConfigSNSRepo.FindOneAndUpdateAsync(t => t.ID == item.ID && t.MallID == mallID,
                        MemberCardConfigSNSRepo.Update.Set(t => t.RefID, item.RefID)
                        .Set(t=>t.BackgroundPictureUrl,item.BackgroundPictureUrl));
                }

                //新增
                if (newMccSnsList?.Count > 0)
                {
                    await memberCardConfigSNSRepo.InsertBatchAsync(newMccSnsList);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }
    }
}