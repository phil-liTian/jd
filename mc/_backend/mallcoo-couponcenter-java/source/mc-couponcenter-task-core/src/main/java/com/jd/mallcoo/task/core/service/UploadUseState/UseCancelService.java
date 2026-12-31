package com.jd.mallcoo.task.core.service.UploadUseState;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.UploadCardVoucherUseStatuModel;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.UploadCouponUseCancelModel;
import com.jd.mallcoo.task.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.task.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.task.core.service.TaskService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;

/**
 * 券核销回滚处理
 */
@Service
public class UseCancelService implements IUseStateService {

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
        return UseCouponState.Normal;
    }

    @Override
    public void handle(UploadCardVoucherUseStatuModel uploadCouponModel, String postDataJson) {
        UploadCouponUseCancelModel useModel = null;
        try {
            useModel = objectMapper.readValue(postDataJson, UploadCouponUseCancelModel.class);
        } catch (Exception e) {
            // Handle JSON parsing exception
            return;
        }

        CardVoucherInfo coupon = couponRepo.updateUseState(uploadCouponModel.getMallID(), uploadCouponModel.getVCode(), uploadCouponModel.getPlatformType()
                , uploadCouponModel.getUseState());

        if (coupon == null) { return; }

        // 记录生命周期
        CouponLifeCycle couponLife = new CouponLifeCycle();
        couponLife.setCardVoucherInfoID(coupon.getId());
        couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
        couponLife.setChangeChannel(useModel.getChangeChannel());
        couponLife.setChangePlatform(useModel.getChangePlatform());
        couponLife.setChangePeopleID(1);
        if (useModel.getOperatorID() > 0) {
            couponLife.setChangePeopleID(useModel.getOperatorID());
        }
        couponLife.setChangePeople("云闪付");
        if (!StringUtils.isEmpty(useModel.getOperatorName())) {
            couponLife.setChangePeople(useModel.getOperatorName());
        }
        couponLife.setUserID(coupon.getUserID());
        couponLife.setChangeTime(LocalDateTime.now());
        couponLife.setChangeType(CouponChangeType.CancelVerification.getCode());
        couponLife.setMallID(coupon.getMallID());
        couponLife.setCancelDesc(useModel.getCancelDesc());
        couponLife.setCancelTypeList(useModel.getCancelTypeList());
        couponLife.setOperatMallID(coupon.getOperatorMallID());
        couponLife.setOperatMallName(coupon.getOperatorMallName());
        
        // 撤销核销方记录
        couponLife.setOperationType(coupon.getVerification());
        couponLife.setShopID(coupon.getOperatorShopID()); // 定死为此券的核销方shopID（即使撤销核销方是"商场"也一样）
        
        couponLifeRepo.insert(couponLife);

        // 存入状态变更通知表
        taskService.saveCouponUseStateNotityTask(coupon, CouponChangeType.CancelVerification);
    }
}