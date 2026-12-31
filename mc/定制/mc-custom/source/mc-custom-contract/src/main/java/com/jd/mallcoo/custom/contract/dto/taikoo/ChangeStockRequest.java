package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/4/14 13:59
 * @Desc 修改礼品库存
 */
public class ChangeStockRequest extends BaseMallIDRequest {
    /**
     * 标签ID
     */
    private String tagName = "每月重置剩余数量";

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }
}
