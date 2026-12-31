package com.jd.mallcoo.custom.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-05
 */
public class MedalDiscountsRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     *3:活动
     * 4：积分换礼
     */
    @JsonProperty("BusiType")
    private int busiType;

    /**
     * 额外的字段
     */
    @JsonProperty("ExtendFields")
    private String extendFields;

    public String getExtendFields() {
        return extendFields;
    }

    public void setExtendFields(String extendFields) {
        this.extendFields = extendFields;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getBusiType() {
        return busiType;
    }

    public void setBusiType(int busiType) {
        this.busiType = busiType;
    }
}
