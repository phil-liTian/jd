package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-06-30
 * 勋章优惠规则
 */
@Document(collection = "IFSMedalDiscountRule")
public class MedalDiscountRule extends BaseMallIdEntity {

    /**
     * 规则名称
     */
    @Field("RuleName")
    private String ruleName;
    /**
     * 模块
     * 3：活动
     * 4:积分换礼
     */
    @Field("Module")
    private int   module;
    /**
     * 业务ID
     */
    @Field("BusinessId")
    private long businessId;
    /**
     * 业务标题
     */
    @Field("BusinessTitle")
    private String  businessTitle;
    /**
     * 是否支持权益叠加
     */
    @Field("HasDiscountOverlay")
    private boolean hasDiscountOverlay;

    /**
     * 勋章折扣详情
     */
    @Field("MedalDiscounts")
    private List<MedalDiscount> medalDiscounts;

    /**
     * 开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 状态
     * 1：正常
     * 0：冻结
     */
    @Field("Status")
    private int status;

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public int getModule() {
        return module;
    }

    public void setModule(int module) {
        this.module = module;
    }

    public long getBusinessId() {
        return businessId;
    }

    public void setBusinessId(long businessId) {
        this.businessId = businessId;
    }

    public String getBusinessTitle() {
        return businessTitle;
    }

    public void setBusinessTitle(String businessTitle) {
        this.businessTitle = businessTitle;
    }

    public boolean isHasDiscountOverlay() {
        return hasDiscountOverlay;
    }

    public void setHasDiscountOverlay(boolean hasDiscountOverlay) {
        this.hasDiscountOverlay = hasDiscountOverlay;
    }

    public List<MedalDiscount> getMedalDiscounts() {
        return medalDiscounts;
    }

    public void setMedalDiscounts(List<MedalDiscount> medalDiscounts) {
        this.medalDiscounts = medalDiscounts;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
