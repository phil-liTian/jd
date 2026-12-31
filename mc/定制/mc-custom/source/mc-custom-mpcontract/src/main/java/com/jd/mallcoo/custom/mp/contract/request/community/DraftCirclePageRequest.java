package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class DraftCirclePageRequest extends BasePageRequest {
    /**
     * 塘ID
     */
    @ApiModelProperty(value = "CircleNo", name = "塘ID")
    @JsonProperty("CircleNo")
    private  String circleNo;
    /**
     * 塘名称
     */
    @ApiModelProperty(value = "CircleName", name = "塘名称")
    @JsonProperty("CircleName")
    private  String circleName;
    /**
     * 标签ID
     */
    @ApiModelProperty(value = "TagId", name = "标签ID")
    @JsonProperty("TagId")
    private  Long tagId;
    /**
     * 审核状态
     * -1:审核不通过
     * 0:待审核
     * 1:审核通过
     */
    @JsonProperty(value = "AuditStatus")
    private Integer auditStatus;

    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @JsonProperty(value = "Type")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getCircleName() {
        return circleName;
    }

    public void setCircleName(String circleName) {
        this.circleName = circleName;
    }

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }
}
