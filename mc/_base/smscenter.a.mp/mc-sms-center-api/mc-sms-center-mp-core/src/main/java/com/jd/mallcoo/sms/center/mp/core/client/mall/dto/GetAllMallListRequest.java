package com.jd.mallcoo.sms.center.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-28
 */
public class GetAllMallListRequest {
    /**
     *  获取范围：默认获取所有正常的项目，传1获取所有正常和冻结的项目，传2获取所有项目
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
