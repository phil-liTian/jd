package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.math.BigDecimal;

/**
 * @Autor： ygm
 * @date： 2022/1/21
 * @description：
 */
public class UpdateWYApplicationFormInfoReq implements ICustomValidate {

    @ApiModelProperty(value = "更新类型: 1代表驳回 2代表通过 3代表变更支付状态 4代表变更推送状态 5代表重新推送")
    public Integer updateType;

    @ApiModelProperty(value = "ID")
    public Long id;

    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "驳回原因")
    private String rejectReason;

    /**
     * 用户组
     */
    @ApiModelProperty(value = "用户组")
    private String userGroup;

    /**
     * 包月规则
     */
    @ApiModelProperty(value = "包月规则")
    private String monthlyRule;

    /**
     * 包月总价
     */
    @ApiModelProperty(value = "包月总价")
    private BigDecimal totalMonthlyPrice;

    @Override
    public String validate() {
        if (this.updateType == null) {
            throw new BizException(-1, "请传入更新类型");
        }
        if (this.id == null) {
            throw new BizException(-1, "请传入ID信息");
        }
        if (this.updateType == 1){
            if (StringUtils.isBlank(this.rejectReason)){
                throw new BizException(-1, "驳回原因不能为空");
            }
        } else if (this.updateType == 2){
            if (StringUtils.isBlank(this.userGroup)) {
                throw new BizException(-1, "用户组不能为空");
            }
            if (StringUtils.isBlank(monthlyRule)) {
                throw new BizException(-1, "包月规则不能为空");
            }
            if (this.totalMonthlyPrice == null) {
                throw new BizException(-1, "包月总价不能为空");
            }
        }
        return null;
    }

    public String getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(String userGroup) {
        this.userGroup = userGroup;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public BigDecimal getTotalMonthlyPrice() {
        return totalMonthlyPrice;
    }

    public void setTotalMonthlyPrice(BigDecimal totalMonthlyPrice) {
        this.totalMonthlyPrice = totalMonthlyPrice;
    }

    public String getRejectReason() {
        return rejectReason;
    }

    public void setRejectReason(String rejectReason) {
        this.rejectReason = rejectReason;
    }

    public Integer getUpdateType() {
        return updateType;
    }

    public void setUpdateType(Integer updateType) {
        this.updateType = updateType;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
