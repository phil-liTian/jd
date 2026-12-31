package com.jd.mallcoo.cardvoucher.ts.service.mpsend;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetPutListByIDsRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.PutInCouponBatchRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.PutInCouponBatchResponse;
import com.jd.mallcoo.cardvoucher.client.user.ClientUserClient;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.GetUserBatchModel;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.GetUserBatchRequest;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.UserBatchCModel;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.UserBatchDicCModel;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.mpsend.SendCouponUserInfo;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.mpsend.TupleUserItem;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.GetPutListByIDsModel;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponInfo;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfo;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.entity.task.MPSendRequestTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CodeEnum;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon.MPPutInCouponInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon.MPPutInCouponRuleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon.MPPutInInfoTRuleInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MPSendRequestTaskRepository;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.concurrent.ConcurrentHashMap;
import java.util.stream.Collectors;

/**
 * 后台发券任务分解并写入hangfire service
 * 对应 C#: MpSendDisassembleService (Mc.CardVoucher.TS.Service.MpSend)
 */
@Slf4j
@Service
public class MpSendDisassembleService {

    /**
     * 后台发券详情表-异步仓储
     */
    @Autowired
    private MPPutInCouponInfoRepository mppiciRep;

    /**
     * 后台发券详细记录-异步仓储
     */
    @Autowired
    private MPPutInInfoTRuleInfoRepository infoTInfoRep;

    /**
     * 后台发券模板表-异步仓储
     */
    @Autowired
    private MPPutInCouponRuleRepository mppicrRep;

    /**
     * 后台发券调用发券接口请求任务表 - 异步仓储
     */
    @Autowired
    private MPSendRequestTaskRepository mpsrTaskRep;

    /**
     * 后台发券通用方法类
     */
    @Autowired
    private MpSendCommon mpsendCommon;

    /**
     * 券服务客户端
     */
    @Autowired
    private CouponClient couponClient;

    @Autowired
    private ClientUserClient userClient;

    /**
     * 开始执行分解
     *
     * @return 任务响应
     */
    public JobResponse<String> startDisassemble() {
        MPPutInCouponRule mppicr = mppicrRep.findAndUpdate();
        if (mppicr == null) {
            return JobResponse.ok(null, "暂无需处理任务");
        }

        disassemble(mppicr);

        return JobResponse.ok(null, "任务处理完成");
    }

