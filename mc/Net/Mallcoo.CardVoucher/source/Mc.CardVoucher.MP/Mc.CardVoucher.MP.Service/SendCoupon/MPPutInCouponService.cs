using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using MongoDB.Repository;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 后台发券服务
    /// </summary>
    public class MPPutInCouponService
    {
        #region 初始化

        /// <summary>
        /// 后台发券详情表-异步仓储
        /// </summary>
        private MPPutInCouponInfoRepositoryAsync mppiciRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInCouponInfoRepositoryAsync>();
            }
        }

        /// <summary>
        /// 后台发券模板表-异步仓储
        /// </summary>
        private MPPutInCouponRuleRepositoryAsync mppicrRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();
            }
        }

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
            }
        }

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();
            }
        }

        /// <summary>
        /// 投放券管理-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();
            }
        }




        /// <summary>
        /// 卡券信息服务
        /// </summary>
        private static CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// 卡券模板服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        #endregion

        #region 查询生成的详细记录数

        /// <summary>
        /// 查询cvrID是否存在
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpPicRid">后台发券ID</param>
        /// <param name="cvrid">cvrid</param>
        /// <returns></returns>
        public Task<long> GetPutInfoCount(long mallId, long mpPicRid, long cvrid)
        {
            return mppiciRepAsync.GetPutInfoCount(mallId: mallId, mpPicRid: mpPicRid, cvrid: cvrid);
        }


        /// <summary>
        /// 根据后台发券模板ID域商场ID查询后台发券详细
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpPicRid">后台发券模板ID</param>
        /// <returns></returns>
        public async Task<List<MPPutInCouponInfo>> GetPutInfoList(long mallid, long mppicrid)
        {
            return await mppiciRepAsync.GetPutInfoList(mallId: mallid, mpPicRid: mppicrid);
        }

        /// <summary>
        /// 获取后台发券详细统计量
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpPicRid">后台发券模板ID</param>
        /// <returns></returns>
        public Task<long> GetPutInfoListCount(long mallId, long mpPicRid)
        {
            return mppiciRepAsync.GetPutInfoListCount(mallId: mallId, mpPicRid: mpPicRid);
        }

        /// <summary>
        /// 通过ID修改模板ID
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="cvrId">卡券模板ID</param>
        /// <returns></returns>
        public Task<bool> ModifyCVRIDByID(string id, long cvrId, int rank = 1)
        {
            return mppiciRepAsync.ModifyCVRIDByID(id: id, cvrId: cvrId, rank: rank);
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpcrid">后台发券ID</param>
        /// <returns></returns>
        public async Task DelOtherInfo(long mallId, long mpcrid)
        {
            await mppiciRepAsync.DelOtherInfo(mallId: mallId, mpcrid: mpcrid);
        }

        #endregion 


        #region 新增[后台发券模板]

        /// <summary>
        /// 新增[后台发券模板]
        /// </summary>
        /// <param name="ruleEntity"></param>
        /// <param name="infoEntityList"></param>
        /// <returns></returns>
        public async Task<MPResponse<long>> AddMPPutInCouponRule(MPPutInCouponRule ruleEntity, List<MPPutInCouponInfo> infoEntityList)
        {
            #region 参数验证

            var result = new MPResponse<long>();
            if (string.IsNullOrEmpty(ruleEntity.Title))
            {
                result.Code = Code.TitleNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }

            if (ruleEntity.MallID < 1)
            {
                result.Code = Code.MallIDNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }

            if (infoEntityList == null || infoEntityList.Count == 0)
            {
                result.Code = Code.Failure;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据补充

            ruleEntity.PutInState = MPPutInState.Lock;
            ruleEntity.CreateTime = DateTime.Now;
            ruleEntity.UpdateTime = ruleEntity.CreateTime;
            ruleEntity.UpdateID = ruleEntity.CreateID;
            ruleEntity.UpdateName = ruleEntity.CreateName;

            #endregion

            //新增后台发券模板
            await mppicrRepAsync.Add(ruleEntity);

            #region 新增日志

            await olRepAsync.Add(new OperatingLog()
            {
                ContentAfter = ruleEntity,
                MallID = ruleEntity.MallID,
                OperatingID = ruleEntity.CreateID,
                OperatingName = ruleEntity.CreateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(MPPutInCouponRule),
                Type = LogType.Add
            });

            #endregion

            infoEntityList.ForEach(
                delegate (MPPutInCouponInfo item)
                {
                    item.MPPutInCouponRuleID = ruleEntity.ID;
                    item.IsSend = false;
                    item.IsSuccess = false;
                    item.IsEnable = null;
                });
            //批量新增后台发券详情
            await mppiciRepAsync.AddList(infoEntityList);

            #region 新增日志

            await olRepAsync.Add(new OperatingLog()
            {
                ContentAfter = infoEntityList,
                MallID = ruleEntity.MallID,
                OperatingID = ruleEntity.CreateID,
                OperatingName = ruleEntity.CreateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(MPPutInCouponInfo),
                Type = LogType.Add
            });

            #endregion

            result.Code = Code.Success;
            result.Message = result.Code.Description();
            result.Data = ruleEntity.ID;
            return result;
        }

        #endregion


        #region 新增[券投放]
        /// <summary>
        /// 新增[券投放]
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="title">标题</param>
        /// <param name="desc">备注</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="storeCount">库存总数</param>
        /// <param name="createID">创建者ID</param>
        /// <param name="createName">创建者姓名</param>
        /// <param name="epMaxGet">每人最多领取</param>
        /// <returns></returns>
        public async Task<MPResponse<string>> AddCouponPutInNew(long mppicrID, string title, string desc, long cvrID, string cvrName, string cvrRuleNo, long mallID, int storeCount, long createID, string createName, int epMaxGet = 1)
        {
            #region 参数验证

            var result = new MPResponse<string>();
            if (mppicrID < 1 || mallID < 1)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrEmpty(title))
            {
                result.Code = Code.TitleNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }

            if (cvrID < 1)
            {
                result.Code = Code.PutInCouponNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }

            //storeCount = Convert.ToInt32(await mppiciRepAsync.CountAsync(x => x.MPPutInCouponRuleID == mppicrID));

            if (storeCount < 1)
            {
                result.Code = Code.StockNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 券投放

            var opeParamList = new List<PutInCouponEntity>();

            PutInCouponEntity opeParam = new PutInCouponEntity();
            opeParam.CardVoucherRuleID = cvrID;
            opeParam.EPMaxGet = epMaxGet;
            opeParam.EDMaxGet = epMaxGet;
            opeParam.IsEDMaxGetInfinite = true;
            opeParam.IsEPMaxGetInfinite = false;
            opeParam.PutInChannelID = 9;
            opeParam.StoreCount = storeCount;
            opeParam.ThirdPartyID = mppicrID;
            opeParam.ThirdPartyName = title;
            opeParam.ThirdPartyItemID = Guid.NewGuid().ToString();
            opeParamList.Add(opeParam);

            PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
            {
                MallID = mallID,
                UserID = createID,
                UserName = createName,
                AddPutInCoupon = opeParamList
            };

            ///调用批量投发接口
            var putInResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);

            //取得投放结果           
            if (putInResult.Code != Coupon.API.ClientCode.APIClientCode.Success || !string.IsNullOrEmpty(putInResult.Data.FailKey))
            {
                result.Code = Code.Failure;
                result.Message = putInResult.Message;
                result.Data = cvrName;
                //因为券模板投放失败所以把当前发券模板状态改为锁定状态
                await mppicrRepAsync.UpdatePutInState(mppicrID, MPPutInState.Lock, createID, createName, mallID);
                return result;
            }

            #endregion

            #region 更新投放信息

            var mppicr = await mppicrRepAsync.GetAsync(mppicrID);

            string failKey = mppicrID.ToString() + (opeParam.ThirdPartyItemID != null ? opeParam.ThirdPartyItemID.ToString() : null);
            await mppicrRepAsync.UpdateCouponPutIn(mppicrID, new MPPutInInfo() { PutInCouponManageID = putInResult.Data.ItemResult[failKey].PutInID, CouponName = cvrName, CouponRuleNo = cvrRuleNo, CardVoucherID = cvrID }, title, desc, createID, createName);

            #endregion

            #region 新增日志

            //日志内容
            var contentAfter = string.Format("[发券模板ID(MPPICRID)]为[{0}]的数据新增券投放。投放ID为[{1}]，投放库存为[{2}]，被投放的券模板ID为[{3}]", mppicrID, putInResult.Data, storeCount, cvrID);

            await olRepAsync.Add(new OperatingLog()
            {
                ContentBefore = mppicr,
                ContentAfter = contentAfter,
                MallID = mallID,
                OperatingID = createID,
                OperatingName = createName,
                OperatingTime = DateTime.Now,
                TableName = nameof(MPPutInCouponRule),
                Type = LogType.Update
            });

            #endregion

            result.Code = Code.Success;
            result.Message = result.Code.Description();
            result.Data = cvrName;
            result.Count = putInResult.Data.ItemResult.Count;
            return result;
        }

        #endregion

        #region 批量新增[后台发券详情]

        /// <summary>
        /// 批量新增[后台发券详情]
        /// </summary>
        /// <param name="entityList"></param>
        /// <param name="mallID"></param>
        /// <param name="createId"></param>
        /// <param name="createName"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<MPPutInCouponInfo>>> AddMPPutInCouponInfoList(List<MPPutInCouponInfo> entityList, long mallID, long createId, string createName)
        {
            await mppiciRepAsync.AddList_Async(entityList);

            #region 新增日志

            await olRepAsync.Add(new OperatingLog()
            {
                ContentBefore = entityList,
                MallID = mallID,
                OperatingID = createId,
                OperatingName = createName,
                OperatingTime = DateTime.Now,
                TableName = nameof(MPPutInCouponInfo),
                Type = LogType.Add
            });

            #endregion

            return new MPResponse<List<MPPutInCouponInfo>>() { Code = Code.Success, Message = Code.Success.Description() };
        }

        #endregion

        #region 修改[券投放库存]

        /// <summary>
        /// 修改[券投放库存]  - 对接API
        /// </summary>
        /// <param name="mppicr"></param>
        /// <param name="title"></param>
        /// <param name="desc"></param>
        /// <param name="picmEpMaxGet">如果值为-1，则表示不修改每人领取量</param>
        /// <param name="userCount"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task<MPResponse<string>> UpdateCouponPutInNew(MPPutInCouponRule mppicr, string title, string desc, Dictionary<long, int> picmEpMaxGet, long userCount, long updateId, string updateName)
        {
            #region 参数验证

            var result = new MPResponse<string>();
            if (mppicr == null || mppicr.MallID < 1 || picmEpMaxGet.Count() < 1)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrEmpty(title))
            {
                result.Code = Code.TitleNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }

            if (userCount < -1)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            //更新标题
            await mppicrRepAsync.UpdateTitle(mppicr.ID, title, desc, updateId, updateName);

            #region 获取投放信息
            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mppicr.MallID,
                PICMIDList = picmEpMaxGet.Keys.ToList()
            };

            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            #endregion

            #region 调用投发API，开始投放

            var opeParamList = new List<PutInCouponEntity>();

            var putInCouponManageList = PutInCouponManageList.Data.Where(x => x.State == Mc.CouponCenter.Enum.State.Normal).ToList();

            foreach (var putManage in putInCouponManageList)
            {

                var EpMaxGet = putManage.EPMaxGet;
                if (picmEpMaxGet.ContainsKey(putManage.ID) && picmEpMaxGet[putManage.ID] != -1)
                {
                    EpMaxGet = picmEpMaxGet[putManage.ID];
                }

                var storeCount = EpMaxGet * userCount - putManage.StoreCount;
                if (storeCount != 0)
                {
                    PutInCouponEntity opeParam = new PutInCouponEntity();
                    opeParam.CardVoucherRuleID = putManage.CardVoucherRuleID;
                    opeParam.EPMaxGet = EpMaxGet;
                    opeParam.EDMaxGet = EpMaxGet;
                    opeParam.ID = putManage.ID;
                    opeParam.IsEDMaxGetInfinite = putManage.IsEDMaxGetInfinite;
                    opeParam.IsEPMaxGetInfinite = putManage.IsEPMaxGetInfinite;
                    opeParam.PutInChannelID = putManage.PutInChannelID;
                    opeParam.StoreCount = (int)storeCount;
                    opeParam.ThirdPartyID = mppicr.ID;
                    opeParam.ThirdPartyName = mppicr.Title;
                    opeParam.ThirdPartyItemID = Guid.NewGuid().ToString();
                    opeParam.Type = putManage.Type;
                    opeParamList.Add(opeParam);
                }
            }

            //更新列表为空时，直接返回
            if (opeParamList.Count <= 0)
            {
                result.Code = Code.Success;
                result.Message = result.Code.Description();
                return result;
            }

            PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
            {
                MallID = mppicr.MallID,
                UserID = mppicr.UpdateID,
                UserName = mppicr.UpdateName,
                UpdatePutInCoupon = opeParamList
            };

            var apiResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);

            if (apiResult.Code != Coupon.API.ClientCode.APIClientCode.Success || !string.IsNullOrEmpty(apiResult.Data.FailKey))
            {
                result.Code = Code.Failure;
                result.Message = apiResult.Message.ToString();
                //因为券模板投放失败所以把当前发券模板状态改为锁定状态
                await mppicrRepAsync.UpdatePutInState(mppicr.ID, MPPutInState.Lock, updateId, updateName, mppicr.MallID);
                return result;
            }

            #endregion

            #region 新增日志

            foreach (var putManage in PutInCouponManageList.Data)
            {

                var storeCount = putManage.EPMaxGet * userCount - putManage.StoreCount;

                //日志内容
                var contentAfter = string.Format("[发券模板ID(MPPICRID)]为[{0}]的数据修改券投放库存。投放ID为[{1}]，投放库存为[{2}]，标题更新为[{3}]", mppicr, putManage.ID, storeCount, title);

                await olRepAsync.Add(new OperatingLog()
                {
                    ContentAfter = contentAfter,
                    MallID = mppicr.MallID,
                    OperatingID = updateId,
                    OperatingName = updateName,
                    OperatingTime = DateTime.Now,
                    TableName = nameof(MPPutInCouponRule),
                    Type = LogType.UpdateStoreCount
                });

            }
            #endregion

            result.Code = Code.Success;
            result.Message = result.Code.Description();
            return result;
        }

        #endregion

        #region 后台分页查询[后台发券模板集合]

        /// <summary>
        /// 后台分页查询[后台发券模板集合]
        /// </summary>
        /// <param name="entity">后台发券模板实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="couponName">券名称</param>
        /// <param name="couponRuleNo">券编号</param>
        /// <param name="putInTimeEnd_Begin">投放结束时间[开始]</param>
        /// <param name="putInTimeEnd_End">投放结束时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<MPResponse<List<MPPutInCouponRule>>> GetMPPutInCouponRulePageList(MPPutInCouponRule entity, DateTime createTimeBegin, DateTime createTimeEnd, string couponName, string couponRuleNo, DateTime putInTimeEnd_Begin, DateTime putInTimeEnd_End, int pageSize = 10, int pageIndex = 1)
        {
            var result = await mppicrRepAsync.GetPageList(entity, createTimeBegin, createTimeEnd, couponName, couponRuleNo, putInTimeEnd_Begin, putInTimeEnd_End, pageSize, pageIndex);
            return new MPResponse<List<MPPutInCouponRule>>() { Code = Code.Success, Count = result.Item2, Data = result.Item1, Message = Code.Success.Description() };
        }

        #endregion

        #region 后台分页查询[发券详情集合]

        /// <summary>
        /// 后台分页查询[发券详情集合]
        /// </summary>
        /// <param name="entity">后台发券详情实体</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<MPResponse<List<MPPutInCouponInfo>>> GetByMPPutInCouponInfoPageList(MPPutInCouponInfo entity, int pageSize = 10, int pageIndex = 1)
        {
            var result = await mppiciRepAsync.GetByMPPutInCouponInfoPageList(entity, pageSize, pageIndex);
            return new MPResponse<List<MPPutInCouponInfo>>() { Code = Code.Success, Count = result.Item2, Data = result.Item1, Message = Code.Success.Description() };
        }

        #endregion

        #region 获取后台发券任务将要发放的券数量
        /// <summary>
        /// 获取后台发券任务将要发放的券数量
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<MPResponse<int>> GetCouponCountByMPPICR(GetCouponCountByMPPICRParam request)
        {
            MPResponse<int> response = new MPResponse<int>() { Code = Code.Success, Message = Code.Success.Description() };

            #region 基础入参校验
            if (request == null || request.MallID <= 0 || request.MPPICRID <= 0)
            {
                response.Code = Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 获取对应的后台发券任务
            var mppicr = await mppicrRepAsync.GetAsync(request.MPPICRID);
            if (mppicr == null)
            {
                response.Code = Code.DataEmpty;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 获取其对应的投放信息
            var getPutListRequest = new GetPutListByIDsParam()
            {
                MallID = request.MallID,
                PICMIDList = mppicr.PICMList.Select(x => x.PutInCouponManageID).ToList()
            };
            var getPutListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListRequest);
            if (getPutListResponse.Code != APIClientCode.Success || getPutListResponse.Data == null)
            {
                response.Code = (Code)getPutListResponse.Code;
                response.Message = getPutListResponse.Message;
                return response;
            }
            #endregion

            response.Data = getPutListResponse.Data.Sum(x => x.StoreCount);
            return response;
        }
        #endregion

        #region 把任务加入开始投放的队列

        /// <summary>
        /// 把任务加入开始投放的队列
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<MPResponse> JoinQueue(long mppicrID, long updateID, string updateName, long mallID)
        {
            var result = new MPResponse();
            //判断当前数据所属状态
            var findEn = await mppicrRepAsync.GetByID(mppicrID, mallID);
            if (findEn == null)
            {
                result.Code = Code.DataError;
                result.Message = "未找到对应任务";
                return result;
            }
            if (findEn.PutInState != MPPutInState.Ready)
            {
                if (findEn.PutInState == MPPutInState.Queue)
                {
                    result.Code = Code.Failure;
                    result.Message = "当前任务已经投放中";
                    return result;
                }
                else
                {
                    if (findEn.PutInState == MPPutInState.AllFail || findEn.PutInState == MPPutInState.PartSuccess || findEn.PutInState == MPPutInState.Success)
                    {
                        result.Code = Code.Failure;
                        result.Message = "已经投放完成！";
                        return result;
                    }
                    else
                    {
                        result.Code = Code.Failure;
                        result.Message = "当前任务已经" + findEn.PutInState.Description();
                        return result;
                    }
                }
            }

            if (await mppicrRepAsync.UpdatePutInState(mppicrID, MPPutInState.Queue, updateID, updateName, mallID) != null)
            {
                #region 营销计划进来发券时，在点击发券按钮后，需要将发券开始时间推送过去
                if (findEn.ThirdType == MpPutInCouponType.Marketing)
                {
                    // TODO: 2023-11-07 BI组反馈Mallcoo.BI.API.Client后端站点已于2023-02-16下线
                    //var upsRequest = new UpdatePushSourceRequest()
                    //{
                    //    Code = findEn.ThirdCode,
                    //    Source = Business.CouponBusiness.GetBISource(findEn.ThirdType),
                    //    TaskID = mppicrID.ToString(),
                    //    StartTime = DateTime.Now
                    //};
                    //Mallcoo.BI.API.Client.APIClient.GetInstance.UpdatePushSource(upsRequest);
                }
                #endregion
                result.Code = Code.Success;
                result.Message = "任务提交" + result.Code.Description();
                return result;
            }
            else
            {
                result.Code = Code.Failure;
                result.Message = "任务提交" + result.Code.Description();
                return result;
            }
        }

        #endregion

        #region 根据条件查询数据
        /// <summary>
        /// 根据条件删除数据
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="phoneNumber">手机号码</param>
        /// <param name="cardNumber">会员卡号</param>
        /// <returns></returns>
        public async Task DelAddUser(long mppid, long mallID, long userID, string phoneNumber, string cardNumber)
        {
            await mppiciRepAsync.DelAddUser(mppid: mppid, mallID: mallID, userID: userID, phoneNumber: phoneNumber, cardNumber: cardNumber);
        }

        #endregion

        #region 删除单个投放用户信息
        /// <summary>
        /// 删除单个投放用户信息
        /// </summary>
        /// <param name="mppicrID">后台发券任务ID</param>
        /// <param name="userID">投放用户ID</param>
        /// <param name="mobile">投放用户手机号</param>
        /// <param name="cardNo">投放用户会员卡号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="deleteID">删除人ID</param>
        /// <param name="deleteName">删除人姓名</param>
        /// <returns></returns>
        public async Task<MPResponse> DeleteMPPutInCouponInfoByID(long mppicrID, long userID, string mobile, string cardNo, long mallID, long deleteID, string deleteName)
        {
            var result = new MPResponse();

            #region 基础数据验证

            if (mppicrID <= 0 || mallID < 1 || deleteID < 1 || string.IsNullOrEmpty(deleteName)
                || (userID <= 0 && string.IsNullOrWhiteSpace(mobile) && string.IsNullOrWhiteSpace(cardNo)))
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }
            var ruleEn1 = await mppicrRepAsync.GetAsync(mppicrID);
            if (ruleEn1.PutInState != MPPutInState.Ready && ruleEn1.PutInState != MPPutInState.Lock)
            {
                result.Code = Code.Failure;
                result.Message = "已经在投放中，不能删除";
                return result;
            }

            #endregion

            //删除此任务下，指定的用户的所有待发券信息
            await mppiciRepAsync.Delete(mallID, mppicrID, userID, mobile, cardNo);

            //更新投放状态
            await UpdatePutInStateToSave(mallID: mallID, mppicrID: mppicrID, updateID: deleteID, updateName: deleteName);

            //获取当前用户数量
            var userCount = await mppiciRepAsync.CountUser(mallID: mallID, id: mppicrID);

            //更新投放库存 picmRepAsync
            var ruleEn = await mppicrRepAsync.GetAsync(mppicrID);
            if (ruleEn.PICMList.Count > 0)
            {
                var findPICMList = ruleEn.PICMList.FindAll(o => o.State == State.Normal);
                if (findPICMList != null && findPICMList.Count > 0)
                {

                    List<long> picmIds = findPICMList.Select(x => x.PutInCouponManageID).ToList();

                    //用户全部删除时，回滚库存，并锁定后台发券模板表实体
                    if (userCount == 0)
                    {
                        await cvrService.ResettingPutInStockNew(mallID: ruleEn1.MallID, thirdPartyID: ruleEn1.ID, thirdPartyName: ruleEn1.Title, ids: picmIds, userID: deleteID, userName: deleteName);

                        await mppicrRepAsync.DeleteCouponPutInBatch(mppicrID, picmIds, deleteID, deleteName);
                    }
                    //用户未全部删除时，更新库存
                    else
                    {

                        Dictionary<long, int> picmEpMaxGet = new Dictionary<long, int>();
                        picmIds.ForEach(x =>
                        {
                            picmEpMaxGet.Add(x, -1);
                        });

                        var updateResult = await UpdateCouponPutInNew(mppicr: ruleEn1, title: ruleEn.Title, ruleEn.Desc, picmEpMaxGet: picmEpMaxGet, userCount: userCount, updateId: deleteID, updateName: deleteName);
                        if (updateResult.Code != Code.Success)
                        {
                            //TODO：是否要作数据回滚？
                            result.Code = updateResult.Code;
                            result.Message = updateResult.Message;

                            return result;
                        }
                    }
                }
            }

            #region 新增日志

            await olRepAsync.Add(new OperatingLog()
            {
                ContentBefore = await mppicrRepAsync.GetAsync(mppicrID),
                ContentAfter = "删除单个投放用户信息",
                MallID = mallID,
                OperatingID = deleteID,
                OperatingName = deleteName,
                OperatingTime = DateTime.Now,
                TableName = nameof(MPPutInCouponInfo),
                Type = LogType.Delete
            });

            #endregion

            result.Code = Code.Success;
            result.Message = "删除" + result.Code.Description();
            return result;
        }

        #endregion

        #region 删除所有【后台发券模板ID】下的投放用户信息

        /// <summary>
        /// 删除所有【后台发券模板ID】下的投放用户信息
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="title">标题</param>
        /// <param name="deleteID">删除人ID</param>
        /// <param name="deleteName">删除人姓名</param>
        /// <returns></returns>
        public async Task<MPResponse> DeleteMPPutInCouponInfoAll(long mppicrID, long mallID, string title, long deleteID, string deleteName)
        {
            var result = new MPResponse();
            if (mppicrID < 1 || mallID < 1 || deleteID < 1 || string.IsNullOrEmpty(deleteName) || string.IsNullOrEmpty(title))
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            var ruleEn1 = await mppicrRepAsync.GetAsync(mppicrID);
            if (ruleEn1.PutInState != MPPutInState.Ready && ruleEn1.PutInState != MPPutInState.Lock)
            {
                result.Code = Code.Failure;
                result.Message = "已经在投放中，不能删除";
                return result;
            }


            //删除所有【后台发券模板ID】下的投放用户信息
            await mppiciRepAsync.DeleteByMPPICRIDAll(mallID, mppicrID);

            //更新投放状态
            await UpdatePutInStateToSave(mallID, mppicrID, deleteID, deleteName);

            var ruleEn = await mppicrRepAsync.GetAsync(mppicrID);
            //更新投放库存
            if (ruleEn.PICMList.Count > 0)
            {
                var normalPICMList = ruleEn.PICMList.FindAll(o => o.State == State.Normal);
                if (normalPICMList != null && normalPICMList.Count > 0)
                {

                    List<long> picmIds = normalPICMList.Select(x => x.PutInCouponManageID).ToList();

                    //重置投放
                    await cvrService.ResettingPutInStockNew(mallID: ruleEn1.MallID, thirdPartyID: ruleEn1.ID, thirdPartyName: ruleEn1.Title, ids: picmIds, userID: deleteID, userName: deleteName);

                    await mppicrRepAsync.DeleteCouponPutInBatch(mppicrID, picmIds, deleteID, deleteName);
                }
            }

            #region 新增日志

            await olRepAsync.Add(new OperatingLog()
            {
                ContentAfter = string.Format("删除所有【后台发券模板ID】为[{0}],标题为【{1}】下的投放用户信息（批量新增前自动删除）", mppicrID, title),
                MallID = mallID,
                OperatingID = deleteID,
                OperatingName = deleteName,
                OperatingTime = DateTime.Now,
                TableName = nameof(MPPutInCouponRule),
                Type = LogType.Delete
            });

            #endregion

            return new MPResponse() { Code = Code.Success, Message = "全部删除" + Code.Success.Description() };
        }

        #endregion

        #region 删除单个券模板投放数据

        /// <summary>
        /// 删除单个券模板投放数据
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <returns></returns>
        public async Task<MPResponse> DeleteCouponRulePutIn(long mppicrID, long picmID, long mallID, long updateID, string updateName)
        {
            var result = new MPResponse();
            if (mppicrID < 1 || picmID < 1 || updateID < 1 || string.IsNullOrEmpty(updateName))
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            long cvrId = 0;

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mallID,
                PICMIDList = new List<long>() { picmID }
            };

            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            var putManage = PutInCouponManageList.Data == null ? null : PutInCouponManageList.Data.Where(x => x.ID == picmID).FirstOrDefault();

            if (putManage != null)
            {
                cvrId = putManage.CardVoucherRuleID;
            }

            var ruleEn1 = await mppicrRepAsync.GetAsync(mppicrID);
            if (ruleEn1.PutInState != MPPutInState.Ready && ruleEn1.PutInState != MPPutInState.Lock)
            {
                result.Code = Code.Failure;
                result.Message = "已经在投放中，不能操作券数据";
                return result;
            }

            //兼容当用户删除完毕时，其对应的投放信息也会全部删除的情况
            if (ruleEn1.PICMList.FirstOrDefault(x => x.State == State.Normal) == null)
            {
                result.Code = Code.Success;
                result.Message = "删除" + result.Code.Description();
                return result;
            }

            //重置投放库存
            var resettingResult = await cvrService.ResettingPutInStockNew(mallID: ruleEn1.MallID, thirdPartyID: ruleEn1.ID, thirdPartyName: ruleEn1.Title, ids: new List<long>() { picmID }, userID: updateID, userName: updateName);
            if (resettingResult.Code != Code.Success)
            {
                result.Code = Code.Failure;
                result.Message = result.Code.Description();
                return result;
            }
            //删除单个券模板投放数据
            await mppicrRepAsync.DeleteCouponPutIn(mppicrID, picmID, updateID, updateName);

            //删除 info数据
            await mppiciRepAsync.DelInfoByCVRID(cvrId: cvrId, mallID: mallID, mppicrid: mppicrID);

            //更新投放状态
            await UpdatePutInStateToSave(mallID, mppicrID, updateID, updateName);

            result.Code = Code.Success;
            result.Message = "删除" + result.Code.Description();
            return result;
        }

        #endregion

        #region 查询后台发券模板
        /// <summary>
        /// 查询后台发券模板
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<MPPutInCouponRule> GetMPPutInRuleById(long id, long mallID)
        {
            return await mppicrRepAsync.GetByID(id, mallID);
        }

        /// <summary>
        /// 查询后台发券模板
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <returns></returns>
        public async Task<MPResponse<GetMPPutInCouponRuleModel>> GetMPPutInCouponRule(long mppicrID)
        {
            #region 参数验证

            var result = new MPResponse<GetMPPutInCouponRuleModel>();
            var model = new GetMPPutInCouponRuleModel();
            if (mppicrID < 1)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            //获取后台发券模板
            var mppicr = await mppicrRepAsync.GetAsync(mppicrID);
            if (mppicr == null)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            model.Title = mppicr.Title;
            model.Desc = mppicr.Desc;
            model.IsUpdate = (mppicr.PutInState == MPPutInState.Ready || mppicr.PutInState == MPPutInState.Lock);

            //判断是否存在券模板投放信息
            if (mppicr.PICMList.Count == 0)
            {
                result.Code = Code.Success;
                result.Message = result.Code.Description();
                result.Data = model;
                return result;
            }

            #region 获取券模板投放信息
            List<GetCouponRuleList_In> couponRuleList = new List<GetCouponRuleList_In>();
            GetCouponRuleList_In getCouponRuleList_In = null;
            GetCouponRuleListParam getCouponRuleListParam = new GetCouponRuleListParam();

            foreach (var item in mppicr.PICMList)
            {
                getCouponRuleList_In = new GetCouponRuleList_In();
                getCouponRuleList_In.CVRID = item.CardVoucherID;
                getCouponRuleList_In.PutInID = item.PutInCouponManageID;
                couponRuleList.Add(getCouponRuleList_In);
            }
            getCouponRuleListParam.GetCouponRuleInList = couponRuleList;

            var responseResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(getCouponRuleListParam);
            if (responseResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = Code.Failure;
                result.Message = responseResult.Code.Description();
                result.Data = model;
                return result;
            }

            var putInCouponInfoList = new List<GetMPPutInCouponRuleModel_PutInCouponInfo>();
            GetMPPutInCouponRuleModel_PutInCouponInfo putInCouponInfo;
            foreach (var item in mppicr.PICMList)
            {
                putInCouponInfo = new GetMPPutInCouponRuleModel_PutInCouponInfo();
                if (item.State != State.Normal)
                {
                    continue;
                }

                var picmCvrInfo = responseResult.Data.GetCouponRuleOutList.Where(x => x.PutInID == item.PutInCouponManageID && x.ID == item.CardVoucherID).FirstOrDefault();

                if (picmCvrInfo == null)
                {

                    continue;
                }
                putInCouponInfo.CVRID = picmCvrInfo.ID;
                putInCouponInfo.IsPwdForVerify = picmCvrInfo.IsPwdForVerify;
                putInCouponInfo.Name = picmCvrInfo.Name;
                putInCouponInfo.PICMID = item.PutInCouponManageID;
                putInCouponInfo.RuleNo = picmCvrInfo.RuleNo;
                putInCouponInfo.StoreCount = picmCvrInfo.StoreCount;
                putInCouponInfo.StoreOverCount = picmCvrInfo.StoreOverGount;
                putInCouponInfo.TypeName = picmCvrInfo.Type.Description();
                putInCouponInfo.Verification = (VerificationType)picmCvrInfo.Verification;
                putInCouponInfo.PutInStoreCount = picmCvrInfo.PutInStoreCount;
                putInCouponInfo.EPMaxGet = picmCvrInfo.EDMaxGet;
                if (putInCouponInfo.Verification == VerificationType.ShopVerification)
                {
                    if (picmCvrInfo.JoinShopList != null && picmCvrInfo.JoinShopList.Count > 0)
                    {
                        var nameList = picmCvrInfo.JoinShopList.Select(o => o.Name).ToList();
                        if (nameList != null && nameList.Count() > 0)
                        {
                            putInCouponInfo.JoinShopList = string.Join(",", nameList);
                        }
                    }
                }

                putInCouponInfoList.Add(putInCouponInfo);
            }
            model.PutInCouponInfoList = putInCouponInfoList;

            #endregion

            result.Code = Code.Success;
            result.Message = result.Code.Description();
            result.Data = model;
            return result;
        }

        #endregion

        #region 保存[后台发券模板]时更新其投放状态【注：完整copy到过Mc.CardVoucher.MP.Service.MPPutInCouponService】

        /// <summary>
        /// 保存[后台发券模板]时更新其投放状态
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>
        public async Task UpdatePutInStateToSave(long mallID, long mppicrID, long updateID, string updateName)
        {
            //获取待投放的用户数量  待更改
            //var count = await mppiciRepAsync.CountAsync(x => x.MPPutInCouponRuleID == mppicrID);
            var count = await mppiciRepAsync.CountUser(mallID: mallID, id: mppicrID);
            //获取[后台发券模板]
            var mppicr = await mppicrRepAsync.GetAsync(mppicrID, readPreference: MongoDB.Driver.ReadPreference.Primary);
            var picmIDList = mppicr.PICMList.FindAll(x => x.State == State.Normal).Select(x => x.PutInCouponManageID).ToList();
            //获取所有已经投放的券模板
            //var picmList = await picmRepAsync.GetList(picmIDList);
            #region 获取券投放信息

            var opeParamList = new List<PutInCouponEntity>();

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mallID,
                PICMIDList = picmIDList
            };

            var picmList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            #endregion

            bool isNormal = true;
            if (count == 0)
            {
                isNormal = false;
            }
            if (isNormal)
            {
                if (picmList.Data == null || picmList.Data.Count == 0)
                {
                    isNormal = false;
                }
                else
                {
                    foreach (var item in picmList.Data)
                    {
                        if (item.State == Mc.CouponCenter.Enum.State.Normal && item.StoreCount < count * item.EPMaxGet)
                        {
                            isNormal = false;
                        }
                    }
                }
            }
            await mppicrRepAsync.UpdatePutInState(mppicrID, isNormal ? MPPutInState.Ready : MPPutInState.Lock, updateID, updateName, mppicr.MallID);
        }

        #endregion


        #region 外部调用后台发券的功能

        /// <summary>
        /// 外部调用后台发券的功能
        /// </summary>
        /// <param name="mppicr"></param>
        /// <returns></returns>
        [Obsolete("2023-11-07 BI组反馈Mallcoo.BI.API.Client后端站点已于2023-02-16下线")]
        public async Task<Response<MPPutInCouponEditModel>> GetMPPutInForThird(MPPutInCouponRule mppicr)
        {
            Response<MPPutInCouponEditModel> result = new Response<MPPutInCouponEditModel>();
            //result.Data = new MPPutInCouponEditModel();
            //if (mppicr.ThirdType == MpPutInCouponType.None || mppicr.ThirdType == MpPutInCouponType.MP) { return result; }
            //CouponPushModelRequest param = new CouponPushModelRequest()
            //{
            //    Code = mppicr.ThirdCode,
            //    Paging = false,
            //    CreateUserID = mppicr.CreateID,
            //    Source = Business.CouponBusiness.GetBISource(mppicr.ThirdType)
            //};
            //var countResult = Mallcoo.BI.API.Client.APIClient.GetInstance.GetCouponUserCount(param);
            //if (countResult.Code != 1 || countResult.Data == 0L)//查询数量的方法正确，如果数量是0，同样也是不支持推送卡券的
            //{
            //提示错误
            result.Code = Code.DataIsNull;
            //    return result;
            //}
            //long currentCount = countResult.Data;

            ////这边生成发券模板
            //if (mppicr.ThirdType == MpPutInCouponType.BI)
            //{
            //    mppicr.Title = string.Format("{0} BI筛选发券({1}人)", DateTime.Now.ToString("yyyy/MM/dd"), currentCount);//YYYY/MM/DD+BI筛选发券+（xxxx人）
            //}

            //#region 查询需要的couponModel

            ////新增后台发券模板,如果当前条件已经有数据了，则进行查询，否则进行新增数据
            //MPPutInCouponEditModel editModel = null;
            //var filterForMPICR = MPPutInCouponRuleRepositoryAsync.Filter.Eq(nameof(MPPutInCouponRule.ThirdCode), mppicr.ThirdCode)
            //    & MPPutInCouponRuleRepositoryAsync.Filter.Eq(nameof(MPPutInCouponRule.MallID), mppicr.MallID)
            //    & MPPutInCouponRuleRepositoryAsync.Filter.Eq(nameof(MPPutInCouponRule.ThirdType), mppicr.ThirdType);
            //var tempmppicr = await mppicrRepAsync.GetAsync(filterForMPICR);
            //if (tempmppicr != null)
            //{
            //    editModel = new MPPutInCouponEditModel()
            //    {
            //        MpPutInCouponRuleID = tempmppicr.ID,
            //        MpPutInCouponInfoCount = (int)currentCount,
            //        Title = tempmppicr.Title,
            //        ThirdType = tempmppicr.ThirdType,
            //        state = tempmppicr.PutInState
            //    };
            //}
            //else
            //{
            //    await mppicrRepAsync.Add(mppicr);

            //    #region 新增后台发券模板日志

            //    await olRepAsync.Add(new OperatingLog()
            //    {
            //        ContentAfter = mppicr,
            //        MallID = mppicr.MallID,
            //        OperatingID = mppicr.CreateID,
            //        OperatingName = mppicr.CreateName,
            //        OperatingTime = DateTime.Now,
            //        TableName = nameof(MPPutInCouponRule),
            //        Type = LogType.Add
            //    });

            //    #endregion

            //    editModel = new MPPutInCouponEditModel()
            //    {
            //        MpPutInCouponRuleID = mppicr.ID,
            //        MpPutInCouponInfoCount = (int)currentCount,
            //        Title = mppicr.Title,
            //        ThirdType = mppicr.ThirdType,
            //        state = mppicr.PutInState
            //    };
            //}
            //#endregion

            //result.Code = Code.Success;
            //result.Data = editModel;
            return result;
        }

        /// <summary>
        /// 第三方后台发券的时候,将当前卡券状态变成待处理
        /// </summary>
        /// <param name="mppicrID"></param>
        /// <param name="state"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task UpdateMPPutInStateToWait(long mppicrID, long updateId, string updateName, long mallID)
        {
            //调用此接口均为系统执行，updateid维持不变
            await mppicrRepAsync.UpdatePutInState(mppicrID, MPPutInState.ThirdMPWaitLoad, updateId, updateName, mallID);
        }


        /// <summary>
        /// 逻辑删除后台投放卡券信息,本逻辑只提供给第三方后台发券功能使用
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse> DeleteMPPutInCouponRule(long mppicrID, long mallID)
        {
            var result = new MPResponse();
            //逻辑和条件：只能是锁定状态，没有占用库存，没有券投放
            var ruleEn1 = await mppicrRepAsync.GetAsync(mppicrID);

            //只接受删除Lock状态的后台发券模板
            if (ruleEn1.PutInState != MPPutInState.Lock)
            {
                result.Code = Code.Failure;
                result.Message = "已经在投放中，不能操作券数据";
                return result;
            }

            //不接受已经分配投放的
            //var filterForPICM = PutInCouponManageRepositoryAsync.Filter.Eq(nameof(PutInCouponManage.ThirdPartyID), mppicrID) &
            //    PutInCouponManageRepositoryAsync.Filter.Eq(nameof(PutInCouponManage.MallID), mallID);
            //var picm = await picmRepAsync.GetAsync(filterForPICM);
            //if (picm != null)
            List<long> putInCouponManageIDs = ruleEn1.PICMList.Select(x => x.PutInCouponManageID).ToList();

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mallID,
                PICMIDList = putInCouponManageIDs
            };

            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            if (PutInCouponManageList != null && PutInCouponManageList.Data != null && PutInCouponManageList.Data.Count > 0)
            {
                result.Code = Code.Failure;
                result.Message = "已经在投放中，不能操作券数据";
                return result;
            }

            var filterForMPICI = MPPutInCouponInfoRepositoryAsync.Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrID) &
                   MPPutInCouponInfoRepositoryAsync.Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID);
            var mpici = await mppiciRepAsync.GetAsync(filterForMPICI);
            if (mpici != null)
            {
                result.Code = Code.Failure;
                result.Message = "已经在投放中，不能操作券数据";
                return result;
            }

            //执行物理删除
            var filterForMPPICR = MPPutInCouponRuleRepositoryAsync.Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID);
            await mppicrRepAsync.DeleteOneAsync(filterForMPPICR);
            result.Code = Code.Success;
            result.Message = "";
            return result;
        }

        #endregion



    }
}
