using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Invite.MP.WebSite.Controllers;
using Mc.Invite.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Invite.MP.Controllers
{
    public class SubGetRuleInfoModel: GetRuleInfoModel
    {
        public string txtEnableTime
        {
            get { return EnableBeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "~" + EnableEndTime.ToString("yyyy-MM-dd HH:mm:ss"); }
        }
        public string txtShowTime
        {
            get { return ShowBeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "~" + ShowEndTime.ToString("yyyy-MM-dd HH:mm:ss"); }
        }
    }
    public class ManzengController : BaseController
    {
        // GET: Manzeng
        public ActionResult Index()
        {
            return View();
        }
        public async Task<ActionResult> ListView(long mallId, string name, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetRuleInfoListAsync(new GetRuleInfoListRequest()
            {
                MallID = mallId,
                Name = name,
                PageIndex = pageIndex,
                PageSize = pageSize
            });
            if (data == null || data.Code != Incentive.Service.Code.ServiceCode.Success || data.Data == null || data.Data.GetRuleInfoList == null || data.Data.GetRuleInfoList.Count <= 0)
            {
                return View(new List<SubGetRuleInfoModel>());
            }
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)data.Data.Count, jsFunc + "({0})");
            ViewBag.pager = pager;

            return View(data.Data.GetRuleInfoList.Select(x => new SubGetRuleInfoModel()
            {
                CalcuRuleDesc = x.CalcuRuleDesc,
                ShowEndTime = x.ShowEndTime,
                ShowBeginTime = x.ShowBeginTime,
                EnableEndTime = x.EnableEndTime,
                EnableBeginTime = x.EnableBeginTime,
                CalcuWayDesc = x.CalcuWayDesc,
                GetRuleAdvancedList = x.GetRuleAdvancedList,
                IBRID = x.IBRID,
                IBRName = x.IBRName,
                IsExtraChance = x.IsExtraChance,
                State = x.State,
            }));
        }
    }
}