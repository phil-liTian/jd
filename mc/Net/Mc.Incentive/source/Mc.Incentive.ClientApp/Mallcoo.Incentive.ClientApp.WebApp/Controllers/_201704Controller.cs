namespace Mc.Incentive.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 201704临时满赠
    /// </summary>
    public class _201704Controller : BaseController
    {
        //#region 初始化

        ///// <summary>
        ///// 临时满赠服务
        ///// </summary>
        //private static TempIncentiveService tiService = new TempIncentiveService();

        //#endregion

        ///// <summary>
        ///// 满赠
        ///// </summary>
        ///// <param name="PPRID">大POS盒子扫码积分记录ID</param>
        ///// <returns></returns>
        //[CheckLogin]
        //public async Task<ActionResult> Index(string PPRID)
        //{
        //    if (string.IsNullOrWhiteSpace(PPRID) || PPRID.Length != 24)
        //    {
        //        return GotoError("参数异常");
        //    }

        //    //判断是否为会员，且获得开卡或者绑卡时间
        //    var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
        //    {
        //        MallID = MallID,
        //        UserID = await GetUID()
        //    });

        //    if (mallCard.Code != 1)
        //    {
        //        ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(new LappResponse<InitIncentiveModel>() { Code = ClientCode.NotSatisfiedCondition, Message = ClientCode.NotSatisfiedCondition.Desc() });
        //        return View();
        //    }

        //    //判断当前会员是否为7日内新注册的
        //    var isNewUser = (DateTime.Now.Date - mallCard.Data.CreateTime.Date).Days <= 7;

        //    var result = await tiService.InitIncentive(new InitIncentiveParam()
        //    {
        //        MallID = MallID,
        //        PPRID = PPRID,
        //        UserID = await GetUID(),
        //        IsNewUser = isNewUser
        //    });

        //    ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(result);
        //    ViewBag.BodyClass = "bodyClass";
        //    return View();
        //}
    }
}