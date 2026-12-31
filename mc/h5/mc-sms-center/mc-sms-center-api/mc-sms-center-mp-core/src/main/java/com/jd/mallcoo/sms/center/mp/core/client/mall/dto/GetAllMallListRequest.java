package com.jd.mallcoo.sms.center.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-28
 */
public class GetAllMallListRequest {
    /**
     *  获取范围：默认获取所有正常的商场，传1获取所有正常和冻结的商场，传2获取所有商场
     */
    @JsonProperty("GetMallType")
    private int getMallType;

    public int getGetMallType() {
        return getMallType;
    }

    public void setGetMallType(int getMallType) {
        this.getMallType = getMallType;
    }
}
