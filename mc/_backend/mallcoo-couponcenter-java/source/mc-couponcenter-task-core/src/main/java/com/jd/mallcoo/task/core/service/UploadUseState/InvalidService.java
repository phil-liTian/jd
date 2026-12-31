package com.jd.mallcoo.task.core.service.UploadUseState;

import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.UploadCardVoucherUseStatuModel;
import com.jd.mallcoo.task.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.task.core.repository.coupon.CouponExpiredNoticeTaskRepository;
import com.jd.mallcoo.task.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.task.core.service.TaskService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * 券作废处理
 */
@Service
public class InvalidService implements IUseStateService {

    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private CouponLifeCycleRepository couponLifeRepo;

    @Autowired
    private CouponExpiredNoticeTaskRepository couponExpiredNoticeTaskRep;

    @Autowired
    private TaskService taskService;

    @Override
    public UseCouponState getUseState() {
        return UseCouponState.GroupbuyCancel;
    }

    @Override
    public void handle(UploadCardVoucherUseStatuModel uploadCouponModel, String postDataJson) {
        CardVoucherInfo coupon = couponRepo.updateUseState(uploadCouponModel.getMallID(), uploadCouponModel.getVCode(), uploadCouponModel.getPlatformType()
                , uploadCouponModel.getUseState());

        if (coupon == null) { return; }

        // 记录生命周期
        CouponLifeCycle couponLife = new CouponLifeCycle();
        couponLife.setCardVoucherInfoID(coupon.getId());
        couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
        couponLife.setChangeChannel(uploadCouponModel.getChangeChannel());
        couponLife.setChangePlatform(uploadCouponModel.getChangePlatform());
        couponLife.setChangePeopleID(uploadCouponModel.getOperatorID());
        couponLife.setChangePeople(uploadCouponModel.getOperatorName());
        couponLife.setUserID(coupon.getUserID());
        couponLife.setUserRefID(coupon.getUserRefID());
        couponLife.setChangeTime(LocalDateTime.now());
        couponLife.setChangeType(CouponChangeType.ReturnCoupon.getCode());
        couponLife.setMallID(coupon.getMallID());
        couponLife.setOperatMallID(coupon.getMallID());
        
        couponLifeRepo.insert(couponLife);

        // 存入状态变更通知表
        taskService.saveCouponUseStateNotityTask(coupon, CouponChangeType.ReturnCoupon);
    }
}