package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-07
 */
public class CircleOrDraftCircleRequest extends BaseMallIDRequest {
    /**
     * 塘Id
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "塘Id")
    private long id;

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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
