using Mc.CardVoucher.ContractModel.DTO.Taskz.MPSend;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.TS.Repository;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.MpSend
{
    /// <summary>
    /// 后台发券任务分解并写入hangfire service
    /// </summary>
    public class MpSendDisassembleService
    {
        #region GetInstance
        private static Lazy<MpSendDisassembleService> _lazy = new Lazy<MpSendDisassembleService>(() => { return new MpSendDisassembleService(); });
        public static MpSendDisassembleService GetInstance => _lazy.Value;
        private MpSendDisassembleService() { }
        #endregion
        #region Init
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
        /// 后台发券详细记录-异步仓储
        /// </summary>
        private MPPutInInfoTRuleInfoRepositoryAsync infoTInfoAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInInfoTRuleInfoRepositoryAsync>();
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
        /// 后台发券调用发券接口请求任务表 - 异步仓储
        /// </summary>
        private MPSendRequestTaskRepositoryAsync mpsrTaskRepAsync => RepositoryContainer.Resolve<MPSendRequestTaskRepositoryAsync>();

        /// <summary>
        /// 后台发券通用方法类
        /// </summary>
        private MpSendCommon mpsendCommon => new MpSendCommon();
        #endregion

        /// <summary>
        /// 开始执行分解
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> StartDisassemble()
        {
            MPPutInCouponRule mppicr = await mppicrRepAsync.FindAndUpdate();
            if (mppicr == null)
            {
                return JobResponse.Ok(null, "暂无需处理任务");
            }

            await Disassemble(mppicr);

            return JobResponse.Ok(null, "任务处理完成");
        }
        public async Task Disassemble(MPPutInCouponRule mppicr)
        {
            //查询有多少个用户
            var Count = await mppiciRepAsync.CountUser(mallID: mppicr.MallID, id: mppicr.ID);
            //查询所有该任务下所有正常的投放
            var normalPicmList = mppicr.PICMList.FindAll(x => x.State == Enum.State.Normal);

            #region 通过API获取所有投放信息

            List<long> putInCouponManageIDs = normalPicmList.Select(x => x.PutInCouponManageID).ToList();

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mppicr.MallID,
                PICMIDList = putInCouponManageIDs
            };

            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            #region 将总的要发放的券数量存储在后台发券模板任务表中
            int sumSendCount = PutInCouponManageList.Data.Sum(x => x.StoreCount);
            await mppicrRepAsync.RecordSumSendCount(mppicr.ID, sumSendCount);
            #endregion

            #endregion

            //每页数据
            var PageSize = 100;
            //共多少页
            int PageCount = ((int)Count - 1) / PageSize + 1;

            var param = new MPPutInCouponInfo();
            param.MPPutInCouponRuleID = mppicr.ID;
            param.MallID = mppicr.MallID;
            //失败数量
            int FailCount = 0;
            //最后非重复用户
            List<MPPutInCouponInfo> mpputInCouponList = new List<MPPutInCouponInfo>();
            for (var i = 1; i <= PageCount; i++)
            {
                var mppiciList = await mppiciRepAsync.GetByMPPutInCouponInfoList(param, PageSize, i, false);
                //存储已经验证通过的用户数据 Key:后台发券详情ID
                var checkUserDic = new Dictionary<string, MPPutInCouponInfo>();
                //存储已经验证失败的ID数据
                var checkFailList = new List<FailUserInfo>();

                #region 检查用户信息

                #region 首次去重
                //首次去重
                var userList = mppiciList.Where((x, f) => mppiciList.FindIndex(z => z.PhoneNumber == x.PhoneNumber && z.UserID == x.UserID && z.CardNumber == x.CardNumber) == f).ToList();

                if ((mppiciList.Count - userList.Count) > 0)
                {
                    //取得重复的用户
                    var RepeatUserList = mppiciList.Except(userList);
                    var strIdList = RepeatUserList.Select(x => x.ID).ToList();
                    //处理重复用户数据
                    await mppiciRepAsync.HandleRepeatData(strIdList);

                    var errCount = await DataProcessing(mpInfoList: normalPicmList, putInCouponManageList: PutInCouponManageList.Data, idlist: strIdList, desc: "重复用户", isEnble: false);
                    await ResetStoreCount(mppicr, mpInfoList: normalPicmList, idlist: strIdList);
                    FailCount = FailCount + errCount;
                    //更新投放异常数据数量
                    await mppicrRepAsync.UpdateFailCount(mppicr.ID, errCount);
                }
                #endregion

                #region 验证用户的有效性

                //取得有手机号码的数据
                var phoneNumberList = userList.Where(x => x.PhoneNumber != null & x.PhoneNumber != "").ToList();
                //第一步，检查【手机号码】
                CheckPhoneNumber(mppicr, ref checkUserDic, ref checkFailList, phoneNumberList);

                //取得有会员卡号的数据
                var cardNumberList = userList.Where(x => x.CardNumber != null & x.CardNumber != "").ToList();
                //第二步，检查【会员卡号】
                CheckCardNumber(mppicr, ref checkUserDic, ref checkFailList, cardNumberList);

                //取得有用户ID的数据
                var userIDList = userList.Where(x => x.UserID > 0).ToList();
                //第三步，检查【用户ID】
                CheckUserID(mppicr, ref checkUserDic, ref checkFailList, userIDList);

                #endregion

                #region 处理无效用户数据

                //判断是否有验证失败的用户数据
                if (checkFailList.Count > 0)
                {
                    var checkIDFailList = checkFailList.Select(o => o.MPPutInCouponInfoID).ToList();
                    var errCount = await DataProcessing1(mpInfoList: normalPicmList, putInCouponManageList: PutInCouponManageList.Data, failList: checkFailList, isEnble: false);
                    await ResetStoreCount(mppicr, mpInfoList: normalPicmList, idlist: checkIDFailList);
                    //处理验证失败的数据
                    await mppiciRepAsync.HandleFailData(checkIDFailList);
                    FailCount = FailCount + errCount;
                    //更新投放异常数据数量
                    await mppicrRepAsync.UpdateExceptionCount(mppicr.ID, errCount);
                }

                #endregion

                #region 处理重复用户数据

                var checkUserList = checkUserDic.Values.ToList();
                //取得已经验证过，且本地不重复的用户信息
                var NotRepeatUserList_Loacl = checkUserList.Where((x, f) => checkUserList.FindIndex(z => z.UserID == x.UserID) == f).ToList();
                //取得已经验证过，且本地不重复的数据ID
                var NotRepeatIDList_Loacl = NotRepeatUserList_Loacl.Select(x => x.ID).ToList();
                //取得已经验证过，且本地重复的用户信息
                var RepeatUserList_Loacl = checkUserDic.Keys.Except(NotRepeatIDList_Loacl).ToList();
                //判断是否有重复的用户数据
                if (RepeatUserList_Loacl.Count > 0)
                {
                    //处理重复用户数据
                    await mppiciRepAsync.HandleRepeatData(RepeatUserList_Loacl);
                    var errCount = await DataProcessing(mpInfoList: normalPicmList, putInCouponManageList: PutInCouponManageList.Data, idlist: RepeatUserList_Loacl, desc: "重复用户", isEnble: false);
                    await ResetStoreCount(mppicr, mpInfoList: normalPicmList, idlist: RepeatUserList_Loacl);
                    FailCount = FailCount + errCount;
                    //更新投放异常数据数量
                    await mppicrRepAsync.UpdateFailCount(mppicr.ID, errCount);
                }

                #endregion

                #region 再次去重
                //再次去重
                var userRepeatList = NotRepeatUserList_Loacl.Where((x, f) => NotRepeatUserList_Loacl.FindIndex(z => z.PhoneNumber == x.PhoneNumber && z.UserID == x.UserID && z.CardNumber == x.CardNumber) == f).ToList();
                if ((NotRepeatUserList_Loacl.Count - userRepeatList.Count) > 0)
                {
                    //取得重复的用户
                    var RepeatUserList1 = NotRepeatUserList_Loacl.Except(userRepeatList);
                    var strIdList1 = RepeatUserList1.Select(x => x.ID).ToList();
                    //处理重复用户数据
                    await mppiciRepAsync.HandleRepeatData(strIdList1);

                    var errCount = await DataProcessing(mpInfoList: normalPicmList, putInCouponManageList: PutInCouponManageList.Data, idlist: strIdList1, desc: "重复用户", isEnble: false);
                    await ResetStoreCount(mppicr, mpInfoList: normalPicmList, idlist: strIdList1);
                    FailCount = FailCount + errCount;
                    //更新投放异常数据数量
                    await mppicrRepAsync.UpdateFailCount(mppicr.ID, errCount);
                }
                #endregion 

                #endregion
                mpputInCouponList.AddRange(userRepeatList);
            }
            #region 分页汇总数据
            if (mpputInCouponList.Count > 0)
            {
                #region 去重
                var userRepeatList = mpputInCouponList.Where((x, f) => mpputInCouponList.FindIndex(z => z.PhoneNumber == x.PhoneNumber && z.UserID == x.UserID && z.CardNumber == x.CardNumber) == f).ToList();
                if ((mpputInCouponList.Count - userRepeatList.Count) > 0)
                {
                    //取得重复的用户
                    var RepeatUserList1 = mpputInCouponList.Except(userRepeatList);
                    var strIdList1 = RepeatUserList1.Select(x => x.ID).ToList();
                    //处理重复用户数据
                    await mppiciRepAsync.HandleRepeatData(strIdList1);
                    var errCount = await DataProcessing(mpInfoList: normalPicmList, putInCouponManageList: PutInCouponManageList.Data, idlist: strIdList1, desc: "重复用户", isEnble: false);
                    await ResetStoreCount(mppicr, mpInfoList: normalPicmList, idlist: strIdList1);
                    FailCount = FailCount + errCount;
                    //更新投放异常数据数量
                    await mppicrRepAsync.UpdateFailCount(mppicr.ID, errCount);
                }
                #endregion

                int SendPageSize = 20;//每次发券20张


                #region 获取需要发券的信息集合
                var TupleUserSendParamList = new List<Tuple<List<TupleUserItem>, Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam>>();
                var tupleUserItemList = new List<TupleUserItem>();
                //总共分多少次调用多次发券接口
                var sendParamList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam>();
                var sendParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                sendParam.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MPSendCoupon;
                sendParam.ChangePeople = mppicr.CreateName;
                sendParam.ChangePeopleID = mppicr.CreateID;
                sendParam.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                sendParam.IsAllSuccess = false;
                sendParam.MallID = param.MallID;
                sendParam.SendType = CouponCenter.Enum.OperationMethod.Mall;
                sendParam.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                var sendCouponUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                int index = 0;//添加了多少条数据了

                //判断有多少个用户、每个用户发多少张券、每组券最多多少张、每组最多可以发多少个用户
                int everyUserCouponCount = 0;//每人发券多少张
                int userNumber = 0;//判断一次性可以给多少个用户发券
                if (normalPicmList != null && normalPicmList.Count > 0)
                {
                    PutInCouponManageList.Data.ForEach(x =>
                    {
                        everyUserCouponCount += x.EPMaxGet;
                    });

                    if (everyUserCouponCount <= SendPageSize)
                    {
                        userNumber = SendPageSize / everyUserCouponCount;   //int类型默认就是向下取整
                    }
                }

                #region 按用户分组发券
                if (normalPicmList != null && normalPicmList.Count > 0 && everyUserCouponCount <= SendPageSize)
                {
                    int userIndex = 0;//当前为给第几个用户发券
                    foreach (var sendItem in userRepeatList)
                    {
                        foreach (var item in normalPicmList)
                        {
                            //每人发券数量
                            var putManage = PutInCouponManageList.Data.Where(x => x.ID == item.PutInCouponManageID).FirstOrDefault();//  await picmRepAsync.GetAsync(x => x.ID == item.PutInCouponManageID);
                            for (int i = 0; i < putManage.EPMaxGet; i++)
                            {
                                var guid = Mc.Util.GUDIHelper.GetBy16();
                                var sendUserModel = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
                                sendUserModel.CardNo = sendItem.CardNumber;
                                sendUserModel.Mobile = sendItem.PhoneNumber;
                                sendUserModel.NickName = sendItem.NickName;
                                sendUserModel.PICMID = item.PutInCouponManageID;
                                sendUserModel.TraceID = guid;
                                sendUserModel.UserID = sendItem.UserID;
                                sendCouponUserList.Add(sendUserModel);

                                #region 拼接数据
                                TupleUserItem tupleUserItem = new TupleUserItem();
                                tupleUserItem.CVRID = putManage.CardVoucherRuleID;
                                tupleUserItem.CVRName = item.CouponName;
                                tupleUserItem.CVRNo = item.CouponRuleNo;
                                tupleUserItem.SendCouponUserInfo = new SendCouponUserInfo(sendUserModel.UserID, sendUserModel.NickName, sendUserModel.CardNo, sendUserModel.Mobile, sendUserModel.PICMID);
                                tupleUserItem.GUID = guid;
                                tupleUserItemList.Add(tupleUserItem);
                                #endregion
                            }
                        }
                        userIndex++;
                        if (userIndex % userNumber == 0)
                        {
                            sendParam.UserList = sendCouponUserList;
                            sendParamList.Add(sendParam);
                            TupleUserSendParamList.Add(new Tuple<List<TupleUserItem>, Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam>(tupleUserItemList, sendParam));
                            tupleUserItemList = new List<TupleUserItem>();
                            sendCouponUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();

                            sendParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                            sendParam.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MPSendCoupon;
                            sendParam.ChangePeople = mppicr.CreateName;
                            sendParam.ChangePeopleID = mppicr.CreateID;
                            sendParam.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                            sendParam.IsAllSuccess = false;
                            sendParam.MallID = param.MallID;
                            sendParam.SendType = CouponCenter.Enum.OperationMethod.Mall;
                            sendParam.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                        }
                    }

                    if (sendCouponUserList.Count > 0)
                    {
                        sendParam.UserList = sendCouponUserList;
                        sendParamList.Add(sendParam);
                        TupleUserSendParamList.Add(new Tuple<List<TupleUserItem>, Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam>(tupleUserItemList, sendParam));
                        tupleUserItemList = new List<TupleUserItem>();
                        sendCouponUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    }
                }
                #endregion

                #region 按数量分组发券
                if (normalPicmList != null && normalPicmList.Count > 0 && everyUserCouponCount > SendPageSize)
                {
                    foreach (var item in normalPicmList)
                    {
                        foreach (var sendItem in userRepeatList)
                        {
                            //每人发券数量
                            var putManage = PutInCouponManageList.Data.Where(x => x.ID == item.PutInCouponManageID).FirstOrDefault();//  await picmRepAsync.GetAsync(x => x.ID == item.PutInCouponManageID);
                            if (putManage != null && putManage.EPMaxGet > 0)
                            {
                                for (var ii = 0; ii < putManage.EPMaxGet; ii++)
                                {
                                    if (index > 0 && index % SendPageSize == 0)
                                    {
                                        sendParam.UserList = sendCouponUserList;
                                        sendParamList.Add(sendParam);

                                        TupleUserSendParamList.Add(new Tuple<List<TupleUserItem>, Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam>(tupleUserItemList, sendParam));
                                        tupleUserItemList = new List<TupleUserItem>();
                                        sendCouponUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();

                                        sendParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                                        sendParam.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MPSendCoupon;
                                        sendParam.ChangePeople = mppicr.CreateName;
                                        sendParam.ChangePeopleID = mppicr.CreateID;
                                        sendParam.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                                        sendParam.IsAllSuccess = false;
                                        sendParam.MallID = param.MallID;
                                        sendParam.SendType = CouponCenter.Enum.OperationMethod.Mall;
                                        sendParam.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;

                                    }
                                    var guid = Mc.Util.GUDIHelper.GetBy16();
                                    var sendUserModel = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
                                    sendUserModel.CardNo = sendItem.CardNumber;
                                    sendUserModel.Mobile = sendItem.PhoneNumber;
                                    sendUserModel.NickName = sendItem.NickName;
                                    sendUserModel.PICMID = item.PutInCouponManageID;
                                    sendUserModel.TraceID = guid;
                                    sendUserModel.UserID = sendItem.UserID;
                                    sendCouponUserList.Add(sendUserModel);

                                    #region 拼接数据
                                    TupleUserItem tupleUserItem = new TupleUserItem();
                                    tupleUserItem.CVRID = putManage.CardVoucherRuleID;
                                    tupleUserItem.CVRName = item.CouponName;
                                    tupleUserItem.CVRNo = item.CouponRuleNo;
                                    tupleUserItem.SendCouponUserInfo = new SendCouponUserInfo(sendUserModel.UserID, sendUserModel.NickName, sendUserModel.CardNo, sendUserModel.Mobile, sendUserModel.PICMID);
                                    tupleUserItem.GUID = guid;
                                    tupleUserItemList.Add(tupleUserItem);
                                    #endregion

                                    index++;
                                }
                            }
                        }
                    }

                    if (sendCouponUserList.Count <= SendPageSize)
                    {
                        sendParam.UserList = sendCouponUserList;
                        sendParamList.Add(sendParam);

                        TupleUserSendParamList.Add(new Tuple<List<TupleUserItem>, Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam>(tupleUserItemList, sendParam));
                        tupleUserItemList = new List<TupleUserItem>();
                    }
                }
                #endregion

                #endregion

                #region 发券

                if (TupleUserSendParamList.Count > 0)
                {
                    //需要调用发券接口的任务数据集合
                    List<MPSendRequestTask> mpsrTaskList = new List<MPSendRequestTask>();
                    foreach (var item in TupleUserSendParamList)
                    {
                        //将调用发券接口的数据存入新的任务表中
                        mpsrTaskList.Add(GetMPSendTaskEntity(mppicr.MallID, mppicr.ID, PutInCouponManageList.Data, item));
                    }

                    //将准备调用发券接口的任务实体集合批量新增到数据库中
                    await mpsrTaskRepAsync.AddBatch(mpsrTaskList);

                    //将调用发券接口任务写入hangfire中
                    await mpsendCommon.AddToHangfire(mpsrTaskList);
                }
                else
                {
                    await mppicrRepAsync.UpdatePutInStopInfo(mppicr.ID, Enum.MPPutInState.AllFail);
                }
                #endregion
            }
            else
            {
                await mppicrRepAsync.UpdatePutInStopInfo(mppicr.ID, Enum.MPPutInState.AllFail);
            }
            #endregion
        }

        #region 将准备调用发券接口的入参写入新的任务表中
        /// <summary>
        /// 将准备调用发券接口的入参写入新的任务表中
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="mppicrID">后台发券任务ID</param>
        /// <param name="tusp">调用发券接口聚合Model</param>
        /// <returns></returns>
        private MPSendRequestTask GetMPSendTaskEntity(long mallID, long mppicrID, List<GetPutListByIDsModel> picmList, Tuple<List<TupleUserItem>, Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam> tusp)
        {
            MPSendRequestTask mpsrTask = new MPSendRequestTask()
            {
                MallID = mallID,
                MPPutInCouponRuleID = mppicrID,
                CouponRequestJson = Newtonsoft.Json.JsonConvert.SerializeObject(tusp.Item2),
                UserItemListJson = Newtonsoft.Json.JsonConvert.SerializeObject(tusp.Item1),
                PICMListJson = Newtonsoft.Json.JsonConvert.SerializeObject(picmList)
            };

            return mpsrTask;
        }
        #endregion

        #region 处理异常数据

        /// <summary>
        /// 处理异常数据
        /// </summary>
        /// <param name="mpInfoList">投放</param>
        /// <param name="idlist">详细ID集合</param>
        /// <param name="desc">描述</param>
        /// <param name="isEnble">是否</param>
        /// <param name="IsSend">是否发送</param>
        /// <param name="IsSuccess">是否成功</param>
        /// <returns></returns>
        private async Task<int> DataProcessing(List<MPPutInInfo> mpInfoList, List<GetPutListByIDsModel> putInCouponManageList, List<string> idlist, string desc, bool? isEnble, bool? IsSend = false, bool? IsSuccess = false)
        {
            //发券之后详细信息记录
            List<MPPutInInfoTRuleInfo> addInfoList = new List<MPPutInInfoTRuleInfo>();
            //无效数据
            var infoList = await mppiciRepAsync.GetListByIdList(idlist);

            foreach (var item in mpInfoList)
            {
                //每人发券数量
                var putManage = putInCouponManageList.Where(x => x.ID == item.PutInCouponManageID).FirstOrDefault();
                if (putManage != null)
                {
                    for (var i = 0; i < putManage.EPMaxGet; i++)
                    {
                        foreach (var infEn in infoList)
                        {
                            MPPutInInfoTRuleInfo entity = new MPPutInInfoTRuleInfo();
                            entity.CardNumber = infEn.CardNumber;
                            entity.CardVoucherRuleID = infEn.CardVoucherRuleID;
                            entity.CouponName = item.CouponName;
                            entity.CouponRuleNo = item.CouponRuleNo;
                            entity.Desc = desc;
                            entity.IsEnable = isEnble;
                            entity.IsSend = IsSend;
                            entity.IsSuccess = IsSuccess;
                            entity.MallID = infEn.MallID;
                            entity.MPPutInCouponRuleID = infEn.MPPutInCouponRuleID;
                            entity.NickName = infEn.NickName;
                            entity.PhoneNumber = infEn.PhoneNumber;
                            entity.UserID = infEn.UserID;
                            addInfoList.Add(entity);
                        }
                    }
                }
            }
            //添加详细信息数据
            if (addInfoList.Count > 0)
            {
                await infoTInfoAsync.InsertBatchAsync(addInfoList);
            }
            return addInfoList.Count;
        }

        /// <summary>
        /// 处理异常数据
        /// </summary>
        /// <param name="mpInfoList">投放</param>
        /// <param name="idlist">详细ID集合</param>
        /// <param name="desc">描述</param>
        /// <param name="isEnble">是否</param>
        /// <param name="IsSend">是否发送</param>
        /// <param name="IsSuccess">是否成功</param>
        /// <returns></returns>
        private async Task<int> DataProcessing1(List<MPPutInInfo> mpInfoList, List<GetPutListByIDsModel> putInCouponManageList, List<FailUserInfo> failList, bool? isEnble, bool? IsSend = false, bool? IsSuccess = false)
        {
            var idlist = new List<string>();
            if (failList != null && failList.Count > 0)
            {
                idlist = failList.Select(o => o.MPPutInCouponInfoID).ToList();
            }
            //发券之后详细信息记录
            List<MPPutInInfoTRuleInfo> addInfoList = new List<MPPutInInfoTRuleInfo>();
            //无效数据
            var infoList = await mppiciRepAsync.GetListByIdList(idlist);

            foreach (var item in mpInfoList)
            {
                //每人发券数量
                var putManage = putInCouponManageList.Where(x => x.ID == item.PutInCouponManageID).FirstOrDefault();
                if (putManage != null)
                {
                    for (var i = 0; i < putManage.EPMaxGet; i++)
                    {
                        foreach (var infEn in infoList)
                        {
                            var desc = "用户不存在";
                            var failEntity = failList.Find(x => x.MPPutInCouponInfoID == infEn.ID);
                            if (failEntity != null && !string.IsNullOrEmpty(failEntity.MPPutInCouponInfoID))
                            {
                                desc = failEntity.FailDesc;
                            }
                            MPPutInInfoTRuleInfo entity = new MPPutInInfoTRuleInfo();
                            entity.CardNumber = infEn.CardNumber;
                            entity.CardVoucherRuleID = infEn.CardVoucherRuleID;
                            entity.CouponName = item.CouponName;
                            entity.CouponRuleNo = item.CouponRuleNo;
                            entity.Desc = desc;
                            entity.IsEnable = isEnble;
                            entity.IsSend = IsSend;
                            entity.IsSuccess = IsSuccess;
                            entity.MallID = infEn.MallID;
                            entity.MPPutInCouponRuleID = infEn.MPPutInCouponRuleID;
                            entity.NickName = infEn.NickName;
                            entity.PhoneNumber = infEn.PhoneNumber;
                            entity.UserID = infEn.UserID;
                            addInfoList.Add(entity);
                        }
                    }
                }
            }
            //添加详细信息数据
            if (addInfoList.Count > 0)
            {
                await infoTInfoAsync.InsertBatchAsync(addInfoList);
            }
            return addInfoList.Count;
        }
        #endregion 

        #region 检查用户手机号码

        /// <summary>
        /// 检查用户手机号码
        /// </summary>
        /// <param name="mppicr">后台发券模板</param>
        /// <param name="checkUserDic">存储已经验证通过的用户数据 Key:后台发券详情ID</param>
        /// <param name="checkFailList">存储已经验证失败的ID数据</param>
        /// <param name="phoneNumberList">有手机号码的数据</param>
        private static void CheckPhoneNumber(MPPutInCouponRule mppicr, ref Dictionary<string, MPPutInCouponInfo> checkUserDic, ref List<FailUserInfo> checkFailList, List<MPPutInCouponInfo> phoneNumberList)
        {
            var userBatchRequest = new GetUserBatchRequest();
            var userBatchModelList = new List<GetUserBatchModel>();
            GetUserBatchModel userBatchMode = null;
            foreach (var item in phoneNumberList)
            {
                userBatchMode = new GetUserBatchModel();
                userBatchMode.MallID = mppicr.MallID;
                userBatchMode.ParaType = 2;
                userBatchMode.ParaValue = item.PhoneNumber;
                userBatchMode.RefID = item.ID;
                userBatchModelList.Add(userBatchMode);
            }
            userBatchRequest.GetList = userBatchModelList;

            Check(mppicr, ref checkUserDic, ref checkFailList, userBatchRequest);
        }

        #endregion

        #region 检查会员卡号

        /// <summary>
        /// 检查会员卡号
        /// </summary>
        /// <param name="mppicr">后台发券模板</param>
        /// <param name="checkUserDic">存储已经验证通过的用户数据 Key:后台发券详情ID</param>
        /// <param name="checkFailList">存储已经验证失败的ID数据</param>
        /// <param name="cardNumberList">有会员卡号的数据</param>
        private static void CheckCardNumber(MPPutInCouponRule mppicr, ref Dictionary<string, MPPutInCouponInfo> checkUserDic, ref List<FailUserInfo> checkFailList, List<MPPutInCouponInfo> cardNumberList)
        {
            var userBatchRequest = new GetUserBatchRequest();
            var userBatchModelList = new List<GetUserBatchModel>();
            GetUserBatchModel userBatchMode = null;
            foreach (var item in cardNumberList)
            {
                userBatchMode = new GetUserBatchModel();
                userBatchMode.MallID = mppicr.MallID;
                userBatchMode.ParaType = 3;
                userBatchMode.ParaValue = item.CardNumber;
                userBatchMode.RefID = item.ID;
                userBatchModelList.Add(userBatchMode);
            }
            userBatchRequest.GetList = userBatchModelList;

            Check(mppicr, ref checkUserDic, ref checkFailList, userBatchRequest);
        }

        #endregion

        #region 检查用户ID

        /// <summary>
        /// 检查用户ID
        /// </summary>
        /// <param name="mppicr">后台发券模板</param>
        /// <param name="checkUserDic">存储已经验证通过的用户数据 Key:后台发券详情ID</param>
        /// <param name="checkFailList">存储已经验证失败的ID数据</param>
        /// <param name="userIDList">有用户ID的数据</param>
        private static void CheckUserID(MPPutInCouponRule mppicr, ref Dictionary<string, MPPutInCouponInfo> checkUserDic, ref List<FailUserInfo> checkFailList, List<MPPutInCouponInfo> userIDList)
        {
            var userBatchRequest = new GetUserBatchRequest();
            var userBatchModelList = new List<GetUserBatchModel>();
            GetUserBatchModel userBatchMode = null;
            foreach (var item in userIDList)
            {
                userBatchMode = new GetUserBatchModel();
                userBatchMode.MallID = mppicr.MallID;
                userBatchMode.ParaType = 1;
                userBatchMode.ParaValue = item.UserID.ToString();
                userBatchMode.RefID = item.ID;
                userBatchModelList.Add(userBatchMode);
            }
            userBatchRequest.GetList = userBatchModelList;

            Check(mppicr, ref checkUserDic, ref checkFailList, userBatchRequest);
        }

        #endregion

        #region 检查用户信息

        /// <summary>
        /// 检查用户信息
        /// </summary>
        /// <param name="mppicr">后台发券模板</param>
        /// <param name="checkUserDic">存储已经验证通过的用户数据 Key:后台发券详情ID</param>
        /// <param name="checkFailList">存储已经验证失败的ID数据</param>
        /// <param name="userBatchRequest">检查用户接口参数</param>
        /// <param name="checkData">检查数据；1:手机号；2:会员卡号;3:用户ID</param>
        private static void Check(MPPutInCouponRule mppicr, ref Dictionary<string, MPPutInCouponInfo> checkUserDic, ref List<FailUserInfo> checkFailList, GetUserBatchRequest userBatchRequest, int checkData = 1)
        {
            MPPutInCouponInfo mppici;
            try
            {
                var userBatchResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatch(userBatchRequest);
                if (userBatchResponse != null && userBatchResponse.Code == 1 || userBatchResponse.Data != null)
                {
                    foreach (var item in userBatchResponse.Data.UserBatchDic)
                    {
                        var findFail = checkFailList.Find(x => x.MPPutInCouponInfoID == item.Key);
                        //判断返回值是否不等于空并且没有被检查成功过
                        if (item.Value != null)
                        {
                            if (findFail != null)
                            {
                                checkFailList.Remove(findFail);
                            }
                            if (checkUserDic.ContainsKey(item.Key))
                            {
                                continue;
                            }
                            mppici = new MPPutInCouponInfo();
                            mppici.ID = item.Key;
                            mppici.IsEnable = true;
                            mppici.MallID = mppicr.MallID;
                            mppici.MPPutInCouponRuleID = mppicr.ID;
                            mppici.PhoneNumber = item.Value.Mobile;
                            mppici.CardNumber = item.Value.CardNo;
                            mppici.NickName = item.Value.NickName;
                            mppici.UserID = item.Value.UserID;
                            checkUserDic.Add(item.Key, mppici);
                        }
                        else
                        {
                            if (findFail != null || checkUserDic.ContainsKey(item.Key))
                            {
                                continue;
                            }
                            FailUserInfo failUser = new FailUserInfo();
                            failUser.MPPutInCouponInfoID = item.Key;
                            failUser.FailDesc = "用户不存在或已冻结";
                            checkFailList.Add(failUser);
                        }
                    }
                }
                else
                {
                    FailUserInfo failUser = null;
                    foreach (var item in userBatchRequest.GetList)
                    {
                        failUser = new FailUserInfo();
                        failUser.MPPutInCouponInfoID = item.RefID;
                        failUser.FailDesc = "接口繁忙请等待[Code:002]";
                        checkFailList.Add(failUser);
                    }
                }
            }
            catch
            {
                FailUserInfo failUser = null;
                foreach (var item in userBatchRequest.GetList)
                {
                    failUser = new FailUserInfo();
                    failUser.MPPutInCouponInfoID = item.RefID;
                    failUser.FailDesc = "调用用户接口超时[Code:001]";
                    checkFailList.Add(failUser);
                }
            }
        }

        #endregion

        #region 回滚发送失败数据的库存
        /// <summary>
        ///  回滚发送失败数据的库存
        /// </summary>
        /// <param name="mppicr"></param>
        /// <param name="mpInfoList"></param>
        /// <param name="idlist"></param>
        /// <returns></returns>
        private async Task ResetStoreCount(MPPutInCouponRule mppicr, List<MPPutInInfo> mpInfoList, List<string> idlist)
        {
            var opeParamList = new List<PutInCouponEntity>();

            List<long> putInCouponManageIDs = mpInfoList.Select(x => x.PutInCouponManageID).ToList();

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mppicr.MallID,
                PICMIDList = putInCouponManageIDs
            };

            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            foreach (var item in mpInfoList)
            {
                //每人发券数量
                var putManage = PutInCouponManageList.Data.Where(x => x.ID == item.PutInCouponManageID).FirstOrDefault();
                if (putManage != null)
                {
                    PutInCouponEntity opeParam = new PutInCouponEntity();
                    opeParam.CardVoucherRuleID = putManage.CardVoucherRuleID;
                    opeParam.EPMaxGet = putManage.EPMaxGet;
                    opeParam.EDMaxGet = putManage.EDMaxGet;
                    opeParam.ID = item.PutInCouponManageID;
                    opeParam.IsEDMaxGetInfinite = putManage.IsEDMaxGetInfinite;
                    opeParam.IsEPMaxGetInfinite = putManage.IsEPMaxGetInfinite;
                    opeParam.PutInChannelID = putManage.PutInChannelID;
                    opeParam.StoreCount = 0 - (putManage.EPMaxGet * idlist.Count);
                    opeParam.ThirdPartyID = mppicr.ID;
                    opeParam.ThirdPartyName = mppicr.Title;
                    opeParam.ThirdPartyItemID = Guid.NewGuid().ToString();
                    opeParam.Type = putManage.Type;
                    opeParamList.Add(opeParam);
                }
            }

            PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
            {
                MallID = mppicr.MallID,
                UserID = mppicr.UpdateID,
                UserName = mppicr.UpdateName,
                UpdatePutInCoupon = opeParamList
            };

            await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);
        }

        #endregion

    }

    /// <summary>
    /// 失败用户描述
    /// </summary>
    public class FailUserInfo
    {
        /// <summary>
        /// 发券详细ID
        /// </summary>
        public string MPPutInCouponInfoID { get; set; }

        /// <summary>
        /// 失败描述
        /// </summary>
        public string FailDesc { get; set; }

    }
}
