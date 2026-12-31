using Mc.ClientUser.Service.ContractModel;
//using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Business;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class EnterInfoController : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        // private static InterfaceConfigRepo configRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private static ParkingButtonDictRepo buttonRepo = RepositoryContainer.Resolve<ParkingButtonDictRepo>();
        private static ParkDemoInfoRepo parkDemoInfoRepo = RepositoryContainer.Resolve<ParkDemoInfoRepo>();
        private static ParkAuthConfigRepo parkAuthConfigRepo = RepositoryContainer.Resolve<ParkAuthConfigRepo>();
        private static ParkPurchaseBenefitsRepo parkPurchaseBenefitsRepo = RepositoryContainer.Resolve<ParkPurchaseBenefitsRepo>();
        private static VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        private static ParkOfflineDeductionTypesRepo parkOfflineDeductionTypesRepo = RepositoryContainer.Resolve<ParkOfflineDeductionTypesRepo>();
        private static ParkDiscountSettingDicRepo parkDiscountSettingDicRepo = RepositoryContainer.Resolve<ParkDiscountSettingDicRepo>();
        private static ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();
        private static ParkCouponWhiteListRepo parkCouponWhiteListRepo = RepositoryContainer.Resolve<ParkCouponWhiteListRepo>();
        private static EnterInfoRepo enterInfoRepo = RepositoryContainer.Resolve<EnterInfoRepo>();


        /// <summary>
        /// 入场记录查询
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }


        /// <summary>
        /// 入场记录视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkList)]
        public async Task<ActionResult> ListView(DateTime? startTime, DateTime? endTime,string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var enterInfoList = await enterInfoRepo.GetList(Identity.MallID, startTime, endTime, keyword, pageIndex, pageSize);
            var count = await enterInfoRepo.GetCount(Identity.MallID, startTime, endTime, keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.EnterInfoList = enterInfoList;
            ViewBag.pager = pager;

            return View();
        }

    }
}