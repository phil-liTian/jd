using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Custom.Entity.XC;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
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
            entity = Assignment(entity) as T;
            return entity as T;
        }

        private BaseMPEntity Assignment(BaseMPEntity entity)
        {
            if (CurrentUser != null)
            {
                entity.UpdateTime = DateTime.Now;
                entity.Updator = CurrentUser.UserName;
                entity.UpdatorID = CurrentUser.UserId;
                string strId = entity.GetId() + "";
                if (strId == "0" || string.IsNullOrEmpty(strId))
                {
                    entity.CreateTime = DateTime.Now;
                    entity.Creator = CurrentUser.UserName;
                    entity.CreatorID = CurrentUser.UserId;
                }
            }
            return entity;
        }

        protected virtual void SetOperatorInfo<T>(T entity) where T : BaseMPEntity
        {
            if (CurrentUser != null)
            {
                string id = entity.GetId() + "";
                if (id.Equals("0") || string.IsNullOrWhiteSpace(id))
                {
                    entity.CreateTime = DateTime.Now;
                    entity.Creator = CurrentUser.UserName;
                    entity.CreatorID = CurrentUser.UserId;
                }
                else
                {
                    entity.UpdateTime = DateTime.Now;
                    entity.Updator = CurrentUser.UserName;
                    entity.UpdatorID = CurrentUser.UserId;
                }
            }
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


        protected async Task<(bool, string)> Del<TLong>(MLong_CustomRepostory<TLong> mongoLongRepostory, long id) where TLong : LBaseMPEntity, new()
        {
            var entity =await mongoLongRepostory.GetAsync(x => x.ID == id);
            if (entity != null)
            {
                try
                {
                    entity.IsDel = true;
                    entity = DefaultVal<TLong>(entity);
                    await mongoLongRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                    return (true, "");
                }
                catch (Exception ex)
                {
                    return (false, ex.Message);
                }
            }
            return (false, "未找到要删除的数据");
        }
        protected async Task<(bool, string)> Del<TGUID>(MString_CustomRepostory<TGUID> mongoLongRepostory, string id) where TGUID : GBaseMPEntity, new()
        {
            var entity = await mongoLongRepostory.GetAsync(x => x.ID == id);
            if (entity != null)
            {
                try
                {
                    entity.IsDel = true;
                    entity = DefaultVal<TGUID>(entity);
                    await mongoLongRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                    return (true, "");
                }
                catch (Exception ex)
                {
                    return (false, ex.Message);
                }
            }
            return (false, "未找到要删除的数据");
        }

        protected async Task<List<PutInCoupon>> ChangeCoupon(List<PutInCoupon> oldPutInCoupon, List<PutInCoupon> newPutInCoupon, long mallid,string ThirdPartyID,string ThirdPartyName,long PutInChannelID)
        {
            List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> UpdatePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> DeletePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            if (newPutInCoupon.Count > 0)
            {
                newPutInCoupon.ForEach(e =>
                {
                    if (e.PutID == 0)
                    {
                        AddPutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                        {
                            CardVoucherRuleID = e.RuleID,
                            IsEPMaxGetInfinite = true,
                            IsEDMaxGetInfinite = true,
                            PutInChannelID = PutInChannelID,
                            StoreCount = e.PutInCount,
                            ThirdPartyID = ThirdPartyID,
                            ThirdPartyItemID = $"{ThirdPartyID}_{e.RuleID}",
                            ThirdPartyName = ThirdPartyName,
                            Type = CouponCenter.Enum.CardVoucherType.Coupon
                        });
                    }
                    else
                    {
                        var old = oldPutInCoupon.FirstOrDefault(x => x.PutID == e.PutID);
                        if (old != null)
                        {
                            var UpdatePutInCount = e.UpdatePutInCount.HasValue ? e.UpdatePutInCount.Value : 0;
                            UpdatePutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                            {
                                ID = e.PutID,
                                CardVoucherRuleID = old.RuleID,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = PutInChannelID,
                                StoreCount = UpdatePutInCount,
                                ThirdPartyID = ThirdPartyID,
                                ThirdPartyItemID = $"{ThirdPartyID}_{e.RuleID}",
                                ThirdPartyName = ThirdPartyName,
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            });
                        }
                    }
                });
            }

            if (oldPutInCoupon.Count > 0)
            {
                oldPutInCoupon.ForEach(e =>
                {
                    if (newPutInCoupon.Count(x => x.PutID == e.PutID) == 0)
                    {
                        DeletePutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                        {
                            ID = e.PutID,
                            PutInChannelID = PutInChannelID,
                            ThirdPartyID = ThirdPartyID,
                            ThirdPartyItemID = $"{ThirdPartyID}_{e.RuleID}",
                            ThirdPartyName = ThirdPartyName,
                            Type = CouponCenter.Enum.CardVoucherType.Coupon
                        });
                    }
                });
            }
            
            var requestModel = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
            {
                MallID = mallid,
                UserID = CurrentUser.UserId,
                UserName = CurrentUser.UserName,
            };

            bool needpost = false;
            if (AddPutInCoupon.Count > 0)
            {
                requestModel.AddPutInCoupon = AddPutInCoupon;
                needpost = true;
            }
            if (UpdatePutInCoupon.Count > 0)
            {
                requestModel.UpdatePutInCoupon = UpdatePutInCoupon;
                needpost = true;
            }
            if (DeletePutInCoupon.Count > 0)
            {
                requestModel.DeletePutInCoupon = DeletePutInCoupon;
                needpost = true;
            }
            if (needpost)
            {
                var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(requestModel);
                if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                    {
                        throw new Exception($"券投放失败{putInRes.Message}");
                    }
                    foreach (var putInData in putInRes.Data.ItemResult.Values)
                    {
                        var putInCoupon = newPutInCoupon.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                        if (putInCoupon != null)
                        {
                            putInCoupon.PutID = putInData.PutInID;
                        }
                    }
                }
                else
                {
                    throw new Exception($"券投放失败{putInRes.Message}");
                }
            }
            return newPutInCoupon;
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
        /// <summary>
        /// 所属商场
        /// </summary>
        public List<long> MallIDList { get; set; }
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
        //public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        //{
        //    return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(expr1.Body, expr2.Body), expr1.Parameters);
        //}
        //public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        //{
        //    return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, expr2.Body), expr1.Parameters);
        //}

        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> lambd0, Expression<Func<T, bool>> lambd1)
        {

            ParameterExpression parameter = Expression.Parameter(typeof(T), "item");//这里第二个参数可以是任意字符值
            ExpressionVisitorMy visitor = new ExpressionVisitorMy(parameter);
            Expression left = visitor.Modify(lambd0.Body);//left = {(item.Length > 2)}
            Expression right = visitor.Modify(lambd1.Body);//right = {(item.Length < 4)}
            BinaryExpression expression = Expression.AndAlso(left, right);//expression = {((item.Length > 2) AndAlso (item.Length < 4))}
            lambd0 = Expression.Lambda<Func<T, bool>>(expression, parameter);//lambda = {item => ((item.Length > 2) AndAlso (item.Length < 4))}
            return lambd0;
        }

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> lambd0, Expression<Func<T, bool>> lambd1)
        {

            ParameterExpression parameter = Expression.Parameter(typeof(T), "item");//这里第二个参数可以是任意字符值
            ExpressionVisitorMy visitor = new ExpressionVisitorMy(parameter);
            Expression left = visitor.Modify(lambd0.Body);//left = {(item.Length > 2)}
            Expression right = visitor.Modify(lambd1.Body);//right = {(item.Length < 4)}
            BinaryExpression expression = Expression.OrElse(left, right);//expression = {((item.Length > 2) AndAlso (item.Length < 4))}
            lambd0 = Expression.Lambda<Func<T, bool>>(expression, parameter);//lambda = {item => ((item.Length > 2) AndAlso (item.Length < 4))}
            return lambd0;
        }

    }

    public class ExpressionVisitorMy : ExpressionVisitor
    {
        private ParameterExpression _Parameter
        {
            get;
            set;
        }

        public ExpressionVisitorMy(ParameterExpression ParameterT)
        {
            _Parameter = ParameterT;
        }

        public System.Linq.Expressions.Expression Modify(System.Linq.Expressions.Expression exp)
        {
            Expression e = this.Visit(exp);//这个Visit会根据VisitParameter返回的Expression修改这里的exp变量
            return e;
        }

        protected override Expression VisitParameter(ParameterExpression p)
        {
            //不管传入的是什么参数，都会返回我的参数
            return _Parameter;
        }
    }

}
