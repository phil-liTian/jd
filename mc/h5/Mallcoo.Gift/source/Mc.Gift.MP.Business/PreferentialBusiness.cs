using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using Mc.Gift.MP.WebSite.Areas.Gift.Models;
using Mc.Mall.Enum;
using Mc.Park.DiscountCore.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class PreferentialBusiness
    {
        #region 优惠核心
        private static CouponPreferentialRepo couponRightsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CouponPreferentialRepo>();
            }
        }
        /// <summary>
        /// 获取优惠首页配置数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public static async Task<Tuple<bool, List<RightsSetParam>,string> > GetDiscountSet(long mallID, string url)
        {
            var result = new List<RightsSetParam>();
            try
            {
                var couponConfigEn = await couponRightsRepo.GetModelByMallID(mallID);
                //此处IsOpen设置为true，默认有新的优惠规则设置为true。
                var discountInfo = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.GetDSInfo(new GetDiscountSettingListRequest() { MallID = mallID, BusiType = 4, IsOpen = false });
                if (discountInfo.Code == 1 && discountInfo.Data?.Count > 0)
                {
                    List<string> hasDel = new List<string>();
                    var dis = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.GetDiscountSettingList(new GetDiscountSettingListRequest()
                    {
                        MallID = mallID,
                        BusiType = 4,
                        BusiID = ""
                    });
                    if (dis.Code == 1 && dis.Data?.Count > 0)
                    {
                        var tempS = dis.Data.Where(x => !x.IsOpen).ToList();
                        if (tempS?.Count > 0)
                        {
                            hasDel = tempS.Select(x => x.OrderRecord).ToList();
                        }
                    }
                    discountInfo.Data.ForEach(item =>
                    {
                        if (!hasDel.Contains(item.OrderRecord))
                        {
                            if (!url.EndsWith("/"))
                            {
                                url += "/";
                            }
                            //var jumpUrl = $"{url}PpreferentialConfig/CouponDeduction?mallID={mallID}&groupID=1";
                            result.Add(new RightsSetParam()
                            {
                                ID = (couponConfigEn != null && couponConfigEn.ID > 0) ? couponConfigEn.ID : 0,
                                MallID = mallID,
                                RightName = item.DiscountName,
                                OrderRecord = item.OrderRecord,
                                TypeName = "商场优惠规则",
                                RightTypeName = item.IsStandard ? "标准规则" : "特制规则",
                                Status = (Mc.Mall.Enum.Status)item.Status,
                                Href = item.IsStandard?item.BackUrl.Replace("Preferential/CouponDeduction?groupID=1", "Preferential/CouponDeduction?groupID=3") : item.BackUrl
                            });
                        }
                    });

                }
            }
            catch (Exception ex)
            {
                return new Tuple<bool, List<RightsSetParam>, string>(false, result, ex.Message);
            }

            return new Tuple<bool, List<RightsSetParam>, string>(true,result,"");

        }
        #endregion
        #region  券规则优惠
        /// <summary>
        ///获取券信息
        /// </summary>
        /// <returns></returns>
        public static async Task<CouponPreferential> GetCouponRights(long mallID)
        {
            return await couponRightsRepo.GetModelByMallID(mallID);
        }
        /// <summary>
        /// 更新规则信息
        /// </summary>
        /// <param name="couponPreferential"></param>
        /// <param name="useId"></param>
        /// <param name="useName"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> updateCouponRightsSet(CouponPreferential couponPreferential, long useId, string useName) {

            var model = await couponRightsRepo.GetModelByMallID(couponPreferential.MallID);
            if (model == null)
            {
                couponPreferential.CreateTime = DateTime.Now;
                couponPreferential.Creator = useName;
                couponPreferential.CreatorID = useId;
                couponPreferential.Status = Status.Normal;
                await couponRightsRepo.InsertModel(couponPreferential);
            }
            else
            {
                model.CouponLimitType = couponPreferential.CouponLimitType;
                model.CouponUseNumber = couponPreferential.CouponUseNumber;
                model.CouponUseNumberEverytime = couponPreferential.CouponUseNumberEverytime;
                model.IsIntellegent = couponPreferential.IsIntellegent;
                model.Updator = useName;
                model.UpdatorID = useId;
                model.UpdateTime = DateTime.Now;
                model.DiscountName = couponPreferential.DiscountName;
                await couponRightsRepo.ModifyModel(model);
            }
            return new Tuple<bool, string>(true,"");
        }

        #endregion
    }
}
