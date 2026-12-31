package com.jd.mallcoo.custom.pojo.mongo.custom.hj.park;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 宜家荟聚 车场优惠 配置
 */
@Document(collection = "HJParkPromotionConfig")
public class HJParkPromotionConfig extends BaseMallIdEntity {

    /**
     * 有效期类型
     * 1：长期有效【长期优惠】
     * 2：定期有效【定期优惠】
     * 3：周期有效【周期优惠】
     */
    @Field(value = "ValidityType")
    private Integer validityType;

    /**
     * 定期优惠 - 活动开始日期
     */
    @Field(value = "StartDate")
    private LocalDateTime startDate;

    /**
     * 定期优惠 -  活动截止日期
     */
    @Field(value = "EndDate")
    private LocalDateTime endDate;

    /**
     * 周期规则 - 周期优惠
     * 1：工作日
     * 2：节假日
     * 3：指定星期
     */
    @Field(value = "PeriodicRule")
    private Integer periodicRule;

    /**
     * 可用时段【周】周一:1.....周日:7
     */
    @Field(value = "WeekDays")
    private List<Integer> weekDays;


    /**
     * 优惠金额【单位元】【仅支持配置整数】
     */
    @Field(value = "PromotionAmount")
    private Integer promotionAmount;

    public Integer getValidityType() {
        return validityType;
    }

    public void setValidityType(Integer validityType) {
        this.validityType = validityType;
    }

    public Integer getPeriodicRule() {
        return periodicRule;
    }

    public void setPeriodicRule(Integer periodicRule) {
        this.periodicRule = periodicRule;
    }

    public List<Integer> getWeekDays() {
        return weekDays;
    }

    public void setWeekDays(List<Integer> weekDays) {
        this.weekDays = weekDays;
    }

    public Integer getPromotionAmount() {
        return promotionAmount;
    }

    public void setPromotionAmount(Integer promotionAmount) {
        this.promotionAmount = promotionAmount;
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
}