    /**
     * 分解任务
     *
     * @param mppicr 后台发券模板
     */
    public void disassemble(MPPutInCouponRule mppicr) {
        // 查询有多少个用户
        long count = mppiciRep.countUser(mppicr.getMallID(), mppicr.getId());
        // 查询所有该任务下所有正常的投放
        List<MPPutInInfo> normalPicmList = mppicr.getPicmList().stream()
                .filter(x -> x.getState() == State.Normal.getCode())
                .collect(Collectors.toList());

        // 通过API获取所有投放信息
//        List<Long> putInCouponManageIDs = normalPicmList.stream()
//                .map(MPPutInInfo::getPutInCouponManageID)
//                .collect(Collectors.toList());
//
//        GetPutListByIDsRequest getPutListByIDsParam = new GetPutListByIDsRequest();
//        getPutListByIDsParam.setMallID(mppicr.getMallID());
//        getPutListByIDsParam.setPICMIDList(putInCouponManageIDs);
////
//        // 调用券服务获取投放信息
//        CouponResult<List<GetPutListByIDsModel>> putInCouponManageResult = couponClient.getPutListByIDs(getPutListByIDsParam);
//        List<GetPutListByIDsModel> putInCouponManageList = new ArrayList<>();
//
//        if (putInCouponManageResult != null && putInCouponManageResult.getCode() == CodeEnum.SUCCESS.getCode() && putInCouponManageResult.getData() != null) {
//            putInCouponManageList = putInCouponManageResult.getData();
//        } else {
//            log.warn("调用券服务获取投放信息失败，返回空列表");
//        }

        // 将总的要发放的券数量存储在后台发券模板任务表中
        int sumSendCount = mppicr.getPicmList().stream().mapToInt(t -> Math.toIntExact(t.getEpMaxGet() * count)).sum();

        mppicrRep.recordSumSendCount(mppicr.getId(), sumSendCount);

        // 每页数据
        int pageSize = 100;
        // 共多少页
        int pageCount = ((int) count - 1) / pageSize + 1;

        MPPutInCouponInfo param = new MPPutInCouponInfo();
        param.setMpPutInCouponRuleID(mppicr.getId());

        // 失败数量
        int failCount = 0;
        // 最后非重复用户
        List<MPPutInCouponInfo> mpputInCouponList = new ArrayList<>();

        for (int i = 1; i <= pageCount; i++) {
            List<MPPutInCouponInfo> mppiciList = mppiciRep.getByMPPutInCouponInfoList(param, pageSize, i, false);
            // 存储已经验证通过的用户数据 Key:后台发券详情ID
            Map<Long, MPPutInCouponInfo> checkUserDic = new HashMap<>();
            // 存储已经验证失败的ID数据
            List<FailUserInfo> checkFailList = new ArrayList<>();

            // 检查用户信息
            // 首次去重
            List<MPPutInCouponInfo> userList = mppiciList.stream()
                    .filter(distinctByKey(x -> x.getPhoneNumber() + "_" + x.getUserID() + "_" + x.getCardNumber()))
                    .collect(Collectors.toList());

            if ((mppiciList.size() - userList.size()) > 0) {
                // 取得重复的用户
                List<MPPutInCouponInfo> repeatUserList = mppiciList.stream()
                        .filter(x -> !userList.contains(x))
                        .collect(Collectors.toList());
                List<Long> strIdList = repeatUserList.stream()
                        .map(MPPutInCouponInfo::getId)
                        .collect(Collectors.toList());
                // 处理重复用户数据
                mppiciRep.handleRepeatData(strIdList);

                int errCount = dataProcessing(normalPicmList, strIdList, "重复用户", false);
                resetStoreCount(mppicr, normalPicmList, strIdList);
                failCount += errCount;
                // 更新投放异常数据数量
                mppicrRep.updateFailCount(mppicr.getId(), errCount);
            }

            // 验证用户的有效性
            // 取得有手机号码的数据
            List<MPPutInCouponInfo> phoneNumberList = userList.stream()
                    .filter(x -> x.getPhoneNumber() != null && !x.getPhoneNumber().isEmpty())
                    .collect(Collectors.toList());
            // 第一步，检查【手机号码】
            checkPhoneNumber(mppicr, checkUserDic, checkFailList, phoneNumberList);

            // 取得有会员卡号的数据
            List<MPPutInCouponInfo> cardNumberList = userList.stream()
                    .filter(x -> x.getCardNumber() != null && !x.getCardNumber().isEmpty())
                    .collect(Collectors.toList());
            // 第二步，检查【会员卡号】
            checkCardNumber(mppicr, checkUserDic, checkFailList, cardNumberList);

            // 取得有用户ID的数据
            List<MPPutInCouponInfo> userIDList = userList.stream()
                    .filter(x -> x.getUserID() > 0)
                    .collect(Collectors.toList());
            // 第三步，检查【用户ID】
            checkUserID(mppicr, checkUserDic, checkFailList, userIDList);

            // 处理无效用户数据
            if (!checkFailList.isEmpty()) {
                List<Long> checkIDFailList = checkFailList.stream()
                        .map(FailUserInfo::getMpPutInCouponInfoID)
                        .collect(Collectors.toList());
                int errCount = dataProcessing1(normalPicmList, checkFailList, false);
                resetStoreCount(mppicr, normalPicmList, checkIDFailList);
                // 处理验证失败的数据
                mppiciRep.handleFailData(checkIDFailList);
                failCount += errCount;
                // 更新投放异常数据数量
                mppicrRep.updateExceptionCount(mppicr.getId(), errCount);
            }

            // 处理重复用户数据
            List<MPPutInCouponInfo> checkUserList = new ArrayList<>(checkUserDic.values());
            // 取得已经验证过，且本地不重复的用户信息
            List<MPPutInCouponInfo> notRepeatUserListLocal = checkUserList.stream()
                    .filter(distinctByKey(x -> String.valueOf(x.getUserID())))
                    .collect(Collectors.toList());
            // 取得已经验证过，且本地不重复的数据ID
            List<Long> notRepeatIDListLocal = notRepeatUserListLocal.stream()
                    .map(MPPutInCouponInfo::getId)
                    .collect(Collectors.toList());
            // 取得已经验证过，且本地重复的用户信息ID
            List<Long> repeatUserListLocal = checkUserDic.keySet().stream()
                    .filter(key -> !notRepeatIDListLocal.contains(key))
                    .collect(Collectors.toList());

            // 判断是否有重复的用户数据
            if (!repeatUserListLocal.isEmpty()) {
                // 处理重复用户数据
                mppiciRep.handleRepeatData(repeatUserListLocal);
                int errCount = dataProcessing(normalPicmList, repeatUserListLocal, "重复用户", false);
                resetStoreCount(mppicr, normalPicmList, repeatUserListLocal);
                failCount += errCount;
                // 更新投放异常数据数量
                mppicrRep.updateFailCount(mppicr.getId(), errCount);
            }

            // 再次去重
            List<MPPutInCouponInfo> userRepeatList = notRepeatUserListLocal.stream()
                    .filter(distinctByKey(x -> x.getPhoneNumber() + "_" + x.getUserID() + "_" + x.getCardNumber()))
                    .collect(Collectors.toList());
            if ((notRepeatUserListLocal.size() - userRepeatList.size()) > 0) {
                // 取得重复的用户
                List<MPPutInCouponInfo> repeatUserList1 = notRepeatUserListLocal.stream()
                        .filter(x -> !userRepeatList.contains(x))
                        .collect(Collectors.toList());
                List<Long> strIdList1 = repeatUserList1.stream()
                        .map(MPPutInCouponInfo::getId)
                        .collect(Collectors.toList());
                // 处理重复用户数据
                mppiciRep.handleRepeatData(strIdList1);

                int errCount = dataProcessing(normalPicmList, strIdList1, "重复用户", false);
                resetStoreCount(mppicr, normalPicmList, strIdList1);
                failCount += errCount;
                // 更新投放异常数据数量
                mppicrRep.updateFailCount(mppicr.getId(), errCount);
            }

            mpputInCouponList.addAll(userRepeatList);
        }

        // 分页汇总数据
        if (!mpputInCouponList.isEmpty()) {
            // 去重
            List<MPPutInCouponInfo> userRepeatList = mpputInCouponList.stream()
                    .filter(distinctByKey(x -> x.getPhoneNumber() + "_" + x.getUserID() + "_" + x.getCardNumber()))
                    .collect(Collectors.toList());
            if ((mpputInCouponList.size() - userRepeatList.size()) > 0) {
                // 取得重复的用户
                List<MPPutInCouponInfo> repeatUserList1 = mpputInCouponList.stream()
                        .filter(x -> !userRepeatList.contains(x))
                        .collect(Collectors.toList());
                List<Long> strIdList1 = repeatUserList1.stream()
                        .map(MPPutInCouponInfo::getId)
                        .collect(Collectors.toList());
                // 处理重复用户数据
                mppiciRep.handleRepeatData(strIdList1);
                int errCount = dataProcessing(normalPicmList, strIdList1, "重复用户", false);
                resetStoreCount(mppicr, normalPicmList, strIdList1);
                failCount += errCount;
                // 更新投放异常数据数量
                mppicrRep.updateFailCount(mppicr.getId(), errCount);
            }

            int sendPageSize = 20; // 每次发券20张

            // 获取需要发券的信息集合
            List<TupleUserSendParam> tupleUserSendParamList = new ArrayList<>();
            List<TupleUserItem> tupleUserItemList = new ArrayList<>();
            // 总共分多少次调用多次发券接口
            List<SendCouponParam> sendParamList = new ArrayList<>();
            SendCouponParam sendParam = new SendCouponParam();
            sendParam.setChangeChannel(CouponChangeChannelV2.MPSendCoupon.getCode());
            sendParam.setChangePeople(mppicr.getCreateName());
            sendParam.setChangePeopleID(mppicr.getCreateID());
            sendParam.setChangePlatform(CouponChangePlatformV2.Web.getCode());
            sendParam.setAllSuccess(false);
            sendParam.setNodeID(mppicr.getSendNodeId());
            sendParam.setReceiveState(ReceiveState.Receive.getCode());
            List<SendCoupon_UserInfo> sendCouponUserList = new ArrayList<>();
            int index = 0; // 添加了多少条数据了

            // 判断有多少个用户、每个用户发多少张券、每组券最多多少张、每组最多可以发多少个用户
            int everyUserCouponCount = 0; // 每人发券多少张
            int userNumber = 0; // 判断一次性可以给多少个用户发券
            if (normalPicmList != null && !normalPicmList.isEmpty()) {
                for (var item : normalPicmList) {
                    everyUserCouponCount += item.getEpMaxGet();
                }

                if (everyUserCouponCount <= sendPageSize) {
                    userNumber = sendPageSize / everyUserCouponCount; // int类型默认就是向下取整
                }
            }

            // 按用户分组发券
            if (normalPicmList != null && !normalPicmList.isEmpty() && everyUserCouponCount <= sendPageSize) {
                int userIndex = 0; // 当前为给第几个用户发券
                for (MPPutInCouponInfo sendItem : userRepeatList) {
                    for (MPPutInInfo item : normalPicmList) {
                        // 每人发券数量
                        for (int i = 0; i < item.getEpMaxGet(); i++) {
                            String guid = generateGuid();
                            SendCoupon_UserInfo sendUserModel = new SendCoupon_UserInfo();
                            sendUserModel.setCardNo(sendItem.getCardNumber());
                            sendUserModel.setMobile(sendItem.getPhoneNumber());
                            sendUserModel.setNickName(sendItem.getNickName());
                            sendUserModel.setPicmid(item.getCardVoucherID());
                            sendUserModel.setTraceID(guid);
                            sendUserModel.setUserID(sendItem.getUserID());
                            sendUserModel.setThirdPartyID(String.valueOf(mppicr.getId()));
                            sendUserModel.setThirdPartyName(mppicr.getTitle());
                            sendUserModel.setThirdPartyItemID(java.util.UUID.randomUUID().toString());
                            sendCouponUserList.add(sendUserModel);

                            // 拼接数据
                            TupleUserItem tupleUserItem = new TupleUserItem();
                            tupleUserItem.setCvrid(item.getCardVoucherID());
                            tupleUserItem.setCvrName(item.getCouponName());
                            tupleUserItem.setCvrNo(item.getCouponRuleNo());
                            tupleUserItem.setSendCouponUserInfo(new SendCouponUserInfo(
                                    sendUserModel.getUserID(),
                                    sendUserModel.getNickName(),
                                    sendUserModel.getCardNo(),
                                    sendUserModel.getMobile(),
                                    sendUserModel.getPicmid()
                            ));
                            tupleUserItem.setGuid(guid);
                            tupleUserItemList.add(tupleUserItem);
                        }
                    }
                    userIndex++;
                    if (userNumber > 0 && userIndex % userNumber == 0) {
                        sendParam.setUserList(sendCouponUserList);
                        sendParamList.add(sendParam);
                        tupleUserSendParamList.add(new TupleUserSendParam(tupleUserItemList, sendParam));
                        tupleUserItemList = new ArrayList<>();
                        sendCouponUserList = new ArrayList<>();

                        sendParam = new SendCouponParam();
                        sendParam.setChangeChannel(CouponChangeChannelV2.MPSendCoupon.getCode());
                        sendParam.setChangePeople(mppicr.getCreateName());
                        sendParam.setChangePeopleID(mppicr.getCreateID());
                        sendParam.setChangePlatform(CouponChangePlatformV2.Web.getCode());
                        sendParam.setAllSuccess(false);
                        sendParam.setNodeID(mppicr.getSendNodeId());
                        sendParam.setReceiveState(ReceiveState.Receive.getCode());
                    }
                }

                if (!sendCouponUserList.isEmpty()) {
                    sendParam.setUserList(sendCouponUserList);
                    sendParamList.add(sendParam);
                    tupleUserSendParamList.add(new TupleUserSendParam(tupleUserItemList, sendParam));
                    tupleUserItemList = new ArrayList<>();
                    sendCouponUserList = new ArrayList<>();
                }
            }

            // 按数量分组发券
            if (normalPicmList != null && !normalPicmList.isEmpty() && everyUserCouponCount > sendPageSize) {
                for (MPPutInInfo item : normalPicmList) {
                    for (MPPutInCouponInfo sendItem : userRepeatList) {
                        // 每人发券数量
                        MPPutInInfo putManage = normalPicmList.stream()
                                .filter(x -> x.getPutInCouponManageID()==(item.getPutInCouponManageID()))
                                .findFirst()
                                .orElse(null);
                        if (putManage != null && putManage.getEpMaxGet() > 0) {
                            for (int ii = 0; ii < putManage.getEpMaxGet(); ii++) {
                                if (index > 0 && index % sendPageSize == 0) {
                                    sendParam.setUserList(sendCouponUserList);
                                    sendParamList.add(sendParam);

                                    tupleUserSendParamList.add(new TupleUserSendParam(tupleUserItemList, sendParam));
                                    tupleUserItemList = new ArrayList<>();
                                    sendCouponUserList = new ArrayList<>();

                                    sendParam = new SendCouponParam();
                                    sendParam.setChangeChannel(CouponChangeChannelV2.MPSendCoupon.getCode());
                                    sendParam.setChangePeople(mppicr.getCreateName());
                                    sendParam.setChangePeopleID(mppicr.getCreateID());
                                    sendParam.setChangePlatform(CouponChangePlatformV2.Web.getCode());
                                    sendParam.setAllSuccess(false);
                                    sendParam.setNodeID(mppicr.getSendNodeId());
                                    sendParam.setReceiveState(ReceiveState.Receive.getCode());
                                }
                                String guid = generateGuid();
                                SendCoupon_UserInfo sendUserModel = new SendCoupon_UserInfo();
                                sendUserModel.setCardNo(sendItem.getCardNumber());
                                sendUserModel.setMobile(sendItem.getPhoneNumber());
                                sendUserModel.setNickName(sendItem.getNickName());
//                                sendUserModel.setPicmid(putManage.getCardVoucherID());
                                sendUserModel.setTraceID(guid);
                                sendUserModel.setUserID(sendItem.getUserID());
                                sendUserModel.setThirdPartyID(String.valueOf(mppicr.getId()));
                                sendUserModel.setThirdPartyName(mppicr.getTitle());
                                sendUserModel.setThirdPartyItemID(java.util.UUID.randomUUID().toString());
                                sendCouponUserList.add(sendUserModel);

                                // 拼接数据
                                TupleUserItem tupleUserItem = new TupleUserItem();
                                tupleUserItem.setCvrid(putManage.getCardVoucherID());
                                tupleUserItem.setCvrName(item.getCouponName());
                                tupleUserItem.setCvrNo(item.getCouponRuleNo());
                                tupleUserItem.setSendCouponUserInfo(new SendCouponUserInfo(
                                        sendUserModel.getUserID(),
                                        sendUserModel.getNickName(),
                                        sendUserModel.getCardNo(),
                                        sendUserModel.getMobile(),
                                        putManage.getCardVoucherID()
                                ));
                                tupleUserItem.setGuid(guid);
                                tupleUserItemList.add(tupleUserItem);

                                index++;
                            }
                        }
                    }
                }

                if (sendCouponUserList.size() <= sendPageSize) {
                    sendParam.setUserList(sendCouponUserList);
                    sendParamList.add(sendParam);

                    tupleUserSendParamList.add(new TupleUserSendParam(tupleUserItemList, sendParam));
                    tupleUserItemList = new ArrayList<>();
                }
            }

            // 发券
            if (!tupleUserSendParamList.isEmpty()) {
                // 需要调用发券接口的任务数据集合
                List<MPSendRequestTask> mpsrTaskList = new ArrayList<>();
                for (TupleUserSendParam item : tupleUserSendParamList) {
                    // 将调用发券接口的数据存入新的任务表中
                    mpsrTaskList.add(getMPSendTaskEntity(mppicr.getSendNodeId(), mppicr.getId(), normalPicmList, item));
                }

                // 将准备调用发券接口的任务实体集合批量新增到数据库中
                mpsrTaskRep.addBatch(mpsrTaskList);

                // 将调用发券接口任务写入hangfire中
                mpsendCommon.addToHangfire(mpsrTaskList);
            } else {
                mppicrRep.updatePutInStopInfo(mppicr.getId(), MPPutInState.AllFail);
            }
        } else {
            mppicrRep.updatePutInStopInfo(mppicr.getId(), MPPutInState.AllFail);
        }
    }

