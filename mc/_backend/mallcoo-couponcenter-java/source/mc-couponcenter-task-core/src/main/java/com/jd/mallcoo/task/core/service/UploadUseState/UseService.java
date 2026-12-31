package com.jd.mallcoo.task.core.service.UploadUseState;


import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.UploadCardVoucherUseStatuModel;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.UploadCouponUseModel;
import com.jd.mallcoo.task.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.task.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.task.core.service.TaskService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * 券核销处理
 */
@Service
public class UseService implements IUseStateService {

    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private CouponLifeCycleRepository couponLifeRepo;

    @Autowired
    private TaskService taskService;

    @Autowired
    private ObjectMapper objectMapper;

    @Override
    public UseCouponState getUseState() {
        return UseCouponState.Used;
    }

    /**
     * 已核销券处理
     * @param uploadCouponModel 消息基础对象
     * @param postDataJson 消息完整内容Json字符串
     */
    @Override
    public void handle(UploadCardVoucherUseStatuModel uploadCouponModel, String postDataJson) {
        UploadCouponUseModel useModel = null;
        try {
            useModel = objectMapper.readValue(postDataJson, UploadCouponUseModel.class);
        } catch (Exception e) {
            // Handle JSON parsing exception
            return;
        }

        // 将券置为 已使用
        CardVoucherInfo coupon = couponRepo.use(useModel.getMallID(), useModel.getMallName(), useModel.getVCode(), useModel.getPlatformType(), useModel.getUseState()
                , useModel.getUseShopID(), useModel.getUseShopName(), useModel.getOperatorID(), useModel.getOperatorName(), useModel.getOperatorTime(), useModel.getChangeChannel()
                , useModel.getPOSID(), useModel.getTradeSerialNo(), useModel.getOrderNo(), useModel.getThirdOperator());

        if (coupon == null) {
            return;
        }

        // 记录生命周期
        CouponLifeCycle couponLife = new CouponLifeCycle();
        couponLife.setCardVoucherInfoID(coupon.getId());
        couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
        couponLife.setChangeChannel(coupon.getVerificationSource());
        couponLife.setChangePeopleID(coupon.getOperatorID());
        couponLife.setChangePeople(coupon.getOperatorName());
        couponLife.setUserID(coupon.getUserID());
        couponLife.setUserRefID(coupon.getUserRefID());
        couponLife.setChangePlatform(coupon.getOPType());
        couponLife.setChangeTime(coupon.getOperatorTime());
        couponLife.setChangeType(CouponChangeType.Use.getCode());
        couponLife.setMallID(coupon.getMallID());

        couponLifeRepo.insert(couponLife);

        // 存入状态变更通知表
        taskService.saveCouponUseStateNotityTask(coupon, CouponChangeType.Use);
    }
}