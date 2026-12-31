using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository.AliPay
{
    public class AliPayProjectTemplateEditStore : IAliPayProjectTemplateEditStore
    {
        private readonly AliPayCRMConfigRepo configs = new AliPayCRMConfigRepo();
        private readonly MemberCardConfigSNSRepo templates = new MemberCardConfigSNSRepo();
        private readonly AliPayCardUpgradeTaskRepo tasks = new AliPayCardUpgradeTaskRepo();
        private readonly AliPayCardConfigChangeLogRepo logs = new AliPayCardConfigChangeLogRepo();
        private readonly AliPayCardUpgradeStore control = new AliPayCardUpgradeStore();

        public Task<AliPayCRMConfig> GetConfigAsync(long mallId) =>
            configs.GetAsync(c => c.MallID == mallId, readPreference: ReadPreference.Primary);
        public Task<AliPayCardUpgradeTask> GetTaskAsync(long taskId) => control.GetTaskAsync(taskId);
        public Task<List<MemberCardConfigSNS>> GetTemplatesAsync(long mallId) => templates.GetAliPayProjectTemplatesAsync(mallId);
        public Task<AliPayCardUpgradeTask> AcquireControlAsync(long taskId, string token) => control.AcquireControlTaskAsync(taskId, token);
        public Task ReleaseControlAsync(long taskId, string token) => control.ReleaseTaskAsync(taskId, token, DateTime.Now);

        public static async Task<bool> CommitAsync(IClientSessionHandle session,
            Func<IClientSessionHandle, CancellationToken, Task<bool>> writeParent,
            Func<IClientSessionHandle, CancellationToken, Task<bool>> writeConfig,
            Func<IClientSessionHandle, CancellationToken, Task<bool>> writeTemplate,
            Func<IClientSessionHandle, CancellationToken, Task<bool>> writeLog)
        {
            try
            {
                return await session.WithTransactionAsync(async (transaction, cancellation) =>
                {
                    if (!await writeParent(transaction, cancellation) || !await writeConfig(transaction, cancellation)
                        || !await writeTemplate(transaction, cancellation) || !await writeLog(transaction, cancellation))
                        throw new TemplateChangedException();
                    return true;
                }, new TransactionOptions(ReadConcern.Snapshot, ReadPreference.Primary, WriteConcern.WMajority));
            }
            catch (TemplateChangedException) { return false; }
        }

        private sealed class TemplateChangedException : Exception { }

        public static FilterDefinition<MemberCardConfigSNS> ProjectFilter(long mallId)
        {
            var f = Builders<MemberCardConfigSNS>.Filter;
            return f.Eq(t => t.MallID, mallId) & f.Eq(t => t.SNSType, SNSType.AliPay)
                & f.Eq(t => t.CardVersion, 31) & f.Eq(t => t.MemberCardConfigID, 0) & f.Eq(t => t.IsDeleted, false);
        }

        public static FilterDefinition<AliPayCRMConfig> ConfigFilter(AliPayCRMConfig config)
        {
            var f = Builders<AliPayCRMConfig>.Filter;
            return f.Eq(c => c.ID, config.ID) & f.Eq(c => c.MallID, config.MallID)
                & (config.CardVersion == 30 ? f.Eq(c => c.CardVersion, 30) | f.Exists(c => c.CardVersion, false) : f.Eq(c => c.CardVersion, config.CardVersion))
                & (config.UpgradeTaskID == 0 ? f.Eq(c => c.UpgradeTaskID, 0) | f.Exists(c => c.UpgradeTaskID, false) : f.Eq(c => c.UpgradeTaskID, config.UpgradeTaskID))
                & (config.UpgradeStatus == 0 ? f.Eq(c => c.UpgradeStatus, 0) | f.Exists(c => c.UpgradeStatus, false) : f.Eq(c => c.UpgradeStatus, config.UpgradeStatus))
                & (config.UpgradeLeaseVersion == 0 ? f.Eq(c => c.UpgradeLeaseVersion, 0) | f.Exists(c => c.UpgradeLeaseVersion, false) : f.Eq(c => c.UpgradeLeaseVersion, config.UpgradeLeaseVersion))
                & f.Eq(c => c.UpdateTime, config.UpdateTime);
        }

        public static FilterDefinition<AliPayCardUpgradeTask> ParentFilter(AliPayCardUpgradeTask task, string token, DateTime now)
        {
            var f = Builders<AliPayCardUpgradeTask>.Filter;
            var filter = f.Eq(t => t.ID, task.ID) & f.Eq(t => t.MallID, task.MallID) & f.Eq(t => t.TaskModelVersion, 2)
                & f.Eq(t => t.Status, task.Status) & f.Eq(t => t.CurrentStep, task.CurrentStep)
                & f.Eq(t => t.IsActive, task.IsActive) & f.Eq(t => t.TargetTemplateID, task.TargetTemplateID)
                & f.Eq(t => t.LeaseVersion, task.LeaseVersion);
            return token == null
                ? filter & f.Eq(t => t.Status, 30) & f.Eq(t => t.IsActive, false)
                    & (f.Eq(t => t.DispatchLease, null) | f.Ne(t => t.LeaseExpiresAt, null) & f.Lte(t => t.LeaseExpiresAt, now))
                : filter & f.In(t => t.Status, new[] { 10, 11, 12 }) & f.Eq(t => t.IsActive, true)
                    & f.Ne(t => t.CurrentStep, 5) & f.Eq(t => t.DispatchLease, token) & f.Gt(t => t.LeaseExpiresAt, now);
        }

        public static UpdateDefinition<AliPayCRMConfig> ConfigUpdate(AliPayCRMConfig config, AliPayCardUpgradeTask task,
            bool changed, DateTime now)
        {
            var update = Builders<AliPayCRMConfig>.Update.Set(c => c.UpdateTime,
                new BsonDateTime(now).MillisecondsSinceEpoch == new BsonDateTime(config.UpdateTime).MillisecondsSinceEpoch
                    ? now.AddMilliseconds(1) : now);
            if (AliPayProjectTemplateEditRules.IsPreparation(config))
            {
                update = update.Set(c => c.UpgradeLeaseVersion, task.LeaseVersion);
                if (changed && config.UpgradeStatus == 12) update = update.Set(c => c.UpgradeStatus, 11);
            }
            return update;
        }

        public async Task<bool> SaveAsync(AliPayCRMConfig config, AliPayCardUpgradeTask task, MemberCardConfigSNS template,
            string templateId, string token, long operatorId, string operatorName)
        {
            if (AliPayProjectTemplateEditRules.ValidateState(config, task, DateTime.Now) != null
                || string.IsNullOrWhiteSpace(templateId) || operatorId <= 0
                || AliPayProjectTemplateEditRules.IsPreparation(config) && (string.IsNullOrWhiteSpace(token) || task.DispatchLease != token)
                || template != null && (template.ID <= 0 || template.MallID != config.MallID || template.CardVersion != 31
                    || template.MemberCardConfigID != 0 || template.SNSType != SNSType.AliPay || template.IsDeleted)) return false;
            var changed = template == null || template.RefID != templateId;
            var now = DateTime.Now;
            var saved = template ?? new MemberCardConfigSNS
            {
                MallID = config.MallID, SNSType = SNSType.AliPay, CardVersion = 31, MemberCardConfigID = 0,
                IsDeleted = false, RefID = templateId, CreateTime = now
            };
            if (template == null) await templates.CreateIncIDAsync(saved);
            var log = new AliPayCardConfigChangeLog
            {
                MallID = config.MallID, ConfigType = 2, OperatorID = operatorId, Operator = operatorName,
                Result = 1, CreateTime = now, Changes = new List<AliPayConfigFieldChange>
                {
                    new AliPayConfigFieldChange { Field = "ProjectTemplateID", FieldLabel = "3.1项目模板ID（本地关联）", Before = template?.RefID, After = templateId },
                    new AliPayConfigFieldChange { Field = "ProjectTemplateRecordID", FieldLabel = "项目模板关联记录ID", Before = (template?.ID ?? 0).ToString(), After = saved.ID.ToString() },
                    new AliPayConfigFieldChange { Field = "UpgradeTaskID", FieldLabel = "当前升级任务ID", Before = config.UpgradeTaskID.ToString(), After = config.UpgradeTaskID.ToString() }
                }
            };
            if (changed) await logs.CreateIncIDAsync(log);
            var configCollection = configs.GetCollection(ReadPreference.Primary);
            var client = configCollection.Database.Client;
            IMongoCollection<T> Collection<T>(IMongoCollection<T> collection) => client
                .GetDatabase(collection.CollectionNamespace.DatabaseNamespace.DatabaseName)
                .GetCollection<T>(collection.CollectionNamespace.CollectionName);
            var parentCollection = Collection(tasks.GetCollection(ReadPreference.Primary));
            var projectCollection = Collection(templates.GetCollection(ReadPreference.Primary));
            var logCollection = Collection(logs.GetCollection(ReadPreference.Primary));
            using var session = await client.StartSessionAsync();
            try
            {
                return await CommitAsync(session,
                    async (transaction, cancellation) =>
                    {
                        if (task == null) return true;
                        var update = Builders<AliPayCardUpgradeTask>.Update.Inc(t => t.ManualOperationRevision, 1).Set(t => t.UpdateTime, now);
                        if (changed && config.UpgradeStatus == 12) update = update.Set(t => t.Status, 11);
                        return (await parentCollection.UpdateOneAsync(transaction, ParentFilter(task, token, DateTime.Now),
                            update, cancellationToken: cancellation)).ModifiedCount == 1;
                    },
                    async (transaction, cancellation) =>
                        (await configCollection.UpdateOneAsync(transaction, ConfigFilter(config)
                            & (task == null ? Builders<AliPayCRMConfig>.Filter.Empty : AliPayCardUpgradeStore.ConfigFenceFilter(task.ID, task.LeaseVersion)),
                            ConfigUpdate(config, task, changed, now),
                            cancellationToken: cancellation)).ModifiedCount == 1,
                    async (transaction, cancellation) =>
                    {
                        var matches = await projectCollection.Find(transaction, ProjectFilter(config.MallID)).Limit(2).ToListAsync(cancellation);
                        if (template == null)
                        {
                            if (matches.Count != 0) return false;
                            await projectCollection.InsertOneAsync(transaction, saved, cancellationToken: cancellation);
                            return true;
                        }
                        if (matches.Count != 1 || matches[0].ID != template.ID || matches[0].RefID != template.RefID) return false;
                        var f = Builders<MemberCardConfigSNS>.Filter;
                        return (await projectCollection.UpdateOneAsync(transaction,
                            ProjectFilter(config.MallID) & f.Eq(t => t.ID, template.ID) & f.Eq(t => t.RefID, template.RefID),
                            Builders<MemberCardConfigSNS>.Update.Set(t => t.RefID, templateId), cancellationToken: cancellation)).MatchedCount == 1;
                    },
                    async (transaction, cancellation) =>
                    {
                        if (changed) await logCollection.InsertOneAsync(transaction, log, cancellationToken: cancellation);
                        return true;
                    });
            }
            catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey) { return false; }
        }
    }
}
