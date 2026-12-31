using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Common;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 后台发券接口控制器
    /// </summary>
    public class MPPutInCouponController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 后台发券服务
        /// </summary>
        private static MPPutInCouponService mppicService = new MPPutInCouponService();

        /// <summary>
        /// 任务服务
        /// </summary>
        private static UserExportTaskService uetService = new UserExportTaskService();

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        #endregion

        #region 后台发券模板分页查询接口

        /// <summary>
        /// 后台发券模板分页查询接口
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponList)]
        [HttpPost]
        public async Task<MPResponse<List<MPPutInCouponRule>>> GetMPPutInCouponRulePageList(GetMPPutInCouponRulePageListParam param)
        {
            var mppicr = new MPPutInCouponRule();
            mppicr.MallID = param.MallID;
            mppicr.Title = (param.Title == null ? null : param.Title.Trim());
            mppicr.PutInState = param.PutInState;
            mppicr.ThirdType = param.ThirdType;
            var result = await mppicService.GetMPPutInCouponRulePageList(mppicr, DateTime.MinValue, DateTime.MinValue, (param.CouponName == null ? null : param.CouponName.Trim()), (param.CouponRuleNo == null ? null : param.CouponRuleNo.Trim()), param.PutInTimeEnd_Begin, param.PutInTimeEnd_End, param.PageSize, param.PageIndex);

            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");
            return result;
        }

        #endregion

        #region 获取后台发券任务将要发放的券数量
        /// <summary>
        /// 获取后台发券任务将要发放的券数量
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public async Task<MPResponse<int>> GetCouponCountByMPPICR(GetCouponCountByMPPICRParam request)
        {
            return await mppicService.GetCouponCountByMPPICR(request);
        }
        #endregion

        #region 把任务加入开始投放的队列接口

        /// <summary>
        /// 把任务加入开始投放的队列接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public Task<MPResponse> JoinQueue(JoinQueueParam param)
        {
            return mppicService.JoinQueue(param.MPPICRID, Identity.CMSUser.ID, Identity.CMSUser.Name, param.MallID);
        }

        #endregion

        #region 后台发券详情集合分页查询接口

        /// <summary>
        /// 后台发券详情集合分页查询接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public async Task<MPResponse<List<MPPutInCouponInfo>>> GetByMPPutInCouponInfoPageList(GetByMPPutInCouponInfoPageListParam param)
        {
            var mppici = new MPPutInCouponInfo();
            mppici.MallID = param.MallID;
            mppici.MPPutInCouponRuleID = param.MPPICRID;
            var result = await mppicService.GetByMPPutInCouponInfoPageList(mppici, param.PageSize, param.PageIndex);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Edit.UserInfo_PageSelect({0})");
            return result;
        }

        #endregion

        #region 删除单个投放用户信息接口

        /// <summary>
        /// 删除单个投放用户信息接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public Task<MPResponse> DeleteMPPutInCouponInfoByID(DeleteMPPutInCouponInfoByIDParam param)
        {
            return mppicService.DeleteMPPutInCouponInfoByID(param.MPPICRID, param.UserID, param.PhoneNumber, param.CardNumber, param.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }

        #endregion

        #region 删除所有【后台发券模板ID】下的投放用户信息接口

        /// <summary>
        /// 删除所有【后台发券模板ID】下的投放用户信息接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public Task<MPResponse> DeleteMPPutInCouponInfoAll(DeleteMPPutInCouponInfoAllParam param)
        {
            return mppicService.DeleteMPPutInCouponInfoAll(param.MPPICRID, param.MallID, param.Title, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }

        #endregion

        #region 保存后台发券模板信息接口

        /// <summary>
        /// 保存后台发券模板信息接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public async Task<MPResponse<List<SaveMPPutInCouponModel>>> SaveMPPutInCoupon(SaveMPPutInCouponParam param)
        {
            param.Title = FieldHandle.XSSReplace(param.Title);
            //获取总的用户数量
            int userTotal = 0;
            MpPutInCouponType type = MpPutInCouponType.MP;//初始化第三方发券类型，用于特殊的逻辑处理
            long couponinfoCount = 0L;//用来存储做投放的时候的逻辑

            #region 参数验证

            var result = new MPResponse<List<SaveMPPutInCouponModel>>();
            if (param.PutInInfoList == null || param.PutInInfoList.Count == 0)
            {
                result.Count = param.MPPICRID;
                result.Code = Code.PutInCouponNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }
            #region 判断没人领取数量限制 暂定为100
            if (param.PutInInfoList.Count > 0)
            {
                var isExists = true;
                foreach (var item in param.PutInInfoList)
                {
                    if (item.EPMaxGet > 100)
                    {
                        isExists = false;
                        break;
                    }
                }
                if (!isExists)
                {
                    result.Count = param.MPPICRID;
                    result.Code = Code.UpdateEPGetFailure;
                    result.Message = "每人领取量超出限制[100]";
                    return result;
                }
            }
            #endregion 

            #endregion
            var mppicList = new List<MPPutInCouponInfo>();
            var mppicrID = param.MPPICRID;
            //第三方相关联ID
            string thirdCode = string.Empty;
            ///是否存在相同的券模板
            bool isHasRepeatCVR = false;
            if (param.MPPICRID > 0)
            {
                var ruleEn1 = await mppicService.GetMPPutInRuleById(param.MPPICRID, param.MallID);
                if (ruleEn1 == null)
                {
                    result.Count = param.MPPICRID;
                    result.Code = Code.Failure;
                    result.Message = "未找到对应的后台发券数据";
                    return result;
                }
                if (ruleEn1.PutInState != MPPutInState.Ready && ruleEn1.PutInState != MPPutInState.Lock)
                {
                    result.Count = param.MPPICRID;
                    result.Code = Code.Failure;
                    result.Message = "已经在投放中，不能修改";
                    return result;
                }

                //得到第三方后台发券相关信息
                type = ruleEn1.ThirdType;
                thirdCode = ruleEn1.ThirdCode;
                if (type == MpPutInCouponType.BI || type == MpPutInCouponType.Marketing)//初始化要投放的数量
                {
                    // TODO: 2023-11-07 BI组反馈Mallcoo.BI.API.Client后端站点已于2023-02-16下线
                    //CouponPushModelRequest cpParam = new CouponPushModelRequest()
                    //{
                    //    Code = ruleEn1.ThirdCode,
                    //    CreateUserID = ruleEn1.CreateID,
                    //    Source = Business.CouponBusiness.GetBISource(type)
                    //};
                    ////查询数量，方便分页查询
                    //var countResult = Mallcoo.BI.API.Client.APIClient.GetInstance.GetCouponUserCount(cpParam);
                    //if (countResult.Code != 1)
                    //{
                    //    //退出查询条件 todo

                    //}
                    //couponinfoCount = countResult.Data;
                }

                //数据是否大于1w      
                if (type == MpPutInCouponType.None || type == MpPutInCouponType.MP)//第三方后台发券就不对长度进行过滤
                {
                    var dataCountGt = await mppicService.GetPutInfoListCount(mallId: param.MallID, mpPicRid: param.MPPICRID);
                    userTotal = userTotal + Convert.ToInt32(dataCountGt);
                    if ((dataCountGt + param.InfoList.Count) > 10000)
                    {
                        result.Count = param.MPPICRID;
                        result.Code = Code.DataOverflow;
                        result.Message = "上传失败，最多只可上传10000条数据！";
                        return result;
                    }
                }
                else
                {
                    userTotal = userTotal + (int)couponinfoCount;//如果是第三方调用后台发券，这边就单独取数量
                }
                //获取后台发券详细
                mppicList = await mppicService.GetPutInfoList(mallid: param.MallID, mppicrid: param.MPPICRID);
                //根据ID查询数据
                var findRuleEn = await mppicService.GetMPPutInRuleById(param.MPPICRID, param.MallID);
                //查询该券在当前发券后台是否已经选择
                foreach (var itemIsRepeat in param.PutInInfoList)
                {
                    if (itemIsRepeat.PICMID == 0)
                    {
                        //查询该券是否已经投放     
                        long countCvr = await mppicService.GetPutInfoCount(mallId: param.MallID, mpPicRid: param.MPPICRID, cvrid: itemIsRepeat.CVRID);
                        if (countCvr > 0)
                        {
                            isHasRepeatCVR = true;
                        }
                    }
                }
                if (!isHasRepeatCVR)
                {
                    var addPutMaList = param.PutInInfoList.FindAll(x => x.PICMID == 0);
                    if (addPutMaList != null && addPutMaList.Count > 0)
                    {
                        //去重复
                        var cvrList = addPutMaList.Where((x, f) => addPutMaList.FindIndex(z => z.CVRID == x.CVRID) == f).ToList();
                        if (cvrList.Count != addPutMaList.Count)
                        {
                            isHasRepeatCVR = true;
                        }
                    }
                }
            }
            else
            {
                #region 新增时判断券是否有重复
                var addPutMaList = param.PutInInfoList;
                if (addPutMaList != null && addPutMaList.Count > 0)
                {
                    //去重复
                    var cvrList = addPutMaList.Where((x, f) => addPutMaList.FindIndex(z => z.CVRID == x.CVRID) == f).ToList();
                    if (cvrList.Count != addPutMaList.Count)
                    {
                        isHasRepeatCVR = true;
                    }
                }
                #endregion
            }
            if (isHasRepeatCVR)
            {
                result.Count = param.MPPICRID;
                result.Code = Code.Failure;
                result.Message = "存在选择相同的券";
                return result;
            }
            //新增的数据
            var mpPutInCouponInfo = new List<MPPutInCouponInfo>();
            #region 判断重复问题
            if (param.InfoList != null && param.InfoList.Count > 0)
            {
                //去重
                var userList = param.InfoList.Where((x, f) => param.InfoList.FindIndex(z => z.PhoneNumber == x.PhoneNumber && z.UserID == x.UserID && z.MenberCard == x.MenberCard) == f).ToList();

                foreach (var itemManage in userList)
                {
                    var isFind = true;
                    if (isFind && itemManage.UserID > 0 && mppicList.Count > 0)
                    {
                        var findEn = mppicList.Find(x => x.UserID == itemManage.UserID);
                        if (findEn != null)
                        {
                            isFind = false;
                        }
                    }
                    if (isFind && !string.IsNullOrEmpty(itemManage.PhoneNumber) && mppicList.Count > 0)
                    {
                        var findEn = mppicList.Find(x => x.PhoneNumber == itemManage.PhoneNumber);
                        if (findEn != null)
                        {
                            isFind = false;
                        }
                    }
                    if (isFind && !string.IsNullOrEmpty(itemManage.MenberCard) && mppicList.Count > 0)
                    {
                        var findEn = mppicList.Find(x => x.CardNumber == itemManage.MenberCard);
                        if (findEn != null)
                        {
                            isFind = false;
                        }
                    }
                    if (isFind)
                    {
                        var entity = new MPPutInCouponInfo();
                        entity.CardNumber = itemManage.MenberCard;
                        entity.MallID = param.MallID;
                        entity.MPPutInCouponRuleID = param.MPPICRID;
                        entity.PhoneNumber = itemManage.PhoneNumber;
                        entity.Rank = 1;
                        entity.UserID = itemManage.UserID.HasValue ? itemManage.UserID.Value : 0;
                        mpPutInCouponInfo.Add(entity);
                    }
                }

                if (mpPutInCouponInfo.Count > 0)
                {
                    userTotal = userTotal + mpPutInCouponInfo.Count;
                    if (param.MPPICRID > 0)
                    { //增加
                        await mppicService.AddMPPutInCouponInfoList(entityList: mpPutInCouponInfo, mallID: param.MallID, createId: Identity.CMSUser.ID, createName: Identity.CMSUser.Name);
                    }
                    else
                    {
                        #region 生成后台券发放规则数据

                        var mppicr = new MPPutInCouponRule();
                        mppicr.CreateID = Identity.CMSUser.ID;
                        mppicr.CreateName = Identity.CMSUser.Name;
                        mppicr.IsRightAway = true;
                        mppicr.MallID = param.MallID;
                        mppicr.PutInObject = MPSendCouponObject.Custom;
                        mppicr.PutInState = MPPutInState.Ready;
                        mppicr.Title = param.Title;
                        mppicr.ThirdType = type;
                        mppicr.Desc = param.Desc;
                        #endregion

                        //新增[后台发券模板]
                        var data = await mppicService.AddMPPutInCouponRule(mppicr, mpPutInCouponInfo);
                        param.MPPICRID = data.Data > 0 ? data.Data : mppicr.ID;
                        mppicrID = data.Data > 0 ? data.Data : mppicr.ID;
                        if (param.MPPICRID == 0)
                        {
                            param.MPPICRID = data.Data > 0 ? data.Data : mppicr.ID;
                        }
                    }

                    mppicList = await mppicService.GetPutInfoList(mallid: param.MallID, mppicrid: param.MPPICRID);

                }
                if (userTotal <= 0)
                {
                    string logsStr1 = "现在总人数" + userTotal;
                    Mallcoo.Extensions.NLogFactory.Instance.Info("查询:" + logsStr1);
                }
            }
            #endregion

            if (param.MPPICRID <= 0)
            {
                result.Count = param.MPPICRID;

                result.Code = Code.Failure;
                result.Message = "数据库返回过慢,请重新提交！";
                return result;
            }

            if (type == MpPutInCouponType.None || type == MpPutInCouponType.MP)
            {
                #region 更新券模板投放数据
                //需要回滚的投放数据
                var resetPutInfoList = new List<SaveMPPutInCouponParam_PutInInfo>();
                var list = new List<SaveMPPutInCouponModel>();
                SaveMPPutInCouponModel model;
                int _rank = 1;//排序字段
                bool isFirstAdd = true; //是否第一次进入
                bool isReset = false;//是否需要重置库存
                                     //删除其他info记录           
                await mppicService.DelOtherInfo(mallId: param.MallID, mpcrid: param.MPPICRID);

                var ruleEn1 = await mppicService.GetMPPutInRuleById(mppicrID, param.MallID);


                #region 获取投放信息
                GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
                {
                    MallID = param.MallID,
                    PICMIDList = param.PutInInfoList.Where(x => x.PICMID > 0).ToList().Select(x => x.PICMID).ToList()
                };

                var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

                #endregion

                foreach (var item in param.PutInInfoList)
                {
                    #region  foreach
                    model = new SaveMPPutInCouponModel();
                    //获取用户数量
                    //var findAll = mppicList.FindAll(x => x.Rank == 0 || x.Rank == 1);
                    //int storeCount = findAll != null ? findAll.Count : 0;
                    int tfTotalCount = userTotal * item.EPMaxGet;
                    if (tfTotalCount <= 0)
                    {
                        string logStr = "MPPICRID:" + param.MPPICRID + ",item.CVRID:" + item.CVRID + ", tfTotalCount:" + tfTotalCount + ",人数：" + userTotal + ",每人" + item.EPMaxGet;
                        Mallcoo.Extensions.NLogFactory.Instance.Info(logStr);
                    }
                    if (item.PICMID == 0)
                    {
                        //新增券投放
                        var addResult = await mppicService.AddCouponPutInNew(param.MPPICRID == 0 ? mppicrID : param.MPPICRID, param.Title, param.Desc, item.CVRID, item.CVRName, item.CVRRuleNo, param.MallID, tfTotalCount, Identity.CMSUser.ID, Identity.CMSUser.Name, item.EPMaxGet);
                        model.CVRID = item.CVRID;
                        model.PICMID = addResult.Count;
                        model.CVRName = item.CVRName;
                        model.IsSuccess = (addResult.Code == Code.Success);
                        model.Message = addResult.Message;

                        list.Add(model);
                    }
                    else
                    {
                        //var picm = await mppicService.GetCouponManageByID(item.PICMID);
                        var picm = PutInCouponManageList.Data.Where(x => x.ID == item.PICMID).FirstOrDefault();
                        if (picm.State == Mc.CouponCenter.Enum.State.Normal)
                        {
                            Dictionary<long, int> picmEpMaxGet = new Dictionary<long, int>();
                            picmEpMaxGet.Add(item.PICMID, item.EPMaxGet);
                            //修改券投放
                            var updateResult = await mppicService.UpdateCouponPutInNew(ruleEn1, param.Title, param.Desc, picmEpMaxGet, userTotal, Identity.CMSUser.ID, Identity.CMSUser.Name);
                            model.CVRID = item.CVRID;
                            model.PICMID = item.PICMID;
                            model.CVRName = item.CVRName;
                            model.IsSuccess = (updateResult.Code == Code.Success);
                            model.Message = updateResult.Message;
                            resetPutInfoList.Add(item);

                            list.Add(model);
                            if (!model.IsSuccess)
                            {
                                isReset = true;
                                break;
                            }
                        }
                        else
                        {
                            //新增券投放
                            var addResult = await mppicService.AddCouponPutInNew(param.MPPICRID == 0 ? mppicrID : param.MPPICRID, param.Title, param.Desc, item.CVRID, item.CVRName, item.CVRRuleNo, param.MallID, tfTotalCount, Identity.CMSUser.ID, Identity.CMSUser.Name, item.EPMaxGet);
                            model.CVRID = item.CVRID;
                            model.PICMID = addResult.Count;
                            model.CVRName = item.CVRName;
                            model.IsSuccess = (addResult.Code == Code.Success);
                            model.Message = addResult.Message;

                            list.Add(model);
                        }
                    }
                    if (param.PutInInfoList.Count == 1)
                    {
                        if (model.IsSuccess)
                        {
                            //修改模板ID
                            foreach (var item1 in mppicList)
                            {
                                await mppicService.ModifyCVRIDByID(id: item1.ID, cvrId: item.CVRID);
                            }
                        }
                    }
                    else
                    {
                        if (model.IsSuccess)
                        {
                            //如果多行记录
                            var findList = mppicList.FindAll(x => x.Rank == 1 || x.Rank == 0);
                            if (isFirstAdd)
                            {
                                foreach (var item1 in findList)
                                {
                                    await mppicService.ModifyCVRIDByID(id: item1.ID, cvrId: item.CVRID);
                                }
                                isFirstAdd = false;
                            }
                            mppicList = await mppicService.GetPutInfoList(mallid: param.MallID, mppicrid: param.MPPICRID);

                            //查找模板ID是否已经存在了
                            var findInfoEn = mppicList.Find(x => x.CardVoucherRuleID == item.CVRID);
                            if (findInfoEn != null)
                            {
                                if (findInfoEn.Rank != 1)
                                {
                                    _rank++;
                                    foreach (var item1 in findList)
                                    {
                                        await mppicService.ModifyCVRIDByID(id: item1.ID, cvrId: item.CVRID, rank: _rank);
                                    }
                                }
                            }
                            else
                            {
                                _rank++;
                                long _mallId = 0;
                                //新增的
                                #region add
                                List<MPPutInCouponInfo> infoList = new List<MPPutInCouponInfo>();
                                foreach (var item1 in findList)
                                {
                                    _mallId = item1.MallID;
                                    var infoEn = new MPPutInCouponInfo();
                                    infoEn.MallID = item1.MallID;
                                    infoEn.MPPutInCouponRuleID = item1.MPPutInCouponRuleID;
                                    infoEn.UserID = item1.UserID;
                                    infoEn.PhoneNumber = item1.PhoneNumber;
                                    infoEn.CardNumber = item1.CardNumber;
                                    infoEn.NickName = item1.NickName;
                                    infoEn.IsEnable = item1.IsEnable;
                                    infoEn.IsSend = item1.IsSend;
                                    infoEn.IsSuccess = item1.IsSuccess;
                                    infoEn.Desc = item1.Desc;
                                    infoEn.CardVoucherRuleID = item.CVRID;
                                    infoEn.CardVoucherInfoID = item1.CardVoucherInfoID;
                                    infoEn.Rank = _rank;
                                    infoList.Add(infoEn);
                                }
                                if (infoList.Count > 0)
                                {
                                    await mppicService.AddMPPutInCouponInfoList(entityList: infoList, mallID: _mallId, createId: Identity.CMSUser.ID, createName: Identity.CMSUser.Name);
                                }
                                #endregion
                            }
                        }
                    }
                    #endregion
                }

                #region 是否有回滚数据 mppicList  mpPutInCouponInfo
                if (resetPutInfoList.Count > 0 && isReset)
                {
                    //var findAll = mppicList.FindAll(x => x.Rank == 0 || x.Rank == 1);
                    //var storeCount = findAll != null ? findAll.Count : 0;
                    //foreach (var itemReset in resetPutInfoList)
                    //{
                    //    var count = (itemReset.EPMaxGet * storeCount - itemReset.EPMaxGet * mpPutInCouponInfo.Count);
                    //    var updateResult = await mppicService.UpdateCouponPutIn(param.MPPICRID, param.Title, itemReset.PICMID, param.MallID, count, Identity.CMSUser.ID, Identity.CMSUser.Name, itemReset.EPMaxGet);
                    //}

                    #region 回滚库存

                    Dictionary<long, int> picmEpMaxGet = new Dictionary<long, int>();
                    resetPutInfoList.ForEach(x =>
                    {
                        picmEpMaxGet.Add(x.PICMID, x.EPMaxGet);
                    });
                    var updateResult = await mppicService.UpdateCouponPutInNew(ruleEn1, param.Title, param.Desc, picmEpMaxGet, mpPutInCouponInfo.Count, Identity.CMSUser.ID, Identity.CMSUser.Name);

                    #endregion

                    //删除新增的数据
                    foreach (var item in mpPutInCouponInfo)
                    {
                        await mppicService.DelAddUser(mppid: item.MPPutInCouponRuleID, mallID: item.MallID, userID: item.UserID, phoneNumber: item.PhoneNumber, cardNumber: item.CardNumber);
                    }

                }
                #endregion

                result.Data = list;

                #endregion

                //很傻，因为方法里面会去查刚投放的投放数据，有可能会因为主从同步延迟导致获取不到，改动又太复杂，所以在此处调整为延迟一秒去获取
                Thread.Sleep(1000);
                await mppicService.UpdatePutInStateToSave(param.MallID, param.MPPICRID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            else
            {
                //如果是第三方调用后台发券功能，则此时券的数据还没有导入，暂时不进行更新，在后面的job中更新数据
                //同时也不进行后台投放券模板的修改
                //进行券投放
                await mppicService.DelOtherInfo(mallId: param.MallID, mpcrid: param.MPPICRID);
                foreach (var item in param.PutInInfoList)
                {
                    int tfTotalCount = userTotal * item.EPMaxGet;
                    if (tfTotalCount <= 0)
                    {
                        string logStr = "MPPICRID:" + param.MPPICRID + ",item.CVRID:" + item.CVRID + ", tfTotalCount:" + tfTotalCount + ",人数：" + userTotal + ",每人" + item.EPMaxGet;
                        Mallcoo.Extensions.NLogFactory.Instance.Info(logStr);
                    }
                    if (item.PICMID == 0)
                    {
                        //新增券投放
                        var addResult = await mppicService.AddCouponPutInNew(param.MPPICRID == 0 ? mppicrID : param.MPPICRID, param.Title, param.Desc, item.CVRID, item.CVRName, item.CVRRuleNo, param.MallID, tfTotalCount, Identity.CMSUser.ID, Identity.CMSUser.Name, item.EPMaxGet);
                    }
                }

                //修改券的状态成待处理
                await mppicService.UpdateMPPutInStateToWait(param.MPPICRID, Identity.CMSUser.ID, Identity.CMSUser.Name, param.MallID);
            }

            #region 营销计划进来发券时，在点击提交按钮后，需要将相应的发券任务信息推过去
            if (type == MpPutInCouponType.Marketing)
            {
                // TODO: 2023-11-07 BI组反馈Mallcoo.BI.API.Client后端站点已于2023-02-16下线
                //var upsRequest = new UpdatePushSourceRequest()
                //{
                //    Code = thirdCode,
                //    Source = Business.CouponBusiness.GetBISource(type),
                //    TaskID = param.MPPICRID.ToString()
                //};
                //Mallcoo.BI.API.Client.APIClient.GetInstance.UpdatePushSource(upsRequest);
            }
            #endregion

            result.Count = param.MPPICRID;
            result.Code = Code.Success;
            result.Message = result.Code.Description();
            return result;

        }

        /// <summary>
        /// 删除后台发券模板信息接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public async Task<MPResponse> QuitMPPutInCoupon(DeleteCouponRulePutInParam param)
        {
            return await mppicService.DeleteMPPutInCouponRule(Convert.ToInt64(param.MPPICRID), param.MallID);
        }

        #endregion

        #region 删除单个券模板投放数据接口

        /// <summary>
        /// 删除单个券模板投放数据接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public Task<MPResponse> DeleteCouponRulePutIn(DeleteCouponRulePutInParam param)
        {
            string name = Identity.CMSUser.Name;
            return mppicService.DeleteCouponRulePutIn(param.MPPICRID, param.PICMID, param.MallID, Identity.CMSUser.ID, name);
        }

        #endregion

        #region 查询单条后台发券模板接口

        /// <summary>
        /// 查询单条后台发券模板接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        public Task<MPResponse<GetMPPutInCouponRuleModel>> GetMPPutInCouponRule(GetMPPutInCouponRuleParam param)
        {
            return mppicService.GetMPPutInCouponRule(param.MPPICRID);
        }

        #endregion

        #region 导出发券详情
        [CheckPermission(PermissionList.cv_MPPutInCouponList)]
        [HttpPost]
        public async Task<MPResponse> Export(ExportMPPutInCouponParam param)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && param.MallID > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = new BsonDocument();

                    #region 拼接条件
                    conditions.Add(nameof(MPPutInInfoTRuleInfo.MallID), param.MallID);
                    conditions.Add(nameof(MPPutInCouponRule.MPPICRID), param.MPPICRID);

                    if (param.UserID.HasValue && param.UserID.Value > 0)
                    {
                        conditions.Add(nameof(MPPutInInfoTRuleInfo.UserID), param.UserID.Value);
                    }
                    if (!string.IsNullOrEmpty(param.UserCard))
                    {
                        conditions.Add(nameof(MPPutInInfoTRuleInfo.CardNumber), param.UserCard);
                    }
                    if (!string.IsNullOrEmpty(param.UserPhone))
                    {
                        conditions.Add(nameof(MPPutInInfoTRuleInfo.PhoneNumber), param.UserPhone);
                    }
                    if (param.IsException.HasValue)
                    {
                        conditions.Add(nameof(MPPutInInfoTRuleInfo.IsEnable), param.IsException);
                    }
                    if (param.SendStatus.HasValue)
                    {
                        conditions.Add(nameof(MPPutInInfoTRuleInfo.IsSuccess), param.SendStatus);
                    }

                    #endregion

                    #region 查询条件是否在限定时间内再次查询
                    bool flag = await uetService.GetByTimeSlot(Identity.CMSUser.ID, conditions.ToJson(), _minute, Enum.ExportTaskType.MPPutInCouponList);
                    if (flag)
                    {
                        return new MPResponse()
                        {
                            Code = Code.Success,
                            Message = _minute + "分钟内已下载过"
                        };
                    }
                    else
                    {
                        UserExportTask entity = new UserExportTask();
                        entity.QueryString = conditions.ToJson();
                        entity.MallID = param.MallID;
                        entity.UID = Identity.CMSUser.ID;
                        entity.ExportTaskType = ExportTaskType.MPPutInCouponList;
                        entity.Status = ExportTaskStatus.Queue;
                        //插入数据
                        await uetService.TaskInsert(entity);
                        return new MPResponse()
                        {
                            Code = Code.Success,
                            Message = "请等待一段时间后去下载页面下载"
                        };

                    }
                    #endregion 
                }
                else
                {
                    return new MPResponse()
                    {
                        Code = Code.Failure,
                        Message = "配置文件分钟设置错误,请联系管理员"
                    };
                }
            }
            else
            {
                return new MPResponse()
                {
                    Code = Code.Failure,
                    Message = "查询条件错误"
                };
            }
        }
        #endregion

        #region 判断是否Int类型

        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        #endregion

        #region 得到卡券模板的状态

        /// <summary>
        /// 得到卡券模板的状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_ThirdPartyVCodeList)]
        [HttpPost]
        public async Task<MPResponse<int>> GetCouponRuleState(GetCouponRuleStateParam param)
        {
            var result = await cvrService.GetCouponRuleState(param);
            return result;
        }

        #endregion
    }
}
