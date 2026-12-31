package com.jd.mallcoo.cardvoucher.ts.service.mpsend;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.PutInCouponBatchRequest;
import com.jd.mallcoo.cardvoucher.client.hangfire.request.JobRequestString;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.mpsend.TupleUserItem;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.PutInCouponsParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.GetPutListByIDsModel;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.entity.task.MPSendRequestTask;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon.MPPutInCouponRuleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon.MPPutInInfoTRuleInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MPSendRequestTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MpSendMsgGroupTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MpSendUserMsgTaskRepository;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

/**
 * 后台发券Service
 */
@Service
public class MPSendCouponService {

    @Autowired
    private MPSendRequestTaskRepository mpSendRequestTaskRepository;

    @Autowired
    private MPPutInCouponRuleRepository mpPutInCouponRuleRepository;

    @Autowired
    private MPPutInInfoTRuleInfoRepository mpPutInInfoTRuleInfoRepository;

    @Autowired
    private MpSendMsgGroupTaskRepository mpSendMsgGroupTaskRepository;

    @Autowired
    private MpSendUserMsgTaskRepository mpSendUserMsgTaskRepository;

    @Autowired
    private CouponClient couponClient;

    /**
     * 后台发券所有结束的投放状态
     */
    private static final List<MPPutInState> FINISH_PUT_IN_STATE_LIST = List.of(
            MPPutInState.Success,
            MPPutInState.PartSuccess,
            MPPutInState.AllFail
    );

    /**
     * 后台发券（调用发券接口进行发券）
     *
     * @param request 请求参数
     * @return 任务响应
     */
    public JobResponse<String> sendCoupon(JobRequestString request) {
        // 获取对应任务数据
        Long taskId = Long.valueOf(request.getData());
        var task = mpSendRequestTaskRepository.getByLock(taskId);
        if (task == null) {
            return taskExistsHandle(taskId);
        }

        // 调用发券接口
        List<SendCouponModel> couponModelList = callCoupon(task);
        if (couponModelList == null) {
            mpSendRequestTaskRepository.fail(task);
            return JobResponse.bad(String.valueOf(taskId), "调用发券接口失败，具体结果见关联任务数据");
        }

        // 处理发券结果
        handCouponResult(task, couponModelList);

        // 完成任务
        mpSendRequestTaskRepository.finish(task.getId());

        // 返回任务执行成功结果
        return JobResponse.ok(String.valueOf(task.getId()), "任务执行成功");
    }

    /**
     * 没有锁定到的任务返回结果处理
     *
     * @param taskID 任务ID
     * @return 任务响应
     */
    private JobResponse<String> taskExistsHandle(Long taskID) {
        boolean taskExists = mpSendRequestTaskRepository.existsById(taskID);
        if (taskExists) {
            // 如果任务还存在，则表示已经被锁住了，本次无法执行
            return JobResponse.bad(String.valueOf(taskID), "任务已锁住，本次无法执行");
        } else {
            return JobResponse.ok(String.valueOf(taskID), "未找到到对应任务，直接完成");
        }
    }

    /**
     * 调用发券接口
     *
     * @param task 调用发券任务实体
     * @return 发券结果列表
     */
    private List<SendCouponModel> callCoupon(MPSendRequestTask task) {
        try {
            SendCouponParam param = JsonUtil.parseObject(task.getCouponRequestJson(), SendCouponParam.class);
            // 调用发券接口
            // 由于 CouponAPIClient 未迁移，这里返回简化版本
            CouponResult<List<SendCouponModel>> res = couponClient.sendCoupon(param);
            // 实际实现需要接入发券服务
            task.setCouponResponseJson(JsonUtil.serialize(res));
            return res.getData();
        } catch (Exception ex) {
            task.setCouponResponseJson(ex.toString());
            return null;
        }
    }

    /**
     * 处理发券结果
     *
     * @param task            任务实体
     * @param couponModelList 发券接口返回结果实体
     */
    private void handCouponResult(MPSendRequestTask task, List<SendCouponModel> couponModelList) {
        // 获取其对应的后台发券任务实体
        MPPutInCouponRule mppicr = mpPutInCouponRuleRepository.getById(task.getMpPutInCouponRuleID());

        // 反序列化此次发券的投放信息集合
        List<GetPutListByIDsModel> picmList = JsonUtil.parseObject(task.getPicmListJson(),
                new com.fasterxml.jackson.core.type.TypeReference<List<GetPutListByIDsModel>>() {
                });

        // 反序列化此次发券的用户集合
        // 由于 TupleUserItem 未定义，这里简化处理
        List<TupleUserItem> userItemList = JsonUtil.parseObject(task.getUserItemListJson(), new TypeReference<List<TupleUserItem>>() {
        });

        // 发券失败需要返还库存
        List<PutInCouponEntity> resetPutList = new ArrayList<>();

        // 发券结果信息集合
        List<MPPutInInfoTRuleInfo> sendInfoList = new ArrayList<>();

        int successCount = 0;   // 本次发券成功的数量
        int failCount = 0;      // 本次发券失败的数量

        // 循环处理每张券的发放结果
        for (SendCouponModel couponModel : couponModelList) {
            // 增加发券详细数据
            MPPutInInfoTRuleInfo infoEntity = new MPPutInInfoTRuleInfo();
            infoEntity.setNodeID(task.getNodeID());
            infoEntity.setMpPutInCouponRuleID(task.getMpPutInCouponRuleID());
            infoEntity.setIsEnable(true);
            infoEntity.setIsSend(true);
            sendInfoList.add(infoEntity);

            // 发券成功
            if (couponModel.getCode() == 1 || couponModel.getCode() == 638) { // APIClientCode.Success or CouponReceive
                infoEntity.setIsSuccess(true);
                successCount++;
                infoEntity.setDesc("成功");
            } else {  // 发券失败
                infoEntity.setDesc("返回失败" + couponModel.getCodeMsg());
                infoEntity.setIsSuccess(false);
                failCount++;
            }

            // 拼接用户信息
            handUserInfo(couponModel, infoEntity, userItemList);

            if (infoEntity.getIsSuccess() == null || !infoEntity.getIsSuccess()) {
                // 发券失败后拼接退还库存数据
                handResetPut(resetPutList, picmList, couponModel.getPicmid(), mppicr);
            } else {
                // 记录到用户推送任务表中（先记录，任务不是现在就去执行）
                mpSendUserMsgTaskRepository.add(infoEntity);
            }
        }

        // 保存发券结果明细
        mpPutInInfoTRuleInfoRepository.addBatch(sendInfoList);

        // 退还库存（如果有发券失败的）
        resetPutStore(resetPutList, mppicr);

        // 更新发券结果
        MPPutInCouponRule finalMppicr = mpPutInCouponRuleRepository.updateSend(mppicr.getId(), successCount, failCount);

        // 如果发券结束（整条后台发券任务都结束了）
        if (FINISH_PUT_IN_STATE_LIST.contains(finalMppicr.getPutInState())) {
            mpSendMsgGroupTaskRepository.add(finalMppicr.getSendNodeId(), finalMppicr.getId());
        }
    }