    /**
     * 将准备调用发券接口的入参写入新的任务表中
     *
     * @param nodeID   组织架构节点ID
     * @param mppicrID 后台发券任务ID
     * @param picmList 投放信息列表
     * @param tup      调用发券接口聚合Model
     * @return 发券请求任务
     */
    private MPSendRequestTask getMPSendTaskEntity(long nodeID, long mppicrID, List<MPPutInInfo> picmList, TupleUserSendParam tup) {
        MPSendRequestTask mpsrTask = new MPSendRequestTask();
        mpsrTask.setNodeID(nodeID);
        mpsrTask.setMpPutInCouponRuleID(mppicrID);
        mpsrTask.setCouponRequestJson(JsonUtil.serialize(tup.getSendParam()));
        mpsrTask.setUserItemListJson(JsonUtil.serialize(tup.getTupleUserItemList()));
        mpsrTask.setPicmListJson(JsonUtil.serialize(picmList));

        return mpsrTask;
    }

    /**
     * 处理异常数据
     *
     * @param mpInfoList 投放
     * @param idlist     详细ID集合
     * @param desc       描述
     * @param isEnable   是否启用
     * @param isSend     是否发送
     * @param isSuccess  是否成功
     * @return 处理的记录数
     */
    private int dataProcessing(List<MPPutInInfo> mpInfoList,
                               List<Long> idlist, String desc, Boolean isEnable, Boolean isSend, Boolean isSuccess) {
        // 发券之后详细信息记录
        List<MPPutInInfoTRuleInfo> addInfoList = new ArrayList<>();
        // 无效数据
        List<MPPutInCouponInfo> infoList = mppiciRep.getListByIdList(idlist);

        for (MPPutInInfo item : mpInfoList) {

            for (int i = 0; i < item.getEpMaxGet(); i++) {
                for (MPPutInCouponInfo infEn : infoList) {
                    MPPutInInfoTRuleInfo entity = new MPPutInInfoTRuleInfo();
                    entity.setCardNumber(infEn.getCardNumber());
                    entity.setCardVoucherRuleID(infEn.getCardVoucherRuleID());
                    entity.setCouponName(item.getCouponName());
                    entity.setCouponRuleNo(item.getCouponRuleNo());
                    entity.setDesc(desc);
                    entity.setIsEnable(isEnable);
                    entity.setIsSend(isSend);
                    entity.setIsSuccess(isSuccess);
                    entity.setMallID(infEn.getMallID());
                    entity.setMpPutInCouponRuleID(infEn.getMpPutInCouponRuleID());
                    entity.setNickName(infEn.getNickName());
                    entity.setPhoneNumber(infEn.getPhoneNumber());
                    entity.setUserID(infEn.getUserID());
                    addInfoList.add(entity);
                }
            }
        }
        // 添加详细信息数据
        if (!addInfoList.isEmpty()) {
            infoTInfoRep.insertBatch(addInfoList);
        }
        return addInfoList.size();
    }

