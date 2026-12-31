using Mc.ClientUser.Business.MallCardUpDeCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using MongoDB.Driver;

namespace Mc.ClientUser.Service.TaskService.MallCardUpDeTask
{
    public class MallCardDeService
    {
        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
            }
        }
        private static GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MallCardUpDeTaskRepo mallCardUpDeTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeTaskRepo>();
            }
        }
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo => RepositoryContainer.Resolve<MemberCardConfigRepo>();
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        /// <summary>
        /// 降级规则集合，内存中，每天更新一次，后台更新后次日生效
        /// </summary>
        private static List<GradeChangeRuleV2> gradeChangeRule_DeList;
        /// <summary>
        /// 商场开关配置集合
        /// </summary>
        private static List<MallCardSetting> mallCardSettingList;
        /// <summary>
        /// 同步时间
        /// </summary>
        public static DateTime updateTime = DateTime.Now.Date;

        /// <summary>
        /// 会员降级作业          
        /// </summary>
        /// <returns></returns>
        public static async Task MallCardDeJob()
        {
            //if (mallCardSettingList == null)
            //{
            //    mallCardSettingList = await mallCardSettingRepo.GetListAsync(t => t.IsThirdCRM == false && t.IsCardAutoDegrade == true);
            //    List<long> mallidlist = mallCardSettingList.Select(t => t.MallID).ToList();
            //    gradeChangeRule_DeList = await gradeChangeRuleV2Repo.GetListAsync(t => t.GradeType == GradeType.Degrade && t.Status == Status.Normal && mallidlist.Contains(t.MallID));
            //}
            //else if (updateTime.AddDays(1) <= DateTime.Now.Date)
            //{
            //    mallCardSettingList = await mallCardSettingRepo.GetListAsync(t => t.IsThirdCRM == false && t.IsCardAutoDegrade == true);
            //    List<long> mallidlist = mallCardSettingList.Select(t => t.MallID).ToList();
            //    gradeChangeRule_DeList = await gradeChangeRuleV2Repo.GetListAsync(t => t.GradeType == GradeType.Degrade && t.Status == Status.Normal && mallidlist.Contains(t.MallID));
            //    updateTime = DateTime.Now.Date;
            //}

            //mallCardSettingList = await mallCardSettingRepo.GetListAsync(t => t.IsThirdCRM == false && t.IsCardAutoDegrade == true&&t.CRMType!=2&&t.CRMType!=3&&t.CRMType!=4&&t.CRMType!=5);
            mallCardSettingList = await mallCardSettingRepo.GetListAsync(t => t.IsThirdCRM == false && t.IsCardAutoDegrade == true && t.CRMType == 1, includeFieldExp: t => new { t.MallID });
            if (mallCardSettingList == null || mallCardSettingList.Count == 0)
            {
                return;
            }
            List<long> mallidlist = mallCardSettingList.Select(t => t.MallID).ToList();
            var mallList = await mallRepo.GetListAsync(t => mallidlist.Contains(t.ID) && t.Status == Status.Normal, includeFieldExp: t => new { t.ID });
            if (mallList == null || mallList.Count == 0)
            {
                return;
            }
            mallidlist = mallList.Select(t => t.ID).ToList();
            gradeChangeRule_DeList = await gradeChangeRuleV2Repo.GetListAsync(t => t.GradeType == GradeType.Degrade && t.Status == Status.Normal && mallidlist.Contains(t.MallID));
            if (gradeChangeRule_DeList == null || gradeChangeRule_DeList.Count == 0)
            {
                return;
            }

            #region 降级条件一降到底修改，主要是给降级规则，等级做了排序，从最高等级降到最低的方式依次执行。
            List<long> mallidlist1 = gradeChangeRule_DeList.Select(t => t.MallID).ToList();
            List<MemberCardConfig> listMemberCardConfig = await memberCardConfigRepo.GetListAsync(g => mallidlist1.Contains(g.MallID.Value) && g.Status != Status.Deleted);
            var dicMemberCardConfig = listMemberCardConfig.ToDicMemberCardConfig();
            var gradeChangeRule_DeList2 = gradeChangeRule_DeList.ToGradechangeRuleAddCardLevel(dicMemberCardConfig);
            #endregion

            foreach (var gradechangerule in gradeChangeRule_DeList2)
            {
                await MallCardUpDeManager.MallCardDe(gradechangerule.GradechangeRule);
            }
        }
        /// <summary>
        /// 会员升级作业
        /// </summary>
        /// <returns></returns>
        public static async Task MallCardUpJob()
        {
            #region 升级暂时走及时触发
            /*
            var mcuplist = await mallCardUpDeQueueRepo.GetListAsync();
            foreach (var mcup in mcuplist.Select(t => new { UserID = t.UserID, MallID = t.MallID }).Distinct())
            {
                //触发升级
                await MallCardUpDeManager.MallCardUP(mcup.MallID, mcup.UserID);
                //删除词此条记录
                await mallCardUpDeQueueRepo.DeleteManyAsync(t => t.UserID == mcup.UserID && t.MallID == mcup.MallID);
            }
          * */
            #endregion
        }
    }

    #region 升降级规则实体加等级
    /// <summary>
    /// 升降级规则实体加等级
    /// </summary>
    public class GradechangeRuleAddCardLevel
    {
        public long ID { get; set; }
        public int CurrentMemberCardConfigIDLevel { get; set; }
        public int PositionMemberCardConfigIDLevel { get; set; }
        public GradeChangeRuleV2 GradechangeRule { get; set; }
    }
    #endregion

    #region GradechangeRuleAddCardLevelEx
    internal static class GradechangeRuleAddCardLevelEx
    {
        #region ToGradechangeRuleAddCardLevel
        /// <summary>
        /// ToGradechangeRuleAddCardLevel
        /// </summary>
        /// <param name="list"></param>
        /// <param name="dicMemberCardConfig"></param>
        /// <returns></returns>
        public static List<GradechangeRuleAddCardLevel> ToGradechangeRuleAddCardLevel(this List<GradeChangeRuleV2> list, Dictionary<long, MemberCardConfig> dicMemberCardConfig)
        {
            List<GradechangeRuleAddCardLevel> returnlist = new List<GradechangeRuleAddCardLevel>();

            if (list?.Count > 0)
            {
                foreach (GradeChangeRuleV2 gradeChangeRuleItem in list)
                {
                    if (dicMemberCardConfig.ContainsKey(gradeChangeRuleItem.CurrentMemberCardConfigID) &&
                        dicMemberCardConfig.ContainsKey(gradeChangeRuleItem.PositionMemberCardConfigID))
                    {
                        returnlist.Add(new GradechangeRuleAddCardLevel
                        {
                            ID = gradeChangeRuleItem.ID,
                            GradechangeRule = gradeChangeRuleItem,
                            CurrentMemberCardConfigIDLevel = dicMemberCardConfig[gradeChangeRuleItem.CurrentMemberCardConfigID].CardLevel.GetValue(),
                            PositionMemberCardConfigIDLevel = dicMemberCardConfig[gradeChangeRuleItem.PositionMemberCardConfigID].CardLevel.GetValue(),
                        });
                    }
                }
            }

            var returnlist1 = returnlist.OrderByDescending(o => o.CurrentMemberCardConfigIDLevel).ThenBy(t => t.PositionMemberCardConfigIDLevel).ToList();
            return returnlist1;
        }
        #endregion

        #region ToDicMemberCardConfig
        public static Dictionary<long, MemberCardConfig> ToDicMemberCardConfig(this List<MemberCardConfig> listMemberCardConfig)
        {
            Dictionary<long, MemberCardConfig> dic = new Dictionary<long, MemberCardConfig>();
            if (listMemberCardConfig?.Count > 0)
            {
                foreach (MemberCardConfig memberCardConfigItem in listMemberCardConfig)
                {
                    if (!dic.ContainsKey(memberCardConfigItem.ID))
                    {
                        dic.Add(memberCardConfigItem.ID, memberCardConfigItem);
                    }
                }
            }
            return dic;
        }
        #endregion

    }
    #endregion
}
