using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    /// <summary>
    /// 调用量统计水位。全表只有一条文档，任务是否执行以它为准。
    /// </summary>
    public class OpenAPICallStatCursorRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<OpenAPICallStatCursor, string>
    {
        private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(10);

        public Task<OpenAPICallStatCursor> GetCursorAsync()
        {
            return GetByIdAsync();
        }

        public async Task<OpenAPICallStatCursor> GetOrCreateAsync(string initialLastSealedHour)
        {
            var current = await GetByIdAsync();
            if (current != null)
            {
                if (current.LagHours < 1)
                {
                    current.LagHours = 1;
                }
                return current;
            }

            var cursor = new OpenAPICallStatCursor
            {
                ID = OpenAPICallStatCursor.DefaultId,
                LastSealedHour = initialLastSealedHour,
                LagHours = 1,
                Status = OpenAPICallStatCursor.StatusIdle,
                UpdateTime = DateTime.Now
            };
            try
            {
                await InsertAsync(cursor);
                return cursor;
            }
            catch
            {
                current = await GetByIdAsync();
                if (current == null)
                {
                    throw;
                }
                if (current.LagHours < 1)
                {
                    current.LagHours = 1;
                }
                return current;
            }
        }

        /// <summary>
        /// 原子占用水位。已被未过期的任务占用时返回 null。
        /// </summary>
        public async Task<OpenAPICallStatCursor> TryLockAsync(string runningHour)
        {
            var now = DateTime.Now;
            var token = Guid.NewGuid().ToString("N");
            var filter = Filter.Eq(nameof(OpenAPICallStatCursor.ID), OpenAPICallStatCursor.DefaultId)
                & (Filter.Ne(nameof(OpenAPICallStatCursor.Status), OpenAPICallStatCursor.StatusRunning)
                   | Filter.Lt(nameof(OpenAPICallStatCursor.LockExpireTime), now));
            var update = Update.Set(nameof(OpenAPICallStatCursor.Status), OpenAPICallStatCursor.StatusRunning)
                .Set(nameof(OpenAPICallStatCursor.LockToken), token)
                .Set(nameof(OpenAPICallStatCursor.LockExpireTime), now.Add(LockDuration))
                .Set(nameof(OpenAPICallStatCursor.RunningHour), runningHour ?? string.Empty)
                .Set(nameof(OpenAPICallStatCursor.UpdateTime), now);
            await UpdateOneAsync(filter, update);

            var current = await GetByIdAsync();
            if (current == null || current.LockToken != token)
            {
                return null;
            }
            if (current.LagHours < 1)
            {
                current.LagHours = 1;
            }
            return current;
        }

        public Task SealAsync(string lockToken, string sealedHour)
        {
            var update = Update.Set(nameof(OpenAPICallStatCursor.LastSealedHour), sealedHour)
                .Set(nameof(OpenAPICallStatCursor.Status), OpenAPICallStatCursor.StatusIdle)
                .Set(nameof(OpenAPICallStatCursor.RunningHour), string.Empty)
                .Set(nameof(OpenAPICallStatCursor.LockToken), string.Empty)
                .Set(nameof(OpenAPICallStatCursor.LastError), string.Empty)
                .Set(nameof(OpenAPICallStatCursor.UpdateTime), DateTime.Now);
            return UpdateOneAsync(LockFilter(lockToken), update);
        }

        public Task ReleaseAsync(string lockToken, string error)
        {
            var update = Update.Set(nameof(OpenAPICallStatCursor.Status), OpenAPICallStatCursor.StatusIdle)
                .Set(nameof(OpenAPICallStatCursor.RunningHour), string.Empty)
                .Set(nameof(OpenAPICallStatCursor.LockToken), string.Empty)
                .Set(nameof(OpenAPICallStatCursor.LastError), error ?? string.Empty)
                .Set(nameof(OpenAPICallStatCursor.UpdateTime), DateTime.Now);
            return UpdateOneAsync(LockFilter(lockToken), update);
        }

        private Task<OpenAPICallStatCursor> GetByIdAsync()
        {
            return GetAsync(Filter.Eq(nameof(OpenAPICallStatCursor.ID), OpenAPICallStatCursor.DefaultId));
        }

        private FilterDefinition<OpenAPICallStatCursor> LockFilter(string lockToken)
        {
            return Filter.Eq(nameof(OpenAPICallStatCursor.ID), OpenAPICallStatCursor.DefaultId)
                & Filter.Eq(nameof(OpenAPICallStatCursor.LockToken), lockToken);
        }
    }
}
