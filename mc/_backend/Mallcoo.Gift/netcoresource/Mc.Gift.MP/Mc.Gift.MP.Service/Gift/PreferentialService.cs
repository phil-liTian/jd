using EmitMapper;
using Mc.Gift.Entity;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Preferential;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.Repository;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public class PreferentialService : BaseService
    {
        private CouponPreferentialRepo couponRightsRepo;
        public PreferentialService(CouponPreferentialRepo _couponRightsRepo)
        {
            couponRightsRepo = _couponRightsRepo;
        }
        /// <summary>
        /// 获取首页配置数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        public async Task<BaseResponse<List<RightsSetParam>>> GetPreferentialList(GetRightsSetRequest request, string url)
        {
            var result = new List<RightsSetParam>();
            try
            {
                var couponConfigEn = await couponRightsRepo.GetModelByMallID(request.MallID);
                //此处IsOpen设置为true，默认有新的优惠规则设置为true。
                var discountInfo = await Mc.DiscountCore.Client.ServiceClient.GetInstance.GetDSInfo(new GetDiscountSettingListRequest()
                {
                    MallID = request.MallID,
                    BusiType = 4,
                    IsOpen = false
                });
                if (discountInfo.Code == 1 && discountInfo.Data?.Count > 0)
                {
                    List<string> hasDel = new List<string>();
                    var dis = await Mc.DiscountCore.Client.ServiceClient.GetInstance.GetDiscountSettingList(new GetDiscountSettingListRequest()
                    {
                        MallID = request.MallID,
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
                                MallID = request.MallID,
                                RightName = item.DiscountName,
                                OrderRecord = item.OrderRecord,
                                TypeName = "商场优惠规则",
                                RightTypeName = item.IsStandard ? "标准规则" : "特制规则",
                                Status = (Mc.Mall.Enum.Status)item.Status,
                                Href = item.IsStandard ? item.BackUrl.Replace("Preferential/CouponDeduction?groupID=1", "Preferential/CouponDeduction?groupID=3") : item.BackUrl
                            });
                        }
                    });

                }
            }
            catch (Exception ex)
            {
                return new BaseResponse<List<RightsSetParam>>()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
            return new BaseResponse<List<RightsSetParam>>()
            {
                Data = result
            };
        }

        /// <summary>
        /// 设置开关
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse> SetDiscountSet(SetDiscountSetRequest request)
        {
            try
            {
                var DMRItemList = new List<DMRItem>();
                DMRItemList.Add(new DMRItem()
                {
                    OrderRecord = request.OrderRecord,
                    IsOpen = !(request.Status == Status.Normal)
                });
                var discountInfo = await Mc.DiscountCore.Client.ServiceClient.GetInstance.SetDSInfo(new SetDSInfoRequest()
                {
                    MallID = request.MallID,
                    BusiType = 4,
                    DMRItemList = DMRItemList
                });
                return new BaseResponse();
            }
            catch (Exception ex)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }

        }

        /// <summary>
        /// 券优惠核心配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<BaseResponse<CouponPreferentialModel>> CouponDeduction(BaseMallIDRequest request)
        {
            var couponModel = await couponRightsRepo.GetModelByMallID(request.MallID);
            if (couponModel == null)
            {
                couponModel = new CouponPreferential()
                {
                    MallID = request.MallID,
                    DiscountName = "券优惠"
                };
            }
            couponModel.DiscountName = "券优惠";
            return new BaseResponse<CouponPreferentialModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<CouponPreferential, CouponPreferentialModel>().Map(couponModel),
            };
        }

        /// <summary>
        /// 获取优惠配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<BaseResponse> EditCouponRightsSet(CouponPreferentialRequest request)
        {
            CouponPreferential couponPreferential = ObjectMapperManager.DefaultInstance.GetMapper<CouponPreferentialRequest, CouponPreferential>().Map(request);
            // 不管前端传什么都只有代金券
            couponPreferential.CouponType = 1;
            var model = await couponRightsRepo.GetModelByMallID(request.MallID);
            if (model == null)
            {
                couponPreferential.CreateTime = DateTime.Now;
                couponPreferential.Creator = CurrentUser.UserName;
                couponPreferential.CreatorID = CurrentUser.UserId;
                couponPreferential.Status = Status.Normal;
                await couponRightsRepo.InsertModel(couponPreferential);
            }
            else
            {
                model.CouponLimitType = couponPreferential.CouponLimitType;
                model.CouponUseNumber = couponPreferential.CouponUseNumber;
                model.CouponUseNumberEverytime = couponPreferential.CouponUseNumberEverytime;
                model.IsIntellegent = couponPreferential.IsIntellegent;
                model.Updator = CurrentUser.UserName;
                model.UpdatorID = CurrentUser.UserId;
                model.UpdateTime = DateTime.Now;
                model.DiscountName = couponPreferential.DiscountName;
                await couponRightsRepo.ModifyModel(model);
            }
            return new BaseResponse();
        }
    }
}
