using Mc.Custom.ClientApp.Repository.Coupon;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.GAGModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.MQ;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    #region 基于券通知
    /// <summary>
    /// 基于券通知的同步服务
    /// </summary>
    public class CouponNotifySyncService<TEntity>
        where TEntity : MQCouponNotify
    {
        readonly Enum.Coupon.MQCouponNotifyType Type;
        readonly string TypeName;
        CouponNotifySyncErrorRecordRepo<TEntity> couponNotifySyncErrorRecordRepo => RepositoryContainer.Resolve<CouponNotifySyncErrorRecordRepo<TEntity>>();


        public CouponNotifySyncService(Enum.Coupon.MQCouponNotifyType type)
        {
            Type = type;
            TypeName = type.GetDesc();
        }
        /// <summary>
        /// 券通知触发同步 - 错误则存入数据库
        /// </summary>
        /// <param name="notify">通知数据</param>
        /// <param name="num">尝试次数</param>
        /// <param name="syncFunc">券同步委托</param>
        /// <param name="errorRecordId"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> CouponSyncByCouponNotify(TEntity notify, int num, Func<TEntity, int, Task<ContractModel.ResponseModel>> syncFunc, long? errorRecordId = null)
        {
            var funcRes = await syncFunc(notify, num);
            if (funcRes.Code == 1)
            {
                if (errorRecordId.HasValue)
                {
                    await couponNotifySyncErrorRecordRepo.SyncComplate(errorRecordId.Value);
                }
            }
            else
            {
                //存储错误数据
                var entity = ConvertToCouponNotifySyncErrorRecord(notify);
                entity.VCode = notify.VCode;
                entity.ErrorCode = funcRes.Code;
                entity.ErrorMessage = funcRes.Message;
                entity.NotifyType = TypeName;
                entity.LastSyncTime = DateTime.Now;
                if (errorRecordId.HasValue)
                {
                    entity.ID = errorRecordId.Value;
                }
                await couponNotifySyncErrorRecordRepo.Save(entity);
            }
            return funcRes;
        }

        /// <summary>
        /// 券同步重试
        /// </summary>
        /// <returns></returns>
        public async Task CouponSyncErrorRecordRetry(long mallId = 0)
        {
            int pageSize = 100;
            int pageIndex = 1;
            int lastCount;
            do
            {
                var res = await couponNotifySyncErrorRecordRepo.GetReTryList(pageIndex: pageIndex, pageSize: pageSize, mallId: mallId);
                pageIndex++;
                if (res.Item1 == null || res.Item1.Count == 0)
                {
                    break;
                }
                else
                {
                    lastCount = res.Item1.Count;
                    foreach (var item in res.Item1)
                    {
                        var pubMsg = new MQCouponSyncRequestModel()
                        {
                            MallID = item.MallID,
                            Type = Type,
                            ErrorRecordID = item.ID,
                            Data = JsonConvert.SerializeObject(item.NotifyData),
                        };
                        var flag = CustomRabbitClient.MQClient.Publish<string>(JsonConvert.SerializeObject(pubMsg), CustomRabbitClient.CouponSyncErrorRetryRouteKey, CustomRabbitClient.EXCHANGE);
                        await Task.Delay(100);
                    }
                }
            }
            while (lastCount == pageSize);
        }

        CouponNotifySyncErrorRecord<TEntity> ConvertToCouponNotifySyncErrorRecord(TEntity notify)
        {
            return new CouponNotifySyncErrorRecord<TEntity>()
            {
                MallID = notify.MallID,
                UserID = notify.UserID,
                //Name = notify.Name,
                //CardVoucherRuleID = notify.CardVoucherRuleID,
                //SendTime = notify.SendTime,
                //Type = notify.Type,
                VCode = notify.VCode,
                ChannelEnumValue = notify.ChannelEnumValue,
                ThirdPartyID = notify.ThirdPartyID,
                ThirdPartyItemID = notify.ThirdPartyItemID,
                BussinessID = notify.BussinessID,
                TraceID = notify.TraceID,
                NotifyData = notify,
            };
        }
    }
    /// <summary>
    /// 基于券通知的同步服务
    /// </summary>
    public class CouponNotifySyncByMQNotifyService
    {
        /// <summary>
        /// 是否启用券同步失败重试
        /// </summary>
        const string ExRetryCouponSync = "RetryCouponSync";
        /// <summary>
        /// 是否开启错误重试 - 默认开启
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        static async Task<bool> IsRetry(long mallId)
        {
            var res = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExRetryCouponSync,
            });
            if (res.Code == 1)
            {
                return bool.Parse(res.Data.ConfigValue);
            }
            return true;
        }
        /// <summary>
        /// 通过发券同步
        /// </summary>
        public static CouponNotifySyncService<MQCouponSendNotifyModel> SendSync { get; private set; }
        static CouponNotifySyncByMQNotifyService()
        {
            SendSync = new CouponNotifySyncService<MQCouponSendNotifyModel>(Enum.Coupon.MQCouponNotifyType.Send);
        }
    }


    /// <summary>
    /// 读取基本结构的券同步服务，用于不区分通知类型的处理
    /// </summary>
    public class BasicCouponNotifySyncService
    {
        static CouponNotifySyncErrorRecordRepo<BaseCouponNotify> couponNotifySyncErrorRecordRepo => RepositoryContainer.Resolve<CouponNotifySyncErrorRecordRepo<BaseCouponNotify>>();

        public static async Task<Tuple<List<CouponNotifySyncErrorRecord<BaseCouponNotify>>, long>> GetAllList(long mallId, int pageIndex, int pageSize)
        {
            return await couponNotifySyncErrorRecordRepo.TupleList(o => o.MallID == mallId, pageIndex: pageIndex, pageSize: pageSize);
        }

        public static async Task SyncComplateManyByVCode(long mallId, List<string> vCodes, List<Enum.Coupon.CouponNotifyType> notifyTypes)
        {
            await couponNotifySyncErrorRecordRepo.SyncComplateManyByVCode(mallId, vCodes, notifyTypes);
        }

        private static MQCouponNotify ConvertToMQCouponNotify(BaseCouponNotify baseCouponNotify)
        {
            return new MQCouponNotify()
            {
                MallID = baseCouponNotify.MallID,
                UserID = baseCouponNotify.UserID,
                VCode = baseCouponNotify.VCode,
                ChannelEnumValue = baseCouponNotify.ChannelEnumValue,
                ThirdPartyID = baseCouponNotify.ThirdPartyID,
                ThirdPartyItemID = baseCouponNotify.ThirdPartyItemID,
                BussinessID = baseCouponNotify.BussinessID,
                TraceID = baseCouponNotify.TraceID,
            };
        }

        private static BaseCouponNotify ConvertToBaseCouponNotify(MQCouponNotify mqCouponNotify)
        {
            return new BaseCouponNotify()
            {
                MallID = mqCouponNotify.MallID,
                UserID = mqCouponNotify.UserID,
                VCode = mqCouponNotify.VCode,
                ChannelEnumValue = mqCouponNotify.ChannelEnumValue,
                ThirdPartyID = mqCouponNotify.ThirdPartyID,
                ThirdPartyItemID = mqCouponNotify.ThirdPartyItemID,
                BussinessID = mqCouponNotify.BussinessID,
                TraceID = mqCouponNotify.TraceID,
            };
        }

        private static Enum.Coupon.CouponNotifyType ConvertNotifyTypeToEnum(string notifyType)
        {
            return (Enum.Coupon.CouponNotifyType)System.Enum.Parse(typeof(Enum.Coupon.CouponNotifyType), notifyType);
        }
    }
    #endregion

    #region 基于实际同步参数
    public class CouponSyncService<T>
    {
        const string RedisKey_CouponSyncStatus = "Custom_CouponSyncThreadLock";
        CouponSyncTaskRepo<T> couponSyncTaskRepo => RepositoryContainer.Resolve<CouponSyncTaskRepo<T>>();
        CouponSyncErrorRecordRepo<T> couponSyncErrorRecordRepo => RepositoryContainer.Resolve<CouponSyncErrorRecordRepo<T>>();

        public async Task AddNewCouponSyncTask(CouponSyncTask<T> couponSyncTask)
        {
            couponSyncTask.CreateTime = DateTime.Now;
            await couponSyncTaskRepo.InsertAsync(couponSyncTask);
        }
        public async Task IncTryNumAsync(long id)
        {
            await couponSyncTaskRepo.IncTryNumAsync(id);
        }

        public async Task DeleteTaskAsync(long mallId = 0, long id = 0)
        {
            if (mallId != 0)
            {
                await couponSyncTaskRepo.DeleteManyAsync(o => o.MallID == mallId);
            }
            if (id != 0)
            {
                await couponSyncTaskRepo.DeleteOneAsync(o => o.ID == id);
            }
        }

        /// <summary>
        /// 处理券同步任务
        /// </summary>
        /// <param name="func"></param>
        /// <param name="mallId"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<string> RunCouponSyncTask(Func<CouponSyncTask<T>, Task<int>> func, long mallId = 0, int pageSize = 10)
        {
            //锁定单线程执行
            if (await RedisServiceClient.CacheInstance.ExistsAsync(RedisKey_CouponSyncStatus))
            {
                return "正在处理";
            }
            string guid = Guid.NewGuid().ToString();

            int getSize;
            long id = 0;
            //单个任务计划最长处理时间
            int singleTaskSecond = 5;
            TimeSpan lockTime = new DateTime(2000, 1, 1).AddSeconds(pageSize * singleTaskSecond) - new DateTime(2000, 1, 1);
            do
            {
                //设置锁
                await RedisServiceClient.CacheInstance.SetAsync(RedisKey_CouponSyncStatus, guid, lockTime);
                var list = await GetCouponSyncTaskList(mallId: 0, id: id, pageSize: pageSize);
                getSize = list.Count;
                if (list.Count > 0)
                {
                    id = list.Last().ID;
                    foreach (var item in list)
                    {
                        if (guid != await RedisServiceClient.CacheInstance.GetAsync<string>(RedisKey_CouponSyncStatus))
                        {
                            return "获取锁失败";
                        }
                        var flag = await func(item);
                        switch (flag)
                        {
                            case 1:
                                await couponSyncTaskRepo.DeleteOneAsync(o => o.ID == item.ID);
                                break;
                            case 0:
                                await IncTryNumAsync(item.ID);
                                break;
                            case 2:
                                await couponSyncTaskRepo.DeleteOneAsync(o => o.ID == item.ID);
                                await couponSyncErrorRecordRepo.InsertAsync(new CouponSyncErrorRecord<T>()
                                {
                                    CouponRuleId = item.CouponRuleId,
                                    CouponRuleNo = item.CouponRuleNo,
                                    CreateTime = DateTime.Now,
                                    FuncParam = item.FuncParam,
                                    LastSyncTime = DateTime.Now,
                                    MallID = item.MallID,
                                    MallName = item.MallName,
                                    MallType = item.MallType,
                                    TraceId = item.TraceId,
                                    TryNum = item.TryNum + 1,//实际执行次数
                                    UseCouponState = item.UseCouponState,
                                    UserID = item.UserID,
                                    VCode = item.VCode,
                                });
                                break;
                        }
                    }
                    //刷新锁
                    await RedisServiceClient.CacheInstance.SetAsync(RedisKey_CouponSyncStatus, guid, lockTime);
                }
            }
            while (getSize == pageSize);
            //移除锁
            await RedisServiceClient.CacheInstance.RemoveAsync(RedisKey_CouponSyncStatus);
            return "处理完成";
        }

        /// <summary>
        /// 获取同步失败记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CouponSyncTask<T>>> GetCouponSyncTaskList(long mallId, long id, int pageSize = 10)
        {
            return await couponSyncTaskRepo.GetListBySkipIdAsync(mallId, id, pageSize);
        }

        public async Task CouponSyncErrorRetry(long mallId, string mallType, long idStart, long idEnd)
        {
            int pageSize = 10;
            int pageIndex = 0;
            int getSize = 0;
            do
            {
                var errorList = await couponSyncErrorRecordRepo.GetListAsync(o => o.ID >= idStart && o.ID <= idEnd && o.MallID == mallId && o.MallType == mallType, limit: pageSize, skip: pageIndex * pageSize);
                getSize = errorList?.Count ?? 0;
                pageIndex++;

                foreach (var o in errorList)
                {
                    var syncItem = new CouponSyncTask<T>()
                    {
                        MallID = o.MallID,
                        MallType = o.MallType,
                        TryNum = 0,
                        MallName = o.MallName,
                        CouponRuleId = o.CouponRuleId,
                        CouponRuleNo = o.CouponRuleNo,
                        FuncParam = o.FuncParam,
                        TraceId = o.TraceId,
                        UseCouponState = o.UseCouponState,
                        UserID = o.UserID,
                        VCode = o.VCode,
                        LastSyncTime = o.LastSyncTime,
                        CreateTime = DateTime.Now,
                    };
                    await couponSyncTaskRepo.InsertAsync(syncItem);
                }

            }
            while (getSize == pageSize);
        }


        Dictionary<string, Dictionary<string, System.Reflection.PropertyInfo>> bsonDocumentToObjectDic = new Dictionary<string, Dictionary<string, System.Reflection.PropertyInfo>>();
        public TEntity BsonDocumentToObject<TEntity>(MongoDB.Bson.BsonDocument document) where TEntity : new()
        {
            TEntity entity = new TEntity();
            var type = typeof(TEntity);
            Dictionary<string, System.Reflection.PropertyInfo> propertyDic;
            if (bsonDocumentToObjectDic.ContainsKey(type.FullName))
            {
                propertyDic = bsonDocumentToObjectDic[type.FullName];
            }
            else
            {
                propertyDic = type.GetProperties().ToDictionary(o => o.Name);
                bsonDocumentToObjectDic[type.FullName] = propertyDic;
            }
            foreach (var item in document.Elements)
            {
                if (propertyDic.ContainsKey(item.Name))
                {
                    var property = propertyDic[item.Name];
                    object value = null;
                    switch (item.Value.BsonType)
                    {
                        case MongoDB.Bson.BsonType.Int32:
                            value = item.Value.AsInt32;
                            break;
                        case MongoDB.Bson.BsonType.Int64:
                            value = item.Value.AsInt64;
                            break;
                        case MongoDB.Bson.BsonType.Decimal128:
                            if (property.PropertyType == typeof(decimal))
                            {
                                value = item.Value.AsDecimal;
                            }
                            break;
                        case MongoDB.Bson.BsonType.Double:
                            value = item.Value.AsDouble;
                            break;
                        case MongoDB.Bson.BsonType.String:
                            value = item.Value.AsString;
                            break;
                        case MongoDB.Bson.BsonType.DateTime:
                            value = item.Value.ToLocalTime();
                            break;
                    }
                    if (value != null)
                    {
                        property.SetValue(entity, value);
                    }
                }
            }
            return entity;
        }
    }
    public class CouponSyncService : CouponSyncService<MongoDB.Bson.BsonDocument>
    { }
    #endregion
}
