using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Repository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.WebSiteService
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    public class PQRTCodeService
    {
        #region 仓储

        private SmallTicketQrCodeRepo stQrCodeRepo = RepositoryContainer.Resolve<SmallTicketQrCodeRepo>();

        private SmallTicketQrCodeInfoRepo stQrCodeInfoRepo = RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepo>();

        #endregion
               

        #region 获取小票二维码信息
        /// <summary>
        /// 获取小票二维码信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetSTQRCodeInfoModel>> GetSTQrCodeInfo(GetSTQRCodeInfoParam request)
        {
            ResponseModel<GetSTQRCodeInfoModel> response = new ResponseModel<GetSTQRCodeInfoModel>() { Code = 1 };

            #region 数据验证
            //传入参数验证
            if (request == null || string.IsNullOrWhiteSpace(request.ID))
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }

            //获取小票二维码详情
            var stQrCodeInfo = await stQrCodeInfoRepo.GetInfo(request.MallID, request.ID);
            if (stQrCodeInfo == null)
            {
                //小票二维码不存在或已被使用
                response.Code = 613;
                response.Message = "数据不存在";
                return response;
            }

            //获取其对应的小票二维码规则
            var stQrCode = await stQrCodeRepo.GetInfo(request.MallID, stQrCodeInfo.SmallTicketQrCodeID, request.JumpType);
            if (stQrCode == null)
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }
            //小票二维码不能超过有效期
            if (stQrCode.EndTime < DateTime.Now)
            {
                response.Code = 617;
                response.Message = "已过期";
                return response;
            }
            #endregion

            response.Data = new GetSTQRCodeInfoModel()
            {
                EPCount = stQrCode.EPCount,
                ID = stQrCodeInfo.ID,
                SmallTicketQrCodeID = stQrCode.ID,
                JumpLink = stQrCode.JumpLink,
                JumpType = stQrCode.JumpType,
                Name = stQrCode.Name,
                Points = stQrCode.Points,
                ThirdPartyID = stQrCode.ThirdPartyID
            };
            return response;
        }
        #endregion

       
        #region 通过发券ID查询券模板信息
        /// <summary>
        /// 通过发券ID查询券模板信息
        /// </summary>
        /// 
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetPQRTCodeCouponInfoBySTQCIDModel>> GetCardVoucherRuleBySCIID(GetPQRTCodeCouponInfoBySTQCID request)
        {
            var result = new ResponseModel<GetPQRTCodeCouponInfoBySTQCIDModel>();

            #region 基础参数校验
            if (string.IsNullOrWhiteSpace(request.STQCID))
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 小票二维码
            //获取小票二维码详情
            var stqci = await stQrCodeInfoRepo.GetAsync(x => x.ID == request.STQCID, y => new { y.ID, y.ReceiveState, y.SmallTicketQrCodeID });
            if (stqci == null)
            {
                result.Code = 3;
                result.Message = "参数错误";
                return result;
            }

            if (stqci.ReceiveState == ReceiveState.Receive)
            {
                result.Code = 638;
                result.Message = "已经领取过";
                return result;
            }

            //获取小票二维码规则
            var stqc = await stQrCodeRepo.GetAsync(x => x.ID == stqci.SmallTicketQrCodeID, y => new { y.ID, y.PutInCouponManageID,y.ThirdPartyID });
            if (stqc == null)
            {
                result.Code =3;
                result.Message =  "数据异常，小票二维码信息查询失败!";
                return result;
            }
            #endregion

            var couponParam = new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDParam() { 
               RuleID= Convert.ToInt64(stqc.ThirdPartyID)
            };

            var couponResult =await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleDetailByIDAsync(couponParam);
            if(couponResult.Code!= Coupon.API.ClientCode.APIClientCode.Success || couponResult.Data==null)
            {
                result.Code = 3;
                result.Message = "券规则或投放信息不存在";
                return result;
            }

            var couponData = couponResult.Data;


            #region 拼接结果集
            var typeName = couponData.Type.Description().Substring(0, 1);

            var cvrbsciidm = new GetPQRTCodeCouponInfoBySTQCIDModel();
            cvrbsciidm.ConsumerHotline = couponData.ConsumerHotline;
            cvrbsciidm.ID = couponData.RuleID;
            cvrbsciidm.Name = couponData.Name;
            cvrbsciidm.PICMID = stqc.PutInCouponManageID;
            cvrbsciidm.Subtitle = couponData.Subtitle;
            cvrbsciidm.Type = (int)couponData.Type;
            cvrbsciidm.UseDesc = couponData.UseDesc;
            cvrbsciidm.Verification = (int)couponData.Verification;
            cvrbsciidm.TypeName = typeName == "优" ? "惠" : typeName;
            cvrbsciidm.PartTime = couponData.ValidityDateDesc; 
            cvrbsciidm.Desc = string.IsNullOrEmpty(couponData.Desc)?"": couponData.Desc;
            cvrbsciidm.ValidityPeriod = string.IsNullOrEmpty(couponData.ValidityDateDesc)?"": couponData.ValidityDateDesc;
            result.Code = 1;
            result.Message = "成功";
            result.Data = cvrbsciidm;
            #endregion

            return result;
        }
        #endregion


    }
}
