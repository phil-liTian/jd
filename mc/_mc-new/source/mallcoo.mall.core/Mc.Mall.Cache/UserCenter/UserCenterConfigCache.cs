using Mc.CacheEntity;
using Mc.Mall.Cache;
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
        private CacheUserCenterBase CacheBase;

        private static Lazy<UserCenterConfigCache> _instance = new Lazy<UserCenterConfigCache>(() => new UserCenterConfigCache());

        public static UserCenterConfigCache Instance => _instance.Value;

        private UserCenterConfigCache()
        {
            CacheBase = new CacheUserCenterBase();
        }
        //
        // 摘要:
        //     根据mallid 获取 商场用户中心相关配置
        //
        // 参数:
        //   mallID:
        public async Task<UserCenterConfig_CE> GetUserCenterConfigCacheByMallID(long mallID)
        {
            UserCenterConfig_CE model = null;
            string key = UserCenterConfig_CE.GetKey(mallID);
            HashEntry[] values = await CacheBase.Database.HashGetAllAsync(key);
            if (values != null && values.Count() > 0)
            {
                model = new UserCenterConfig_CE();
                HashEntry[] array = values;
                for (int i = 0; i < array.Length; i++)
                {
                    HashEntry v = array[i];
                    if (v.Name == "MallID")
                    {
                        long mallid = 0L;
                        if (long.TryParse(v.Value.ToString(), out mallid))
                        {
                            model.MallID = mallid;
                        }
                    }
                    else if (v.Name == "IsWXOpenCard")
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsWXOpenCard = true;
                        }
                    }
                    else if (v.Name == "IsWXCreatUser")
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsWXCreatUser = true;
                        }
                    }
                    else if (v.Name == "IsThirdCRM")
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsThirdCRM = true;
                        }
                    }
                    else if (v.Name == "IsRegisterOpenCard")
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsRegisterOpenCard = true;
                        }
                    }
                    else if (v.Name == "IsOpenCard")
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsOpenCard = true;
                        }
                    }
                    else if (v.Name == "IsChangeMallCard")
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsChangeMallCard = true;
                        }
                    }
                    else if (v.Name == "IsBingMallCard")
                    {
                        if (v.Value.ToString() == "1")
                        {
                            model.IsBingMallCard = true;
                        }
                    }
                    else if (v.Name == "BindSearchType")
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

        //
        // 摘要:
        //     Set整个hash
        //
        // 参数:
        //   model:
        public async Task<bool> SetUserCenterConfig(UserCenterConfig_CE model)
        {
            if (model != null && model.MallID != 0)
            {
                string key = UserCenterConfig_CE.GetKey(model.MallID);
                List<HashEntry> hashFields = new List<HashEntry>
                {
                    new HashEntry("MallID", model.MallID),
                    new HashEntry("IsWXOpenCard", model.IsWXOpenCard),
                    new HashEntry("IsWXCreatUser", model.IsWXCreatUser),
                    new HashEntry("IsThirdCRM", model.IsThirdCRM),
                    new HashEntry("IsRegisterOpenCard", model.IsRegisterOpenCard),
                    new HashEntry("IsOpenCard", model.IsOpenCard),
                    new HashEntry("IsChangeMallCard", model.IsChangeMallCard),
                    new HashEntry("IsBingMallCard", model.IsBingMallCard),
                    new HashEntry("BindSearchType", model.IsBingMallCard)
                };
                if (hashFields != null && hashFields.Count > 0)
                {
                    await CacheBase.Database.HashSetAsync(key, hashFields.ToArray());
                }

                return true;
            }

            return false;
        }

        //
        // 摘要:
        //     Set指定字段
        //
        // 参数:
        //   model:
        public async Task<bool> SetUserCenterConfig(long mallID, List<HashEntry> hashFields)
        {
            List<HashEntry> hashlist = new List<HashEntry>();
            if (hashFields != null && hashFields.Count() != 0)
            {
                foreach (HashEntry v in hashFields)
                {
                    if (v.Name == "MallID")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "IsWXOpenCard")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "IsWXCreatUser")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "IsThirdCRM")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "IsRegisterOpenCard")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "IsOpenCard")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "IsChangeMallCard")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "IsBingMallCard")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                    else if (v.Name == "BindSearchType")
                    {
                        hashlist.Add(new HashEntry(v.Name, v.Value));
                    }
                }

                string key = UserCenterConfig_CE.GetKey(mallID);
                if (hashlist != null && hashlist.Count > 0)
                {
                    await CacheBase.Database.HashSetAsync(key, hashFields.ToArray());
                }

                return true;
            }

            return false;
        }

        //
        // 摘要:
        //     按照字段查找
        //
        // 参数:
        //   mallID:
        //
        //   field:
        //
        // 类型参数:
        //   T:
        public async Task<RedisValue> GetUserCenterConfigByField(long mallID, string field)
        {
            string key = UserCenterConfig_CE.GetKey(mallID);
            RedisValue rv = field;
            RedisValue value = await CacheBase.Database.HashGetAsync(key, rv);
            if (value.HasValue)
            {
                return value;
            }

            return default(RedisValue);
        }
    }
}
