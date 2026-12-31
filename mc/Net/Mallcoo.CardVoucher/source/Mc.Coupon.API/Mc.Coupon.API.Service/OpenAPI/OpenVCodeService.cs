using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI;
using Mc.Coupon.API.Repository;
using Mc.Coupon.API.Service.Rule;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.OpenAPI
{
    /// <summary>
    /// 开放平台 券码相关
    /// </summary>
    public class OpenVCodeService
    {
        #region GetInstance
        private static Lazy<OpenVCodeService> _lazy = new Lazy<OpenVCodeService>(() => { return new OpenVCodeService(); });
        public static OpenVCodeService GetInstance => _lazy.Value;
        private OpenVCodeService() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券管理-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 券模板 - 异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync RuleRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 第三方券管理-异步仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync TpVCodeRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>(); }
        }
        #endregion

        #region 上传第三方券码【第三方平台专用】
        /// <summary>
        /// 上传第三方券码
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <param name="ThirdPartyVCodeAddMaxCount">一次最多支持导入的券码数量</param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<ThirdVCodeBatchAddModel>> ThirdVCodeBatchAdd(ThirdVCodeBatchAddParam request, int ThirdPartyVCodeAddMaxCount)
        {
            var _param = Mc.Util.ModelConverter.ConvertObject<ThirdVCodeBatchAddParam, ContractModel.DTO.V1.Rule.ThirdVCodeBatchAddParam>(request);
            var rawResult = await ThirdPartyVCodeService.GetInstance.ThirdVCodeBatchAdd(_param, ThirdPartyVCodeAddMaxCount);
            OpenAPIResponse<ThirdVCodeBatchAddModel> result = Mc.Util.ModelConverter.ConvertObject<APIResponse<ContractModel.DTO.V1.Rule.ThirdVCodeBatchAddModel>
                , OpenAPIResponse<ThirdVCodeBatchAddModel>>(rawResult);

            return result;
        }
        #endregion

        #region 根据券码获取对应的券信息（本service内使用）
        /// <summary>
        /// 根据券码获取对应的券信息（private，本service内使用）【单张券】
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="vCode">券码</param>
        /// <returns></returns>
        internal async Task<CardVoucher.Entity.CardVoucherInfo> GetCVIInfo(long mid, string vCode)
        {
            var cvi = await CouponRepAsync.GetByVCodeAndMallID(mallid: mid, vcode: vCode);
            if (cvi == null)
            {
                var tpvc = await TpVCodeRepAsync.GetVCode(mid, vCode.Trim());
                if (tpvc == null)
                {
                    return null;
                }
                cvi = await CouponRepAsync.GetAsync(tpvc.CardVoucherInfoID);
            }
            return cvi;
        }

        /// <summary>
        /// 根据券码获取对应的券信息（兼容猫酷券和第三方券）【多张券】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vCodeList">集合</param>
        /// <returns></returns>
        internal async Task<List<CardVoucher.Entity.CardVoucherInfo>> GetCVIInfoList(long mallID, IEnumerable<string> vCodeList)
        {
            //注：先拿VCode集合去券表找，找不到的就表示可能是第三方券码，所以去第三方券码表找对应

            List<CardVoucher.Entity.CardVoucherInfo> cviList = await CouponRepAsync.GetListByVCodeAndMallID(mallID, vCodeList);
            if (cviList == null) { cviList = new List<CardVoucher.Entity.CardVoucherInfo>(); }

            List<string> tpVCodeList = new List<string>();

            if (cviList.Count < vCodeList.Count())
            {
                foreach (var vCode in vCodeList)
                {
                    if (cviList.FirstOrDefault(x => x.VCode == vCode) == null) { tpVCodeList.Add(vCode); }
                }
            }
            if (tpVCodeList.Count > 0)
            {
                List<CardVoucher.Entity.ThirdPartyVCode> tpvcList = await TpVCodeRepAsync.GetListVCodes(mallID, tpVCodeList);
                if (tpvcList != null && tpvcList.Count > 0)
                {
                    var tp_cviIDs = tpvcList.Select(m => m.CardVoucherInfoID).ToList();
                    List<CardVoucher.Entity.CardVoucherInfo> tp_cviList = await CouponRepAsync.GetListAsync(x => tp_cviIDs.Contains(x.ID));
                    if (tp_cviList != null && tp_cviList.Count > 0) { cviList.AddRange(tp_cviList); }
                }
            }
            return cviList;
        }

        #endregion

        #region 根据券码批量查询券状态【第三方平台专用】
        /// <summary>
        /// 根据券码批量查询券状态【第三方平台专用】
        /// </summary>
        /// <param name="request"></param>
        /// <param name="getBatchUseStateByVCodeMaxCount">每批次获取的最大数据量</param>
        /// <returns></returns>
        public async Task<OpenAPIResponse<List<GetBatchUseStateByVCodeModel>>> GetBatchUseStateByVCode(GetBatchUseStateByVCodeParam request
            , int getBatchUseStateByVCodeMaxCount)
        {
            OpenAPIResponse<List<GetBatchUseStateByVCodeModel>> response = new OpenAPIResponse<List<GetBatchUseStateByVCodeModel>>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.VCodeList == null || request.VCodeList.Count == 0)
            {
                response.Code = ClientCode.ClientCode_OpenAPI.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            //限制数量验证
            if (request.VCodeList.Count > getBatchUseStateByVCodeMaxCount)
            {
                response.Code = ClientCode.ClientCode_OpenAPI.DataOverflow;
                response.Message = string.Format("{0}[限制数量：{1}]", response.Code.Description(), getBatchUseStateByVCodeMaxCount);
                return response;
            }
            #endregion

            #region 获取券信息集合
            List<CardVoucher.Entity.CardVoucherInfo> couponList = await GetCVIInfoList(request.MallID, request.VCodeList);
            if (couponList == null || couponList.Count == 0)
            {
                response.Code = ClientCode.ClientCode_OpenAPI.DataIsNull;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 拼接结果集
            response.Data = new List<GetBatchUseStateByVCodeModel>(couponList.Count);
            foreach (var coupon in couponList)
            {
                #region vcode处理，兼容第三方code，保持跟接收的vcode一致
                string vcode = coupon.VCode;
                if (coupon.IsThirdVCode.HasValue && coupon.IsThirdVCode.Value)
                {
                    vcode = request.VCodeList.FirstOrDefault(x => x == coupon.VCode);
                    if (string.IsNullOrWhiteSpace(vcode))
                    {
                        vcode = request.VCodeList.FirstOrDefault(x => coupon.VCode.Contains(x));
                    }
                }
                #endregion

                response.Data.Add(new GetBatchUseStateByVCodeModel() { VCode = vcode, UseState = coupon.UseState });
            }
            #endregion

            response.Code = ClientCode.ClientCode_OpenAPI.Success;
            response.Message = response.Code.Description();
            return response;
        }
        #endregion
    }
}
