using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MemberCardConfigSNSRepo : ClientUserBaseRepository_Mongo<MemberCardConfigSNS, long>
    {
        public static FilterDefinition<MemberCardConfigSNS> AliPayGradeTemplateEditFilter(long mallId, long recordId, long[] gradeIds)
        {
            var f = Builders<MemberCardConfigSNS>.Filter;
            return f.Eq(t => t.ID, recordId) & f.Eq(t => t.MallID, mallId) & f.Eq(t => t.SNSType, SNSType.AliPay)
                & f.Gt(t => t.MemberCardConfigID, 0) & f.In(t => t.MemberCardConfigID, gradeIds)
                & (f.In(t => t.CardVersion, new[] { 0, 30 }) | f.Exists(t => t.CardVersion, false))
                & (f.Eq(t => t.IsDeleted, false) | f.Exists(t => t.IsDeleted, false));
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="memberCardConfigID"></param>
        /// <param name="snsType"></param>
        /// <returns></returns>
        public async Task<List<MemberCardConfigSNS>> GetList(long? mallID, long? memberCardConfigID,SNSType? snsType)
        {
            List<FilterDefinition<MemberCardConfigSNS>> filterList = new List<FilterDefinition<MemberCardConfigSNS>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (memberCardConfigID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MemberCardConfigID, memberCardConfigID.Value));
            }
            if (snsType.HasValue && snsType.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.SNSType, snsType.Value));
            }
            
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime));

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 读取当前生效的一条支付宝模板。入参与现有查询一致。
        /// 支付宝按配置生效版本选择模板；3.1 忽略卡样 ID。
        /// </summary>
        public async Task<MemberCardConfigSNS> GetAliPayTemplate(long mallID, long? memberCardConfigID, SNSType snsType)
        {
            var list = await GetAliPayTemplateList(mallID, memberCardConfigID, snsType);
            if (list == null || list.Count == 0)
            {
                return null;
            }
            return list[0];
        }

        public async Task<MemberCardConfigSNS> GetAliPayGradeTemplate(long mallId, long cardId)
        {
            var list = await GetListAsync(BuildAliPayGradeTemplateFilter(mallId, cardId), null,
                Sort.Ascending(x => x.CreateTime), readPreference: ReadPreference.Primary, limit: 1);
            return list?.FirstOrDefault();
        }

        public Task<MemberCardConfigSNS> GetAliPayProjectTemplateAsync(long mallId)
            => GetAsync(t => t.MallID == mallId && t.SNSType == SNSType.AliPay && t.CardVersion == 31
                && t.MemberCardConfigID == 0 && t.IsDeleted == false, readPreference: ReadPreference.Primary);

        public Task<MemberCardConfigSNS> GetAliPayTemplateByRefAsync(long mallId, string templateId)
            => GetAsync(BuildAliPayTemplateByRefFilter(mallId, templateId), readPreference: ReadPreference.Primary);

        public static FilterDefinition<MemberCardConfigSNS> BuildAliPayTemplateByRefFilter(long mallId, string templateId)
        {
            var filter = Builders<MemberCardConfigSNS>.Filter;
            return filter.And(
                filter.Eq(t => t.MallID, mallId),
                filter.Eq(t => t.SNSType, SNSType.AliPay),
                filter.Eq(t => t.RefID, templateId),
                new BsonDocument("IsDeleted", new BsonDocument("$in", new BsonArray { false, BsonNull.Value })));
        }

        public Task<List<MemberCardConfigSNS>> GetAliPayProjectTemplatesAsync(long mallId, int limit = 2)
            => GetListAsync(t => t.MallID == mallId && t.SNSType == SNSType.AliPay && t.CardVersion == 31
                && t.MemberCardConfigID == 0 && t.IsDeleted == false, null, t => t.ID,
                MallCoo.Framework.MongoDB.SortType.Ascending, limit, 0, readPreference: ReadPreference.Primary);

        public static FilterDefinition<MemberCardConfigSNS> BuildAliPayGradeTemplateFilter(long mallId, long? cardId)
        {
            var filter = Builders<MemberCardConfigSNS>.Filter;
            var filters = new List<FilterDefinition<MemberCardConfigSNS>>
            {
                filter.Eq(t => t.MallID, mallId),
                filter.Eq(t => t.SNSType, SNSType.AliPay),
                new BsonDocument("CardVersion", new BsonDocument("$in", new BsonArray { 30, BsonNull.Value })),
                new BsonDocument("IsDeleted", new BsonDocument("$in", new BsonArray { false, BsonNull.Value }))
            };
            if (cardId.HasValue)
            {
                filters.Add(filter.Eq(t => t.MemberCardConfigID, cardId.Value));
            }

            return filter.And(filters);
        }

        /// <summary>
        /// 读取当前生效的支付宝模板列表。非支付宝走 GetList，不附加版本和软删条件。
        /// </summary>
        public async Task<List<MemberCardConfigSNS>> GetAliPayTemplateList(long mallID, long? memberCardConfigID, SNSType snsType)
            => await GetAliPayTemplateList(mallID, memberCardConfigID, snsType,
                id => MongoDB.Repository.RepositoryContainer.Resolve<AliPayCRMConfigRepo>()
                    .GetAsync(t => t.MallID == id, readPreference: ReadPreference.Primary),
                GetAliPayProjectTemplateAsync,
                async (id, cardId, type) => type != SNSType.AliPay
                    ? await GetList(id, cardId, type)
                    : await GetListAsync(BuildAliPayGradeTemplateFilter(id, cardId), null,
                        Sort.Ascending(x => x.CreateTime), readPreference: ReadPreference.Primary));

        public static async Task<List<MemberCardConfigSNS>> GetAliPayTemplateList(long mallID, long? memberCardConfigID, SNSType snsType,
            Func<long, Task<AliPayCRMConfig>> loadConfig,
            Func<long, Task<MemberCardConfigSNS>> loadProject,
            Func<long, long?, SNSType, Task<List<MemberCardConfigSNS>>> loadGrades)
        {
            if (snsType != SNSType.AliPay)
            {
                return await loadGrades(mallID, memberCardConfigID, snsType);
            }

            var config = await loadConfig(mallID);
            var cardVersion = AliPayCardRules.ResolveCardVersion(config != null, config?.CardVersion ?? 0);
            if (cardVersion == (int)AliPayCardVersion.V3_1)
            {
                var project = await loadProject(mallID);
                return project == null ? new List<MemberCardConfigSNS>() : new List<MemberCardConfigSNS> { project };
            }
            if (cardVersion != (int)AliPayCardVersion.V3_0)
            {
                return new List<MemberCardConfigSNS>();
            }

            var list = await loadGrades(mallID, memberCardConfigID, snsType);
            return list == null ? new List<MemberCardConfigSNS>() : list.ToList();
        }

        /// <summary>
        /// 统计 3.1 项目级模板条数。只计 CardVersion=31，不把仍保留的 3.0 卡样记录算入。
        /// </summary>
        public async Task<long> CountAliPayProjectTemplates(long mallID)
        {
            var filter = Filter.And(
                Filter.Eq(t => t.MallID, mallID),
                Filter.Eq(t => t.SNSType, SNSType.AliPay),
                Filter.Eq(t => t.CardVersion, 31),
                Filter.Eq(t => t.MemberCardConfigID, 0L),
                Filter.Eq(t => t.IsDeleted, false));
            return await CountAsync(filter);
        }
    }
}
