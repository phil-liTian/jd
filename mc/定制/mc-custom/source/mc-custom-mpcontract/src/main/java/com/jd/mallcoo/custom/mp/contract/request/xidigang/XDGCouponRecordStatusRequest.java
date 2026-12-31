package com.jd.mallcoo.custom.mp.contract.request.xidigang;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 熙地港结算单状态修改请求
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港结算单状态修改请求")
public class XDGCouponRecordStatusRequest implements ICustomValidate {

    @ApiModelProperty(value = "结算单ID列表", required = true)
    @NotEmpty(message = "结算单ID列表不能为空")
    private List<Long> settlementIds;

    @ApiModelProperty(value = "目标状态：1-待确认 2-已确认 3-已作废 4-已完成", required = true)
    @NotNull(message = "目标状态不能为空")
    private Integer targetStatus;

    @ApiModelProperty("操作备注")
    private String remark;

    @ApiModelProperty("商户ID（当状态为确认时，可指定特定商户）")
    private Long shopId;

    @ApiModelProperty("确认人ID")
    private Long confirmerId;

    @ApiModelProperty("确认人姓名")
    private String confirmerName;

    public List<Long> getSettlementIds() {
        return settlementIds;
    }

    public void setSettlementIds(List<Long> settlementIds) {
        this.settlementIds = settlementIds;
    }

    public Integer getTargetStatus() {
        return targetStatus;
    }

    public void setTargetStatus(Integer targetStatus) {
        this.targetStatus = targetStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Long getConfirmerId() {
        return confirmerId;
    }

    public void setConfirmerId(Long confirmerId) {
        this.confirmerId = confirmerId;
    }

    public String getConfirmerName() {
        return confirmerName;
    }

    public void setConfirmerName(String confirmerName) {
        this.confirmerName = confirmerName;
    }

    @Override
    public String validate() {
        if (settlementIds == null || settlementIds.isEmpty()) {
            return "结算单ID列表不能为空";
        }
        if (targetStatus == null) {
            return "目标状态不能为空";
        }
        if (targetStatus < 1 || targetStatus > 4) {
            return "目标状态值无效，必须在1-4之间";
        }
        return null;
    }
}