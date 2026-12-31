using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API;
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
    /// 猫管家发券2.0主表
    /// </summary>
    public class CatSendCouponService
    {
        #region 初始化
        /// <summary>
        /// 猫管家发券仓储
        /// </summary>
        private CatSendCouponRespositoryAsync catSendAsync
        {
            get { return RepositoryContainer.Resolve<CatSendCouponRespositoryAsync>(); }
        }

        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 投放券管理-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picRepAsync
        {
            get { return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>(); }
        }

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 猫管家投放券管理仓储 针对冻结
        /// </summary>
        private CatPutInCouponManageRespository picmRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<CatPutInCouponManageRespository>();
            }
        }
        #endregion 

        #region 后台

        #region 新增
        /// <summary>
        /// 发券主表信息新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(CatSendCoupon entity)
        {
            return await catSendAsync.Insert_Async(entity: entity);
        }

        /// <summary>
        /// 一次性增加多条
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public async Task InsertBatch_Async(List<CatSendCoupon> list)
        {
            await catSendAsync.InsertBatchAsync(list);
        }

        #endregion

        #region 通过ID删除
        /// <summary>
        /// 通过ID删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> Del_Async(long id)
        {
            return await catSendAsync.Del_Async(id: id);
        }
        #endregion

        #region 通过IDList删除
        /// <summary>
        /// 通过ID删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DelList_Async(List<long> idList)
        {
            return await catSendAsync.DelList_Async(idList: idList);
        }
        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CatSendCoupon> GetByID(long id)
        {
            return await catSendAsync.GetByID(id: id);
        }

        #endregion 

        #region 修改投放ID
        /// <summary>
        /// 修改投放ID
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="putid">投放ID</param>
        /// <returns></returns>
        public async Task<bool> UpdatePutID(long id, long putid)
        {
            return await catSendAsync.UpdatePutID(id: id, putID: putid);
        }
        #endregion

        #region 修改每人最多领取
        /// <summary>
        /// 修改每人最多领取
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="maxGet">最多领取</param>
        /// <returns></returns>
        public async Task<bool> UpdateEPMaxGet(long id, long maxGet)
        {
            return await catSendAsync.UpdateEPMaxGet(id: id, maxGet: maxGet);
        }
        #endregion

        #region 修改每人每天最多领取
        /// <summary>
        /// 修改每人每天最多领取
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="maxGet">最多领取</param>
        /// <returns></returns>
        public async Task<bool> UpdateEPedMaxGet(long id, long maxGet)
        {
            return await catSendAsync.UpdateEPedMaxGet(id: id, maxGet: maxGet);
        }
        #endregion 

        #region 集合新增
        /// <summary>
        /// 发券主表信息新增
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public async Task InsertList_Async(List<CatSendCoupon> list)
        {
            await catSendAsync.InsertList_Async(list: list);
        }
        #endregion

        #region 根据券ID与商家查询
        /// <summary>
        /// 根据券ID与商家查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="cviid">卡券模板ID</param>
        /// <param name="shopIdList">商家ID集合</param>
        /// <returns></returns>
        public async Task<List<CatSendCoupon>> GetListByCVIId(long mallId, long cvrid, List<long> shopIdList)
        {
            return await catSendAsync.GetListByCVIId(mallId: mallId, cvrid: cvrid, shopIdList: shopIdList);
        }
        #endregion

        #region 通过条件查询
        /// <summary>
        /// 通过条件查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="ruleNo">券编号</param>
        /// <param name="ruleName">券名称</param>
        /// <param name="name">发券方名称</param>
        /// <param name="type">发券方</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatSendCoupon>, long>> GetList_Async(long mallId, string ruleNo, string ruleName, string name, VerificationType? type, int pageIndex = 1, int pageSize = 10)
        {
            return await catSendAsync.GetList_Async(mallId: mallId, ruleNo: ruleNo, ruleName: ruleName, name: name, type: type, pageIndex: pageIndex, pageSize: pageSize);
        }

        #endregion
        
        #region 判断当前数据是否插入过
        /// <summary>
        /// 判断商场或商家数据是否已经插入过
        /// </summary>
        /// <param name="cvid">券编号</param>
        /// <param name="type">发券方(2商场；3商家)</param>
        /// <param name="joinShopList">商家集合</param>
        /// <param name="joinMallUserIDList">商场集合</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long? id, long mid, long cvid, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList, AttributeType? attributeType)
        {
            return await catSendAsync.IsExists(id: id, mid: mid, cvid: cvid, type: type, joinShopList: joinShopList, joinMallUserList: joinMallUserList,attributeType:attributeType);
        }

        /// <summary>
        /// 判断商场或商家数据是否已经插入过
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="mid">商场ID</param>
        /// <param name="cvidList">卡券模板ID集合</param>
        /// <param name="type">发放方</param>
        /// <param name="joinShopList">商家集合</param>
        /// <param name="joinMallUserIDList">商场集合</param>
        /// <param name="attributeType">属性</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long? id, long mid, List<long> cvrdList, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList, AttributeType? attributeType)
        {
            return await catSendAsync.IsExists(id: id, mid: mid, cvrdList: cvrdList, type: type, joinShopList: joinShopList, joinMallUserList: joinMallUserList, attributeType: attributeType);
        }

        /// <summary>
        /// 判断商场或商家数据是否已经插入过
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="mid">商场ID</param>
        /// <param name="cvidList">卡券模板ID集合</param>
        /// <param name="type">发放方</param>
        /// <param name="joinShopList">商家集合</param>
        /// <param name="joinMallUserIDList">商场集合</param>
        /// <param name="attributeType">属性</param>
        /// <returns>已经插入过的信息</returns>
        public async Task<List<CatSendCoupon>> IsExistsList(long? id, long mid, List<long> cvrdList, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList, AttributeType? attributeType)
        {
            return await catSendAsync.IsExistsList(id: id, mid: mid, cvrdList: cvrdList, type: type, joinShopList: joinShopList, joinMallUserList: joinMallUserList, attributeType: attributeType);
        }
        #endregion

        #region 修改商场用户信息
        /// <summary>
        /// 修改商场用户信息
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="list">商场用户列表</param>
        /// <param name="uid">用户ID</param>
        /// <param name="operatorN">操作人名称</param>
        /// <returns></returns>
        public async Task<bool> UpdateMallUsrList(long id, List<JoinMallUser> list, long uid, string operatorN)
        {
            return await catSendAsync.UpdateMallUsrList(id: id, list: list, uid: uid, operatorN: operatorN);
        }

        #endregion 

        #region 通过商户ID查询已经生成好的卡券
        /// <summary>
        /// 通过商户与商场ID查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="joinShopList">商户</param>
        /// <returns></returns>
        public async Task<List<CatSendCoupon>> GetListByShopIDList(long mallId, long cvrID, List<Entity.JoinShop> joinShopList, AttributeType attributeType)
        {
            return await catSendAsync.GetListByShopIDList(mallId: mallId,cvrID:cvrID, joinShopList: joinShopList, attributeType: attributeType);
        }


        /// <summary>
        /// 通过商户ID查询已经生成好的卡券
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="cvrIDList">卡券模板ID</param>
        /// <param name="joinShopList">商家</param>
        /// <param name="attributeType">属性</param>
        /// <returns></returns>
        public async Task<List<CatSendCoupon>> GetListByCVRIDListShopIDList(long mallId, List<long> cvrIDList, List<Entity.JoinShop> joinShopList, AttributeType attributeType)
        {
            return await catSendAsync.GetListByCVRIDListShopIDList(mallId: mallId, cvrIDList: cvrIDList, joinShopList: joinShopList, attributeType: attributeType);
        }

        #endregion 

        #region 数据类型转换

        /// <summary>
        /// 数据类型转换
        /// </summary>
        /// <param name="cvilist"></param>
        /// <param name="cvrlist"></param>
        /// <returns></returns>
        private static List<RefCouponListModel> ConvertCouponInfoModel(List<CatSendCoupon> csclist, List<CardVoucherRule> cvrlist, List<CatPutInCouponManage> piclist)
        {
            var rclmlist = new List<RefCouponListModel>();
            RefCouponListModel refModel=null;
            //var rclmlist = Mc.Util.ModelConverter.ConvertObject<List<Entity.CatSendCoupon>, List<RefCouponListModel>>(csclist);

            CardVoucherRule cvr = null;
            CatPutInCouponManage picm = null;

            foreach (var item in csclist)
            {
                cvr = cvrlist.Find(x => x.ID == item.CardVoucherRuleID);
                picm = piclist.Find(x => x.PICMID == item.PICMID);

                if (cvr == null || picm == null)
                {
                    continue;
                }
                refModel = new RefCouponListModel();
                refModel.PutCouponStatus = 1;//默认正常券

                if (picm.StoreOverCount == 0)
                {
                    refModel.PutCouponStatus = 2;
                }
                else if (cvr.IsFixedDate)
                {
                    if (DateTime.Compare(DateTime.Now, cvr.FixedDateEnd) > 0)
                    {
                        refModel.PutCouponStatus = 3;
                    }
                }
                refModel.ID = item.ID;
                refModel.CVRID = cvr.ID;
                refModel.CVRName = cvr.Name;
                refModel.PICMID = picm.PICMID;
                refModel.Type = cvr.Type;
                refModel.StoreOverCount = picm.StoreOverCount;
                #region 拼接描述
                var desc = "";
                if (cvr.IsFixedDate)
                {
                    desc = cvr.FixedDateBegin.ToString("yyyy.MM.dd") + "-" + cvr.FixedDateEnd.ToString("yyyy.MM.dd");
                }
                else
                {
                    if (cvr.DelayEffectiveDays == 0)
                    {
                        desc = string.Format("领券后{0}天内有效", cvr.EffectiveDays);
                    }
                    else
                    {
                        desc = string.Format("领券{0}天后起效,{1}天内有效", cvr.DelayEffectiveDays, cvr.EffectiveDays);
                    }
                }
                #endregion 
                refModel.CVRValidity = desc;

                rclmlist.Add(refModel);
            }

            return rclmlist;
        }

        #endregion

        #endregion

        #region 接口

        #region 选择券列表
        /// <summary>
        /// 选择券列表
        /// </summary>
        /// <param name="param">SelCouponListParam</param>
        /// <returns>Response<List<RefCouponListModel>></returns>
        public async Task<Response<Tuple<List<RefCouponListModel>, long>>> GetCouponList(SelCouponListParam param)
        {
            if (param.MallID < 1)
            {
                return new Response<Tuple<List<RefCouponListModel>, long>>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            //获取主动发券集合
            var data = await catSendAsync.GetPageList(param);

            if (data.Item1 == null || data.Item1.Count == 0)
            {
                return new Response<Tuple<List<RefCouponListModel>, long>>() { Code = Code.Success, Message = Code.Success.Description() };
            }

            //获取券模板信息
            var cvridlist = data.Item1.Select(x => x.CardVoucherRuleID).Distinct().ToList();            
            var cvrlist = await cvrRepAsync.GetListByIDList(cvridlist);
            if (cvrlist == null || cvrlist.Count == 0)
            {
                return new Response<Tuple<List<RefCouponListModel>, long>>() { Code = Code.DataError, Message = Code.DataError.Description() + "；在券模板表中查询不到数据！" };
            }

            //获取投放信息 GetListByPICMID
            var picidlist = data.Item1.Select(x => x.PICMID).Distinct().ToList();
            //var piclist = await picRepAsync.GetList(picidlist);
            var piclist = await picmRepAsync.GetListByPICMID(mallID: param.MallID, picmid: picidlist);
            if (piclist == null || piclist.Count == 0)
            {
                return new Response<Tuple<List<RefCouponListModel>, long>>() { Code = Code.DataError, Message = Code.DataError.Description() + "；在投放表中查询不到数据！" };
            }

            var rclist = ConvertCouponInfoModel(data.Item1, cvrlist, piclist);

            //rclist.OrderByDescending(a => a.StoreOverCount == 0 || a.FixedDateEnd > DateTime.Now);
            //rclist.OrderBy(x => x.PutCouponStatus);

            //跳过条数
            int skip = (param.pageIndex - 1) * param.pageSize;
            List<RefCouponListModel> slist = (from a in rclist orderby a.PutCouponStatus ascending select a).Skip(skip).Take(param.pageSize).ToList();

            return new Response<Tuple<List<RefCouponListModel>, long>>() { Code = Code.Success, Message = Code.Success.Description(), Data = new Tuple<List<RefCouponListModel>, long>(slist, data.Item2) };
        }

        #endregion 



        #endregion 

    }
}
