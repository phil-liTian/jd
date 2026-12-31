using MallCoo.Framework.MongoDB;
using Mc.Settlement.Business.Model;
using Mc.Settlement.Entity;
using Mc.Settlement.Enum;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Repository.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlTypes;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Business
{
    public class CashPoolingBusiness
    {

        private CashPoolingDetailRepository _CashPoolingDetailRepository;
        private CashPoolingRepository _CashPoolingRepository;
        private AutoIncrementedRepository _autoIncrementedRepository;
        private CashPlatformBussiness _cashPlatformBussiness;
        public CashPoolingBusiness(CashPoolingDetailRepository cashPoolingDetailRepository, CashPoolingRepository cashPoolingRepository, AutoIncrementedRepository autoIncrementedRepository, CashPlatformBussiness cashPlatformBussiness)
        {

            _CashPoolingDetailRepository = cashPoolingDetailRepository;
            _CashPoolingRepository = cashPoolingRepository;
            _cashPlatformBussiness = cashPlatformBussiness;
            _autoIncrementedRepository = autoIncrementedRepository;
        }

        public async Task<CashPooling> GetInfo(long ID)
        {
            var info = await _CashPoolingRepository.GetAsync(ID);
            return info;
        }

        public async Task<CashPoolingDetailVm<CashPoolingDetail>> GetDetailList(string no, string approveNo, string agreementNo, string mallCashNo, long? mallID, CashPoolingOperationType? operationType, long? cashPlatformID, int pageIndex = 1, int pageSize = 20)
        {
            //Expression<Func<CashPoolingDetail, bool>> exp = null;
            //Expression<Func<CashPoolingDetail, bool>> exp1 = null;
            //if (!string.IsNullOrWhiteSpace(no))
            //{
            //    exp = p => p.No == no;
            //}
            //if (!string.IsNullOrWhiteSpace(approveNo))
            //{
            //    exp1 = p => p.ApproveNo == approveNo;
            //    exp = AndAlse(exp, exp1);
            //}
            //if (!string.IsNullOrWhiteSpace(agreementNo))
            //{
            //    exp1 = p => p.AgreementNo == agreementNo;
            //    exp = AndAlse(exp, exp1);
            //}
            //if (!string.IsNullOrWhiteSpace(mallCashNo))
            //{
            //    exp1 = p => p.MallCashNo == mallCashNo;
            //    exp = AndAlse(exp, exp1);
            //}
            //if (mallID.HasValue)
            //{
            //    exp1 = p => p.MallID == mallID.Value;
            //    exp = AndAlse(exp, exp1);
            //}
            //if (operationType.HasValue)
            //{
            //    exp1 = p => p.OperationType == operationType.Value;
            //    exp = AndAlse(exp, exp1);
            //}
            //if (cashPlatformID.HasValue)
            //{
            //    exp1 = p => p.CashPlatformID == cashPlatformID.Value;
            //    exp = AndAlse(exp, exp1);
            //}
            var exp = GetFilter(no, approveNo, agreementNo, mallCashNo, mallID, operationType, cashPlatformID);
            var data = new CashPoolingDetailVm<CashPoolingDetail>();
            var list = await _CashPoolingDetailRepository.GetListAsync(exp, limit: pageSize, skip: (pageIndex - 1) * pageSize, sortExp: s => s.ID, sortType: SortType.Descending);
            data._list = list;
            data.total = await GetCount(no, approveNo, agreementNo, mallCashNo, mallID, operationType, cashPlatformID);
            return data;
        }
        public async Task<long> GetCount(string no, string approveNo, string agreementNo, string mallCashNo, long? mallID, CashPoolingOperationType? operationType, long? cashPlatformID)
        {
            var exp = GetFilter(no, approveNo, agreementNo, mallCashNo, mallID, operationType, cashPlatformID);
            long count = await _CashPoolingDetailRepository.CountAsync(exp);
            return count;
        }
        public Expression<Func<CashPoolingDetail, bool>> GetFilter(string no, string approveNo, string agreementNo, string mallCashNo, long? mallID, CashPoolingOperationType? operationType, long? cashPlatformID)
        {
            Expression<Func<CashPoolingDetail, bool>> exp = null;
            Expression<Func<CashPoolingDetail, bool>> exp1 = null;
            if (!string.IsNullOrWhiteSpace(no))
            {
                exp = p => p.No == no;
            }
            if (!string.IsNullOrWhiteSpace(approveNo))
            {
                exp1 = p => p.ApproveNo == approveNo;
                exp = AndAlse(exp, exp1);
            }
            if (!string.IsNullOrWhiteSpace(agreementNo))
            {
                exp1 = p => p.AgreementNo == agreementNo;
                exp = AndAlse(exp, exp1);
            }
            if (!string.IsNullOrWhiteSpace(mallCashNo))
            {
                exp1 = p => p.MallCashNo == mallCashNo;
                exp = AndAlse(exp, exp1);
            }
            if (mallID.HasValue)
            {
                exp1 = p => p.MallID == mallID.Value;
                exp = AndAlse(exp, exp1);
            }
            if (operationType.HasValue)
            {
                exp1 = p => p.OperationType == operationType.Value;
                exp = AndAlse(exp, exp1);
            }
            if (cashPlatformID.HasValue)
            {
                exp1 = p => p.CashPlatformID == cashPlatformID.Value;
                exp = AndAlse(exp, exp1);
            }
            return exp;
        }
        private static Expression<Func<T, bool>> AndAlse<T>(Expression<Func<T, bool>> exp, Expression<Func<T, bool>> exp1)
        {
            if (exp == null)
            {
                return exp1;
            }

            if (exp1 == null)
            {
                return exp;
            }

            var parameter = Expression.Parameter(typeof(T));

            var leftVisitor = new ReplaceExpressionVisitor(exp.Parameters[0], parameter);
            var left = leftVisitor.Visit(exp.Body);

            var rightVisitor = new ReplaceExpressionVisitor(exp1.Parameters[0], parameter);
            var right = rightVisitor.Visit(exp1.Body);

            return Expression.Lambda<Func<T, bool>>(
                Expression.AndAlso(left, right), parameter);
        }

        /// <summary>
        /// 检查资金池是否可以进行调整
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public async Task<bool> CheckCashPool(CashPoolingDetail m)
        {
            if (m.OperationType == CashPoolingOperationType.Cashout)
            {

                var cashPool = await _CashPoolingRepository.GetAsync(o => o.MallID == m.MallID && o.CashPlatformID == m.CashPlatformID && o.MchNo == m.MchNo);
                if (cashPool == null)
                {
                    return false;
                }
                decimal tempAmount = Convert.ToDecimal(m.Amount);
                m.Amount = Convert.ToDouble(tempAmount * 100);
                if (cashPool.AvailableMoney < m.Amount)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 添加资金明细
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public async Task CreateCashPoolingDetail(CashPoolingDetail m)
        {
            try
            {
                if (m.ID != 0)
                {
                    throw new Exception("数据有误");
                }
                ///判断该商户有没有对应资金平台得资金池数据
                var info = await _CashPoolingRepository.GetAsync(o => o.MallID == m.MallID && o.CashPlatformID == m.CashPlatformID && o.MchNo == m.MchNo);
                if (info == null)
                {
                    info = new CashPooling();
                    info.Creator = m.Creator;
                    info.CreatorID = m.CreatorID;
                    var cashPlatfrom = await _cashPlatformBussiness.GetInfo(m.CashPlatformID);
                    info.MallCashNo = cashPlatfrom.EName + await SetOrderNum("CashPooling", "MallCashNo");
                }
                info.MallID = m.MallID;
                info.CashPlatformID = m.CashPlatformID;
                info.MchNo = m.MchNo;
                info.Channel = m.Channel;
                info.ChannelName = m.ChannelName;

                m.BeforePoolingAvailableMoney = info.AvailableMoney;
                if (m.OperationType == CashPoolingOperationType.Recharge)
                    info.AvailableMoney += m.Amount;
                else
                    info.AvailableMoney -= m.Amount;
                info.Updator = m.Creator;
                info.UpdatorID = m.CreatorID;
                if (info.ID == 0)
                    await _CashPoolingRepository.InsertAsync(info);
                else
                {
                    await _CashPoolingRepository.UpdateOneAsync(o => o.ID == info.ID, info);
                }
                m.No = await SetOrderNum() + "";
                m.Status = Status.Normal;
                m.CashPoolingID = info.ID;
                m.MallCashNo = info.MallCashNo;
                m.AfterPoolingAvailableMoney = info.AvailableMoney;


                await _CashPoolingDetailRepository.InsertAsync(m);

            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        /// <summary>
        /// 获取商场的资金池信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="CashPlatformID"></param>
        /// <returns></returns>
        public async Task<CashPooling> GetCashPooling(long mallId, long CashPlatformID, string MchNo)
        {
            var data = await _CashPoolingRepository.GetAsync(o => o.MallID == mallId && o.CashPlatformID == CashPlatformID && o.MchNo == MchNo);
            return data;
        }
        /// <summary>
        /// 设置流水号
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<long> SetOrderNum(string tableName = "CashPoolingDetail", string fildID = "No")
        {
            var ID = await _autoIncrementedRepository.GetIncValueAsync(0, tableName, fildID);

            return ID;
        }

        public async Task RefreshCashPooling()
        {
            var UpdateDocument = MongoDB.Bson.BsonDocument.Parse("{$set:{'MchNo':'1273887201','ChannelName':'猫酷微信支付默认服务商','Channel':8}}");
            await _CashPoolingRepository.UpdateManyAsync(x => x.MchNo == null, UpdateDocument, false);
            await _CashPoolingDetailRepository.UpdateManyAsync(x => x.MchNo == null, UpdateDocument, false);
        }
        public class ReplaceExpressionVisitor
        : System.Linq.Expressions.ExpressionVisitor
        {
            private readonly Expression _oldValue;
            private readonly Expression _newValue;

            public ReplaceExpressionVisitor(Expression oldValue, Expression newValue)
            {
                _oldValue = oldValue;
                _newValue = newValue;
            }

            public override Expression Visit(Expression node)
            {
                if (node == _oldValue)
                    return _newValue;
                return base.Visit(node);
            }
        }
    }
}
