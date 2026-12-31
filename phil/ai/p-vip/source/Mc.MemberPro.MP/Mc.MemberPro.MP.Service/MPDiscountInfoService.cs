using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.MemberPro.Business;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.MP.Config;
using Mc.MemberPro.ContractModel.MP.Order;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Entity.Orders;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Repository.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PDC = Mc.Park.DiscountService.ContractModel;
using PDCClinet = Mc.Park.DiscountService.Client.ServiceClient;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 券优惠service
    /// </summary>
    public class MPDiscountInfoService
    {
        #region 仓储        
        /// <summary>
        /// 券权益设置
        /// </summary>
        private readonly CouponRightsSetRepo couponRightsSetInfoRep;

        public MPDiscountInfoService(CouponRightsSetRepo couponRightsSetRepo)
        {
            this.couponRightsSetInfoRep = couponRightsSetRepo;
        }
        #endregion
        //

        /// <summary>
        /// 获取优惠首页配置数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<GetRightsSetResponse> GetDiscountSet(long mallID, string url)
        {
            GetRightsSetResponse res = new GetRightsSetResponse();
            res.Data = new List<RightsSetParam>();
            try
            {
                var couponConfigEn = await couponRightsSetInfoRep.GetModelByMallID(mallID);
                //此处IsOpen设置为true，默认有新的优惠规则设置为true。
                var discountInfo = await PDCClinet.GetInstance.GetDSInfo(new PDC.GetDiscountSettingListRequest() { MallID = mallID, BusiType = 5, IsOpen = false });
                if (discountInfo.Code == 1 && discountInfo.Data?.Count > 0)
                {
                    List<string> hasDel = new List<string>();
                    var dis = await PDCClinet.GetInstance.GetDiscountSettingList(new PDC.GetDiscountSettingListRequest()
                    {
                        MallID = mallID,
                        BusiType = 5,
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
                            var jumpUrl = string.IsNullOrEmpty(item.BackUrl) ? "" : item.BackUrl;
                            if (!string.IsNullOrEmpty(item.BackUrl) && item.BackUrl.ToLower().Equals("ppreferentialconfig/coupondeduction"))
                            {
                                jumpUrl = $"{url}PpreferentialConfig/CouponDeduction?mallID={mallID}&groupID=5";
                            }
                            res.Data.Add(new RightsSetParam()
                            {
                                ID = (couponConfigEn != null && couponConfigEn.ID > 0) ? couponConfigEn.ID : 0,
                                MallID = mallID,
                                RightName = item.DiscountName,
                                OrderRecord = item.OrderRecord,
                                TypeName = "商场优惠规则",
                                RightTypeName = item.IsStandard ? "标准规则" : "特制规则",
                                Status = (Status)item.Status,
                                Href = jumpUrl //!string.IsNullOrWhiteSpace(item.BackUrl) ? item.BackUrl : ""
                            });
                        }
                    });

                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = ex.Message;
                return res;
            }

            return res;

        }


        #region 设置券优惠规则
        /// <summary>
        /// 券优惠规则
        /// </summary>
        /// <param name="requestParam"></param>
        /// <param name="useId"></param>
        /// <param name="useName"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddCouponRightsSetAsync(CouponRightsSetParam requestParam, long useId, string useName)
        {
            ResponseModel result = new ResponseModel();
            var model = await couponRightsSetInfoRep.GetModelByMallID(requestParam.MallID);
            if (model == null)
            {
                var entity = Newtonsoft.Json.JsonConvert.DeserializeObject<CouponRightsSet>(Newtonsoft.Json.JsonConvert.SerializeObject(requestParam));

                entity.CreateTime = DateTime.Now;
                entity.Creator = useName;
                entity.CreatorID = useId;
                entity.Status = (int)Status.Normal;
                await couponRightsSetInfoRep.InsertModelAsync(entity);
            }
            else
            {
                model.CouponLimitType = requestParam.CouponLimitType;
                model.CouponUseNumber = requestParam.CouponUseNumber;
                model.CouponUseNumberEverytime = requestParam.CouponUseNumberEverytime;
                model.IsIntellegent = requestParam.IsIntellegent;
                model.Updator = useName;
                model.UpdatorID = useId;
                model.UpdateTime = DateTime.Now;
                await couponRightsSetInfoRep.ModifyModelAsync(model);
            }
            return result;
        }
        #endregion

        #region 查询券配置
        /// <summary>
        /// 查询商场券配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<CouponRightsSet> GetCouponConfig(long mallID)
        {
            return await couponRightsSetInfoRep.GetModelByMallID(mallID);
        }
        #endregion

        #region 设置
        /// <summary>
        /// 设置规则状态
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> SetDiscountSet(RightsSetParam item)
        {
            ResponseModel result = new ResponseModel();
            try
            {
                var DMRItemList = new List<PDC.DMRItem>();
                DMRItemList.Add(new PDC.DMRItem()
                {
                    OrderRecord = item.OrderRecord,
                    IsOpen = !(item.Status == Enum.Status.Normal)
                });
                var discountInfo = await PDCClinet.GetInstance.SetDSInfo(new PDC.SetDSInfoRequest()
                {
                    MallID = item.MallID,
                    BusiType = 5,
                    DMRItemList = DMRItemList
                });
                result.Code = discountInfo.Code;
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            result.Code = CodeEnum.Success.GetValue();
            return result;
        }
        #endregion


    }
}
