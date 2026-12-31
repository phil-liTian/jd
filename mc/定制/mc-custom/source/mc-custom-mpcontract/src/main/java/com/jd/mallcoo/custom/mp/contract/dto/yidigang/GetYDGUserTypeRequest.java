package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class GetYDGUserTypeRequest extends BasePageRequestV2 {
    private Integer type;
    private String typeName;
    private String groupId;
    private Boolean white;
    private Integer status;
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String groupId) {
        this.groupId = groupId;
    }

    public Boolean getWhite() {
        return white;
    }

    public void setWhite(Boolean white) {
        this.white = white;
    }
}
