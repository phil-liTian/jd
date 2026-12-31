using Mc.ClientUser.Business;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    public static class MallService
    {
        #region 仓储
        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static GradeChangeRuleRepo gradeChangeRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleRepo>();
            }
        }

        private static GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }

        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }

        private static UserConsumeStaticByMonthRepo userConsumeStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserConsumeStaticByMonthRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }


        #endregion

        /// <summary>
        /// Get商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallGetResponse> GetMall(MallGetRequest request)
        {
            MallGetResponse res = new MallGetResponse();
            var mall = await mallrepo.GetAsync(x => x.ID == request.ID);



            if (mall != null)
            {
                try
                {
                    var mallcmodel = ModelConverter.ConvertObject<Mc.Mall.Entity.Mall, MallCModel>(mall);
                    res.Data = mallcmodel;
                }
                catch (Exception)
                {
                    res.Code = CodeEnum.Error.GetValue();
                    res.Message = CodeEnum.Error.GetDesc();
                }
            }
            else
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
            }
            return res;

        }
        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GradeChangeRuleCModelResponse> GetGradeChangeRuleList(GradeChangeRuleCModelRequest request)
        {
            GradeChangeRuleCModelResponse res = new GradeChangeRuleCModelResponse();
            res.Data = new List<GradeChangeRuleCModel>();


            var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == request.MallID, t => new { t.ID, t.Title, t.CardLevel });


            var rulelist = await gradeChangeRuleRepo.GetListAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (rulelist != null && rulelist.Count > 0)
            {
                rulelist.ForEach((t) =>
                {
                    var cardcurr = cardconfiglist.Where(s => s.ID == t.CurrentMemberCardConfigID).FirstOrDefault();
                    var cardposi = cardconfiglist.Where(s => s.ID == t.PositionMemberCardConfigID).FirstOrDefault();
                    res.Data.Add(new GradeChangeRuleCModel()
                    {
                        BonusCondition = t.BonusCondition,
                        CurrentMemberCardConfigID = t.CurrentMemberCardConfigID,
                        DeGradeCondition = t.DeGradeCondition,
                        DeGradeTimeCondition = t.DeGradeTimeCondition,
                        GradeType = t.GradeType,
                        MallID = t.MallID,
                        PositionMemberCardConfigID = t.PositionMemberCardConfigID,
                        UpGradeCondition = t.UpGradeCondition,
                        UpGradeTimeCondition = t.UpGradeTimeCondition,
                        CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
                        PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
                        PositionCardLevel = cardposi.CardLevel
                    });
                });
            }
            return res;
        }
        /// <summary>
        /// 商场熔断
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> BlowMall(BlowMallRequest request)
        {
            ResponseModel res = new ResponseModel();
            if(request==null || request.MallID<=0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            await BlowMallCache.Instance.BlowMall(request.MallID);
            return res;
        }
        /// <summary>
        /// 商场熔断恢复
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CancleBlowMall(BlowMallRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            await BlowMallCache.Instance.CancleBlowMall(request.MallID);
            return res;
        }
    }
}