    /**
     * 处理异常数据（简化版本）
     */
    private int dataProcessing(List<MPPutInInfo> mpInfoList,
                               List<Long> idlist, String desc, Boolean isEnable) {
        return dataProcessing(mpInfoList, idlist, desc, isEnable, false, false);
    }

    /**
     * 处理异常数据（带失败原因）
     *
     * @param mpInfoList 投放
     * @param failList   失败用户信息列表
     * @param isEnable   是否启用
     * @param isSend     是否发送
     * @param isSuccess  是否成功
     * @return 处理的记录数
     */
    private int dataProcessing1(List<MPPutInInfo> mpInfoList,
                                List<FailUserInfo> failList, Boolean isEnable, Boolean isSend, Boolean isSuccess) {
        List<Long> idlist = new ArrayList<>();
        if (failList != null && !failList.isEmpty()) {
            idlist = failList.stream()
                    .map(FailUserInfo::getMpPutInCouponInfoID)
                    .collect(Collectors.toList());
        }
        // 发券之后详细信息记录
        List<MPPutInInfoTRuleInfo> addInfoList = new ArrayList<>();
        // 无效数据
        List<MPPutInCouponInfo> infoList = mppiciRep.getListByIdList(idlist);

        for (MPPutInInfo item : mpInfoList) {
            // 每人发券数量

            for (int i = 0; i < item.getEpMaxGet(); i++) {
                for (MPPutInCouponInfo infEn : infoList) {
                    String desc = "用户不存在";
                    FailUserInfo failEntity = failList.stream()
                            .filter(x -> Objects.equals(x.getMpPutInCouponInfoID(), infEn.getId()))
                            .findFirst()
                            .orElse(null);
                    if (failEntity != null && failEntity.getMpPutInCouponInfoID() != null) {
                        desc = failEntity.getFailDesc();
                    }
                    MPPutInInfoTRuleInfo entity = new MPPutInInfoTRuleInfo();
                    entity.setCardNumber(infEn.getCardNumber());
                    entity.setCardVoucherRuleID(infEn.getCardVoucherRuleID());
                    entity.setCouponName(item.getCouponName());
                    entity.setCouponRuleNo(item.getCouponRuleNo());
                    entity.setDesc(desc);
                    entity.setIsEnable(isEnable);
                    entity.setIsSend(isSend);
                    entity.setIsSuccess(isSuccess);
                    entity.setMpPutInCouponRuleID(infEn.getMpPutInCouponRuleID());
                    entity.setNickName(infEn.getNickName());
                    entity.setPhoneNumber(infEn.getPhoneNumber());
                    entity.setUserID(infEn.getUserID());
                    addInfoList.add(entity);
                }
            }
        }
        // 添加详细信息数据
        if (!addInfoList.isEmpty()) {
            infoTInfoRep.insertBatch(addInfoList);
        }
        return addInfoList.size();
    }

