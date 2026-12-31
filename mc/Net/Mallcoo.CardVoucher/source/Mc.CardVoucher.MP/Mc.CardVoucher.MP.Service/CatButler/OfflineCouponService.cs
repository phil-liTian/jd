using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 线下主动发券
    /// </summary>
    public class OfflineCouponService
    {
        /// <summary>
        /// 线下发券仓储
        /// </summary>
        private OfflineCouponRespositoryAsync offCouponAsync
        {
            get { return RepositoryContainer.Resolve<OfflineCouponRespositoryAsync>(); }
        }

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }

        /// <summary>
        ///投放信息
        /// </summary>
        private PutInCouponManageRepositoryAsync putRepAsync
        {
            get { return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>(); }
        }
        
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<List<OfflineCouponModel>> GetListByMSID(long? shopid, long? mallid, long? uid)
        {
            List<OfflineCouponModel> returnList = new List<OfflineCouponModel>();
            var list = await offCouponAsync.GetListByMSID(shopid: shopid, mallid: mallid,uid:uid);

            if (list != null && list.Count > 0)
            {
                var idlist = list.Select(x => x.CardVoucherRuleID).ToList();
                var cvrlist = await cvrRepAsync.GetListByIDList(idlist);

                var putIDList = list.Select(x => x.PICMID).ToList();
                var putList = await putRepAsync.GetList(putIDList);


                foreach (var item in list)
                {
                    int _totalOverCount = 0;
                    DateTime? _endFixedData = null;
                    bool? _isFixedDate = null;

                    var putEntity = putList.Find(x => x.ID == item.PICMID);
                    if(putEntity!=null)
                    {
                        _totalOverCount = putEntity.StoreOverGount;
                    }
                    if (_totalOverCount > 0)
                    {
                        var cvrEntity = cvrlist.Find(x => x.ID == item.CardVoucherRuleID);
                        var desc = "";
                        if (cvrEntity != null)
                        {
                            _isFixedDate = cvrEntity.IsFixedDate;
                            if (cvrEntity.IsFixedDate) { _endFixedData = cvrEntity.FixedDateEnd; }
                            if (cvrEntity.IsFixedDate)
                            {
                                desc = cvrEntity.FixedDateBegin.ToString("yyyy.MM.dd") + "-" + cvrEntity.FixedDateEnd.ToString("yyyy.MM.dd");
                            }
                            else
                            {
                                if (cvrEntity.DelayEffectiveDays == 0)
                                {
                                    desc = string.Format("领券后{0}天内有效", cvrEntity.EffectiveDays);
                                }
                                else
                                {
                                    desc = string.Format("领券{0}天后起效,{1}天内有效", cvrEntity.DelayEffectiveDays, cvrEntity.EffectiveDays);
                                }
                            }
                        }

                        returnList.Add(new OfflineCouponModel()
                        {
                            ID = item.ID,
                            CVRID = item.CardVoucherRuleID,
                            PIMID = item.PICMID,
                            Type = item.Type,
                            IsFixedDate = _isFixedDate,
                            FixedEndTime = _endFixedData,
                            CVRName = item.CardVoucherRuleName,
                            CVRValidity = desc
                        });
                    }
                }

            }
            return returnList;
        }

        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="entity">发券实体</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="skip">跳过多少条记录</param>
        /// <param name="limit">查询多少条记录</param>
        /// <returns></returns>
        public Task<Tuple<List<OfflineCoupon>, long>> GetList(OfflineCoupon entity, string shopName, int skip = 0, int limit = 10)
        {
            return offCouponAsync.GetList(entity: entity, shopName: shopName, skip: skip, limit: limit);
        }

        /// <summary>
        /// 判断商场或商家数据是否已经插入过
        /// </summary>
        /// <param name="cvid">券编号</param>
        /// <param name="type">发券方(2商场；3商家)</param>
        /// <param name="joinShopList">商家集合</param>
        /// <param name="joinMallUserIDList">商场集合</param>
        /// <returns></returns>
        public Task<bool> IsExists(long? id,long mid, long cvid, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList)
        {
            return offCouponAsync.IsExists(id:id, mid: mid, cvid: cvid, type: type, joinShopList: joinShopList, joinMallUserList: joinMallUserList);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<OfflineCoupon> GetByID(long id)
        {
            return await offCouponAsync.GetAsync(x => x.ID == id);
        }

        /// <summary>
        /// 根据picmid查询
        /// </summary>
        /// <param name="picmid"></param>
        /// <returns></returns>
        public async Task<OfflineCoupon> GetByPICMID(long picmid)
        {
            return await offCouponAsync.GetAsync(x => x.PICMID == picmid);
        }

        /// <summary>
        /// 根据picmid List查询
        /// </summary>
        /// <param name="picmid"></param>
        /// <returns></returns>
        public async Task<List<OfflineCoupon>> GetByPICMIDList(List<long> picmidList)
        {
            
            return await offCouponAsync.GetListAsync(x => picmidList.Contains(x.PICMID));
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<bool> Add(OfflineCoupon entity)
        {
            return offCouponAsync.Add(entity: entity);
        }

        /// <summary>
        /// 添加多条记录
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task AddBatch(List<OfflineCoupon> entityList)
        {
            await offCouponAsync.AddBatch(entityList);
        }

        /// <summary>
        /// 修改投放ID
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="putid">投放ID</param>
        /// <returns></returns>
        public async Task UpdatePutID(long id, long putid)
        {
            await offCouponAsync.UpdatePutID(id: id, putid: putid);
        }

        /// <summary>
        /// 通过ID修改商场用户列表
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="list">商场用户列表</param>
        /// <param name="uid">修改人ID</param>
        /// <param name="operatorN">操作人</param>
        /// <returns></returns>
        public Task<bool> UpdateMallUsrList(long id, List<JoinMallUser> list, long uid, string operatorN)
        {
            return offCouponAsync.UpdateMallUsrList(id: id, list: list, uid: uid, operatorN: operatorN);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> OfflineDel(long id)
        {
            return (await offCouponAsync.FindOneAndDeleteAsync(x => x.ID == id)) != null;
        }

        #region 修改投放量
        /// <summary>
        /// 修改投放量
        /// </summary>
        /// <param name="id">发券ID</param>
        /// <param name="operatorCount">修改的投放数量(正数为加；负数为减)</param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        /// <returns></returns>
        //public Task<bool> UpdateStoreCount(long id, int operatorCount, long operatorID, string operatorName)
        //{
        //    return offCouponAsync.UpdateStoreCount(id: id, operatorCount: operatorCount, operatorID: operatorID, operatorName: operatorName);
        //}

        #endregion


    }
}
