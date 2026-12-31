#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using MongoDB.Bson;

namespace Mc.ClientUser.Repository
{
    public class PosTicketBonusRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<PosTicketBonus, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<PosTicketBonus>> GetList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, "", null, null, null, null, null);

            SortDefinition<PosTicketBonus> sort = Sort.Descending(t => t.ID);
            if (status.HasValue && status == PosTicketBonusStatus.WaitApprove)
            {
                sort = Sort.Ascending(t => t.ID);
            }

            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<PosTicketBonus>, long>> GetTupleList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isAssignOrIntervene, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isAssignOrIntervene, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, null);
            SortDefinition<PosTicketBonus> sort = Sort.Descending(t => t.CreateTime);
            if (status.HasValue && status == PosTicketBonusStatus.WaitApprove)
            {
                sort = Sort.Ascending(t => t.CreateTime);
            }

            // 2. 判断是否需要强制使用索引(DelStatus是默认查询正常状态的), 强制使用索引，否则容易走错到其它索引导致慢查询
            BsonValue hint =null;
            if ((applytimeStart.HasValue || applytimeEnd.HasValue) && string.IsNullOrEmpty(cardno) &&  string.IsNullOrEmpty(mobile))
            {
                if (status.HasValue)
                {
                    hint = "MallID_1_Status_1_DelStatus_1_CreateTime_1"; 
                }
                else
                {
                    hint = "MallID_1_CreateTime_1";
                }
            }

            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize, hint: hint);
                
            long count = await CountAsync(filter, hint: hint);

            return new Tuple<List<PosTicketBonus>, long>(list, count);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<PosTicketBonus>> GetList(long? mallID, long? uid, DateTime? applytimeStart=null, DateTime? applytimeEnd=null, Status? delStatus=null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, uid, applytimeStart,applytimeEnd, delStatus);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isAssignOrIntervene, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus)
        {
            var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isAssignOrIntervene, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, null);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<PosTicketBonus> GetFilter(long? mallID, long? uid, DateTime? applytimeStart, DateTime? applytimeEnd, Status? delStatus)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            if (applytimeStart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.CreateTime, applytimeStart.Value));
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (delStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.DelStatus, delStatus));
            }

            var filter = Filter.And(filterList);

            return filter;
        }

        private FilterDefinition<PosTicketBonus> GetFilter(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isAssignOrIntervene, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, long? id)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardno));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (applytimeStart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.CreateTime, applytimeStart.Value));
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (tradetimestart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, tradetimestart.Value));
            }
            if (tradetimeend.HasValue)
            {
                var endtime = tradetimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.TradeTime, endtime));
            }

            if (approvedtimestart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ApprovedTime, approvedtimestart.Value));
            }
            if (approvedtimeend.HasValue)
            {
                var endtime = approvedtimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.ApprovedTime, endtime));
            }

            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            if (verifyErrCode.HasValue)
            {
                if (verifyErrCode.Value == 7)
                {
                    filterList.Add(Filter.Eq(x => x.VerifyErrCode, verifyErrCode.Value));
                }
                else
                {
                    filterList.Add(Filter.Ne(x => x.VerifyErrCode, 7));
                }
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (!string.IsNullOrWhiteSpace(approver))
            {
                filterList.Add(Filter.Eq(x => x.Approver, approver));
            }

            if (isAssignOrIntervene.HasValue)
            {
                List<RVApprovedActionRole> rvAppActionRoleList = new List<RVApprovedActionRole>()
                {
                    RVApprovedActionRole.AssignMallApproved,
                    RVApprovedActionRole.MallApprovedIntervene
                };
                if (isAssignOrIntervene.Value)
                {
                    filterList.Add(Filter.In(x => x.RVApprovedActionRole, rvAppActionRoleList));
                }
                else
                {
                    filterList.Add(Filter.Nin(x => x.RVApprovedActionRole, rvAppActionRoleList));
                }
            }

            if (isInvoiceAutomaticPass.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.IsInvoiceAutomaticPass, isInvoiceAutomaticPass.Value));
            }
            if (receiptActionStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ReceiptActionStatus, receiptActionStatus.Value));
            }
            if (receiptSampleReVerifyStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ReceiptSampleReVerifyStatus, receiptSampleReVerifyStatus.Value));
            }

            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }

        private static void AppendSelfMlgExclude(List<FilterDefinition<PosTicketBonus>> filters, long excludeSelfMlgUserId)
        {
            if (excludeSelfMlgUserId <= 0)
            {
                return;
            }
            filters.Add(Filter.Or(
                Filter.Ne(x => x.DataSource, PosTicketDataSource.MLG),
                Filter.Ne(x => x.CreatorID, excludeSelfMlgUserId)));
        }

        private static List<PosTicketBonus> ExcludeSelfMlg(IEnumerable<PosTicketBonus> list, long excludeSelfMlgUserId)
        {
            if (list == null)
            {
                return null;
            }
            if (excludeSelfMlgUserId <= 0)
            {
                return list as List<PosTicketBonus> ?? list.ToList();
            }
            return list.Where(t => !(t.DataSource == PosTicketDataSource.MLG && t.CreatorID == excludeSelfMlgUserId)).ToList();
        }

        public async Task<PosTicketBonus> GetDefaultOne(long mallId, DateTime? createTime = null, long? curId = 0, bool isMCOutSource = false, long excludeSelfMlgUserId = 0)
        {
            List<RVApprovedActionRole> rvAppActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            if (createTime.HasValue)
            {
                //Filter.Or(Filter.Ne(x => x.ID, curId.Value), Filter.Ne(x => x.ID, curId.Value));
                filterList.Add(Filter.Gte(x => x.CreateTime, createTime.Value));
            }
            //if (curId.HasValue && curId.Value != 0)
            //{
            //    filterList.Add(Filter.Ne(x => x.ID, curId.Value));
            //}
            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            //查询不属于猫酷众包审核的小票
            if (isMCOutSource)
            {
                //filterList.Add(Filter.Ne(x => x.IsMcOutSource, true));
                //不属于猫酷众包审核小票Or(属于猫酷众包审核小票&&审核动作为指派介入)
                //filterList.Add(Filter.And(Filter.Or(Filter.And(Filter.Eq(x => x.IsMcOutSource, true), Filter.In(x => x.RVApprovedActionRole, rvAppActionList)), Filter.Ne(x => x.IsMcOutSource, true))));
                filterList.Add(Filter.Where(t => t.IsMcOutSource != true || (t.IsMcOutSource && rvAppActionList.Contains(t.RVApprovedActionRole))));
            }

            filterList.Add(Filter.And(Filter.Eq(x => x.MallID, mallId), Filter.Eq(x => x.Status, PosTicketBonusStatus.WaitApprove)));
            AppendSelfMlgExclude(filterList, excludeSelfMlgUserId);
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime));
            if (list?.Count > 0 && curId.HasValue && curId.Value != 0)
            {
                list = list.Where(t => t.ID != curId).ToList();
            }
            list = ExcludeSelfMlg(list, excludeSelfMlgUserId);
            if (list?.Count > 0)
            {
                return list.First();
            }
            else
            {
                //没有查到从头开始再查一遍
                List<FilterDefinition<PosTicketBonus>> _filterList = new List<FilterDefinition<PosTicketBonus>>();
                //if (curId.HasValue && curId.Value != 0)
                //{
                //    _filterList.Add(Filter.Ne(x => x.ID, curId.Value));
                //}
                _filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
                if (isMCOutSource)
                {
                    //查询不属于猫酷众包审核的小票
                    //_filterList.Add(Filter.Ne(x => x.IsMcOutSource, true));
                    //不属于猫酷众包审核小票Or(属于猫酷众包审核小票&&审核动作为指派介入)
                    //_filterList.Add(Filter.And(Filter.Or(Filter.And(Filter.Eq(x => x.IsMcOutSource, true), Filter.In(x => x.RVApprovedActionRole, rvAppActionList)), Filter.Ne(x => x.IsMcOutSource, true))));
                    _filterList.Add(Filter.Where(t => t.IsMcOutSource != true || (t.IsMcOutSource && rvAppActionList.Contains(t.RVApprovedActionRole))));
                }
                _filterList.Add(Filter.And(Filter.Eq(x => x.MallID, mallId), Filter.Eq(x => x.Status, PosTicketBonusStatus.WaitApprove)));
                AppendSelfMlgExclude(_filterList, excludeSelfMlgUserId);
                var _filter = Filter.And(_filterList);
                var _list = await GetListAsync(_filter, null, Sort.Ascending(x => x.CreateTime));
                if (_list?.Count > 0 && curId.HasValue && curId.Value != 0)
                {
                    _list = _list.Where(t => t.ID != curId).ToList();
                }
                _list = ExcludeSelfMlg(_list, excludeSelfMlgUserId);
                if (_list?.Count > 0)
                {
                    return _list.First();
                }
                else
                {
                    return null;
                }
            }
        }

        public async Task<List<PosTicketBonus>> GetListExport(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isAssignOrIntervene, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int pageSize, long? id)
        {
            FilterDefinition<PosTicketBonus> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isAssignOrIntervene, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, id.Value);
            }
            else
            {
                filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isAssignOrIntervene, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, null);
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize);

            return list;

        }

        public async Task<PosTicketBonus> CheckIsExist(long mallID, long uid, long? shopid, double? amount, DateTime? tradeTime, string deviceID, string serialNo, string additional1, string additional2, Enum.PayType? payType)
        {
            FilterDefinition<PosTicketBonus> filter;
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();

            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.UID, uid));
            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            filterList.Add(Filter.Ne(x => x.Status, PosTicketBonusStatus.Reject));
            if (shopid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopid.Value));
            }
            if (amount.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Amount, amount.Value));
            }
            if (tradeTime.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.TradeTime, tradeTime.Value));
            }
            if (!string.IsNullOrEmpty(deviceID))
            {
                filterList.Add(Filter.Eq(x => x.DeviceID, deviceID));
            }
            if (!string.IsNullOrEmpty(serialNo))
            {
                filterList.Add(Filter.Eq(x => x.SerialNo, serialNo));
            }
            if (!string.IsNullOrEmpty(additional1))
            {
                filterList.Add(Filter.Eq(x => x.Additional1, additional1));
            }
            if (!string.IsNullOrEmpty(additional2))
            {
                filterList.Add(Filter.Eq(x => x.Additional2, additional2));
            }
            if (payType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PayType, payType.Value));
            }
            filter = Filter.And(filterList);
            var obj = await GetAsync(filter);
            return obj;
        }

        #region OutSourceing专用
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="mallID"></param>
        /// <param name="applytimeStart"></param>
        /// <param name="applytimeEnd"></param>
        /// <param name="tradetimestart"></param>
        /// <param name="tradetimeend"></param>
        /// <param name="approvedtimestart"></param>
        /// <param name="approvedtimeend"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<PosTicketBonus>> OutSourceGetList(List<long> mallIDList, long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isInvoiceAutomaticPass, PosTicketErrorOrderType? errorOrderType, bool? isAssignOrIntervene, string mobile, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int pageIndex = 1, int pageSize = 10)
        {
            var filter = OutSourceGetFilter(mallIDList, mallID, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus, null);

            SortDefinition<PosTicketBonus> sort = Sort.Descending(t => t.CreateTime);
            if (status.HasValue && status == PosTicketBonusStatus.WaitApprove)
            {
                sort = Sort.Ascending(t => t.CreateTime);
            }

            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 猫酷众包-拍照积分列表导出
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="mallID"></param>
        /// <param name="applytimeStart"></param>
        /// <param name="applytimeEnd"></param>
        /// <param name="tradetimestart"></param>
        /// <param name="tradetimeend"></param>
        /// <param name="approvedtimestart"></param>
        /// <param name="approvedtimeend"></param>
        /// <param name="status"></param>
        /// <param name="verifyErrCode"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<PosTicketBonus>> OutSourceGetListExport(List<long> mallIDList, long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isInvoiceAutomaticPass, PosTicketErrorOrderType? errorOrderType, bool? isAssignOrIntervene, string mobile, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int pageSize, long? id)
        {
            FilterDefinition<PosTicketBonus> filter;
            if (id.HasValue)
            {
                filter = OutSourceGetFilter(mallIDList, mallID, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus, id.Value);
            }
            else
            {
                filter = OutSourceGetFilter(mallIDList, mallID, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus, null);
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize);

            return list;

        }

        /// <summary>
        /// 获取列表数量
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="mallID"></param>
        /// <param name="applytimeStart"></param>
        /// <param name="applytimeEnd"></param>
        /// <param name="tradetimestart"></param>
        /// <param name="tradetimeend"></param>
        /// <param name="approvedtimestart"></param>
        /// <param name="approvedtimeend"></param>
        /// <param name="status"></param>
        /// <param name="verifyErrCode"></param>
        /// <returns></returns>
        public async Task<long> OutSourceGetCount(List<long> mallIDList, long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isInvoiceAutomaticPass, PosTicketErrorOrderType? errorOrderType, bool? isAssignOrIntervene, string mobile, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus)
        {
            var filter = OutSourceGetFilter(mallIDList, mallID, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, isInvoiceAutomaticPass, errorOrderType, isAssignOrIntervene, mobile, receiptActionStatus, receiptSampleReVerifyStatus, null);

            long count = await CountAsync(filter);
            return count;
        }


        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="mallID"></param>
        /// <param name="applytimeStart"></param>
        /// <param name="applytimeEnd"></param>
        /// <param name="tradetimestart"></param>
        /// <param name="tradetimeend"></param>
        /// <param name="approvedtimestart"></param>
        /// <param name="approvedtimeend"></param>
        /// <param name="status"></param>
        /// <param name="verifyErrCode"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private FilterDefinition<PosTicketBonus> OutSourceGetFilter(List<long> mallIDList, long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isInvoiceAutomaticPass, PosTicketErrorOrderType? errorOrderType, bool? isAssignOrIntervene, string mobile, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, long? id)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallIDList));
            }
            if (mallID.HasValue && mallID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (applytimeStart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.CreateTime, applytimeStart.Value));
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (tradetimestart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, tradetimestart.Value));
            }
            if (tradetimeend.HasValue)
            {
                var endtime = tradetimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.TradeTime, endtime));
            }

            if (approvedtimestart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ApprovedTime, approvedtimestart.Value));
            }
            if (approvedtimeend.HasValue)
            {
                var endtime = approvedtimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.ApprovedTime, endtime));
            }

            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            if (verifyErrCode.HasValue)
            {
                if (verifyErrCode.Value == 7)
                {
                    filterList.Add(Filter.Eq(x => x.VerifyErrCode, verifyErrCode.Value));
                }
                else
                {
                    filterList.Add(Filter.Ne(x => x.VerifyErrCode, 7));
                }
            }
            if (isInvoiceAutomaticPass.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.IsInvoiceAutomaticPass, isInvoiceAutomaticPass.Value));
            }
            if (errorOrderType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ErrorOrderType, errorOrderType.Value));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (isAssignOrIntervene.HasValue)
            {
                List<RVApprovedActionRole> rvAppActionRoleList = new List<RVApprovedActionRole>()
                {
                    RVApprovedActionRole.AssignMallApproved,
                    RVApprovedActionRole.MallApprovedIntervene
                };
                if (isAssignOrIntervene.Value)
                {
                    filterList.Add(Filter.In(x => x.RVApprovedActionRole, rvAppActionRoleList));
                }
                else
                {
                    filterList.Add(Filter.Nin(x => x.RVApprovedActionRole, rvAppActionRoleList));
                }
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (receiptActionStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ReceiptActionStatus, receiptActionStatus.Value));
            }
            if (receiptSampleReVerifyStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ReceiptSampleReVerifyStatus, receiptSampleReVerifyStatus.Value));
            }
            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            filterList.Add(Filter.Eq(x => x.IsMcOutSource, true));
            //filterList.Add(Filter.Ne(x => x.IsApportion, false));
            var filter = Filter.And(filterList);

            return filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public async Task<PosTicketBonus> GetFindOneUpdatePosTiketBonus(List<long> mallIDList, long mpUserID, int verfiyNumber)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            filterList.Add(Filter.And(Filter.In(x => x.MallID, mallIDList), Filter.Eq(x => x.Status, PosTicketBonusStatus.WaitApprove)));
            filterList.Add(Filter.Where(x => !x.ApproverList.Contains(mpUserID)));
            //filterList.Add(Filter.Lt(x => x.ApproverList.Count, verfiyNumber));
            filterList.Add(Filter.Where(x => x.ApproverList.Count < verfiyNumber));
            filterList.Add(Filter.Ne(x => x.IsReVerify, true));
            filterList.Add(Filter.Eq(x => x.IsMcOutSource, true));
            filterList.Add(Filter.Ne(x => x.IsApportion, false));
            filterList.Add(Filter.Ne(x => x.IsInvoiceAutomaticPass, true));
            //var filter1 = Filter.And(filterList);
            //filterList.Add(Filter.Where(x => x.ApproverList==null));
            var filter = Filter.And(filterList);

            //var posTiketBonus = await FindOneAndUpdateAsync(filter,PosTicketBonusRepo.Update.Set(t => t.ApproverList, new List<long> { mpUserID}));
            //if (posTiketBonus == null)
            //{
            //    posTiketBonus = await FindOneAndUpdateAsync(filter1, PosTicketBonusRepo.Update.Push(t => t.ApproverList,mpUserID));
            //}
            var ptBonus = await GetAsync(filter, null, Sort.Ascending(x => x.CreateTime), readPreference: ReadPreference.PrimaryPreferred);
            if (ptBonus == null)
            {
                return ptBonus;
            }

            List<long> approverList = new List<long>();
            if (ptBonus.ApproverList != null)
            {
                approverList = ptBonus.ApproverList;
            }
            approverList.Add(mpUserID);
            //var posTiketBonus = await FindOneAndUpdateAsync(filterExp:t=>t.ID==ptBonus.ID&&!t.ApproverList.Contains(mpUserID)&&t.ApproverList.Count< verfiyNumber,update:PosTicketBonusRepo.Update.Push(t=>t.ApproverList, mpUserID));
            var posTiketBonus = await FindOneAndUpdateAsync(filterExp: t => t.ID == ptBonus.ID && !t.ApproverList.Contains(mpUserID) && t.ApproverList.Count < verfiyNumber, update: PosTicketBonusRepo.Update.Set(t => t.ApproverList, approverList));
            if (posTiketBonus == null)
            {
                posTiketBonus = await GetFindOneUpdatePosTiketBonus(mallIDList, mpUserID, verfiyNumber);
            }
            return posTiketBonus;
            //var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime));

            //if (list != null && list.Count > 0)
            //{
            //    return list.First();
            //}
            //else
            //{
            //    return null;
            //}

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public async Task<PosTicketBonus> GetWaitApprovePosPosTiketBonus(List<long> mallIDList, long mpUserID, int verfiyNumber)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            filterList.Add(Filter.And(Filter.In(x => x.MallID, mallIDList), Filter.Eq(x => x.Status, PosTicketBonusStatus.WaitApprove)));
            filterList.Add(Filter.Where(x => !x.ApproverList.Contains(mpUserID)));
            filterList.Add(Filter.Where(x => x.ApproverList.Count < verfiyNumber));
            filterList.Add(Filter.Ne(x => x.IsReVerify, true));
            filterList.Add(Filter.Eq(x => x.IsMcOutSource, true));
            filterList.Add(Filter.Ne(x => x.IsApportion, false));
            filterList.Add(Filter.Ne(x => x.IsInvoiceAutomaticPass, true));
            var filter = Filter.And(filterList);

            var posTiketBonus = await GetAsync(filter, null, Sort.Ascending(x => x.CreateTime), readPreference: ReadPreference.PrimaryPreferred);
            return posTiketBonus;
        }

        public async Task<PosTicketBonus> GetWaitApprovePosTiketBonus(List<long> mallIDList)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            filterList.Add(Filter.And(Filter.In(x => x.MallID, mallIDList), Filter.Eq(x => x.Status, PosTicketBonusStatus.WaitApprove)));
            var filter = Filter.And(filterList);
            var posTicketBonus = await GetAsync(filter, null, Sort.Ascending(x => x.CreateTime));
            return posTicketBonus;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<PosTicketBonus> GetFindOneUpdatePosTiketBonus(long mallID, long mpUserID, int verfiyNumber)
        {
            var endTime = DateTime.Now;
            var startTime = endTime.Date.AddDays(-15);
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            filterList.Add(Filter.And(Filter.Eq(x => x.MallID, mallID), Filter.Eq(x => x.Status, PosTicketBonusStatus.WaitApprove)));
            filterList.Add(Filter.Gte(x => x.CreateTime, startTime));
            filterList.Add(Filter.Lte(x => x.CreateTime, endTime));
            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));
            filterList.Add(Filter.Where(x => !x.ApproverList.Contains(mpUserID)));
            filterList.Add(Filter.Where(x => x.ApproverList.Count < verfiyNumber)); 
            filterList.Add(Filter.Ne(x => x.IsReVerify, true));
            filterList.Add(Filter.Eq(x => x.IsMcOutSource, true));
            filterList.Add(Filter.Ne(x => x.IsApportion, false));
            filterList.Add(Filter.Ne(x => x.IsInvoiceAutomaticPass, true));

            var filter = Filter.And(filterList);

            return await GetAsync(filter, null, Sort.Ascending(x => x.CreateTime), readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 开放平台提供接口
        public async Task<List<PosTicketBonus>> GetListWebForOpen(long mallId = 0, long shopId = 0, long userId = 0, string mobile = "",DateTime? createStartTime = null, DateTime? createEndTime = null, 
            List<int> statusList = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterWebForOpen(mallId, shopId, userId, mobile, createStartTime, createEndTime, statusList, id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }

        public async Task<long> GetCountWebForOpen(long mallId = 0, long shopId = 0, long userId = 0, string mobile = "",DateTime? createStartTime = null, DateTime? createEndTime = null, 
            List<int> statusList = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterWebForOpen(mallId, shopId, userId, mobile, createStartTime, createEndTime, statusList, id);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<PosTicketBonus> GetFilterWebForOpen(long mallId = 0, long shopId = 0, long userId = 0, string mobile = "", DateTime? createStartTime = null, DateTime? createEndTime = null,
            List<int> statusList = null, long? id = null)
        {
            List<FilterDefinition<PosTicketBonus>> filterList = new List<FilterDefinition<PosTicketBonus>>();
            if (mallId > 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId));
            }
            if (shopId > 0)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopId));
            }
            if (userId > 0)
            {
                filterList.Add(Filter.Eq(x => x.UID, userId));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, createEndTime.Value));
            }
            if (statusList != null && statusList.Count > 0)
            {
                List<PosTicketBonusStatus> posTicketBonusStatuses = new List<PosTicketBonusStatus>();
                foreach (var status in statusList) {
                    try
                    {
                        if (posTicketBonusStatuses.Contains((PosTicketBonusStatus)status) == false)
                        {
                            posTicketBonusStatuses.Add((PosTicketBonusStatus)status);
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }

                filterList.Add(Filter.Where(x => posTicketBonusStatuses.Contains(x.Status)));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            filterList.Add(Filter.Eq(x => x.DelStatus, Status.Normal));

            var filter = Filter.And(filterList);
            return filter;
        }

        #endregion
    }
}