    /**
     * 处理异常数据（带失败原因的简化版本）
     */
    private int dataProcessing1(List<MPPutInInfo> mpInfoList,
                                List<FailUserInfo> failList, Boolean isEnable) {
        return dataProcessing1(mpInfoList, failList, isEnable, false, false);
    }

    /**
     * 检查用户手机号码
     *
     * @param mppicr          后台发券模板
     * @param checkUserDic    存储已经验证通过的用户数据 Key:后台发券详情ID
     * @param checkFailList   存储已经验证失败的ID数据
     * @param phoneNumberList 有手机号码的数据
     */
    private void checkPhoneNumber(MPPutInCouponRule mppicr, Map<Long, MPPutInCouponInfo> checkUserDic,
                                  List<FailUserInfo> checkFailList, List<MPPutInCouponInfo> phoneNumberList) {
        GetUserBatchRequest userBatchRequest = new GetUserBatchRequest();
        List<GetUserBatchModel> userBatchModelList = new ArrayList<>();
        for (MPPutInCouponInfo item : phoneNumberList) {
            GetUserBatchModel userBatchModel = new GetUserBatchModel();
            userBatchModel.setMallID(mppicr.getMallID());
            userBatchModel.setParaType(2);
            userBatchModel.setParaValue(item.getPhoneNumber());
            userBatchModel.setRefID(String.valueOf(item.getId()));
            userBatchModelList.add(userBatchModel);
        }
        userBatchRequest.setGetList(userBatchModelList);

        check(mppicr, checkUserDic, checkFailList, userBatchRequest, 1);
    }

