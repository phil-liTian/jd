package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 创建申请单
 * @author yeshuaihui
 */
public class CreateApplyRequest extends BaseUserIdRequest {
    /**
     * 车主绑定车牌Id
     */
    @ApiModelProperty(value = "车主绑定车牌Id")
    private Long bindCardId;
    /**
     * 申请类型
     * 0：续费
     * 1：新申请
     */
    @ApiModelProperty(value = "申请类型")
    private Integer applyType;

    /**
     * 申请单ID
     */
    @ApiModelProperty(value = "申请单ID")
    private Long applyId;

    @ApiModelProperty(value = "是否有车场数据")
    private Boolean hasParkInfo;

    private Boolean force;

    public Boolean getHasParkInfo() {
        return hasParkInfo;
    }

    public void setHasParkInfo(Boolean hasParkInfo) {
        this.hasParkInfo = hasParkInfo;
    }

    public Boolean getForce() {
        if(force==null){
            return false;
        }
        return force;
    }



    public void setForce(Boolean force) {
        this.force = force;
    }

    public Long getBindCardId() {
        return bindCardId;
    }

    public void setBindCardId(Long bindCardId) {
        this.bindCardId = bindCardId;
    }

    public Integer getApplyType() {
        return applyType;
    }

    public void setApplyType(Integer applyType) {
        this.applyType = applyType;
    }

    public Long getApplyId() {
        return applyId;
    }

    public void setApplyId(Long applyId) {
        this.applyId = applyId;
    }

    @Override
    public String validate() {
        if (bindCardId <= 0) {
            return "车主绑定车牌Id错误";
        }
        if(applyType==null){
            return "申请类型不能为空";
        }
        return super.validate();
    }
}
