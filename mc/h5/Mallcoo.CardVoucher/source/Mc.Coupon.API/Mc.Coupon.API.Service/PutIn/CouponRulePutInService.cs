using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.CardVoucher.Enum;
using System.Collections;
using Mc.Coupon.API.Repository;
using Mc.CardVoucher.Entity;
using MongoDB.Driver;
using MongoDB.Repository;
using Mc.Util;
using Mc.CardVoucher.API.Business;

namespace Mc.Coupon.API.Service.PutIn
{
    /// <summary>
    /// 券模板投放服务
    /// </summary>
    public class CouponRulePutInService
    {
        #region 初始化

        /// <summary>
        /// 卡券模板Repository
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRep = RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 卡券模板投放Repository
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRep = RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();

        /// <summary>
        /// 商户优惠表-异步仓储
        /// </summary>
        private ShopPromotionRepositoryAsync spRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopPromotionRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商户团购表-异步仓储
        /// </summary>
        private ShopGrouponRepositoryAsync sgRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopGrouponRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商户与活动表-异步仓储
        /// </summary>
        private ShopActivityRepositoryAsync saRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopActivityRepositoryAsync>();
            }
        }

        #endregion


        #region 投放批量接口

        #region 投放批量接口，支持新增投放，修改投放，删除投放

        /// <summary>
        /// 投放批量接口，支持新增投放，修改投放，删除投放
        /// </summary>
        /// <param name="putinList"></param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponBatchModel>> PutInCouponBatch(PutInCouponsParam putinList)
        {
            #region 校验模型

            //校验是否为空
            APIResponse<PutInCouponBatchModel> result = new APIResponse<PutInCouponBatchModel>();
            result.Data = new PutInCouponBatchModel();//代表失败的券的id，初始化为0
            string failMessage = null;

            if (putinList == null)
            {
                result.Code = ClientCode.APIClientCode.DataIsNull;
                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                return result;
            }

            //数据为空
            if (putinList.AddPutInCoupon.Count() < 1 && putinList.UpdatePutInCoupon.Count() < 1 && putinList.DeletePutInCoupon.Count() < 1)
            {
                result.Code = ClientCode.APIClientCode.DataIsNull;
                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                return result;
            }

            //用户或者商场信息不完整
            if (putinList.MallID < 1 || putinList.UserID < 1 || string.IsNullOrEmpty(putinList.UserName))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            //修改数据，必须有putinid
            if (putinList.UpdatePutInCoupon.Any(l => l.ID < 1) || putinList.DeletePutInCoupon.Any(l => l.ID < 1))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            #endregion

            #region 检查数据

            List<PutInCouponEntity> allPutInList = new List<PutInCouponEntity>();
            allPutInList.AddRange(putinList.UpdatePutInCoupon);
            allPutInList.AddRange(putinList.DeletePutInCoupon);

            //删除和修改存在重复数据
            if (allPutInList.GroupBy(l => l.ID).Any(l => l.Count() > 1))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }


            #region 判断投放数据及其对应券模板数据是否正常

            var tempfilterForPICM = PutInCouponManageRepositoryAsync.Filter.In(nameof(PutInCouponManage.ID), allPutInList.Select(l => l.ID))
                  & PutInCouponManageRepositoryAsync.Filter.Eq(nameof(PutInCouponManage.MallID), putinList.MallID);
            var tempprojectionForPICM = PutInCouponManageRepositoryAsync.Projection
                .Include(nameof(PutInCouponManage.ID))
                .Include(nameof(PutInCouponManage.CardVoucherRuleID))
                .Include(nameof(PutInCouponManage.StoreOverGount))
                .Include(nameof(PutInCouponManage.State));
            var tempPicmList = await picmRep.GetListAsync(tempfilterForPICM, tempprojectionForPICM);
            if (tempPicmList.Any(l => l.State != State.Normal))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = "传入的投放数据包含状态异常的投放数据";
                return result;
            }

            #region 判断 投放 跟 券模板 所属关系是否正确
            foreach (var putIn in allPutInList)
            {
                var tempPicm = tempPicmList.FirstOrDefault(x => x.ID == putIn.ID);
                if (tempPicm == null) { continue; }
                //如果传入券模板ID，则判断是否匹配，如果没传入，则自动赋值券模板ID
                if (putIn.CardVoucherRuleID > 0 && putIn.CardVoucherRuleID != tempPicm.CardVoucherRuleID)
                {
                    result.Code = ClientCode.APIClientCode.ParamError;
                    result.Message = "传入的投放数据与券模板对应异常";
                    return result;
                }
                putIn.CardVoucherRuleID = tempPicm.CardVoucherRuleID;
            }
            #endregion

            #endregion

            allPutInList.AddRange(putinList.AddPutInCoupon);

            //没有传入任何投放相关的数据
            if (allPutInList.Count() < 1)
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            //数据基本格式校验
            if (putinList.AddPutInCoupon.Any(l => l.CardVoucherRuleID < 1 || l.StoreCount < 1))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            #region 检验库存操作是否可能成功

            //先取出所有需要操作的券模板ID和库存信息
            Dictionary<long, int> dictCoupon = new Dictionary<long, int>();//储存的是卡券ID和当前库存

            var rulelist = allPutInList.Select(l => l.CardVoucherRuleID);
            var filterForCVR = CardVoucherRuleRepositoryAsync.Filter.In(nameof(CardVoucherRule.ID), rulelist)
                            & CardVoucherRuleRepositoryAsync.Filter.Eq(nameof(CardVoucherRule.MallID), putinList.MallID);
            var projectionForCVR = CardVoucherRuleRepositoryAsync.Projection.Include(nameof(CardVoucherRule.ID))
                .Include(nameof(CardVoucherRule.RuleNo))
                .Include(nameof(CardVoucherRule.StoreOverCount))
                .Include(nameof(CardVoucherRule.State))
                .Include(nameof(CardVoucherRule.Type));
            var cvrList = await cvrRep.GetListAsync(filterForCVR, projectionForCVR);

            //遍历，初始化dictCoupon
            foreach (var item in cvrList)
            {
                var tempFailItem = allPutInList.First(l => l.CardVoucherRuleID == item.ID);
                tempFailItem.Type = item.Type;
                if (item.State != State.Normal)//出现已被删除的券模板
                {
                    result.Data.FailKey = tempFailItem.ThirdPartyID.ToString() + (tempFailItem.ThirdPartyItemID != null ? tempFailItem.ThirdPartyItemID.ToString() : null);
                    result.Code = ClientCode.APIClientCode.CouponDelete;
                    result.Message = ClientCode.APIClientCode.CouponDelete.Description();
                    return result;
                }
                dictCoupon.Add(item.ID, item.StoreOverCount);
            }

            //如果是新增，不支持新增库存为负数
            if (putinList.AddPutInCoupon.Any(l => l.StoreCount < 1))//出现新增为负的库存
            {
                var tempFailItem = putinList.AddPutInCoupon.First(l => l.StoreCount < 1);
                result.Data.FailKey = tempFailItem.ThirdPartyID.ToString() + (tempFailItem.ThirdPartyItemID != null ? tempFailItem.ThirdPartyItemID.ToString() : null);
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = "新增投放库存不能为负数";
                return result;
            }

            #endregion

            #region 计算删除回收的当前库存

            if (putinList.DeletePutInCoupon.Count() > 0)//存在删除的
            {
                var deleteRuleIds = putinList.DeletePutInCoupon.Select(l => l.ID);
                var filterForPICM = PutInCouponManageRepositoryAsync.Filter.In(nameof(PutInCouponManage.ID), deleteRuleIds)
                    & PutInCouponManageRepositoryAsync.Filter.Eq(nameof(PutInCouponManage.MallID), putinList.MallID);
                var projectionForPICM = PutInCouponManageRepositoryAsync.Projection.Include(nameof(PutInCouponManage.ID)).Include(nameof(PutInCouponManage.StoreOverGount));
                var picmList = await picmRep.GetListAsync(filterForPICM, projectionForPICM);
                foreach (var item in putinList.DeletePutInCoupon)//附加剩余库存，放入模型中
                {
                    item.StoreCount = -picmList.First(l => l.ID == item.ID).StoreOverGount;
                }
            }

            foreach (var item in allPutInList)
            {
                dictCoupon[item.CardVoucherRuleID] += -item.StoreCount;
            }

            #endregion

            #region 判断投放之后是否会出现库存不足的情况

            if (dictCoupon.Any(l => l.Value < 0))
            {
                //经过本次投放之后，当前会出现库存不足
                var tempFailItem = allPutInList.First(l => l.CardVoucherRuleID == dictCoupon.First(p => p.Value < 0).Key);
                result.Data.FailKey = tempFailItem.ThirdPartyID.ToString() + (tempFailItem.ThirdPartyItemID != null ? tempFailItem.ThirdPartyItemID.ToString() : null);
                result.Code = ClientCode.APIClientCode.StockNotEnough;
                result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                return result;
            }

            #endregion

            #endregion

            #region 执行操作

            //执行结果
            PutInCouponsParam successPutInList = new PutInCouponsParam() { MallID = putinList.MallID, UserID = putinList.UserID, UserName = putinList.UserName };
            ClientCode.APIClientCode operatingReult = ClientCode.APIClientCode.Success;//执行结果

            //1、执行删除
            foreach (var item in putinList.DeletePutInCoupon)
            {
                var resettingPutInResponse = await this.ResettingPutInStock(item, putinList.MallID, putinList.UserID, putinList.UserName);
                string thirdKey = item.ThirdPartyID.ToString() + (item.ThirdPartyItemID != null ? item.ThirdPartyItemID.ToString() : null);
                if (resettingPutInResponse.Code != ClientCode.APIClientCode.Success)
                {
                    result.Data.FailKey = thirdKey;
                    failMessage = resettingPutInResponse.Code.Description();// "删除投放失败";
                    operatingReult = resettingPutInResponse.Code;
                    break;
                }
                else
                {
                    var thirdEntity = ModelConverter.ConvertObject<PutInCouponManage, PutInEntity>(resettingPutInResponse.Data);
                    thirdEntity.PutInID = resettingPutInResponse.Data.ID;
                    result.Data.ItemResult.Add(thirdKey, thirdEntity);//增加数据
                }

                successPutInList.DeletePutInCoupon.Add(item);
            }

            //2、执行更新
            if (operatingReult == ClientCode.APIClientCode.Success)//前面执行成功
            {
                //查询出当前投放信息
                var putManeList = new List<PutInCouponManage>();
                if (putinList.UpdatePutInCoupon != null && putinList.UpdatePutInCoupon.Count > 0)
                {
                    var putIdList = putinList.UpdatePutInCoupon.Select(o => o.ID).ToList();
                    putManeList = await picmRep.GetListAsync(x => putIdList.Contains(x.ID));
                }
                foreach (var item in putinList.UpdatePutInCoupon.OrderBy(l => l.StoreCount))
                {
                    var putManage = putManeList.Find(x => x.ID == item.ID);
                    var operatingPutInResponse = await OperatingPutIn(item, putinList.MallID, putinList.UserID, putinList.UserName);
                    string thirdKey = item.ThirdPartyID.ToString() + (item.ThirdPartyItemID != null ? item.ThirdPartyItemID.ToString() : null);
                    if (operatingPutInResponse.Code != ClientCode.APIClientCode.Success)
                    {
                        result.Data.FailKey = thirdKey;
                        failMessage = operatingPutInResponse.Code.Description();// "更新投放失败";
                        operatingReult = operatingPutInResponse.Code;
                        break;
                    }
                    else
                    {
                        var thirdEntity = ModelConverter.ConvertObject<PutInCouponManage, PutInEntity>(operatingPutInResponse.Data);
                        thirdEntity.PutInID = operatingPutInResponse.Data.ID;
                        result.Data.ItemResult.Add(thirdKey, thirdEntity);//增加数据
                    }
                    item.IsEDMaxGetInfinite = putManage.IsEDMaxGetInfinite;
                    item.IsEPMaxGetInfinite = putManage.IsEPMaxGetInfinite;
                    item.IsEPEDMaxGetInfinite = putManage.IsEPEDMaxGetInfinite;
                    item.EPMaxGet = putManage.EPMaxGet;
                    item.EDMaxGet = putManage.EDMaxGet;
                    item.EPEDMaxGet = putManage.EPEDMaxGet;
                    successPutInList.UpdatePutInCoupon.Add(item);
                }
            }

            //3、执行新增
            if (operatingReult == ClientCode.APIClientCode.Success)//前面执行成功
            {
                foreach (var item in putinList.AddPutInCoupon)
                {
                    CardVoucherRule cvr = cvrList.First(l => l.ID == item.CardVoucherRuleID);
                    if(item.Type == CardVoucherType.None) { item.Type = cvr.Type; }
                    var initPutResponse = await InitPutInCoupon(item, putinList.MallID, putinList.UserID, putinList.UserName);
                    string thirdKey = item.ThirdPartyID.ToString() + (item.ThirdPartyItemID != null ? item.ThirdPartyItemID.ToString() : null);
                    if (initPutResponse.Code != ClientCode.APIClientCode.Success)
                    {
                        result.Data.FailKey = thirdKey;
                        failMessage = initPutResponse.Code.Description();//"新增投放失败";
                        operatingReult = initPutResponse.Code;
                        break;
                    }
                    else
                    {
                        var thirdEntity = ModelConverter.ConvertObject<PutInCouponManage, PutInEntity>(initPutResponse.Data);
                        thirdEntity.PutInID = initPutResponse.Data.ID;
                        result.Data.ItemResult.Add(thirdKey, thirdEntity);//增加数据
                    }
                    item.ID = initPutResponse.Data.ID;
                    successPutInList.AddPutInCoupon.Add(item);
                }
            }

            #endregion

            //回滚投放操作（前面有投放失败的）
            if (operatingReult != ClientCode.APIClientCode.Success)
            {
                await RollBack(successPutInList);
            }

            //更新商户是否有相关 团购/优惠/活动
            await ShopRelation(putinList, operatingReult);

            result.Code = operatingReult;
            result.Message = failMessage ?? operatingReult.Description();
            return result;
        }
        #endregion

        #region 回滚投放操作
        /// <summary>
        /// 回滚投放操作
        /// </summary>
        /// <param name="successPutInList">成功的投放信息</param>
        /// <returns></returns>
        private async Task<APIResponse> RollBack(PutInCouponsParam successPutInList)
        {
            APIResponse response = new APIResponse();

            //执行逆操作,这边的回滚顺序按照重要性就行排序回滚
            foreach (var item in successPutInList.DeletePutInCoupon)//回滚删除
            {
                await ResettingPutInStockRollBack(item, successPutInList.MallID, successPutInList.UserID, successPutInList.UserName);
            }

            foreach (var item in successPutInList.UpdatePutInCoupon)//回滚修改
            {
                await OperatingPutInRollBack(item, successPutInList.MallID, successPutInList.UserID, successPutInList.UserName);
            }

            foreach (var item in successPutInList.AddPutInCoupon)//回滚新增
            {
                await InitPutInCouponRollBack(item, successPutInList.MallID, successPutInList.UserID, successPutInList.UserName);
            }

            return response;
        }
        #endregion

        #region 更新商户是否有相关 团购/优惠/活动
        /// <summary>
        /// 更新商户是否有相关 团购/优惠/活动
        /// </summary>
        /// <param name="putinList">投放信息</param>
        /// <param name="operatingReult">投放操作结果</param>
        /// <returns></returns>
        private async Task ShopRelation(PutInCouponsParam putinList, ClientCode.APIClientCode operatingReult)
        {
            if (operatingReult != ClientCode.APIClientCode.Success) { return; }

            foreach (var item in putinList.DeletePutInCoupon)
            {
                switch (item.PutInChannelID)
                {
                    case 3:
                        //通过投放ID删除优惠与商户的关系数据
                        await spRepAsync.DeleteManyAsync(x => x.PICMID == item.ID);
                        break;
                    case 4:
                        //通过投放ID删除团购与商户的关系数据
                        await sgRepAsync.DeleteManyAsync(x => x.PICMID == item.ID);
                        break;
                    case 2:
                        //通过投放ID删除活动与商户的关系数据
                        await saRepAsync.DeleteManyAsync(x => x.PICMID == item.ID);
                        break;
                }
            }

            foreach (var item in putinList.AddPutInCoupon)
            {
                //更新商户是否存在优惠及团购
                switch (item.PutInChannelID)
                {
                    case 2:
                        await OtherSysService.GetInstance.UpdateShopHasActivity(putinList.MallID, item.CardVoucherRuleID, true, Convert.ToInt64(item.ThirdPartyID), item.ID);
                        break;
                    case 3:
                        await OtherSysService.GetInstance.UpdateShopHasPromotion(putinList.MallID, item.CardVoucherRuleID, true, Convert.ToInt64(item.ThirdPartyID), item.ID);
                        break;
                    case 4:
                        await OtherSysService.GetInstance.UpdateShopHasGroupon(putinList.MallID, item.CardVoucherRuleID, true, Convert.ToInt64(item.ThirdPartyID), item.ID);
                        break;
                }
            }
        }
        #endregion

        #region 重置库存与回滚操作

        /// <summary>
        /// 重置投放的库存
        /// </summary>
        /// <param name="id">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponManage>> ResettingPutInStock(PutInCouponEntity entity, long mallID, long userID, string userName)
        {
            //重置库存
            var data = await picmRep.ResettingStock(entity, mallID, userID, userName);
            //判断是否重置成功
            if (data == null || data.ID < 1)
            {
                return new APIResponse<PutInCouponManage>() { Code = ClientCode.APIClientCode.Failure, Message = Code.Failure.Description() };
            }

            if (data.StoreOverGount > 0)//这边是重新取得可用库存
            {
                await cvrRep.OperatingStoreOverGount(data.CardVoucherRuleID, data.StoreOverGount, mallID, userID, userName);
            }

            return new APIResponse<PutInCouponManage>() { Code = ClientCode.APIClientCode.Success, Message = Code.Success.Description(), Data = data };
        }


        /// <summary>
        /// 重置投放的库存回滚
        /// </summary>
        /// <param name="id">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        public async Task ResettingPutInStockRollBack(PutInCouponEntity entity, long mallID, long userID, string userName)
        {
            //重置库存回滚
            await picmRep.ResettingStockRollBack(entity, mallID, userID, userName);

            await cvrRep.OperatingStoreOverGount(entity.CardVoucherRuleID, -entity.StoreCount, mallID, userID, userName);

        }
        #endregion

        #region 修改投放数据（包括库存）及回滚操作

        /// <summary>
        /// 修改券库存投放数据
        /// </summary>
        /// <param name="picList">投放集合</param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponManage>> OperatingPutIn(PutInCouponEntity entity, long mallId, long userId, string userName)
        {
            APIResponse<PutInCouponManage> result = new APIResponse<PutInCouponManage>();

            //循环操作投放库存
            if (entity.StoreCount > 0)
            {
                //对模板数据中的可用库存进行操作，并判断是否操作成功
                if (await cvrRep.OperatingStoreOverGount(entity.CardVoucherRuleID, -entity.StoreCount, mallId, userId, userName) == null)
                {
                    //操作失败
                    result.Code = ClientCode.APIClientCode.StockNotEnough;
                    result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                    return result;
                }

                //操作投放库存
                result.Data = await picmRep.ModifyPutInCoupon(entity, mallId, userId, userName);
            }
            else if (entity.StoreCount < 0)
            {
                //操作投放库存
                result.Data = await picmRep.ModifyPutInCoupon(entity, mallId, userId, userName);
                if (result.Data != null)
                {
                    //对模板数据中的可用库存进行操作，并判断是否操作成功
                    await cvrRep.OperatingStoreOverGount(entity.CardVoucherRuleID, Math.Abs(entity.StoreCount), mallId, userId, userName);
                }
                else
                {
                    //操作失败
                    result.Code = ClientCode.APIClientCode.StockNotEnough;
                    result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                    return result;
                }
            }
            else if (entity.StoreCount == 0)
            {
                //操作投放库存
                await cvrRep.OperatingStoreOverGount(entity.CardVoucherRuleID, Math.Abs(entity.StoreCount), mallId, userId, userName);

                result.Data = await picmRep.ModifyPutInCoupon(entity, mallId, userId, userName);
            }
            result.Code = ClientCode.APIClientCode.Success;
            result.Message = ClientCode.APIClientCode.Success.Description();
            return result;
        }

        /// <summary>
        /// 修改券投放数据回滚
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task OperatingPutInRollBack(PutInCouponEntity entity, long mallId, long userId, string userName)
        {
            //对模板数据中的可用库存进行操作，并判断是否操作成功
            await cvrRep.OperatingStoreOverGount(entity.CardVoucherRuleID, entity.StoreCount, mallId, userId, userName);

            entity.StoreCount = -entity.StoreCount;
            //操作投放库存
            var data = await picmRep.ModifyPutInCoupon(entity, mallId, userId, userName);
        }

        #endregion

        #region 初始化券库存投放和回滚操作

        /// <summary>
        /// 初始化券库存投放
        /// </summary>
        /// <param name="picList"></param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponManage>> InitPutInCoupon(PutInCouponEntity entity, long mallId, long userId, string userName)
        {
            APIResponse<PutInCouponManage> result = new APIResponse<PutInCouponManage>();

            //把DTO对象转换为内部实体
            PutInCouponManage picm = Mc.Util.ModelConverter.ConvertObject<PutInCouponEntity, PutInCouponManage>(entity);
            Dictionary<string, APIResponse<long>> dic = new Dictionary<string, APIResponse<long>>();

            //对模板数据中的可用库存进行操作，并判断是否操作成功
            if (await cvrRep.OperatingStoreOverGount(picm.CardVoucherRuleID, -Math.Abs(picm.StoreCount), picm.MallID, userId, userName) == null)
            {
                //操作失败
                result.Code = ClientCode.APIClientCode.StockNotEnough;
                result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                return result;
            }
            picm.CreateID = userId;
            picm.CreateName = userName;
            picm.CreateTime = DateTime.Now;
            picm.State = State.Normal;
            picm.UpdateTime = DateTime.Now;
            picm.StoreOverGount = picm.StoreCount;
            //补充数据
            picm.MallID = mallId;
            picm.UpdateID = userId;
            picm.UpdateName = userName;
            //券中心
            picm.PlatformType = CouponBusiness.PLATFORMTYPE_VALUE;

            //开始投放
            await picmRep.AddPutInCoupon(picm);

            result.Code = ClientCode.APIClientCode.Success;
            result.Message = ClientCode.APIClientCode.Success.Description();
            result.Data = picm;
            return result;
        }

        /// <summary>
        /// 初始化投放回滚【接口】
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task InitPutInCouponRollBack(PutInCouponEntity entity, long mallId, long userId, string userName)
        {
            //恢复库存
            await cvrRep.OperatingStoreOverGount(entity.CardVoucherRuleID, Math.Abs(entity.StoreCount), mallId, userId, userName);
            //重置库存
            await picmRep.ResettingStock(entity, mallId, userId, userName);
        }

        #endregion

        #endregion

        //#region 根据投放ID集合，获取对应的投放信息集合
        ///// <summary>
        ///// 根据投放ID集合，获取对应的投放信息集合
        ///// </summary>
        ///// <param name="request">接口入参</param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<GetPutListByIDsModel>>> GetPutListByIDs(GetPutListByIDsParam request)
        //{
        //    APIResponse<List<GetPutListByIDsModel>> response = new APIResponse<List<GetPutListByIDsModel>>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.PICMIDList == null || request.PICMIDList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    //获取对应投放信息集合
        //    List<PutInCouponManage> picmList = await picmRep.GetListByIDs(request.MallID, request.PICMIDList);
        //    if (picmList == null || picmList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }

        //    #region 结果集拼接
        //    response.Data = Mc.Util.ModelConverter.ConvertObject<List<PutInCouponManage>, List<GetPutListByIDsModel>>(picmList);
        //    #endregion

        //    return response;
        //}
        //#endregion

    }
}
