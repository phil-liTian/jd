
﻿using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// SNS用户
    /// </summary>
    public class UserInfoRepo : ClientUserBaseRepository_Mongo<UserInfo, long>
    {

        int[] _sex = new int[] { 1/*男*/, 2/*女*/ };
        /// <summary>
        /// 批量获取用户ID
        /// </summary>
        /// <param name="userIds"></param>
        /// <param name="sex"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="minAge"></param>
        /// <param name="maxAge"></param>
        /// <returns></returns>
        public async Task<List<long>> GetBatchUserID(List<long> userIds, int sex = -1, DateTime? startDate = null, DateTime? endDate = null, int? minAge = null, int? maxAge = null)
        {
            if (userIds == null || userIds.Count == 0)
                return null;
            if (sex == -1 && startDate == null && endDate == null)
                return userIds;
            var filter = Filter.In(nameof(UserInfo.UID), userIds);
            //-1查全部性别
            if (sex != -1)
            {
                if (sex == 99)//查询非男非女性别
                    filter = Filter.And(filter, Filter.Not(Filter.In(nameof(UserInfo.Gender), _sex)));
                else
                    filter = Filter.And(filter,Filter.Eq(nameof(UserInfo.Gender), sex));
            }

            FilterDefinition<UserInfo> birthdayFilter = null;
            if (startDate != null)
                birthdayFilter = Filter.Gte(nameof(UserInfo.Birthday), startDate.Value);
            if (endDate != null)
            {
                if (birthdayFilter == null)
                    birthdayFilter = Filter.And(Filter.Lte(nameof(UserInfo.Birthday), endDate.Value), Filter.Gt(nameof(UserInfo.Birthday), DateTime.MinValue));
                else
                    birthdayFilter = Filter.And(birthdayFilter, Filter.Lte(nameof(UserInfo.Birthday), endDate.Value),Filter.Gt(nameof(UserInfo.Birthday), DateTime.MinValue));
            }

            FilterDefinition<UserInfo> ageFilter = null;
            if (maxAge != null && maxAge.Value != 0)
                ageFilter = Filter.And(Filter.Lte(nameof(UserInfo.Age), maxAge.Value), Filter.Gt(nameof(UserInfo.Age), 0));
            if (minAge != null && minAge.Value != 0)
            {
                if (ageFilter == null)
                    ageFilter = Filter.Gte(nameof(UserInfo.Age), minAge.Value);
                else
                    ageFilter = Filter.And(ageFilter,Filter.Gte(nameof(UserInfo.Age), minAge.Value));
            }

            if (ageFilter != null)//优先按生日为准，生日未填写的时候按年龄查询
                ageFilter = Filter.And(Filter.Eq(nameof(UserInfo.Birthday), MongoDB.Bson.BsonNull.Value), ageFilter);

            if (birthdayFilter != null)
            {
                if (ageFilter != null)
                    filter = Filter.And(filter, Filter.Or(birthdayFilter, ageFilter));
                else
                    filter = Filter.And(filter, birthdayFilter);
            }

            var projection = Projection.Include(nameof(UserInfo.UID));
            var sort =Sort.Ascending(nameof(UserInfo.UID));
            var userInfos = await GetListAsync(filter, projection, sort);
            if (userInfos == null || userInfos.Count == 0)
                return null;
            return userInfos.Select(u => u.UID).ToList();
        }
    }
}