    /**
     * 处理需要退还库存的数据
     *
     * @param resetPutList 需要退还库存的数据实体集合
     * @param picmList     投放集合
     * @param picmID       投放ID
     * @param mppicr       后台发券任务模板实体
     */
    private void handResetPut(List<PutInCouponEntity> resetPutList, List<GetPutListByIDsModel> picmList, Long picmID, MPPutInCouponRule mppicr) {
        var resetPut = resetPutList.stream().filter(x -> x.getId().equals(picmID)).findFirst().orElse(null);
        if (resetPut == null) {
            var putManage = picmList.stream().filter(x -> x.getId().equals(picmID)).findFirst().orElse(null);
            resetPut = getResetPutEntity(putManage, mppicr);
            if (resetPut != null) {
                resetPutList.add(resetPut);
            }
        } else {
            resetPut.setStoreCount(resetPut.getStoreCount() - 1);
        }
    }

    /**
     * 获取要退还库存的请求实体
     *
     * @param putManage 对应的投放实体
     * @param mppicr    后台发券模板任务实体
     * @return 投放券实体
     */
    private PutInCouponEntity getResetPutEntity(GetPutListByIDsModel putManage, MPPutInCouponRule mppicr) {
        if (putManage == null) {
            return null;
        }
        var opeParam = new PutInCouponEntity();
        opeParam.setCardVoucherRuleID(putManage.getCardVoucherRuleID());
        opeParam.setEPMaxGet(putManage.getEpMaxGet());
        opeParam.setEDMaxGet(putManage.getEdMaxGet());
        opeParam.setId(putManage.getId());
        opeParam.setIsEDMaxGetInfinite(putManage.getIsEDMaxGetInfinite());
        opeParam.setIsEPMaxGetInfinite(putManage.getIsEPMaxGetInfinite());
        opeParam.setPutInChannelID(putManage.getPutInChannelID());
        opeParam.setStoreCount(-1);
        opeParam.setThirdPartyID(mppicr.getId());
        opeParam.setThirdPartyItemID(mppicr.getTitle());
        opeParam.setThirdPartyName(UUID.randomUUID().toString());
        opeParam.setType(putManage.getType());
        return opeParam;
    }

    /**
     * 处理发券结果上的用户信息
     *
     * @param couponModel  发券接口返回结果Model
     * @param infoEntity   发券结果信息实体
     * @param userItemList
     */
    private void handUserInfo(SendCouponModel couponModel, MPPutInInfoTRuleInfo infoEntity, List<TupleUserItem> userItemList) {
        // 由于 TupleUserItem 和 SendCouponUserInfo 未定义，这里简化处理
        var findUser = userItemList.stream().filter(x -> x.getGuid().equals(couponModel.getTraceID())).findFirst().orElse(null);
        if (findUser == null) {
            return;
        }
        infoEntity.setCardNumber(findUser.getSendCouponUserInfo().getCardNo());
        infoEntity.setCardVoucherInfoID(couponModel.getCviid());
        infoEntity.setCouponRuleNo(findUser.getCvrNo());
        infoEntity.setCouponName(findUser.getCvrName());
        infoEntity.setCardVoucherRuleID(findUser.getCvrid());
        infoEntity.setNickName(findUser.getSendCouponUserInfo().getNickName());
        infoEntity.setPhoneNumber(findUser.getSendCouponUserInfo().getMobile());
        infoEntity.setUserID(findUser.getSendCouponUserInfo().getUserID());
    }

    /**
     * 调用投放接口退还发券失败失败的库存
     *
     * @param resetPutList 需要退还库存的数据集合
     * @param mppicr       后台发券模板任务实体
     */
    private void resetPutStore(List<PutInCouponEntity> resetPutList, MPPutInCouponRule mppicr) {
        if (resetPutList.isEmpty()) {
            return;
        }

        PutInCouponBatchRequest putInCouponsParam = new PutInCouponBatchRequest();
        putInCouponsParam.setMallID(mppicr.getMallID());
        putInCouponsParam.setUserID(mppicr.getUpdateID());
        putInCouponsParam.setUserName(mppicr.getUpdateName());
        putInCouponsParam.setUpdatePutInCoupon(resetPutList);
        couponClient.putInCouponBatch(putInCouponsParam);
    }
}
