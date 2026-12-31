using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MPUserIdentity.Enum;
using Mallcoo.BzLog.AOP;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 用户信息仓储
    /// </summary>
    public class MPUserRepo : BaseRepository_Mongo<CMSUser, long>
    {
        #region 查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="company">公司</param>
        /// <param name="city">城市</param>
        /// <param name="status">状态</param>
        /// <param name="keword">关键字</param>
        /// <param name="typeList">用户类型集合（登录用户能查询的用户类型集合）</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页多少行</param>
        /// <param name="isPadding">是否分页</param>
        /// <param name="ctype">用户类型（当前登录用户的类型）</param>
        /// <param name="msid">商场ID集合火商家ID集合</param>
        /// <param name="selIdentityType">查询的用户类型</param>
        /// <returns>用户集合</returns>
        public List<CMSUser> GetMPUserList(out long count, long? mallID, long? shopID, string company, string city, int? status, int? flag, string keword, List<CMSUserType> typeList, int pageIndex = 1, int pageSize = 10, bool isPadding = true, Enum.CMSUserType ctype = Enum.CMSUserType.InnerUser, List<long> msid = null, Enum.CMSUserType? selIdentityType = null)
        {
            var filter = Filter.Ne(nameof(CMSUser.Status), -1);//查询不等于删除的数据
            if (mallID.HasValue && mallID.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallIDList.Contains(mallID.Value));
            }
            if (shopID.HasValue && shopID.Value > 0)
            {
                filter = filter & Filter.Where(x => x.ShopIDList.Contains(shopID.Value));
            }
            if (!string.IsNullOrEmpty(company))
            {
                filter = filter & Filter.Where(x => x.Company.ToLower().Contains(company.ToLower()));
            }
            if (!string.IsNullOrEmpty(city))
            {
                filter = filter & Filter.Where(x => x.City == city);
            }
            if (status.HasValue)
            {
                if (status.Value > -1)
                {
                    filter = filter & Filter.Where(x => x.Status == status.Value) & Filter.Ne(nameof(CMSUser.IsActivation), 1);
                }
                else
                {
                    filter = filter & Filter.Eq(nameof(CMSUser.Status), 1) & Filter.Eq(nameof(CMSUser.IsActivation), 1);
                }
            }
            if (flag.HasValue)
            {
                if (flag.Value==3)
                {
                    filter = filter & Filter.Where(x => x.Flag == 3);
                }
                else
                {
                    filter = filter & Filter.Where(x => x.Flag != 3);
                }
            }
            if (!string.IsNullOrEmpty(keword))
            {
                filter = filter & Filter.Where(x => x.Name.ToLower().Contains(keword) || x.NickName.ToLower().Contains(keword) || x.RealName.ToLower().Contains(keword));
            }

            filter = filter & Filter.In(x => x.IdentityType, typeList);

            if (selIdentityType.HasValue && (int)selIdentityType.Value > 0)
            {
                filter = filter & Filter.Where(x => x.IdentityType == selIdentityType.Value);
            }

            if (ctype == Enum.CMSUserType.MallUser || ctype == Enum.CMSUserType.ShopUser || ctype == Enum.CMSUserType.GroupMallUser || ctype == Enum.CMSUserType.GroupShopUser || ctype == Enum.CMSUserType.OperatingUser)
            {
                if (ctype == Enum.CMSUserType.MallUser || ctype == Enum.CMSUserType.GroupMallUser || ctype == Enum.CMSUserType.OperatingUser)
                {
                    //filter = filter & Filter.Where(x => x.MallIDList.Contains(msid));

                    filter = filter & Filter.AnyIn(x => x.MallIDList, msid);

                    //Filter.ElemMatch(nameof(CMSUser.MallIDList),(new FilterDefinitionBuilder<CMSUser>()).AnyIn<List<long>>.)
                }
                else
                {
                    //filter = filter & Filter.Where(x => x.ShopIDList.Contains(msid));
                    filter = filter & Filter.AnyIn(x => x.ShopIDList, msid);
                }
            }

            if (ctype == Enum.CMSUserType.OperatingUser && (!mallID.HasValue || (mallID.HasValue && mallID.Value == 0)) && (!shopID.HasValue || (shopID.HasValue && shopID.Value == 0)))
            {
                var filter1 = Filter.Empty;
                if (status.HasValue)
                {
                    filter1 = Filter.Where(x => x.Status == status.Value);
                }
                if (!string.IsNullOrEmpty(keword))
                {
                    filter1 = filter1 & Filter.Where(x => x.Name.ToLower().Contains(keword) || x.NickName.ToLower().Contains(keword) || x.RealName.ToLower().Contains(keword));
                }
                filter1 = filter1 & Filter.Eq(nameof(CMSUser.IdentityType), Enum.CMSUserType.SupplierUser);

                filter = Filter.Or(filter, filter1);
            }
            //if (weakList != null && weakList.Count > 0)
            //{
            //    var weakLi = weakList.Select(o => o.MallcooMD5).ToList();

            //    filter = filter & Filter.Where(x => weakLi.Contains(x.Password));
            //}

            count = Count(filter);
            if (isPadding)
            {
                int _skip = (pageIndex - 1) * pageSize;
                return GetList(filter: filter, sort: Sort.Ascending(x => x.ID), limit: pageSize, skip: _skip).ToList();
            }
            else
            {
                return GetList(filter).ToList();
            }
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="count">返回记录数</param>
        /// <param name="mallID">商场</param>
        /// <param name="shopID">商家</param>
        /// <param name="status">状态</param>
        /// <param name="keywords">关键字</param>
        /// <param name="typeList">当前用户可以查询的用户类型</param>
        /// <param name="selIdentityType">查询的用户类型</param>
        /// <param name="msid">商场ID集合或商家ID集合</param>
        /// <param name="ctype">当前用户类型</param>
        /// <param name="isPadding">是否分页</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public List<CMSUser> GetMPUserList(out long count, long? mallID, long? shopID, int? status,int? flag, string keywords, List<CMSUserType> typeList, Enum.CMSUserType? selIdentityType, List<long> msid = null, CMSUserType ctype = Enum.CMSUserType.InnerUser, bool isPadding = true, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Ne(nameof(CMSUser.Status), -1);//查询不等于删除的数据
            #region 查询条件
            filter = filter & Filter.In(x => x.IdentityType, typeList);

            if (mallID.HasValue && mallID.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallIDList.Contains(mallID.Value));
            }
            if (shopID.HasValue && shopID.Value > 0)
            {
                filter = filter & Filter.Where(x => x.ShopIDList.Contains(shopID.Value));
            }
            if (status.HasValue)
            {
                if (status.Value > -1)
                {
                    filter = filter & Filter.Where(x => x.Status == status.Value) & Filter.Ne(nameof(CMSUser.IsActivation), 1);
                }
                else
                {
                    //filter = filter & Filter.Eq(nameof(CMSUser.Status), 1) & Filter.Eq(nameof(CMSUser.IsActivation), 1);
                    filter = filter & Filter.Eq(nameof(CMSUser.IsActivation), 1);
                }
            }
            if (flag.HasValue)
            {
                if (flag.Value == 3)
                {
                    filter = filter & Filter.Where(x => x.Flag == 3);
                }
                else
                {
                    filter = filter & Filter.Where(x => x.Flag != 3);
                }
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                filter = filter & Filter.Where(x => x.Name.ToLower().Contains(keywords) || x.NickName.ToLower().Contains(keywords) || x.RealName.ToLower().Contains(keywords));
            }
            if (selIdentityType.HasValue && (int)selIdentityType.Value > 0)
            {
                filter = filter & Filter.Where(x => x.IdentityType == selIdentityType.Value);
            }

            if (ctype == Enum.CMSUserType.MallUser || ctype == Enum.CMSUserType.ShopUser || ctype == Enum.CMSUserType.GroupMallUser || ctype == Enum.CMSUserType.GroupShopUser || ctype == Enum.CMSUserType.OperatingUser || ctype == Enum.CMSUserType.MallGroupUser)
            {
                if (ctype == Enum.CMSUserType.MallUser || ctype == Enum.CMSUserType.GroupMallUser || ctype == Enum.CMSUserType.OperatingUser || ctype == Enum.CMSUserType.MallGroupUser)
                {
                    filter = filter & Filter.AnyIn(x => x.MallIDList, msid);
                }
                else
                {
                    filter = filter & Filter.AnyIn(x => x.ShopIDList, msid);
                }
            }
            #endregion 
            count = Count(filter);
            if (isPadding)
            {
                int _skip = (pageIndex - 1) * pageSize;
                return GetList(filter: filter, sort: Sort.Ascending(x => x.ID), limit: pageSize, skip: _skip).ToList();
            }
            else
            {
                return GetList(filter).ToList();
            }
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="identityType">身份类别，1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户</param>
        /// <returns></returns>
        public CMSUser GetUserByUIDAndIdentityType(long uid, Enum.CMSUserType identityType)
        {
            return base.Get(p => p.ID == uid && p.IdentityType == identityType && p.Status == 1);
        }
        /// <summary>
        /// 通过用户第三方绑定关系查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public CMSUser GetUserByOpenID(Dictionary<string, object> param)
        {
            if (param == null || param.Count == 0)
            {
                return null;
            }
            var unionId = string.Empty;
            var liteId = string.Empty;
            var openId = string.Empty;
            if (param.Keys.Contains(nameof(CMSUser.WeiXinUnionID)) && param[nameof(CMSUser.WeiXinUnionID)] != null)
            {
                unionId = param[nameof(CMSUser.WeiXinUnionID)].ToString();
            }
            if (param.Keys.Contains(nameof(CMSUser.WeiXinLiteOpenID)) && param[nameof(CMSUser.WeiXinLiteOpenID)] != null)
            {
                liteId = param[nameof(CMSUser.WeiXinLiteOpenID)].ToString();
            }
            if (param.Keys.Contains(nameof(CMSUser.WeiXinOpenID)) && param[nameof(CMSUser.WeiXinOpenID)] != null)
            {
                openId = param[nameof(CMSUser.WeiXinOpenID)].ToString();
            }
            if (string.IsNullOrWhiteSpace(unionId) && string.IsNullOrWhiteSpace(liteId) && string.IsNullOrWhiteSpace(openId))
            {
                return null;
            }
            var filter = Filter.Where(x => x.Status == 1 &&
            ((!string.IsNullOrWhiteSpace(unionId) && x.WeiXinUnionID == unionId) ||
            (!string.IsNullOrWhiteSpace(liteId) && x.WeiXinLiteOpenID == liteId) ||
            (!string.IsNullOrWhiteSpace(openId) && x.WeiXinOpenID == openId)));
            var user = Get(filter);
            return user;
        }

        /// <summary>
        /// 通过用户名密码查询实体
        /// </summary>
        /// <param name="name">用户名</param>
        /// <param name="pwd">密码</param>
        /// <returns>用户实体</returns>
        public CMSUser LoginMPUserByNameAPWord(string name, string pwd)
        {
            return base.Get(x => x.Name == name && x.Password == pwd && x.Status == 1);
        }

        /// <summary>
        /// 通过用户名密码查询实体
        /// </summary>
        /// <param name="name">用户名</param>
        /// <param name="pwd">密码</param>
        /// <returns>用户实体</returns>
        public CMSUser GetMPUserByNameAPWord(string name, string pwd)
        {
            return base.Get(x => x.Name == name && x.Password == pwd && x.Status == 1);
        }

        /// <summary>
        /// 根据手机号与用户名查找
        /// </summary>
        /// <param name="name">用户登录名称</param>
        /// <param name="mobile">手机号</param>
        /// <returns></returns>
        public CMSUser GetUserByMobile(string name, string mobile)
        {
            var filter = Filter.Eq(nameof(CMSUser.Name), name) & Filter.Eq(nameof(CMSUser.Mobile), mobile);
            return base.Get(filter: filter);
        }

        /// <summary>
        /// 根据ID修改密码
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="password">用户密码</param>
        /// <returns></returns>
        public bool ModifyPassWordById(long id, string password)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), id);
            var update = Update.Set(nameof(CMSUser.Password), password).Set(nameof(CMSUser.ModifyPasswordTime), DateTime.Now);
            var findEn = base.FindOneAndUpdate(filter: filter, update: update);
            if (findEn != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 查找商场下面所有单商场用户
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<CMSUser> GetMallUserByMID(long mid)
        {
            return base.GetList(x => x.MallIDList.Contains(mid) && x.Status == 1 && x.IdentityType == Enum.CMSUserType.MallUser);
        }

        /// <summary>
        /// 判断用户名是否存在
        /// </summary>
        /// <param name="name">登录名</param>
        /// <param name="isEdit">更新状态时</param>
        /// <returns></returns>
        public bool UserIsExists(string name, bool isEdit = true)
        {
            //return base.Get(x => x.Name.ToLower() == name.ToLower() && x.Status == 1) != null;
            //var filter = MPUserRepo.Filter.Eq(nameof(CMSUser.Name), name) & MPUserRepo.Filter.Eq(nameof(CMSUser.Status), 1);
            if (isEdit)
            {
                var filter = MPUserRepo.Filter.Where(x => x.Name == name);//.Eq(nameof(CMSUser.Name), name);
                return base.Get(filter) != null;
            }
            else
            {
                //var filter = MPUserRepo.Filter.Eq(nameof(CMSUser.Name), name) & MPUserRepo.Filter.Eq(nameof(CMSUser.Status), 1);
                var filter = MPUserRepo.Filter.Where(x => x.Name == name) & MPUserRepo.Filter.Ne(nameof(CMSUser.Status), -1);
                return base.Get(filter) != null;
            }
        }

        /// <summary>
        /// 修改时判断用户是否存在
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="name">用户名</param>
        /// <returns></returns>
        public bool ModifyUserIsExists(long userId, string name)
        {
            var filter = MPUserRepo.Filter.Where(x => x.Name == name) & MPUserRepo.Filter.Ne(nameof(CMSUser.Status), -1) & MPUserRepo.Filter.Ne(nameof(CMSUser.ID), userId);
            return base.Get(filter) != null;

        }

        /// <summary>
        /// 修改用户密码
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="oldpwd">原来的用户密码</param>
        /// <param name="newpwd">新的密码</param>
        /// <param name="passwordHistory">历史密码</param>
        /// <param name="updaterUser">更新人</param>
        /// <returns></returns>
        public bool ModifyPassWord(long uid, string oldpwd, string newpwd, List<string> passwordHistory, string updaterUser)
        {

            var model = base.FindOneAndUpdate((x => x.ID == uid && x.Password == oldpwd),
                 u => u.Set(x => x.Password, newpwd)
                 .Set(x => x.ModifyPasswordTime, DateTime.Now)
                 .Set(x => x.UpdateTime, DateTime.Now)
                 .Set(x => x.Updator, updaterUser)
                 .Set(x => x.PasswordHistory, passwordHistory)
                 .Set(x => x.Flag, 1));
            return model != null;
        }
        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="pwd"></param>
        public void ResetPassWord(long uid, string pwd)
        {
            base.UpdateOne(x => x.ID == uid, u => u.Set(x => x.Password, pwd));
        }

        /// <summary>
        /// 修改用户状态
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="status"></param>
        /// <param name="updatorId">修改人ID</param>
        /// <param name="updator">操作人名称</param>
        /// <returns></returns>
        public bool ModifyUserStatus(long uid, int status, long updatorId, string updator)
        {
            return base.FindOneAndUpdate(x => x.ID == uid, u => u.Set(x => x.Status, status).Set(x => x.UpdatorID, updatorId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now)) != null;
        }

        #region 修改用户图片、昵称
        /// <summary>
        /// 修改用户图片、昵称
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="nickName"></param>
        /// <param name="avatar"></param>
        /// <returns></returns>
        public bool ModifyNickName(long userid, string nickName, string avatar)
        {
            var model = base.FindOneAndUpdate((x => x.ID == userid),
                 u => u.Set(x => x.NickName, nickName)
                      .Set(x => x.Avatar, avatar));
            return (model != null);
        }
        #endregion


        /// <summary>
        /// 修改用户信息
        /// </summary>
        /// <param name="entity">用户实体</param>
        [BzLogAdviceAsync(BzType = 25, ConnName = "MongoDB_Mall.MPuserIdentity", DBName = "Mallcoo", EntityName = "Mc.MPUserIdentity.Entity.CMSUser")]
        public bool ModifyMpUser(long id, CMSUser entity)
        {
            var returnModel = base.FindOneAndUpdate((x => x.ID == entity.ID),
                       u => u.Set(x => x.NickName, entity.NickName)
                             .Set(x => x.RealName, entity.RealName)
                             .Set(x => x.LastLoginTime, entity.LastLoginTime)
                             .Set(x => x.LastLoginIP, entity.LastLoginIP)
                             .Set(x => x.Mobile, entity.Mobile)
                             .Set(x => x.City, entity.City)
                             .Set(x => x.Company, entity.Company)
                             .Set(x => x.Avatar, entity.Avatar)
                             .Set(x => x.IdentityType, entity.IdentityType)
                             .Set(x => x.Password, entity.Password)
                             .Set(x => x.PasswordHistory, entity.PasswordHistory)
                             .Set(x => x.RoleIDList, entity.RoleIDList)
                             .Set(x => x.MallIDList, entity.MallIDList)
                             .Set(x => x.MallName, entity.MallName)
                             .Set(x => x.GroupIDList, entity.GroupIDList)
                             .Set(x => x.SubGroupIDList, entity.SubGroupIDList)
                             .Set(x => x.ShopIDList, entity.ShopIDList)
                             .Set(x => x.ShopName, entity.ShopName)
                             .Set(x => x.Email, entity.Email)
                             .Set(x => x.PayType, entity.PayType)
                             .Set(x => x.UpdateTime, entity.UpdateTime)
                             .Set(x => x.Updator, entity.Updator)
                             .Set(x => x.UpdatorID, entity.UpdatorID)
                             .Set(x => x.ModifyPasswordTime, entity.ModifyPasswordTime)
                             .Set(x => x.LastLoginTime, entity.LastLoginTime == null ? DateTime.Now : entity.LastLoginTime)
                             .Set(x => x.Flag, entity.Flag == null ? 1 : entity.Flag)
                             );
            if (returnModel != null)
                return true;
            else
                return false;
        }
        /// <summary>
        /// 修改用户的令牌码
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="secretKey"></param>
        /// <param name="updatorID"></param>
        /// <param name="updatorName"></param>
        /// <returns></returns>
        public bool UpdateSecretKey(long userID, string secretKey = "", long updatorID = 0, string updatorName = "")
        {
            var update = Update.Set(x => x.GoogleAuthSecretKey, secretKey).Set(x => x.UpdateTime, DateTime.Now);
            if (updatorID > 0)
            {
                update = update.Set(x => x.Updator, updatorName).Set(x => x.UpdatorID, updatorID);
            }
            var updateResult = base.FindOneAndUpdate(x => x.ID == userID, update);
            if (updateResult != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 根据用户ID查询有效用户实体
        /// <summary>
        /// 根据用户ID查询有效用户实体
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <returns>实体</returns>
        public CMSUser GetUserByID(long uid)
        {
            return base.Get(x => x.ID == uid && x.Status == 1);
        }
        #endregion 

        #region 根据Name查询用户
        /// <summary>
        /// 根据Name查询有效用户
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="isAll">查询所有</param>
        /// <returns></returns>
        public CMSUser GetUserByName(string userName, bool isAll = false)
        {
            if (isAll)
            {
                return base.Get(x => x.Name == userName);
            }
            else
            {
                return base.Get(x => x.Name == userName && x.Status == 1);
            }
            //var entity= base.Get(x => x.Name.ToLower() == userName.ToLower() && x.Status==1);
            //var entity = base.Get(x => x.Name== userName);
            //return entity;
        }

        /// <summary>
        /// 修改供应商类型状态(注销)
        /// </summary>
        /// <param name="sid">供应商ID</param>
        /// <param name="opid">操作人ID</param>
        /// <param name="opuser">操作人</param>
        /// <param name="delOrRecover">注销还是恢复,默认删除</param>
        /// <returns></returns>
        public bool DelSupplier(long sid, long opid, string opuser, bool delOrRecover = true)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), sid) & Filter.Eq(nameof(CMSUser.IdentityType), Mc.MPUserIdentity.Enum.CMSUserType.SupplierUser);
            var update = Update.Set(nameof(CMSUser.UpdatorID), opid).Set(nameof(CMSUser.Updator), opuser).Set(nameof(CMSUser.UpdateTime), DateTime.Now);
            if (delOrRecover)
            {
                update = update.Set(nameof(CMSUser.Status), -1);
            }
            else
            {
                update = update.Set(nameof(CMSUser.Status), 1);
            }
            return base.FindOneAndUpdate(filter: filter, update: update) != null;
        }

        /// <summary>
        /// 根据Name查询所有用户
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public List<CMSUser> GetAllUserByName(string userName)
        {
            return base.GetList(x => x.Name.ToLower() == userName.ToLower()).ToList();
        }

        #endregion 

        #region 根据Mobile查询

        /// <summary>
        /// 根据Mobile查询
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public bool IsUserMobileExists(string mobile)
        {
            var model = base.Get(x => x.Mobile == mobile && x.Status == 1);
            if (model == null)
                return false;
            else
                return true;
        }

        /// <summary>
        /// 根据手机查询所有相关用户
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public List<CMSUser> GetAllUserByMobile(string mobile)
        {
            return base.GetList(x => x.Mobile.ToLower() == mobile.ToLower()).ToList();
        }


        #endregion

        /// <summary>
        /// 修改微信ＯＰｅｎＩＤ
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="weiXinOpenID"></param>
        /// <returns></returns>
        public void ModifyWeiXinOpenID(long uid, string weiXinOpenID, string lastLoginIP = "")
        {
            if (string.IsNullOrEmpty(lastLoginIP))
            {
                base.UpdateOne(x => x.ID == uid, u => u.Set(x => x.WeiXinOpenID, weiXinOpenID));
            }
            else
            {
                base.UpdateOne(x => x.ID == uid, u => u.Set(x => x.WeiXinOpenID, weiXinOpenID).Set(x => x.LastLoginIP, lastLoginIP)
                    .Set(x => x.LastLoginTime, DateTime.Now).Inc(x => x.LoginCount, 1));
            }
        }

        /// <summary>
        /// 修改快捷方式
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="urlList"></param>
        /// <param name="shortcutsList"></param>
        public void ModifyShortcuts(long uid, List<string> urlList, List<string> shortcutsList)
        {
            base.UpdateOne(x => x.ID == uid, u => u.Set(x => x.Shortcuts, shortcutsList).Set(x => x.ShortcutsUrl, urlList));
        }

        #region 修改图像
        /// <summary>
        /// 修改图像
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="avatar"></param>
        /// <returns></returns>
        public bool ModifyAvatar(long userId, string avatar)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId);
            var update = Update.Set(nameof(CMSUser.Avatar), avatar);
            return (base.FindOneAndUpdate(filter: filter, update: update) != null);
        }
        #endregion

        #region 修改真实姓名
        /// <summary>
        /// 修改真实姓名
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="realName"></param>
        /// <returns></returns>
        public bool ModifyRealName(long userId, string realName)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId);
            var update = Update.Set(nameof(CMSUser.RealName), realName);
            return (base.FindOneAndUpdate(filter: filter, update: update) != null);
        }
        #endregion

        #region 修改手机号
        /// <summary>
        /// 修改手机号
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public bool ModifyMobile(long userId, string mobile)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId);
            var update = Update.Set(nameof(CMSUser.Mobile), mobile);
            return (base.FindOneAndUpdate(filter: filter, update: update) != null);
        }
        #endregion

        #region  根据用户ID修改用户头像、真实姓名
        /// <summary>
        /// 根据用户ID修改用户头像、真实姓名、手机号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="avatar">头像</param>
        /// <param name="mobile">手机号</param>
        /// <param name="realName">真实姓名</param>
        /// <returns></returns>
        public bool ModifyAvatarARNameAPhone(long userId, string avatar = null, string realName = null, string mobile = null)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId);
            var update = Update.Set(x => x.UpdateTime, DateTime.Now);
            if (!string.IsNullOrWhiteSpace(avatar))
            {
                update = update.Set(x => x.Avatar, avatar);
            }
            if (!string.IsNullOrWhiteSpace(realName))
            {
                update = update.Set(x => x.RealName, realName);
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                update = update.Set(x => x.Mobile, mobile);
            }
            return (base.FindOneAndUpdate(filter: filter, update: update) != null);
        }

        #endregion

        #region  根据用户ID修改真实姓名、手机号
        /// <summary>
        /// 根据用户ID修改真实姓名、手机号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mobile">手机号</param>
        /// <param name="realName">真实姓名</param>
        /// <returns></returns>
        public bool ModifyRealNameAPhone(long userId, string mobile, string realName)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId);
            var udpate = Update.Set(nameof(CMSUser.Mobile), mobile).Set(nameof(CMSUser.RealName), realName);
            return (base.FindOneAndUpdate(filter: filter, update: udpate) != null);
        }

        #endregion

        #region 根据用户ID修改用户激活状态
        /// <summary>
        /// 修改激活状态
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="isActivation">1：未激活，2：已激活</param>
        /// <returns></returns>
        public bool ModifyIsActivation(long userId, int isActivation = 2)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId);
            var update = Update.Set(nameof(CMSUser.IsActivation), isActivation);
            return (base.FindOneAndUpdate(filter: filter, update: update) != null);
        }

        #endregion

        #region 修改用户第三方关系
        /// <summary>
        /// 修改用户第三方绑定id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public bool ModifyOpenID(long userId, Dictionary<string, object> param)
        {
            var filter = Filter.Where(x => x.ID == userId);
            UpdateDefinition<CMSUser> update;
            FilterDefinition<CMSUser> filterClear;
            UpdateDefinition<CMSUser> clear;

            if (param.Keys.Contains(nameof(CMSUser.WeiXinOpenID)))
            {
                var weixinopenId = param[nameof(CMSUser.WeiXinOpenID)] ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(weixinopenId.ToString()))
                {
                    filterClear = Filter.Where(x => x.WeiXinOpenID == weixinopenId.ToString());
                    clear = Update.Set(x => x.WeiXinOpenID, string.Empty);
                    UpdateMany(filterClear, clear);
                }
                update = Update.Set(x => x.WeiXinOpenID, weixinopenId.ToString());
                UpdateOne(filter, update);
            }
            if (param.Keys.Contains(nameof(CMSUser.WeiXinLiteOpenID)))
            {
                var weixinliteId = param[nameof(CMSUser.WeiXinLiteOpenID)] ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(weixinliteId.ToString()))
                {
                    filterClear = Filter.Where(x => x.WeiXinLiteOpenID == weixinliteId.ToString());
                    clear = Update.Set(x => x.WeiXinLiteOpenID, string.Empty);
                    UpdateMany(filterClear, clear);
                }
                update = Update.Set(x => x.WeiXinLiteOpenID, weixinliteId.ToString());
                base.UpdateOne(filter, update);
            }
            if (param.Keys.Contains(nameof(CMSUser.WeiXinUnionID)))
            {
                var weixinUnionID = param[nameof(CMSUser.WeiXinUnionID)] ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(weixinUnionID.ToString()))
                {
                    filterClear = Filter.Where(x => x.WeiXinUnionID == weixinUnionID.ToString());
                    clear = Update.Set(x => x.WeiXinUnionID, string.Empty);
                    UpdateMany(filterClear, clear);
                }
                update = Update.Set(x => x.WeiXinUnionID, weixinUnionID.ToString());
                UpdateOne(filter, update);
            }
            return true;
        }
        /// <summary>
        /// 清除所有第三方关系
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ClearOpenID(long userId)
        {
            var filter = Filter.Eq(x => x.ID, userId);
            var update = Update.Unset(x => x.WeiXinOpenID).Unset(x => x.WeiXinLiteOpenID).Unset(x => x.WeiXinUnionID);
            var result = FindOneAndUpdate(filter, update);
            return result != null;
        }


        #endregion

        #region 刷数据仓储方法

        #region 查询除了超级管理员之外拥有超级管理员角色的用户
        /// <summary>
        /// 查询所有拥有超级管理员权限用户
        /// </summary>
        /// <returns></returns>
        public List<CMSUser> GetUserListByRole()
        {
            var filter = Filter.Eq(nameof(CMSUser.RoleIDList), 1);
            return base.GetList(filter: filter);
        }
        #endregion

        #region 通过用户ID修改用户角色
        /// <summary>
        /// 通过用户ID修改用户角色
        /// </summary>
        /// <param name="id"></param>
        /// <param name="roleIdList"></param>
        /// <returns></returns>
        public bool ModifyUserRoleById(long id, List<long> roleIdList)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), id);
            var update = Update.Set(nameof(CMSUser.RoleIDList), roleIdList);
            var findEn = base.FindOneAndUpdate(filter: filter, update: update);
            return findEn != null;
        }

        /// <summary>
        /// 修改用户类型与管理商场
        /// </summary>
        /// <param name="id"></param>
        /// <param name="identityType"></param>
        /// <param name="mallIdList"></param>
        public void ModifyUserRoleAndIdentity(long id, CMSUserType identityType, List<long> mallIdList)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), id);
            var update = Update.Set(nameof(CMSUser.IdentityType), identityType).Set(nameof(CMSUser.MallIDList), mallIdList);
            base.FindOneAndUpdate(filter: filter, update: update);
        }
        #endregion

        #region 删除除admin之外所有内部用户与运营类型账号
        /// <summary>
        /// 删除除开admin的内部用户与运营用户
        /// </summary>
        /// <returns></returns>
        public void ClearUser()
        {
            //删除不等于1的内部用户与运营用户账号
            var filter = Filter.Ne(nameof(CMSUser.ID), 1) & Filter.Ne(nameof(CMSUser.ID), 7144) & Filter.Or(Filter.Eq(nameof(CMSUser.IdentityType), CMSUserType.InnerUser), Filter.Eq(nameof(CMSUser.IdentityType), CMSUserType.OperatingUser));
            var update = Update.Set(nameof(CMSUser.Status), -1);
            base.UpdateMany(filter: filter, update: update);
            //return result.ModifiedCount;
        }

        public long GetClearUser()
        {
            //删除不等于1的内部用户与运营用户账号
            var filter = Filter.Ne(nameof(CMSUser.ID), 1) & Filter.Ne(nameof(CMSUser.ID), 7144) & Filter.Or(Filter.Eq(nameof(CMSUser.IdentityType), CMSUserType.InnerUser), Filter.Eq(nameof(CMSUser.IdentityType), CMSUserType.OperatingUser));

            return base.Count(filter: filter);
        }

        #endregion

        #region 批量插入数据
        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="list"></param>
        public void Inser_Batch(List<CMSUser> list)
        {
            base.InsertBatch(entitys: list);
        }

        #endregion

        #region 根据ID修改商场数据
        /// <summary>
        /// 根据ID修改商场数据
        /// </summary>
        /// <param name="userId">商场ID</param>
        /// <param name="mallIdList">商场ID集合</param>
        public void ModifyMallIDListByUserID(long userId, List<long> mallIdList)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId);
            var update = Update.Set(nameof(CMSUser.MallIDList), mallIdList);
            base.FindOneAndUpdate(filter: filter, update: update);
        }

        #endregion


        #region 更改除admin之外的所有内部账号与运营账号密码

        public CMSUser Get_OpXyc()
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), 54473);
            return base.Get(filter: filter);
        }


        /// <summary>
        /// 更改除admin之外的所有内部账号与运营账号密码
        /// </summary>
        /// <returns></returns>
        public List<CMSUser> Get_ResetUserPwd()
        {
            var filter = Filter.Eq(nameof(CMSUser.Status), Status.Normal);
            var except_Filter = Filter.Ne(nameof(CMSUser.ID), 1);
            var selFilter = Filter.Or(Filter.Eq(nameof(CMSUser.IdentityType), CMSUserType.InnerUser),
                                      Filter.Eq(nameof(CMSUser.IdentityType), CMSUserType.OperatingUser));
            var reset_Filter = filter & except_Filter & selFilter;

            var projection = Projection.Include(nameof(CMSUser.ID)).Include(nameof(CMSUser.Name)).Include(nameof(CMSUser.Email))
                                       .Include(nameof(CMSUser.NickName));
            return base.GetList(filter: reset_Filter, projection: projection);
        }
        #endregion

        #region 修改账号密码
        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="pwd">密码</param>
        /// <returns></returns>
        public bool Modify_ResetPwd(long id, string pwd)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), id);
            var update = Update.Set(nameof(CMSUser.Password), pwd)
                               .Set(nameof(CMSUser.UpdatorID), 7144)
                               .Set(nameof(CMSUser.Updator), "resepwd")
                               .Set(nameof(CMSUser.UpdateTime), DateTime.Now)
                               .Set(nameof(CMSUser.IsActivation), 1);//登录修改密码
            var findEn = base.FindOneAndUpdate(filter: filter, update: update);
            return (findEn != null);
        }
        #endregion

        #endregion

        #region 通过用户名查询信息
        /// <summary>
        /// 通过用户名查询信息
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public CMSUser GetUserByName(string name)
        {
            var filter = Filter.Ne(nameof(CMSUser.Status), -1);//查询不等于删除的数据
            filter = filter & Filter.Where(x => x.Name == name);
            return base.Get(filter: filter);
        }
        #endregion

        #region 更新所属集团子集团商场数据
        /// <summary>
        /// 更新所属集团子集团商场数据
        /// </summary>
        public bool ModifyMallAndGroup(long ID, long currentId, string currentName, List<long> groppIds, List<long> subGroupIds, List<long> mallIDList)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), ID);
            var update = Update
                .Set(nameof(CMSUser.GroupIDList), groppIds)
                .Set(nameof(CMSUser.SubGroupIDList), subGroupIds)
                .Set(nameof(CMSUser.MallIDList), mallIDList)
                .Set(nameof(CMSUser.UpdateTime), DateTime.Now)
                .Set(nameof(CMSUser.Updator), currentName)
                .Set(nameof(CMSUser.UpdatorID), currentId);
            return FindOneAndUpdate(filter: filter, update: update) != null;
        }
        /// <summary>
        /// 获取所有需要更新集团子集团数据的用户（商场不为空的运营用户，多商场用户）
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <returns></returns>
        public List<CMSUser> GetMPUserListByUserType(CMSUserType userType)
        {
            var filter = Filter.Where(x => x.IdentityType == userType && x.Status != -1 && x.LastLoginTime > new DateTime(2020, 1, 1)
            && x.MallIDList != null && x.MallIDList.Count > 0
            && (x.GroupIDList == null || x.GroupIDList.Count == 0)); ;
            var projection = Projection.Include(nameof(CMSUser.ID)).Include(nameof(CMSUser.Name)).Include(nameof(CMSUser.MallIDList));
            return GetList(filter: filter, projection: projection);
        }
        #endregion

        #region 查询用户信息 仅查询用户id与修改密码时间
        /// <summary>
        /// 查询用户信息 仅查询用户id与修改密码时间
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public CMSUser GetCmsUserByIDReturnLitterInclude(long userId)
        {
            var filter = Filter.Eq(nameof(CMSUser.ID), userId) & Filter.Eq(nameof(CMSUser.Status), 1);
            var projection = Projection.Include(x => x.ID).Include(x => x.ModifyPasswordTime);
            return base.Get(filter: filter, projection: projection);
        }
        #endregion

        #region 商场商家分页查询
        /// <summary>
        /// 通过商场商家ID查询用户列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="status"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public Tuple<List<CMSUser>, long> GetListByMID(long mallID, long shopID, int? status, int pageSize, int pageIndex)
        {
            var filter = Filter.Empty;
            if (mallID > 0)
            {
                //查询单商场用户
                filter &= Filter.Where(x => x.MallIDList.Contains(mallID));
                filter &= Filter.Where(x => x.IdentityType == CMSUserType.MallUser || x.IdentityType == CMSUserType.ShopUser);
            }
            if (shopID > 0)
            {
                //查询单商户用户
                filter &= Filter.Where(x => x.ShopIDList.Contains(shopID));
                filter &= Filter.Eq(x => x.IdentityType, CMSUserType.ShopUser);
            }
            if (status != null)
            {
                //状态查询
                filter &= Filter.Eq(x => x.Status, status.Value);
            }
            var sort = Sort.Descending(x => x.Createtime);
            var count = Count(filter);
            var list = GetList(filter, sort: sort, limit: pageSize, skip: pageSize * (pageIndex - 1));
            return new Tuple<List<CMSUser>, long>(list, count);
        }
        #endregion


        #region 通过用户类型查询所有用户，数据兼容处理专用，其他逻辑请勿使用
        /// <summary>
        /// 通过用户类型查询所有用户
        /// </summary>
        /// <param name="identityType"></param>
        /// <returns></returns>
        public List<CMSUser> GetCMSUserListByUserType(CMSUserType identityType)
        {
            var filter = Filter.Where(x => x.IdentityType == identityType);
            return GetList(filter);
        }
        /// <summary>
        /// 保存用户组织关系
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool UpdateUserOrganization(CMSUser user)
        {
            try
            {
                base.UpdateOne(x => x.ID == user.ID, Update.Set(x => x.OrgIDList, user.OrgIDList).Set(x => x.OrgName, user.OrgName));
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region 模糊搜索用户
        /// <summary>
        /// 模糊搜索后台用户
        /// </summary>
        /// <param name="key"></param>
        /// <param name="searchCount"></param>
        /// <returns></returns>
        public List<CMSUser> SearchUser(string key, int searchCount)
        {
            var datetime = DateTime.Today.AddYears(-1);
            var containsUserType = new CMSUserType[] { CMSUserType.MallUser, CMSUserType.MallGroupUser, CMSUserType.OperatingUser };
            var status = new int[] { 0, 1 };
            var filter = Filter.Where(x => x.LastLoginTime > datetime && containsUserType.Contains(x.IdentityType) && status.Contains(x.Status) && x.Name.Contains(key));
            var projection = Projection.Include(nameof(CMSUser.ID)).Include(nameof(CMSUser.Name)).Include(nameof(CMSUser.RealName));
            return GetList(filter: filter, projection: projection, sort: Sort.Ascending(x => x.Name), limit: searchCount);
        }
        #endregion

        /// <summary>
        /// 批量修改为弱密码类型
        /// </summary>
        /// <param name="userIds"></param>
        public void BatchUpdateWeakPwd(List<long> userIds)
        {
            var filter = Filter.Where(x => userIds.Contains(x.ID));
            var update = Update
               .Set(nameof(CMSUser.Flag), 3);

            base.UpdateMany(filter, update);
        }

        /// <summary>
        /// 批量修改为弱密码类型
        /// </summary>
        /// <param name="userIds"></param>
        public void BatchFreezeUser(List<long> userIds)
        {
            var filter = Filter.Where(x => userIds.Contains(x.ID));
            var update = Update
               .Set(nameof(CMSUser.Status), 0);

            base.UpdateMany(filter, update);
        }
    }
}
