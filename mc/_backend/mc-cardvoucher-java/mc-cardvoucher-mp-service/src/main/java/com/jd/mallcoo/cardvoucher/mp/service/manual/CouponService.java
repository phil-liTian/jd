package com.jd.mallcoo.cardvoucher.mp.service.manual;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.record.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponUseStateNotifyTaskRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 券服务（手动作废）
 * 对应 C#: CouponService
 */
@Slf4j
@Service
public class CouponService {

    private static volatile CouponService instance;

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    @Autowired
    private CouponLifeCycleRepository couponLifeCycleRepository;

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    @Autowired
    private CouponUseStateNotifyTaskRepository couponUseStateNotifyTaskRepository;

    private CouponService() {
    }


    /**
     * 券作废【直接作废，无论当前处于什么状态】
     *
     * @param mallID      商场ID
     * @param vcodeList   券码列表
     * @param operatID    操作人ID
     * @param operatName  操作人名称
     * @return 结果
     */
    public Result couponInvalid(long mallID, List<String> vcodeList, long operatID, String operatName) {
        Result response = new Result();

        // 上传内容校验
        if (vcodeList == null || vcodeList.isEmpty()) {
            response.setCode(Code.FileNotEmpty.getCode());
            response.setMessage("文件不能为空");
            return response;
        }
        if (vcodeList.size() > 100000) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage("操作失败，单次处理的数据量不能超过 100000");
            return response;
        }

        cardVoucherInfoRepository.updateByCouponInvalid(mallID, vcodeList);

        // 增加券作废的操作日志
        addOpLog(mallID, vcodeList, operatID, operatName);

        List<CardVoucherInfo> couponList = cardVoucherInfoRepository.getInvalidIdsByVCodes(mallID, vcodeList);

        // 异步处理（防止单次操作的数据量过大导致超时）
        asyncProcess(mallID, operatID, operatName, couponList);

        response.setMessage(String.format("券作废完成，共处理 %d 张券", couponList.size()));
        return response;
    }

    /**
     * 异步处理
     *
     * @param mallID     商场ID
     * @param operatID   操作人ID
     * @param operatName 操作人名称
     * @param couponList 券列表
     */
    @Async
    public void asyncProcess(long mallID, long operatID, String operatName, List<CardVoucherInfo> couponList) {
        try {
            // 增加生命周期
            addCouponLifeCycle(mallID, operatID, operatName, couponList);

            // 将状态变更需要通知的券保存到 券状态变更通知任务 中
            couponUseStateNotifyTaskRepository.saveCouponUseStateNotifyTask(couponList, CouponChangeType.ReturnCoupon);
        } catch (Exception e) {
            log.error("异步处理券作废后续操作失败", e);
        }
    }

    /**
     * 增加券生命周期
     *
     * @param mallID     商场ID
     * @param operatID   操作人ID
     * @param operatName 操作人名称
     * @param couponList 券列表
     */
    private void addCouponLifeCycle(long mallID, long operatID, String operatName, List<CardVoucherInfo> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponLifeCycle> coList = new ArrayList<>();
        for (CardVoucherInfo coupon : couponList) {
            CouponLifeCycle co = new CouponLifeCycle();
            co.setCardVoucherInfoID(coupon.getId());
            co.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
            co.setChangeChannel(CouponChangeChannelV2.CouponManual.getCode());
            co.setChangePeople(operatName);
            co.setUserID(coupon.getUserID());
            co.setChangePeopleID(operatID);
            co.setChangePlatform(CouponChangePlatformV2.Web.getCode());
            co.setChangeTime(LocalDateTime.now());
            co.setChangeType(CouponChangeType.ReturnCoupon.getCode());
            co.setMallID(mallID);
            co.setOperatMallID(mallID);
            coList.add(co);
        }

        // 新增券操作记录
        couponLifeCycleRepository.insertBatch(coList);
    }

    /**
     * 增加券作废的操作日志
     *
     * @param mallID     商场ID
     * @param vcodeList  券码列表
     * @param operatID   操作人ID
     * @param operatName 操作人名称
     */
    private void addOpLog(long mallID, List<String> vcodeList, long operatID, String operatName) {
        OperatingLog opLog = new OperatingLog();
        opLog.setContentBefore("手动作废券操作");
        opLog.setContentAfter(vcodeList.toString());
        opLog.setMallID(mallID);
        opLog.setOperatingTime(LocalDateTime.now());
        opLog.setTableName("CardVoucherInfo");
        opLog.setType(LogType.Update.getCode());
        opLog.setOperatingID(operatID);
        opLog.setOperatingName(operatName);

        operatingLogRepository.insert(opLog);
    }





}
