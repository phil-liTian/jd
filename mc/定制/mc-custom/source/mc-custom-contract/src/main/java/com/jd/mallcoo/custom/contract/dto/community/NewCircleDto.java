package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-29
 */
public class NewCircleDto {
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id", value = "主键ID")
    private Long id;

    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type", value = "类型(1：个人塘;2：商家塘;3：商家分塘)")
    private Integer type;

    /**
     * 审核状态
     * -1:审核不通过
     * 0:待审核
     * 1:审核通过
     */
    @JsonProperty(value = "AuditStatus")
    @ApiModelProperty(name = "审核状态",value = "-1:审核不通过;0:待审核;1:审核通过")
    private Integer auditStatus;

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

}
