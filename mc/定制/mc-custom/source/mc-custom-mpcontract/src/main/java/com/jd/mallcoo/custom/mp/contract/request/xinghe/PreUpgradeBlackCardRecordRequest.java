package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
public class PreUpgradeBlackCardRecordRequest extends BasePageRequest {
    /**
     * 关键字
     */
    @JsonProperty("Keyword")
    private String keyword;
    /**
     * 类型
     * 1：待处理
     * 2：已处理
     */
    @JsonProperty("Type")
    private int type;

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
