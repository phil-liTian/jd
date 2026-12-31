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
 * 券过期处理
 */
@Service
public class ExpireService implements IUseStateService {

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
        return UseCouponState.Expire;
    }

    /**
     * 处理通知数据
     * @param uploadCouponModel 消息基础对象
     * @param postDataJson 消息完整内容Json字符串
     */
    @Override
    public void handle(UploadCardVoucherUseStatuModel uploadCouponModel, String postDataJson) {
        CardVoucherInfo coupon = couponRepo.updateUseState(uploadCouponModel.getMallID(), uploadCouponModel.getVCode(), uploadCouponModel.getPlatformType()
                , uploadCouponModel.getUseState());

        if (coupon == null) { return; }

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
        couponLife.setChangeTime(LocalDateTime.now());
        couponLife.setChangeType(CouponChangeType.Expire.getCode());
        couponLife.setMallID(coupon.getMallID());
        
        couponLifeRepo.insert(couponLife);

        // 存入过期任务通知表（已过期）
        taskService.saveExpiredCouponTask(coupon);

        // 存入状态变更通知表
        taskService.saveCouponUseStateNotityTask(coupon, CouponChangeType.Expire);
    }
}