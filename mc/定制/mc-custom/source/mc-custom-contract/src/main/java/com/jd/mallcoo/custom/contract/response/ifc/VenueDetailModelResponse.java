package com.jd.mallcoo.custom.contract.response.ifc;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class VenueDetailModelResponse extends VenueModelResponse {

    /**
     * 详情图
     */
    @ApiModelProperty(value = "详情图")
    private List<String> detailImages;

    /**
     * 场馆描述
     */
    @ApiModelProperty(value = "场馆描述")
    private String description;

    /**
     * 场馆使用须知
     */
    @ApiModelProperty(value = "场馆使用须知")
    private String notice;

    /**
     * 客服电话
     */
    @ApiModelProperty(value = "客服电话")
    private String telephone;

    /**
     * 订单短信通知手机
     */
    @ApiModelProperty(value = "订单短信通知手机")
    private String mobile;

    /**
     * 可预订时间段
     */
    @ApiModelProperty(value = "可预订时间段")
    private List<EstimateRangeModel> estimateRange;

    public List<String> getDetailImages() {
        return detailImages;
    }

    public void setDetailImages(List<String> detailImages) {
        this.detailImages = detailImages;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getNotice() {
        return notice;
    }

    public void setNotice(String notice) {
        this.notice = notice;
    }

    public String getTelephone() {
        return telephone;
    }

    public void setTelephone(String telephone) {
        this.telephone = telephone;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public List<EstimateRangeModel> getEstimateRange() {
        return estimateRange;
    }

    public void setEstimateRange(List<EstimateRangeModel> estimateRange) {
        this.estimateRange = estimateRange;
    }

    public static class EstimateRangeModel{

        @ApiModelProperty(value = "开始时间")
        private Long startTime;

        @ApiModelProperty(value = "截止时间")
        private Long endTime;

        public Long getStartTime() {
            return startTime;
        }

        public void setStartTime(Long startTime) {
            this.startTime = startTime;
        }

        public Long getEndTime() {
            return endTime;
        }

        public void setEndTime(Long endTime) {
            this.endTime = endTime;
        }
    }
}
