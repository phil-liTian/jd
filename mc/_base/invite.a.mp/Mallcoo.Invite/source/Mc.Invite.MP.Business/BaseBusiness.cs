using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.Invite.MP.Business
{
    public class BaseBusiness
    {
        public User CurrentUser { get; set; } = null;

        protected T DefaultVal<T>(LBaseMPEntity entity) where T : LBaseMPEntity
        {
            entity = Assignment(entity) as LBaseMPEntity;
            return entity as T;
        }
        protected T DefaultVal<T>(GBaseMPEntity entity) where T : GBaseMPEntity
        {
            entity = Assignment(entity) as GBaseMPEntity;
            return entity as T;
        }

        private BaseMPEntity<T> Assignment<T>(BaseMPEntity<T> entity)
        {
            if (CurrentUser != null)
            {

                entity.UpdateTime = DateTime.Now;
                entity.Updator = CurrentUser.UserName;
                entity.UpdatorID = CurrentUser.UserId;
                string strId = entity.ID.ToString();
                if (strId == "0" || string.IsNullOrEmpty(strId))
                {
                    entity.CreateTime = DateTime.Now;
                    entity.Creator = CurrentUser.UserName;
                    entity.CreatorID = CurrentUser.UserId;
                }
            }
            return entity;
        }

        protected async Task<bool> Del<TLong>(MLong_CustomRepostory<TLong> mongoLongRepostory, TLong tlong) where TLong : LBaseMPEntity, new()
        {
            tlong = DefaultVal<TLong>(tlong);
            tlong.IsDel = true;
            try
            {
                await mongoLongRepostory.UpdateOneAsync(x => x.ID == tlong.ID, tlong);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        protected async Task<bool> Del<TGUID>(MString_CustomRepostory<TGUID> mongoGUIDRepostory, TGUID tGUID) where TGUID : GBaseMPEntity, new()
        {
            tGUID = DefaultVal<TGUID>(tGUID);
            tGUID.IsDel = true;
            try
            {
                await mongoGUIDRepostory.UpdateOneAsync(x => x.ID == tGUID.ID, tGUID);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
    }




    public class User
    {
        /// <summary>
        /// 当前登录用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 当前登录用户id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 当前商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 公司
        /// </summary>
        public string Company { get; set; }
        /// <summary>
        /// 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
        /// </summary>
        public int IdentityType { get; set; }
        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 用户认证来源 0：猫酷创建 1.第三方认证
        /// </summary>
        public int AuthType { get; set; }
    }

    public static class Help
    {
        public static bool IsNumericType(this Type o)
        {
            return !o.IsClass && !o.IsInterface && o.GetInterfaces().Any(q => q == typeof(IFormattable));
        }
        public static bool IsNullableNumericType(this Type o)
        {
            if (!o.Name.StartsWith("Nullable")) return false;
            return o.GetGenericArguments()[0].IsNumericType();
        }
        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
             expr1= Expression.Lambda<Func<T, bool>>(Expression.AndAlso(expr1.Body, expr2.Body), expr1.Parameters);
            return expr1;
        }
        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, expr2.Body), expr1.Parameters);
        }
    }
}
