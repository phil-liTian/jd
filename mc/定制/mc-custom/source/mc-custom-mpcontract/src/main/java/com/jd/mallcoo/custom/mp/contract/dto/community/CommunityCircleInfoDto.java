package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class CommunityCircleInfoDto {
    /**
     * 塘ID
     */
    @JsonProperty(value = "Id")
    private long id;
    /**
     * 标签名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 塘编号
     */
    @JsonProperty(value = "CircleNo")
    private String circleNo;

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