    /**
     * 检查会员卡号
     *
     * @param mppicr         后台发券模板
     * @param checkUserDic   存储已经验证通过的用户数据 Key:后台发券详情ID
     * @param checkFailList  存储已经验证失败的ID数据
     * @param cardNumberList 有会员卡号的数据
     */
    private void checkCardNumber(MPPutInCouponRule mppicr, Map<Long, MPPutInCouponInfo> checkUserDic,
                                 List<FailUserInfo> checkFailList, List<MPPutInCouponInfo> cardNumberList) {
        GetUserBatchRequest userBatchRequest = new GetUserBatchRequest();
        List<GetUserBatchModel> userBatchModelList = new ArrayList<>();
        for (MPPutInCouponInfo item : cardNumberList) {
            GetUserBatchModel userBatchModel = new GetUserBatchModel();
            userBatchModel.setMallID(mppicr.getMallID());
            userBatchModel.setParaType(3);
            userBatchModel.setParaValue(item.getCardNumber());
            userBatchModel.setRefID(String.valueOf(item.getId()));
            userBatchModelList.add(userBatchModel);
        }
        userBatchRequest.setGetList(userBatchModelList);

        check(mppicr, checkUserDic, checkFailList, userBatchRequest, 2);
    }

    /**
     * 检查用户ID
     *
     * @param mppicr        后台发券模板
     * @param checkUserDic  存储已经验证通过的用户数据 Key:后台发券详情ID
     * @param checkFailList 存储已经验证失败的ID数据
     * @param userIDList    有用户ID的数据
     */
    private void checkUserID(MPPutInCouponRule mppicr, Map<Long, MPPutInCouponInfo> checkUserDic,
                             List<FailUserInfo> checkFailList, List<MPPutInCouponInfo> userIDList) {
        GetUserBatchRequest userBatchRequest = new GetUserBatchRequest();
        List<GetUserBatchModel> userBatchModelList = new ArrayList<>();
        for (MPPutInCouponInfo item : userIDList) {
            GetUserBatchModel userBatchModel = new GetUserBatchModel();
            userBatchModel.setMallID(mppicr.getMallID());
            userBatchModel.setParaType(1);
            userBatchModel.setParaValue(String.valueOf(item.getUserID()));
            userBatchModel.setRefID(String.valueOf(item.getId()));
            userBatchModelList.add(userBatchModel);
        }
        userBatchRequest.setGetList(userBatchModelList);

        check(mppicr, checkUserDic, checkFailList, userBatchRequest, 3);
    }

