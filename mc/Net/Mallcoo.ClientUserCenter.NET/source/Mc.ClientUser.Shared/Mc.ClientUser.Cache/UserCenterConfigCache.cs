using Mc.CacheEntity;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    public class UserCenterConfigCache
    {
        private CacheBase CacheBase;
        #region Instance

        private static Lazy<UserCenterConfigCache> _instance = new Lazy<UserCenterConfigCache>(() => new UserCenterConfigCache());
        public static UserCenterConfigCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private UserCenterConfigCache()
        {
            CacheBase = new CacheBase();
            CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }
        /// <summary>
        /// 根据mallid 获取 商场用户中心相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<UserCenterConfig_CE> GetUserCenterConfigCacheByMallID(long mallID)
        {
            UserCenterConfig_CE model = null;
            var key = UserCenterConfig_CE.GetKey(mallID);
            var values = await CacheBase.Database.HashGetAllAsync(key);
            if (values != null && values.Count() > 0)
            {
                model = new UserCenterConfig_CE();
                foreach (var v in values)
                {
                    if (v.Name == nameof(UserCenterConfig_CE.MallID))
                    {
                        long mallid = 0;
                        if (long.TryParse(v.Value.ToString(), out mallid))
                        {
                            model.MallID = mallid;
                        }
                    }
                    //else if (v.Name == nameof(UserCenterConfig_CE.ProjectType))
                    //{
                    //    long projecttype = 0;
                    //    if (long.TryParse(v.Value.ToString(), out projecttype))
                    //    {
                    //        model.ProjectType = projecttype;
                    //    }
                    //}
                    else if (v.Name == nameof(UserCenterConfig_CE.IsWXOpenCard))
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsWXOpenCard = true;
                        }
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsWXCreatUser))
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsWXCreatUser = true;
                        }
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsThirdCRM))
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsThirdCRM = true;
                        }
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsRegisterOpenCard))
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsRegisterOpenCard = true;
                        }
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsOpenCard))
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsOpenCard = true;
                        }
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsChangeMallCard))
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsChangeMallCard = true;
                        }
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsBingMallCard))
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsBingMallCard = true;
                        }
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.BindSearchType))
                    {
                        int bindSearchType = 0;
                        if (int.TryParse(v.Value, out bindSearchType))
                        {
                            model.BindSearchType = bindSearchType;
                        }
                    }
                }
            }
            return model;
        }
        /// <summary>
        /// Set整个hash
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SetUserCenterConfig(UserCenterConfig_CE model)
        {
            if (model != null && model.MallID != 0)
            {
                var key = UserCenterConfig_CE.GetKey(model.MallID);

                List<HashEntry> hashFields = new List<HashEntry>();
                hashFields.Add(new HashEntry(nameof(model.MallID), model.MallID));
                //hashFields.Add(new HashEntry(nameof(model.ProjectType), model.ProjectType));
                hashFields.Add(new HashEntry(nameof(model.IsWXOpenCard), model.IsWXOpenCard));
                hashFields.Add(new HashEntry(nameof(model.IsWXCreatUser), model.IsWXCreatUser));
                hashFields.Add(new HashEntry(nameof(model.IsThirdCRM), model.IsThirdCRM));
                hashFields.Add(new HashEntry(nameof(model.IsRegisterOpenCard), model.IsRegisterOpenCard));
                hashFields.Add(new HashEntry(nameof(model.IsOpenCard), model.IsOpenCard));
                hashFields.Add(new HashEntry(nameof(model.IsChangeMallCard), model.IsChangeMallCard));
                hashFields.Add(new HashEntry(nameof(model.IsBingMallCard), model.IsBingMallCard));
                hashFields.Add(new HashEntry(nameof(model.BindSearchType), (int)model.BindSearchType));

                if (hashFields != null && hashFields.Count > 0)
                {
                    await CacheBase.Database.HashSetAsync(key, hashFields.ToArray());
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// Set指定字段
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SetUserCenterConfig(long mallID, List<HashEntry> hashFields)
        {
            List<HashEntry> hashlist = new List<HashEntry>();
            if (hashFields != null && hashFields.Count() != 0)
            {
                foreach (var v in hashFields)
                {
                    if (v.Name == nameof(UserCenterConfig_CE.MallID))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    //else if (v.Name == nameof(UserCenterConfig_CE.ProjectType))
                    //{
                    //    hashlist.Add(new HashEntry(v.Name, v.Value));
                    //}
                    else if (v.Name == nameof(UserCenterConfig_CE.IsWXOpenCard))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsWXCreatUser))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsThirdCRM))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsRegisterOpenCard))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsOpenCard))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsChangeMallCard))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.IsBingMallCard))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == nameof(UserCenterConfig_CE.BindSearchType))
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                }
                var key = UserCenterConfig_CE.GetKey(mallID);
                if (hashlist != null && hashlist.Count > 0)
                {
                    await CacheBase.Database.HashSetAsync(key, hashFields.ToArray());
                }
                return true;
            }
            return false;
        }
        /// <summary>
        ///按照字段查找
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallID"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public async Task<RedisValue> GetUserCenterConfigByField(long mallID, string field)
        {
            var key = UserCenterConfig_CE.GetKey(mallID);
            RedisValue rv = field;

            var value = await CacheBase.Database.HashGetAsync(key, rv);
            if (value.HasValue)
            {

                return value;
            }
            else
            {
                return new RedisValue();
            }
        }
    }
}
