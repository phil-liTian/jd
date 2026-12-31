using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.Repository.Itc;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.FrogPro;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.ITC;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class FrogProService
    {

        #region 核销券码验证
        /// <summary>
        /// 批量核销券码验证
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ResponseModel<CheckVCodeModel>> BatchCheckVCode(CheckVCodeRequest request)
        {
            ResponseModel<CheckVCodeModel> result = new ResponseModel<CheckVCodeModel>();

            if (string.IsNullOrWhiteSpace(request.VCode))
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Message = "券码有误！";
                return result;
            }
            if (request.ShopID <= 0)
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Message = "核销商户有误！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.FrogID))
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Message = "核销设备有误！";
                return result;
            }

            //调用卡券校验接口查询数据
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckVCode(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckVCodeParam()
            {
                MallID = request.MallID,
                VCode = request.VCode,
                ShopID = request.ShopID,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.FrogPro //青蛙设备渠道
            });
            if (CouponResult.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)//验证没有通过，直接返回给前台页面
            {
                result.Code = (int)CouponResult.Code;
                result.Message = CouponResult.Message;
                return result;
            }
            if (CouponResult.Data == null)
            {
                result.Code = (int)CouponResult.Code;
                result.Message = CouponResult.Message;
                return result;
            }

            result.Data = CouponResult.Data;
            result.Code = (int)CouponResult.Code;
            result.Message = CouponResult.Message;
            return result;
        }

        #endregion


        #region 批量核销 青蛙核销 固定核销人ID 
        /// <summary>
        /// 单券核销 青蛙核销 固定核销人ID 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ResponseModel<UseCouponModel>> BatchVerify(BatchVerifyRequest request)
        {
            var result = new ResponseModel<UseCouponModel>();
            if (string.IsNullOrWhiteSpace(request.VCode))
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Message = "券码有误！";
                return result;
            }
            if (request.ShopID <= 0)
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Message = "核销商户有误！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.FrogID))
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Message = "核销设备有误！";
                return result;
            }

            var couponInfoList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>() { new UseCoupon_Input() {
                    VCode = request.VCode
            } };
            var useResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
            {
                MallID = request.MallID,
                MallName = request.MallName,
                UseShopID = request.ShopID,
                UseShopName = request.UseShopName,
                IsAllSuccess = true,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.FrogPro,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                OperatorID = 1,
                OperatorName = request.FrogID,
                UseInfoList = couponInfoList,

            });

            result.Code = (int)useResult.Code;
            result.Message = useResult.Message;
            if (useResult.Data != null && useResult.Data.UseInfoList != null && useResult.Data.UseInfoList.Count > 0)
            {
                result.Message = useResult.Data.UseInfoList[0].CodeMsg;
            }
            //result.Data = useResult.Data;
            return result;

        }

        #endregion



        #region 已核销券明细列表
        public async Task<VerifyDetalListResponse> GetVerifyDetailList(GetUseDetailListRequest request)
        {

            VerifyDetalListResponse result = new VerifyDetalListResponse();
            if (request.ShopID <= 0)
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Message = "核销商户有误！";
                return result;
            }
            var useDetailResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetUseDetailListAsync(new Mc.Coupon.API.ContractModel.DTO.V1.Statistics.GetUseDetailListParam()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                VCode = request.VCode,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            });

            if (useDetailResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                useDetailResult.Data.GetUseDetailOutList.ForEach(e =>
                {
                    e.Mobile = EncodeMobile(e.Mobile);
                });
            }

            if (useDetailResult.Data != null && useDetailResult.Data.GetUseDetailOutList != null && useDetailResult.Data.GetUseDetailOutList.Count > 0)
            {
                result.Data = Mc.Util.ModelConverter.ConvertObject<List<Mc.Coupon.API.ContractModel.DTO.V1.Statistics.GetUseDetailList_Out>, List<GetUseDetailList_Out>>(useDetailResult.Data.GetUseDetailOutList);
            }
            result.Code = (int)useDetailResult.Code;
            result.Message = useDetailResult.Message;
            return result;
        }

        #endregion


        #region 核销券详情
        public async Task<ResponseModel<VerifyDetailModel>> GetVerifyDetail(GetUseDetailListRequest request)
        {
            ResponseModel<VerifyDetailModel> result = new ResponseModel<VerifyDetailModel>();
            result.Data = new VerifyDetailModel();


            var listByIDResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetListByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle.GetListByIDOrVCodeParam()
            {
                MallID = request.MallID,
                VCode = request.VCode,
            });
            if (listByIDResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && listByIDResult.Data != null && listByIDResult.Data.GetListByIDOrVCodeList != null && listByIDResult.Data.GetListByIDOrVCodeList.Count > 0)
            {
                result.Data.GetListByIDOrVCodeList = listByIDResult.Data.GetListByIDOrVCodeList;
            }

            var singleCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.QuerySingleCouponBasicMessage(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.QuerySingleCouponParam()
            {
                MallID = request.MallID,
                VCode = request.VCode,
            });
            if (singleCouponResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && singleCouponResult.Data != null)
            {
                result.Data.GetQuerySingleCoupon = singleCouponResult.Data;
            }

            if (listByIDResult.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success && singleCouponResult.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = 2;// APIClientCode.Failure;
                result.Data = null;
                result.Message = "接口调用失败";
            }
            else
            {
                string mobile = result.Data.GetQuerySingleCoupon.Mobile;
                //result.Data.GetQuerySingleCoupon.Mobile = mobile.Substring(0, 3) + "****" + mobile.Substring(7);
                result.Data.GetQuerySingleCoupon.Mobile = EncodeMobile(mobile);
                result.Message = singleCouponResult.Message;
            }

            return result;
        }

        #endregion



        #region 对手机号码进行遮盖
        /// <summary>
        /// 对手机号码进行遮盖
        /// </summary>
        /// <returns></returns>
        public static string EncodeMobile(string mobile)
        {
            string result = mobile;
            if (!string.IsNullOrEmpty(mobile) && System.Text.RegularExpressions.Regex.IsMatch(mobile, "^[0-9]{11}$"))
            {
                result = mobile.Substring(0, 3) + "****" + mobile.Substring(mobile.Length - 4, 4);
            }
            return result;
        }
        #endregion

    }
}
