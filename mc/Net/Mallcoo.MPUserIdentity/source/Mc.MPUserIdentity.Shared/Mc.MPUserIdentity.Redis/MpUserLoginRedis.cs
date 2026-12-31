using System;

namespace Mc.MPUserIdentity.Redis
{
    /// <summary>
    /// 后台用户登录次数缓存
    /// </summary>
    public class MpUserLoginRedis : BaseMpUser_Redis
    {
        #region 账号密码缓存设置

        /// <summary>
        /// 默认五分钟过期
        /// </summary>
        private const int expireMinutes = 5;
        /// <summary>
        /// 限制登录错误次数上限
        /// </summary>
        private const int limitCount = 5;
        /// <summary>
        /// 通用Redis键
        /// </summary>
        private const string _key = "MpUser_Login_Limit_{0}";

        #endregion

        #region 手机验证码缓存设置

        /// <summary>
        /// 验证码次数缓存十五分钟过期
        /// </summary>
        private const int pnhoneCodeExpireMinutes = 15;
        /// <summary>
        /// 验证码错误次数上限
        /// </summary>
        private const int pnhoneCodelimitCount = 3;
        /// <summary>
        /// 验证码Redis键
        /// </summary>
        private const string _pnhoneCodeKey = "MpUser_PhoneCode_Limit_{0}";

        #endregion

        /// <summary>
        /// 记录登录redis(每次加1，如果不存在会新建)
        /// </summary>
        /// <param name="userName">用户登录名</param>
        public void SetLoginCount(string userName)
        {
            var key = string.Format(_key, userName);
            var ts = new TimeSpan(0, expireMinutes, 0);
            var exists = Database.KeyExists(key);
            if (!exists)
            {
                base.Database.StringSet(key, 1, expiry: ts);
            }
            else
            {
                base.Database.StringIncrement(key, 1);
            }

        }
        /// <summary>
        /// 是否限制登录
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public bool IsLimitLogin(string userName)
        {
            var key = string.Format(_key, userName);
            var count = 0;
            var value = base.Database.StringGet(key);
            value.TryParse(out count);
            return count >= limitCount;
        }

        /// <summary>
        /// 记录验证码输入redis(每次加1，如果不存在会新建)
        /// </summary>
        /// <param name="phone">手机号</param>
        public void SetPhoneCodeCount(string phone)
        {
            var key = string.Format(_pnhoneCodeKey, phone);
            var ts = new TimeSpan(0, pnhoneCodeExpireMinutes, 0);
            var exists = Database.KeyExists(key);
            if (!exists)
            {
                base.Database.StringSet(key, 1, expiry: ts);
            }
            else
            {
                base.Database.StringIncrement(key, 1);
            }

        }
        /// <summary>
        /// 是否限制获取验证码
        /// </summary>
        /// <param name="phone"></param>
        /// <returns></returns>
        public bool IsLimitPhoneCode(string phone)
        {
            var key = string.Format(_pnhoneCodeKey, phone);
            var count = 0;
            var value = base.Database.StringGet(key);
            value.TryParse(out count);
            return count >= pnhoneCodelimitCount;
        }
        /// <summary>
        /// 清除缓存
        /// </summary>
        /// <param name="phone"></param>
        public void ClearPhoneCodeCount(string phone)
        {
            var key = string.Format(_pnhoneCodeKey, phone);
            Database.KeyDelete(key);
        }
    }
}