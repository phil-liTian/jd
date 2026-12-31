package com.jd.mallcoo.custom.contract.dto.xajr;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class BindAddTagRequest extends BaseUserIdRequest {
    private Long tagId;

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }
}
