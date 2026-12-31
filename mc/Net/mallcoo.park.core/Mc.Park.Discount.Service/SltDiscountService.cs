using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 三里屯太古里 黑钻卡享受每次减免24小时->后台配置
    /// </summary>
    [ParameterCheck(false)]
    public class SltDiscountService : BaseDiscountService, IDiscountService
    {
        //DZMemberRightSetRepo dzMemberRightSetRepo = RepositoryContainer.Resolve<DZMemberRightSetRepo>();
        //DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public SltDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.Checked = true;
            string cardGrade = "黑钻卡";

            if (request == null || request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc() || request.CardTitle == Code.CodeEnum.Exception.GetDesc())
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = "";
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                result.Data.RightsList.Add(rm);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
            if (rightsSet == null || rightsSet.SltConfigSet == null)
            {
                result.Code = 0;
                result.Message = "未配置优惠规则";
                return result;
            }
            if (request.CardTitle != cardGrade)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc() + ":非" + cardGrade;
                return result;
            }
            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = request.UID.ToString() + DateTime.Now.ToString("yyyyMMddHHmmss");
            m.RightsType = rightsSet.SltConfigSet.AmountOffset > 0 ? 0 : 1;
            m.Amount = rightsSet.SltConfigSet.AmountOffset;
            m.Minutes = rightsSet.SltConfigSet.TimeOffset;
            m.RightsName = m.Amount > 0 ? $"黑钻卡会员停车享受{((decimal)m.Amount / 100.0m)}元免费" : $"黑钻卡会员停车享受首{m.Minutes}分钟免费";
            result.Data.RightsList.Add(m);

            //result.Data.Status = false;
            return result;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            return result;
        }

        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            return result;
        }
    }
}