    /**
     * 检查用户信息
     *
     * @param mppicr           后台发券模板
     * @param checkUserDic     存储已经验证通过的用户数据 Key:后台发券详情ID
     * @param checkFailList    存储已经验证失败的ID数据
     * @param userBatchRequest 检查用户接口参数
     * @param checkData        检查数据；1:手机号；2:会员卡号;3:用户ID
     */
    private void check(MPPutInCouponRule mppicr, Map<Long, MPPutInCouponInfo> checkUserDic,
                       List<FailUserInfo> checkFailList, GetUserBatchRequest userBatchRequest, int checkData) {
        MPPutInCouponInfo mppici;
        try {
            // 调用用户服务批量获取用户信息
            // TODO: 需要实现ClientUserClient的getUserBatch方法

            ResultVO<UserBatchDicCModel> userBatchResponse = userClient.getUserBatch(userBatchRequest);
            log.warn("ClientUserClient 的 getUserBatch 方法未实现，返回模拟数据");

            // 模拟响应
            if (userBatchResponse != null && userBatchResponse.code == Code.Success.getCode() && userBatchResponse.data != null) {
                for (Map.Entry<String, UserBatchCModel> entry : userBatchResponse.data.getUserBatchDic().entrySet()) {
                    Long key = Long.valueOf(entry.getKey());
                    UserBatchCModel item = entry.getValue();
                    // 模拟所有用户验证通过
                    FailUserInfo findFail = checkFailList.stream()
                            .filter(x -> Objects.equals(x.getMpPutInCouponInfoID(), key))
                            .findFirst()
                            .orElse(null);
                    if (item != null) {
                        if (findFail != null) {
                            checkFailList.remove(findFail);
                        }
                        if (checkUserDic.containsKey(key)) {
                            continue;
                        }
                        mppici = new MPPutInCouponInfo();
                        mppici.setId(key);
                        mppici.setIsEnable(true);
                        mppici.setMallID(mppicr.getMallID());
                        mppici.setMpPutInCouponRuleID(mppicr.getId());
                        mppici.setPhoneNumber(item.getMobile());
                        mppici.setCardNumber(item.getCardNo());
                        mppici.setNickName(item.getNickName());
                        mppici.setUserID(item.getUserID());

                        checkUserDic.put(key, mppici);
                    } else {
                        if (findFail != null || checkUserDic.containsKey(key)) {
                            continue;
                        }
                        FailUserInfo failUser = new FailUserInfo();
                        failUser.setMpPutInCouponInfoID(key);
                        failUser.setFailDesc("用户不存在或已冻结");
                        checkFailList.add(failUser);
                    }

                }
            }
        } catch (Exception ex) {
            log.error("调用用户接口异常", ex);
            for (GetUserBatchModel item : userBatchRequest.getGetList()) {
                FailUserInfo failUser = new FailUserInfo();
                failUser.setMpPutInCouponInfoID(Long.valueOf(item.getRefID()));
                failUser.setFailDesc("调用用户接口超时[Code:001]");
                checkFailList.add(failUser);
            }
        }
    }

