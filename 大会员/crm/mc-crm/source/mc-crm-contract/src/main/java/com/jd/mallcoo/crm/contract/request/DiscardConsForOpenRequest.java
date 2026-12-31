package com.jd.mallcoo.crm.contract.request;

import com.jd.mallcoo.crm.contract.request.consume.SerialNumberStrong;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberWeak;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-03-04
 */
@ApiModel("消费积分作废请求")
public class DiscardConsForOpenRequest {
    /**
     * 强流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
     */
    @ApiModelProperty(value = "强流水号方式 SerialNumberStrong和SerialNumberWeak选填一个")
    private SerialNumberStrong serialNumberStrong;
    /**
     * 弱流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
     */
    @ApiModelProperty(value = "弱流水号方式 SerialNumberStrong和SerialNumberWeak选填一个")
    private SerialNumberWeak serialNumberWeak;

    /**
     * 消费积分记录id
     */
    @ApiModelProperty(value = "消费积分记录id")
    private Long id;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    private long userId;
    /**
     * 用户外部编号
     */
    @ApiModelProperty(value = "用户外部编号")
    private String userRefId;

    /**
     * 会员等级id
     */
    @ApiModelProperty(value = "会员等级id")
    private Long memberCardConfigId;

    /**
     * 作废原因
     */
    @Length(max = 200)
    @ApiModelProperty(value = "作废原因")
    private String discardRemark;

    @ApiModelProperty(value = "操作人id")
    private Long operatorId;

    @ApiModelProperty(value = "操作人姓名")
    private String operatorName;

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public SerialNumberStrong getSerialNumberStrong() {
        return this.serialNumberStrong;
    }

    public void setSerialNumberStrong(SerialNumberStrong serialNumberStrong) {
        this.serialNumberStrong = serialNumberStrong;
    }

    public SerialNumberWeak getSerialNumberWeak() {
        return this.serialNumberWeak;
    }

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public void setSerialNumberWeak(SerialNumberWeak serialNumberWeak) {
        this.serialNumberWeak = serialNumberWeak;
    }

    public long getUserId() {
        return this.userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return this.userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getDiscardRemark() {
        return discardRemark;
    }

    public void setDiscardRemark(String discardRemark) {
        this.discardRemark = discardRemark;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }


}
