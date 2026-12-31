using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.YouFang;
using Mc.Custom.Enum.Common;
using Mc.Custom.Enum.YouFang;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.YouFang
{
    public class YouFangService : BaseBusiness
    {
        Mc.ClientUser.Service.Client.APIClient userclient = Mc.ClientUser.Service.Client.APIClient.GetInstance;
        private MLong_CustomRepostory<YFModifyBonusLog> YFModifyBonus => RepositoryContainer.Resolve<MLong_CustomRepostory<YFModifyBonusLog>>();
        private MLong_CustomRepostory<YFConsumeBonusConfigure> YFConsumeBonusConfigureRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<YFConsumeBonusConfigure>>();
        private MLong_CustomRepostory<YFConsumeBonusActivityConfigure> YFConsumeBonusActivityConfigureRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<YFConsumeBonusActivityConfigure>>();
        private bool IsMobile(string value)
        {
            if (Regex.IsMatch(value, @"^1\d{10}$"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="tab"></param>
        /// <param name="operatingName"></param>
        /// <returns></returns>
        public async Task<Tuple<int, string>> ModifyBonus(long mallid, DataTable tab, string operatingName)
        {
            ConcurrentBag<YFModifyBonusLog> logs = new ConcurrentBag<YFModifyBonusLog>();
            StringBuilder message = new StringBuilder();
            if (!tab.Columns.Contains("手机号") || !tab.Columns.Contains("积分"))
            {
                return new Tuple<int, string>(0, "请按模板格式导入数据！");
            }
            if (tab.Rows.Count == 0)
            {
                return new Tuple<int, string>(0, "请确保excel中至少有一条数据！");
            }
            if (tab.Rows.Count > 500)
            {
                return new Tuple<int, string>(0, "单次最多导入500条数据！");
            }
            int index = 0;
            List<Task> allTask = new List<Task>();
            List<string> mobiles = new List<string>();
            foreach (DataRow dr in tab.Rows)
            {
                index++;
                int thenIndex = index;
                allTask.Add(Task.Run(async () =>
                {
                    string mobile = dr[0].ToString();
                    string bonus = dr[1].ToString();
                    try
                    {
                        if (string.IsNullOrEmpty(mobile))
                        {
                            logs.Add(new YFModifyBonusLog() { MallID = mallid, Mobile = mobile, IsSuc = false, Exception = $"第{thenIndex}行手机号码为空" });
                            return;
                        }
                        if (!IsMobile(mobile))
                        {
                            logs.Add(new YFModifyBonusLog() { MallID = mallid, Mobile = mobile, IsSuc = false, Exception = $"第{thenIndex}行,{mobile}手机号格式错误" });
                            return;
                        }
                        if (string.IsNullOrEmpty(bonus))
                        {
                            logs.Add(new YFModifyBonusLog() { MallID = mallid, Mobile = mobile, IsSuc = false, Exception = $"第{thenIndex}行积分值为空" });
                            return;
                        }
                        if (ToDouble(bonus) == 0)
                        {
                            logs.Add(new YFModifyBonusLog() { MallID = mallid, Mobile = mobile, IsSuc = false, Exception = $"第{thenIndex}行变动的积分为0" });
                            return;
                        }
                        if (mobiles.Contains(mobile))
                        {
                            logs.Add(new YFModifyBonusLog() { MallID = mallid, Mobile = mobile, IsSuc = false, Exception = $"第{thenIndex}行{mobile}重复" });
                            return;
                        }
                        else
                        {
                            mobiles.Add(mobile);
                        }
                        var log = new YFModifyBonusLog() { MallID = mallid, Mobile = mobile, ModifyBonus = ToDouble(bonus) };
                        await ModifyMallCardBonus(log);
                        logs.Add(log);
                    }
                    catch (Exception ex)
                    {
                        logs.Add(new YFModifyBonusLog() { MallID = mallid, Mobile = mobile, IsSuc = false, Exception = ex.Message });
                    }
                }));
            }
            Task.WaitAll(allTask.ToArray());

            if (logs.Count > 0)
            {
                Parallel.ForEach(logs, log =>
                {
                    log = DefaultVal<YFModifyBonusLog>(log);
                });
                await YFModifyBonus.InsertBatchAsync(logs);
            }
            return new Tuple<int, string>(1, "执行完成！");

        }

        private async Task ModifyMallCardBonus(YFModifyBonusLog log)
        {
            // 查询会员信息
            var mallcard = await userclient.GetMallCardAsync(new MallCardGetRequest()
            {
                Mobile = log.Mobile,
                MallID = log.MallID,
                ISRealBonus = true
            });
            if (mallcard.Code == 1)
            {
                var modifyVipBonus = await userclient.ModifyVipBonusAsync(new BonusPostRequest()
                {
                    MallID = log.MallID,
                    UserID = mallcard.Data.UID,
                    //业务唯一单号
                    RefID = $"yf{mallcard.Data.UID}{log.ModifyBonus}{DateTime.Now.ToString("yyyyMMddHHmmssfff")}",
                    BonusTime = DateTime.Now,
                    BonusAction = ClientUser.Enum.BonusAction.Manual,
                    Bonus = log.ModifyBonus,
                    Reason = "积分批量调整"
                });
                log.UserID = mallcard.Data.UID;
                log.CardNo = mallcard.Data.RefID;
                log.IsSuc = modifyVipBonus.Code == 1;
                log.Exception = modifyVipBonus.Message;
                log.Bonus = mallcard.Data.Bonus;
                log.CurrentBonus = log.Bonus + log.ModifyBonus;
            }
            else
            {
                log.Exception = mallcard.Message;
                log.IsSuc = false;
            }

        }

        public static double ToDouble(object d)
        {
            double t = 0;
            if (d != null && double.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0;
        }

        public async Task<Tuple<List<YFModifyBonusLog>, long>> GetTupleModifyBonusLogAsync(long mallid, string mobile, string creator, DateTime? startTime, DateTime? endTime, bool? isSuc, int pageIndex, int pageSize)
        {
            return await GetTuple(mallid, mobile, creator, startTime, endTime, isSuc, pageIndex, pageSize);
        }

        private async Task<Tuple<List<YFModifyBonusLog>, long>> GetTuple(long mallid, string mobile, string creator, DateTime? startTime, DateTime? endTime, bool? isSuc, int pageIndex, int pageSize)
        {
            List<FilterDefinition<YFModifyBonusLog>> filterList = new List<FilterDefinition<YFModifyBonusLog>>();
            filterList.Add(MLong_CustomRepostory<YFModifyBonusLog>.Filter.Eq(x => x.MallID, mallid));
            filterList.Add(MLong_CustomRepostory<YFModifyBonusLog>.Filter.Eq(x => x.IsDel, false));
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(MLong_CustomRepostory<YFModifyBonusLog>.Filter.Where(x => x.Mobile.Equals(mobile)));
            }
            if (!string.IsNullOrEmpty(creator))
            {
                filterList.Add(MLong_CustomRepostory<YFModifyBonusLog>.Filter.Where(x => x.Creator.Equals(creator)));
            }
            if (isSuc.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFModifyBonusLog>.Filter.Where(x => x.IsSuc == isSuc));
            }
            if (startTime.HasValue && endTime.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFModifyBonusLog>.Filter.Where(x => x.CreateTime >= startTime.Value && x.CreateTime <= endTime.Value));
            }
            var filter = MLong_CustomRepostory<YFModifyBonusLog>.Filter.And(filterList);
            return await YFModifyBonus.TupleList(filter, MLong_CustomRepostory<YFModifyBonusLog>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }

        public async Task<List<ShopInfo>> GetShops(long mallID)
        {
            List<ShopInfo> shops = new List<ShopInfo>();
            var configures = await YFConsumeBonusConfigureRepostory.GetListAsync(s => s.MallID == mallID && s.Status == Enum.Common.Status.Normal);
            if (configures == null)
            {
                return shops;
            }
            configures.ForEach(s => shops.AddRange(s.Shops));
            return shops;
        }

        public async Task<List<CommercialConfigure>> GetCommercials(long mallID)
        {
            List<CommercialConfigure> commercials = new List<CommercialConfigure>();
            var configures = await YFConsumeBonusConfigureRepostory.GetListAsync(s => s.MallID == mallID && s.Status == Enum.Common.Status.Normal);
            if (configures == null)
            {
                return commercials;
            }
            configures.ForEach(s => commercials.AddRange(s.Commercials));
            return commercials;
        }

        public async Task<List<ShopInfo>> GetActivityShops(long mallID)
        {
            List<ShopInfo> shops = new List<ShopInfo>();
            var configures = await YFConsumeBonusActivityConfigureRepostory.GetListAsync(s => s.MallID == mallID && s.Status == Enum.Common.Status.Normal);
            if (configures == null)
            {
                return shops;
            }
            configures.ForEach(s => shops.AddRange(s.Shops));
            return shops;
        }

        public async Task<List<CommercialConfigure>> GetCommercialsActivity(long mallID)
        {
            List<CommercialConfigure> commercials = new List<CommercialConfigure>();
            var configures = await YFConsumeBonusActivityConfigureRepostory.GetListAsync(s => s.MallID == mallID && s.Status == Enum.Common.Status.Normal);
            if (configures == null)
            {
                return commercials;
            }
            configures.ForEach(s => commercials.AddRange(s.Commercials));
            return commercials;
        }

        public async Task<List<MemberCardConfigure>> GetMemberCardConfigures(long mallID, ConfigureTypeEnum? configureType, long Id)
        {
            List<MemberCardConfigure> cardConfigures = new List<MemberCardConfigure>();
            List<YFConsumeBonusConfigure> configures = new List<YFConsumeBonusConfigure>();
            if (configureType == ConfigureTypeEnum.Mall)
            {
                configures = await YFConsumeBonusConfigureRepostory.GetListAsync(s => s.MallID == mallID && s.Status != Enum.Common.Status.Delete);
                if (Id == 0)
                {
                    configures = configures.Where(s => s.ConfigureType == configureType).ToList();
                }
                else
                {
                    configures = configures.Where(s => s.ConfigureType == configureType && s.ID != Id).ToList();
                }
            }
            if (configures == null)
            {
                return cardConfigures;
            }
            configures.ForEach(s => cardConfigures.AddRange(s.CardConfigures));
            return cardConfigures;
        }

        public async Task<List<MemberCardConfigure>> GetMemberCardConfiguresActivity(long mallID, ConfigureTypeEnum? configureType, long Id)
        {
            List<MemberCardConfigure> cardConfigures = new List<MemberCardConfigure>();
            List<YFConsumeBonusActivityConfigure> configures = new List<YFConsumeBonusActivityConfigure>();
            if (configureType == ConfigureTypeEnum.Mall)
            {
                configures = await YFConsumeBonusActivityConfigureRepostory.GetListAsync(s => s.MallID == mallID && s.Status != Enum.Common.Status.Delete);
                if (Id == 0)
                {
                    configures = configures.Where(s => s.ConfigureType == configureType).ToList();
                }
                else
                {
                    configures = configures.Where(s => s.ConfigureType == configureType && s.ID != Id).ToList();
                }
            }
            if (configures == null)
            {
                return cardConfigures;
            }
            configures.ForEach(s => cardConfigures.AddRange(s.CardConfigures));
            return cardConfigures;
        }

        private static AutoIncrementedRepository autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        public async Task CreateConsumeBonusConfigure(YFConsumeBonusConfigure configure)
        {
            configure.Identifier = await autoIncrementedRepo.GetSerialNumberWidthMallID("YFConsumeBonusConfigure", "Identifier", configure.MallID, 1, 1);
            configure.CreateTime = DateTime.Now;
            configure.UpdateTime = DateTime.Now;
            configure.Status = Enum.Common.Status.Normal;
            await YFConsumeBonusConfigureRepostory.InsertAsync(configure);
        }

        public async Task UpdateConsumeBonusConfigure(YFConsumeBonusConfigure configure)
        {
            configure.UpdateTime = DateTime.Now;
            await YFConsumeBonusConfigureRepostory.UpdateOneAsync(s => s.ID == configure.ID, configure);
        }

        public async Task UpdateStatusConsumeBonusConfigure(long id, Enum.Common.Status status, string name, long Id)
        {
            await YFConsumeBonusConfigureRepostory.FindOneAndUpdateAsync(s => s.ID == id, f => f.Set(x => x.Status, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, name).Set(x => x.ID, id));
        }

        public async Task<YFConsumeBonusConfigure> GetConsumeBonusConfigure(long Id)
        {
            return await YFConsumeBonusConfigureRepostory.GetAsync(s => s.ID == Id);
        }

        public async Task CreateConsumeBonusActivityConfigure(YFConsumeBonusActivityConfigure configure)
        {
            configure.Identifier = await autoIncrementedRepo.GetSerialNumberWidthMallID("YFConsumeBonusConfigure", "Identifier", configure.MallID, 1, 1);
            configure.CreateTime = DateTime.Now;
            configure.UpdateTime = DateTime.Now;
            configure.Status = Enum.Common.Status.Normal;
            await YFConsumeBonusActivityConfigureRepostory.InsertAsync(configure);
        }

        public async Task UpdateConsumeBonusActivityConfigure(YFConsumeBonusActivityConfigure configure)
        {
            configure.UpdateTime = DateTime.Now;
            await YFConsumeBonusActivityConfigureRepostory.UpdateOneAsync(s => s.ID == configure.ID, configure);
        }

        public async Task UpdateStatusConsumeBonusActivityConfigure(long id, Enum.Common.Status status)
        {
            await YFConsumeBonusActivityConfigureRepostory.FindOneAndUpdateAsync(s => s.ID == id, f => f.Set(x => x.Status, status));
        }

        public async Task<YFConsumeBonusActivityConfigure> GetConsumeBonusActivityConfigure(long Id)
        {
            return await YFConsumeBonusActivityConfigureRepostory.GetAsync(s => s.ID == Id);
        }

        private async Task<Tuple<List<YFConsumeBonusConfigure>, long>> GetConsumeBonusConfigureTuple(long mallid, ConfigureTypeEnum? configureType, long? cardConfigure, long? commercial, long? shop, string ruleName, string identifier, Status? status, int pageIndex, int pageSize)
        {
            List<FilterDefinition<YFConsumeBonusConfigure>> filterList = new List<FilterDefinition<YFConsumeBonusConfigure>>
            {
                MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Eq(x => x.MallID, mallid),
                MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Eq(x => x.IsDel, false)
            };
            if (configureType.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.ConfigureType == configureType.Value));
            }
            if (cardConfigure.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.CardConfigures.Any(s => s.ID == cardConfigure.Value)));
            }
            if (commercial.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.Commercials.Any(s => s.ID == commercial)));
            }
            if (shop.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.Shops.Any(s => s.ShopID == shop.Value)));
            }
            if (status.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.Status == status.Value));
            }
            else
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.Status != Status.Delete));
            }
            if (!string.IsNullOrWhiteSpace(ruleName))
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.RuleName.Contains(ruleName)));
            }
            if (!string.IsNullOrWhiteSpace(identifier))
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.Where(x => x.Identifier.Contains(identifier)));
            }
            var filter = MLong_CustomRepostory<YFConsumeBonusConfigure>.Filter.And(filterList);
            return await YFConsumeBonusConfigureRepostory.TupleList(filter, MLong_CustomRepostory<YFConsumeBonusConfigure>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }

        public async Task<Tuple<List<YFConsumeBonusConfigure>, long>> GetYFConsumeBonusConfigures(long mallid, ConfigureTypeEnum? configureType, long? cardConfigure, long? commercial, long? shop, string ruleName, string identifier, Status? status, int pageIndex, int pageSize)
        {
            return await GetConsumeBonusConfigureTuple(mallid, configureType, cardConfigure, commercial, shop, ruleName, identifier, status, pageIndex, pageSize);
        }

        private async Task<Tuple<List<YFConsumeBonusActivityConfigure>, long>> GetYFConsumeBonusActivityConfigureTuple(long mallid, ConfigureTypeEnum? configureType, long? cardConfigure, long? commercial, long? shop, string ruleName, string identifier, Status? status, int pageIndex, int pageSize)
        {
            List<FilterDefinition<YFConsumeBonusActivityConfigure>> filterList = new List<FilterDefinition<YFConsumeBonusActivityConfigure>>
            {
                MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Eq(x => x.MallID, mallid),
                MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Eq(x => x.IsDel, false)
            };
            if (configureType.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.ConfigureType == configureType.Value));
            }
            if (cardConfigure.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.CardConfigures.Any(s => s.ID == cardConfigure.Value)));
            }
            if (commercial.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.Commercials.Any(s => s.ID == commercial)));
            }
            if (shop.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.Shops.Any(s => s.ShopID == shop.Value)));
            }
            if (status.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.Status == status.Value));
            }
            else
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.Status != Status.Delete));
            }
            if (!string.IsNullOrWhiteSpace(ruleName))
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.RuleName.Contains(ruleName)));
            }
            if (!string.IsNullOrWhiteSpace(identifier))
            {
                filterList.Add(MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.Where(x => x.Identifier.Contains(identifier)));
            }
            var filter = MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Filter.And(filterList);
            return await YFConsumeBonusActivityConfigureRepostory.TupleList(filter, MLong_CustomRepostory<YFConsumeBonusActivityConfigure>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }

        public async Task<Tuple<List<YFConsumeBonusActivityConfigure>, long>> GetYFConsumeBonusActivityConfigures(long mallid, ConfigureTypeEnum? configureType, long? cardConfigure, long? commercial, long? shop, string ruleName, string identifier, Status? status, int pageIndex, int pageSize)
        {
            return await GetYFConsumeBonusActivityConfigureTuple(mallid, configureType, cardConfigure, commercial, shop, ruleName, identifier, status, pageIndex, pageSize);
        }
    }

}
