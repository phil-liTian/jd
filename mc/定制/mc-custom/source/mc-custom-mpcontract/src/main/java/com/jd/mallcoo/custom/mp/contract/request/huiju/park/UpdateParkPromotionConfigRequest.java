package com.jd.mallcoo.custom.mp.contract.request.huiju.park;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.MenuInfoModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import java.time.LocalDateTime;
import java.util.List;

public class UpdateParkPromotionConfigRequest extends BaseMallIDRequest {

    @Min(0)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }


    /**
     * 有效期类型
     * 1：长期有效【长期优惠】
     * 2：定期有效【定期优惠】
     * 3：周期有效【周期优惠】
     */
    @ApiModelProperty(value = "有效期类型")
    private Integer validityType;


    @ApiModelProperty(value = "活动开始日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startDate;

    @ApiModelProperty(value = "活动截止日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endDate;


    /**
     * 周期规则 - 周期优惠
     * 1：工作日
     * 2：节假日
     * 3：指定星期
     */
    @ApiModelProperty(value = "周期规则")
    private Integer periodicRule;

    /**
     * 可用时段【周】周一:1.....周日:7
     */
    @ApiModelProperty(value = "可用时段")
    private List<Integer> weekDays;


    /**
     * 优惠金额【单位元】【仅支持配置整数】
     */
    @ApiModelProperty(value = "优惠金额")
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
