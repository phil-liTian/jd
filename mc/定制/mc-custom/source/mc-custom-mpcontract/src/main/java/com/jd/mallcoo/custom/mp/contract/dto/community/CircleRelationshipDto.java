package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author HUAWEI
 * @date 2022-12-23
 */
public class CircleRelationshipDto {
    /**
     * 塘ID
     */
    @JsonProperty(value = "CircleId")
    private long circleId;
    /**
     *频道或者话题的Id
     */
    @JsonProperty(value = "ExternalId")
    private long externalId;
    /**
     * 频道或者话题的名称
     */
    @JsonProperty(value = "ExternalName")
    private String externalName;
    /**
     * 类型
     * 1:频道
     * 2：话题
     */
    @JsonProperty(value = "Type")
    private int type;

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }

    public long getExternalId() {
        return externalId;
    }

    public void setExternalId(long externalId) {
        this.externalId = externalId;
    }

    public String getExternalName() {
        return externalName;
    }

    public void setExternalName(String externalName) {
        this.externalName = externalName;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
