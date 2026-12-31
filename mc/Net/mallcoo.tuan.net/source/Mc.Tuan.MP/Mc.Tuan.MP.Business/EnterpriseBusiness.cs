using Mc.Mall.Enum;
using Mc.Tuan.AllClientService;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Repository;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.MP.Business
{
    public class EnterpriseBusiness
    {

        static Log _log = new Log("EnterpriseBusiness");

        private static EnterpriseConfigRepository EnterpriseConfigRep => GlobalAppContext.ServiceProvider.GetRequiredService<EnterpriseConfigRepository>();

        private static EnterpriseConfigRuleRepository EnterpriseConfigRuleRep => GlobalAppContext.ServiceProvider.GetRequiredService<EnterpriseConfigRuleRepository>();


        private static TuanRepository TuanRep => GlobalAppContext.ServiceProvider.GetRequiredService<TuanRepository>();

        /// <summary>
        /// 团购分类
        /// </summary>
        private static CategoryRepository CategoryRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CategoryRepository>(); }
        }


        private static EnterpriseServiceClient enterpriseServiceClient = EnterpriseServiceClient.GetInstance;


        /// <summary>
        /// 变更企业微信接口中的状态
        /// </summary>
        /// <param name="businessConfigId"></param>
        /// <param name="tuanIds"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> BusinessConfigUpdateStatus(long businessConfigId, List<long> tuanIds, long uid, string uname, int status)
        {
            var res = await enterpriseServiceClient.BusinessConfigUpdateStatus(new AllClientService.Entity.BusinessConfigUpdateStatusRequest
            {
                businessConfigId = businessConfigId,
                status = status,
                updator = uname,
                updatorId = uid,
                channelIdList = tuanIds
            });
            if (res.Code == 1 && res.Data.bizCode == 1)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 分页获取企微配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<EnterpriseConfig>, long>> GetConfigList(long mallID, string name, string type, int pageIndex, int pageSize)
        {
            var list = await EnterpriseConfigRep.GetList(mallID, name, type, pageIndex, pageSize);
            return list;
        }
        /// <summary>
        /// 改变配置状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeConfigStatus(long id, long uid, string uname, long mallId, Status status)
        {
            EnterpriseConfig config = await EnterpriseConfigRep.GetAsync(id);
            if (config == null || config.Status == Mall.Enum.Status.Deleted)
            {
                throw new Exception("该企微配置不存在或已被删除");
            }
            if (config.MallId != mallId)
            {
                throw new Exception(string.Format("该企微配置不属于商场[{0}]，删除失败", mallId));
            }
            config.Status = status;
            var res = await EnterpriseConfigRep.ChangeStatus(id, uname, uid, status);
            if (res)
            {
                //更改配置版本
                await EnterpriseConfigRep.UpdateConfigVersion(id);
                if (status == Status.Deleted)
                {
                    //删除配置规则
                    await EnterpriseConfigRuleRep.DeleteManyRule(id, mallId, uname, uid);
                }
            }
            return res;
        }

        /// <summary>
        /// 根据Id获取企微配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<EnterpriseConfig> GetConfigByID(long id)
        {
            return await EnterpriseConfigRep.GetAsync(id);
        }


        /// <summary>
        /// 获取企微配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<Tuple<EnterpriseConfig, List<TuanOffer>, List<Category>>> GetConcreteConfigByID(long mallID, long id)
        {
            EnterpriseConfig config = await EnterpriseConfigRep.GetAsync(id);
            //TuanActivityRule
            var ruleList = await EnterpriseConfigRuleRep.GetListById(mallID, id);
            List<TuanOffer> tuanList = new List<TuanOffer>();
            if (ruleList.Count > 0)
            {
                //获取团购Id列表
                var tuanIds = ruleList.Select(it => it.TuanId).Distinct().ToList();
                //获取团购列表
                tuanList = await TuanRep.GetTuanListByIds(tuanIds);
            }
            List<Category> categoryList = await CategoryRep.GetList(mallID);
            Tuple<EnterpriseConfig, List<TuanOffer>, List<Category>> res = new Tuple<EnterpriseConfig, List<TuanOffer>, List<Category>>(config, tuanList, categoryList);
            return res;
        }


        /// <summary>
        /// 获取配置规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<List<EnterpriseConfigRule>> GetRuleListByID(long mallID, long id)
        {
            return await EnterpriseConfigRuleRep.GetListById(mallID, id);
        }

        /// <summary>
        /// 插入企微配置
        /// </summary>
        /// <param name="activity"></param>
        /// <param name="activityRuleList"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> InsertConfig(EnterpriseConfig config, List<TuanGoodsStateSubmitModel> ruleList)
        {
            var tuanIdlist = ruleList.Select(it => it.TuanID).Distinct().ToList();
            await EnterpriseConfigRep.InsertAsync(config);
            if (config.ID > 0)
            {
                await InsertRule(config, ruleList);
            }

            return new Tuple<bool, string>(true, "保存成功");
        }

        /// <summary>
        /// 插入配置规则
        /// </summary>
        /// <param name="config"></param>
        /// <param name="ruleList"></param>
        /// <returns></returns>
        public static async Task InsertRule(EnterpriseConfig config, List<TuanGoodsStateSubmitModel> ruleList)
        {
            List<EnterpriseConfigRule> newRuleList = new List<EnterpriseConfigRule>();
            EnterpriseConfigRule rule;
            foreach (var ai in ruleList)
            {
                rule = new EnterpriseConfigRule();
                rule = new EnterpriseConfigRule();
                rule.MallId = config.MallId;
                rule.IsDel = false;
                rule.BusinessConfigId = config.ID;
                rule.CreateTime = DateTime.Now;
                rule.UpdateTime = DateTime.Now;
                rule.ShowBeginTime = config.ShowBeginTime;
                rule.ShowEndTime = config.ShowEndTime;
                rule.PeriodType = config.PeriodType;
                rule.UpdateID = config.UpdateID;
                rule.Updator = config.Updator;
                rule.TuanId = ai.TuanID;
                newRuleList.Add(rule);
            }
            if (newRuleList != null && newRuleList.Count > 0)
            {
                //插入新得规则
                await EnterpriseConfigRuleRep.InsertBatchAsync(newRuleList);
            }
        }

        /// <summary>
        /// 编辑企微配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="ruleList"></param>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> UpdateConfig(EnterpriseConfig config, List<TuanGoodsStateSubmitModel> ruleList)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();

            EnterpriseConfig u_config = await EnterpriseConfigRep.GetAsync(config.ID);
            if (u_config == null || u_config.Status == Status.Deleted)
            {
                throw new Exception("该企微配置不存在或已被删除");
            }
            if (config.MallId != u_config.MallId)
            {
                throw new Exception(string.Format("该企微配置属于商场[{0}]，保存失败", u_config.MallId));
            }

            if (u_config.Version != config.Extended.InitVersion)
            {
                throw new Exception("该企微配置信息已变更，请刷新页面");
            }

            u_config.Name = config.Name;
            u_config.UpdateTime = DateTime.Now;
            u_config.Version++;
            u_config.MainTitle = config.MainTitle;
            u_config.SubTitle = config.SubTitle;
            u_config.AllowShowPages = config.AllowShowPages;
            u_config.BusinessConfigId = config.BusinessConfigId;
            u_config.ShowBeginTime = config.ShowBeginTime;
            u_config.ShowEndTime = config.ShowEndTime;
            u_config.PeriodType = config.PeriodType;
            u_config.Type = config.Type;
            u_config.BusinessCode = config.BusinessCode;
            //更改营销活动
            await EnterpriseConfigRep.UpdateOneAsync(x => x.ID == u_config.ID, u_config);
            //删除配置规则
            await EnterpriseConfigRuleRep.DeleteManyRule(config.ID, config.MallId, config.Updator, config.UpdateID);
            //插入配置规则
            await InsertRule(config, ruleList);
            return dic;
        }

        /// <summary>
        /// 获取可供选择的团购
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<TuanOffer>, long, List<Category>>> GetCanSelectTuanList(long mallID, string type, long id, string name, int pageIndex, int pageSize)
        {
            var tuple = await TuanRep.GetTuanListByName(mallID, name, false, pageIndex, pageSize);
            List<Category> categoryList = await CategoryRep.GetList(mallID);
            Tuple<List<TuanOffer>, long, List<Category>> res = new Tuple<List<TuanOffer>, long, List<Category>>(tuple.Item1, tuple.Item2, categoryList);
            return res;
        }



        /// <summary>
        /// 判断规则是否已经存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanIdList"></param>
        /// <param name="configId"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> IsExistSameConfigRule(EnterpriseConfig config, List<long> tuanIdList)
        {

            //1.如果是指定团购
            if (config.Type == GoodsJoinType.SpecifyJoined)
            {
                // 一：判断是否存在指定团购长期有效得企微配置
                var tupleResult = await EnterpriseConfigRuleRep.IsExistLongTermRule(config, tuanIdList);
                if (tupleResult.Item1)
                {
                    //获取团购列表
                    var tuan = await TuanRep.GetAsync(tupleResult.Item2);
                    return new Tuple<bool, string>(true, $"团购【{tuan.Name ?? ""}】已参与相同时段得其他企微配置，请重新选择");
                }
                //指定日期,判断是否存在指定团购固定期限重合得配置
                //长期有效,判断是否存在指定团购是否存在固定期限得企微配置
                var tupleSameResult = await EnterpriseConfigRuleRep.IsExistSameRule(config, tuanIdList);
                if (tupleSameResult.Item1)
                {
                    //获取团购列表
                    var tuan = await TuanRep.GetAsync(tupleSameResult.Item2);
                    return new Tuple<bool, string>(true, $"团购【{tuan.Name ?? ""}】已参与相同时段得其他企微配置，请重新选择");
                }
            }
            else
            {
                //全部团购，长期有效得企微配置
                bool checkResult = await EnterpriseConfigRep.IsExistAllTuanLongTerm(config);
                if (checkResult)
                {
                    return new Tuple<bool, string>(true, "存在相同时段、相同团购的企微配置，请检查后重试");
                }
                //全部团购，是否存在固定期限得企微配置
                checkResult = await EnterpriseConfigRep.IsExistAllTuanSame(config);
                if (checkResult)
                {
                    return new Tuple<bool, string>(true, "存在相同时段、相同团购的企微配置，请检查后重试");
                }
            }
            return new Tuple<bool, string>(false, "");
        }


        /// <summary>
        /// 校验商场是否开通企微授权
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<bool> CheckMallAuthorize(long mallId)
        {
            var res = await enterpriseServiceClient.GetMallAuthorize(new AllClientService.Entity.BusinessConfigGetMallAuthorizeRequest
            {
                mallId = mallId
            });
            if (res.Code == 1 && res.Data.bizCode == 1)
            {
                return true;
            }
            return false;
        }
    }
}