    /**
     * 回滚发送失败数据的库存
     *
     * @param mppicr     后台发券模板
     * @param mpInfoList 投放列表
     * @param idlist     ID列表
     */
    private void resetStoreCount(MPPutInCouponRule mppicr, List<MPPutInInfo> mpInfoList, List<Long> idlist) {
        List<PutInCouponEntity> opeParamList = new ArrayList<>();

        List<Long> putInCouponManageIDs = mpInfoList.stream()
                .map(MPPutInInfo::getPutInCouponManageID)
                .collect(Collectors.toList());

        GetPutListByIDsRequest getPutListByIDsParam = new GetPutListByIDsRequest();
        getPutListByIDsParam.setMallID(mppicr.getMallID());
        getPutListByIDsParam.setPICMIDList(putInCouponManageIDs);

        // 调用券服务获取投放信息
        CouponResult<List<GetPutListByIDsModel>> putInCouponManageResult = couponClient.getPutListByIDs(getPutListByIDsParam);
        List<GetPutListByIDsModel> putInCouponManageList = new ArrayList<>();

        if (putInCouponManageResult != null && putInCouponManageResult.getCode() == CodeEnum.SUCCESS.getCode() && putInCouponManageResult.getData() != null) {
            putInCouponManageList = putInCouponManageResult.getData();
        } else {
            log.warn("调用券服务获取投放信息失败，返回空列表");
        }

        for (MPPutInInfo item : mpInfoList) {
            // 每人发券数量
            GetPutListByIDsModel putManage = putInCouponManageList.stream()
                    .filter(x -> x.getId().equals(item.getPutInCouponManageID()))
                    .findFirst()
                    .orElse(null);
            if (putManage != null) {
                PutInCouponEntity opeParam = new PutInCouponEntity();
                opeParam.setCardVoucherRuleID(putManage.getCardVoucherRuleID());
                opeParam.setEPMaxGet(putManage.getEpMaxGet());
                opeParam.setEDMaxGet(putManage.getEdMaxGet());
                opeParam.setId(item.getPutInCouponManageID());
                opeParam.setIsEDMaxGetInfinite(putManage.getIsEDMaxGetInfinite());
                opeParam.setIsEPMaxGetInfinite(putManage.getIsEPMaxGetInfinite());
                opeParam.setPutInChannelID(putManage.getPutInChannelID());
                opeParam.setStoreCount(0 - (putManage.getEpMaxGet() * idlist.size()));
                opeParam.setThirdPartyID(mppicr.getId());
                opeParam.setThirdPartyName(mppicr.getTitle());
                opeParam.setThirdPartyItemID(UUID.randomUUID().toString());
                opeParam.setType(putManage.getType());
                opeParamList.add(opeParam);
            }
        }

        PutInCouponBatchRequest putInCouponsParam = new PutInCouponBatchRequest();
        putInCouponsParam.setMallID(mppicr.getMallID());
        putInCouponsParam.setUserID(mppicr.getUpdateID());
        putInCouponsParam.setUserName(mppicr.getUpdateName());
        putInCouponsParam.setUpdatePutInCoupon(opeParamList);

        // 调用券服务批量更新投放信息
        CouponResult<PutInCouponBatchResponse> result = couponClient.putInCouponBatch(putInCouponsParam);
        if (result == null || result.getCode() != CodeEnum.SUCCESS.getCode()) {
            log.warn("调用券服务批量更新投放信息失败");
        }
    }

    /**
     * 生成16位GUID
     *
     * @return 16位GUID字符串
     */
    private String generateGuid() {
        return UUID.randomUUID().toString().replace("-", "").substring(0, 16);
    }

    /**
     * 根据key去重的辅助方法
     */
    private static <T> java.util.function.Predicate<T> distinctByKey(java.util.function.Function<? super T, ?> keyExtractor) {
        Set<Object> seen = ConcurrentHashMap.newKeySet();
        return t -> seen.add(keyExtractor.apply(t));
    }

    /**
     * Tuple用户发送参数封装类
     */
    private static class TupleUserSendParam {
        private final List<TupleUserItem> tupleUserItemList;
        private final SendCouponParam sendParam;

        public TupleUserSendParam(List<TupleUserItem> tupleUserItemList, SendCouponParam sendParam) {
            this.tupleUserItemList = tupleUserItemList;
            this.sendParam = sendParam;
        }

        public List<TupleUserItem> getTupleUserItemList() {
            return tupleUserItemList;
        }

        public SendCouponParam getSendParam() {
            return sendParam;
        }
    }

//    /**
//     * 批量获取用户请求
//     * 对应 C#: GetUserBatchRequest
//     */
//    @lombok.Data
//    public static class GetUserBatchRequest {
//        private List<GetUserBatchModel> getList;
//    }

//    /**
//     * 批量获取用户模型
//     * 对应 C#: GetUserBatchModel
//     */
//    @lombok.Data
//    public static class GetUserBatchModel {
//        private Long mallID;
//        private Integer paraType;
//        private String paraValue;
//        private String refID;
//    }

    /**
     * 失败用户描述
     * 对应 C#: FailUserInfo
     */
    @lombok.Data
    public static class FailUserInfo {
        /**
         * 发券详细ID
         */
        @JsonProperty("MPPutInCouponInfoID")
        private Long mpPutInCouponInfoID;

        /**
         * 失败描述
         */
        @JsonProperty("FailDesc")
        private String failDesc;
    }
}
