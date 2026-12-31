using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MeiTuanOP.Client.DataContracts;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Models;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.WebSite.Controllers;

[CheckMaint("MTDPtdhyt")]
[MallPermission]
public class MeituanController : BaseController
{
    private readonly MemberCardConfigRepo memberCardConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberCardConfigRepo>();
    private readonly MeiTuanMemberCardConfigRepo meiTuanMemberCardConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MeiTuanMemberCardConfigRepo>();

    /// <summary>
    /// 美团点评会员卡配置
    /// </summary>
    /// <param name="mallId"></param>
    /// <returns></returns>
    [CheckPermission(PermissionList.MeiTuanMemberCardConfig)]
    public async Task<ActionResult> MemberCardConfig(long? mallId)
    {
        if (mallId.HasValue && mallId.Value > 0)
        {
            ViewBag.MemberCardConfigs = await memberCardConfigRepo.GetList(mallId.Value);
            ViewBag.MeiTuanMemberCardConfig = await meiTuanMemberCardConfigRepo.GetByMallIdAsync(mallId.Value);
        }

        ViewBag.MallID = mallId;
        return View();
    }

    /// <summary>
    /// 美团点评会员卡配置（更新或新增）
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="spec"></param>
    /// <returns></returns>
    [CheckPermission(PermissionList.MeiTuanMemberCardConfigEdit)]
    public async Task<JsonResult> UpdateMemberCardConfig([FromQuery]long mallId, [FromBody] MeiTuanMemberCardConfigUpsertSpec spec)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(spec.MeiTuanPoiId))
            {
                return Json(new { success = false, err = "请填写 美团门店ID" });
            }

            if (string.IsNullOrWhiteSpace(spec.DianPingPoiId))
            {
                return Json(new { success = false, err = "请填写 点评门店ID" });
            }

            var longMeiTuanPoiId = long.Parse(spec.MeiTuanPoiId);
            var longDianPingPoiId = long.Parse(spec.DianPingPoiId);
            var meiTuanOpQueryResponse = await Mc.ClientUser.MeiTuanOP.Client.ApiClient.GetInstance.QueryPoiMappingAsync(new MeiTuanPoiMappingQueryRequest()
            {
                MallID = mallId,
                PoiIds = new List<long>
                {
                    longMeiTuanPoiId,
                    longDianPingPoiId
                }
            });
            if (meiTuanOpQueryResponse?.Code != 1 || meiTuanOpQueryResponse.Data == null)
            {
                return Json(new { success = false, err = "获取对应客户门店ID映射关系失败" });
            }

            // 获取美团门店的混淆ID
            var opMeiTuan = meiTuanOpQueryResponse.Data.FirstOrDefault(x => x.poiId == longMeiTuanPoiId);
            var opDianPing = meiTuanOpQueryResponse.Data.FirstOrDefault(x => x.poiId == longDianPingPoiId);
            if (opMeiTuan == null || opDianPing == null)
            {
                return Json(new { success = false, err = "获取对应客户门店ID映射关系结果异常" });
            }
            var opMeiTuanPoiId = opMeiTuan.opPoiId ?? string.Empty;
            var opDianPingPoiId = opDianPing.opPoiId ?? string.Empty;

            var meiTuanMemberCardConfig = await meiTuanMemberCardConfigRepo.GetByMallIdAsync(spec.MallID);
            if (meiTuanMemberCardConfig == null)
            {
                meiTuanMemberCardConfig = new MeiTuanMemberCardConfig
                {
                    MallID = spec.MallID,
                    IsEnabled = spec.IsEnabled,
                    IsEnablePointAuth= spec.IsEnablePointAuth,
                    // MeiTuanName = spec.MeiTuanName,
                    MeiTuanPoiId = spec.MeiTuanPoiId,
                    DianPingPoiId = spec.DianPingPoiId,
                    OpMeiTuanPoiId = opMeiTuanPoiId,
                    OpDianPingPoiId = opDianPingPoiId,
                    OpMeiTuanPoiIdErrMsg = opMeiTuan.errMsg ?? string.Empty,
                    OpDianPingPoiIdErrMsg = opDianPing.errMsg ?? string.Empty,
                    Creator = Identity.CMSUser.Name,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreatorID = Identity.CMSUser.ID
                };
                await meiTuanMemberCardConfigRepo.CreateAsync(meiTuanMemberCardConfig);
                return Json(new { success = true });
            }

            meiTuanMemberCardConfig.IsEnabled = spec.IsEnabled;
            meiTuanMemberCardConfig.IsEnablePointAuth = spec.IsEnablePointAuth;
            // meiTuanMemberCardConfig.MeiTuanName = spec.MeiTuanName;
            meiTuanMemberCardConfig.MeiTuanPoiId = spec.MeiTuanPoiId;
            meiTuanMemberCardConfig.DianPingPoiId = spec.DianPingPoiId;
            meiTuanMemberCardConfig.OpMeiTuanPoiId = opMeiTuanPoiId;
            meiTuanMemberCardConfig.OpDianPingPoiId = opDianPingPoiId;
            meiTuanMemberCardConfig.OpMeiTuanPoiIdErrMsg = opMeiTuan.errMsg ?? string.Empty;
            meiTuanMemberCardConfig.OpDianPingPoiIdErrMsg = opDianPing.errMsg ?? string.Empty;
            meiTuanMemberCardConfig.Updator = Identity.CMSUser.Name;
            meiTuanMemberCardConfig.UpdatorID = Identity.CMSUser.ID;
            meiTuanMemberCardConfig.UpdateTime = DateTime.Now;
            await meiTuanMemberCardConfigRepo.UpdateAsync(meiTuanMemberCardConfig);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, err = ex.Message });
        }
    }
}