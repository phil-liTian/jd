package com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 天津 伊势丹
 * 停车权益配置
 */
@Document(collection = "TJYSDParkingBenefitConfig")
public class TJYSDParkingBenefitConfig extends BaseMallIdEntity {

    @Field("ValidType")
    private Integer validType;           // 有效期类型:1-长期有效,2-定期有效 【StartDate - EndDate】

    /**
     * validType == 2 定期优惠时起效
     * yyyy-MM-dd 00:00:00
     * yyyy-MM-dd 23:59:59
     */
    @Field("StartDate")
    private LocalDateTime startDate;     // 开始时间
    @Field("EndDate")
    private LocalDateTime endDate;       // 结束时间

    /**
     * 周可用时段集合(存储：1 [代表周一]，2 [代表周二]…)
     */
    @Field("PartTimeList")
    private List<Integer> partTimeList;
    /**
     * 是否启用每日时间限制
     */
    @Field("EnableDailyTimeLimit")
    private Boolean enableDailyTimeLimit;
    /**
     * 每日可用时间段
     * 09:30:00
     * 14:45:00
     */
    @Field("DPTList")
    private List<DPTInfo> dptList;

    /**
     * 卡级配置
     */
    @Field("MemberLevelBenefitList")
    private List<MemberLevelBenefit> memberLevelBenefitList;

    public Integer getValidType() {
        return validType;
    }

    public void setValidType(Integer validType) {
        this.validType = validType;
    }

    public LocalDateTime getStartDate() {
        return startDate;
    }

    public void setStartDate(LocalDateTime startDate) {
        this.startDate = startDate;
    }

    public LocalDateTime getEndDate() {
        return endDate;
    }

    public void setEndDate(LocalDateTime endDate) {
        this.endDate = endDate;
    }

    public List<Integer> getPartTimeList() {
        return partTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.partTimeList = partTimeList;
    }

    public List<DPTInfo> getDptList() {
        return dptList;
    }

    public void setDptList(List<DPTInfo> dptList) {
        this.dptList = dptList;
    }

    public List<MemberLevelBenefit> getMemberLevelBenefitList() {
        return memberLevelBenefitList;
    }

    public void setMemberLevelBenefitList(List<MemberLevelBenefit> memberLevelBenefitList) {
        this.memberLevelBenefitList = memberLevelBenefitList;
    }

    public Boolean getEnableDailyTimeLimit() {
        return enableDailyTimeLimit;
    }

    public void setEnableDailyTimeLimit(Boolean enableDailyTimeLimit) {
        this.enableDailyTimeLimit = enableDailyTimeLimit;
    }
}
