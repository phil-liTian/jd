package com.jd.mallcoo.custom.mp.contract.request.yishidan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.yishidan.DPTInfoDTO;
import com.jd.mallcoo.custom.mp.contract.dto.yishidan.MemberLevelBenefitDTO;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 天津伊势丹停车权益配置DTO
 */
public class SaveParkingBenefitConfigRequest extends BaseIdRequest {

    /**
     * 有效期类型:1-长期有效,2-定期有效
     */
    @ApiModelProperty(value = "有效期类型:1-长期有效,2-定期有效")
    private Integer validType;

    /**
     * 开始时间 (yyyy-MM-dd)
     */
    @ApiModelProperty(value = "开始时间 (yyyy-MM-dd)")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startDate;

    /**
     * 结束时间 (yyyy-MM-dd)
     */
    @ApiModelProperty(value = "结束时间 (yyyy-MM-dd)")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endDate;

    /**
     * 周可用时段集合(存储：1 [代表周一]，2 [代表周二]…)
     */
    @ApiModelProperty(value = "周可用时段集合(存储：1 [代表周一]，2 [代表周二]…)")
    private List<Integer> partTimeList;

    @ApiModelProperty(value = "是否启用每日时间限制")
    private Boolean enableDailyTimeLimit;

    /**
     * 每日可用时间段
     */
    @ApiModelProperty(value = "每日可用时间段")
    private List<DPTInfoDTO> dptList;

    /**
     * 卡级配置
     */
    @ApiModelProperty(value = "卡级配置")
    private List<MemberLevelBenefitDTO> memberLevelBenefitList;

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

    public List<DPTInfoDTO> getDptList() {
        return dptList;
    }

    public void setDptList(List<DPTInfoDTO> dptList) {
        this.dptList = dptList;
    }

    public List<MemberLevelBenefitDTO> getMemberLevelBenefitList() {
        return memberLevelBenefitList;
    }

    public void setMemberLevelBenefitList(List<MemberLevelBenefitDTO> memberLevelBenefitList) {
        this.memberLevelBenefitList = memberLevelBenefitList;
    }

    public Boolean getEnableDailyTimeLimit() {
        return enableDailyTimeLimit;
    }

    public void setEnableDailyTimeLimit(Boolean enableDailyTimeLimit) {
        this.enableDailyTimeLimit = enableDailyTimeLimit;
    }
}
