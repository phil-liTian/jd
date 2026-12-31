using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.Rule;
using Mc.HF.ContractModels;
using Mc.UniqueCode.Client;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.UpdateVcode
{
    /// <summary>
    /// Vcode null update
    /// </summary>
    public class UpdateVcodeService
    {
        #region GetInstance
        private static Lazy<UpdateVcodeService> lazy => new Lazy<UpdateVcodeService>(() => { return new UpdateVcodeService(); });
        private UpdateVcodeService() { }
        public static UpdateVcodeService GetInstance => lazy.Value;
        #endregion

        #region 初始化

        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }
        #endregion

        #region Vcode null 更新服务

        /// <summary>
        /// Vcode Null Update【Vcode更新服务使用】
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> CouponVcodeUpdate()
        {
            return await VcodeUpdate().ConfigureAwait(false);
        }

        /// <summary>
        /// Vcode update
        /// </summary>
        /// <returns></returns>
        private async Task<JobResponse<string>> VcodeUpdate()
        {
            var data = await cviRepAsync.GetVcodeIsNull().ConfigureAwait(false);
            if (data.Count == 0)
            {
                return JobResponse.Ok(null, "未找到需处理的券数据");
            }
            //减少变更券表数据的次数
            string batchNo = System.Guid.NewGuid().ToString("N");
            //await cviRepAsync.BatchVcodeIsNull(data.Select(x => x.ID).ToList()).ConfigureAwait(false);
            foreach (var cvi in data)
            {
                if (cvi.IsThirdVCode.HasValue && cvi.IsThirdVCode.Value)
                {
                    continue;
                }

                var uniqueData = await UniqueCodeAPIClient.GetInstance.GetUniqueCodeByIDsAsync(UCodeType.CouponSys, new List<long> { cvi.ID }, UniqueCode.ServiceModel.UCodeCategory.Num10);

                //判断是否请求成功
                if (uniqueData != null && uniqueData.Code == UniqueCode.Code.CodeEnum.Success && uniqueData.Data.ContainsKey(cvi.ID))
                {
                    //cvi.PlatformVCode = cvi.VCode = CouponBusiness.SynthetizeVCode(cvi.Type, ReturnData.Data.Trim(), cvr.ShowType);
                    cvi.PlatformVCode = cvi.VCode = CouponBusiness.SynthetizeVCode(cvi.Type, uniqueData.Data[cvi.ID].Trim(), Enum.CouponShowType.None);
                    cvi.CenterVCode = CouponBusiness.GetCenterVCode(cvi.VCode);
                    await cviRepAsync.SetVCode(cvi.ID, cvi.VCode, cvi.CenterVCode, batchNo).ConfigureAwait(false);
                }
            }

            return JobResponse.Ok(null, $"共处理 {data.Count} 条数据");
        }

        #endregion
    }
}
