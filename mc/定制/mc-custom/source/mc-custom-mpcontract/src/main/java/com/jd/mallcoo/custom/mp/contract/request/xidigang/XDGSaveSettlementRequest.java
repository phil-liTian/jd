package com.jd.mallcoo.custom.mp.contract.request.xidigang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 熙地港结算单保存请求
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港结算单保存请求")
public class XDGSaveSettlementRequest extends BaseMallIDRequest {

    @ApiModelProperty("结算单ID（编辑时必填，新增时为空）")
    private Long id;

    @ApiModelProperty(value = "结算单名称", required = true)
    @NotBlank(message = "结算单名称不能为空")
    private String settlementName;

    @ApiModelProperty(value = "券核销查询开始时间", required = true)
    @NotNull(message = "券核销查询开始时间不能为空")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime queryStartTime;

    @ApiModelProperty(value = "券核销查询结束时间", required = true)
    @NotNull(message = "券核销查询结束时间不能为空")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime queryEndTime;

    @ApiModelProperty(value = "结算单确认截止时间", required = true)
    @NotNull(message = "结算单确认截止时间不能为空")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime confirmDeadline;

    @ApiModelProperty(value = "需要结算的券模板编号列表", required = true)
    @NotEmpty(message = "券模板编号列表不能为空")
    private List<String> couponTemplateNos;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getSettlementName() {
        return settlementName;
    }

    public void setSettlementName(String settlementName) {
        this.settlementName = settlementName;
    }

    public LocalDateTime getQueryStartTime() {
        return queryStartTime;
    }

    public void setQueryStartTime(LocalDateTime queryStartTime) {
        this.queryStartTime = queryStartTime;
    }

    public LocalDateTime getQueryEndTime() {
        return queryEndTime;
    }

    public void setQueryEndTime(LocalDateTime queryEndTime) {
        this.queryEndTime = queryEndTime;
    }

    public LocalDateTime getConfirmDeadline() {
        return confirmDeadline;
    }

    public void setConfirmDeadline(LocalDateTime confirmDeadline) {
        this.confirmDeadline = confirmDeadline;
    }

    public List<String> getCouponTemplateNos() {
        return couponTemplateNos;
    }

    public void setCouponTemplateNos(List<String> couponTemplateNos) {
        this.couponTemplateNos = couponTemplateNos;
    }


    @Override
    public String validate() {
        if (settlementName == null || settlementName.trim().isEmpty()) {
            return "结算单名称不能为空";
        }
        if (queryStartTime == null) {
            return "券核销查询开始时间不能为空";
        }
        if (queryEndTime == null) {
            return "券核销查询结束时间不能为空";
        }
        if (confirmDeadline == null) {
            return "结算单确认截止时间不能为空";
        }
        if (couponTemplateNos == null || couponTemplateNos.isEmpty()) {
            return "券模板编号列表不能为空";
        }
        if (queryStartTime.isAfter(queryEndTime)) {
            return "查询开始时间不能晚于结束时间";
        }
        if (confirmDeadline.isBefore(LocalDateTime.now())) {
            return "确认截止时间不能早于当前时间";
        }
        return null;
    }
}