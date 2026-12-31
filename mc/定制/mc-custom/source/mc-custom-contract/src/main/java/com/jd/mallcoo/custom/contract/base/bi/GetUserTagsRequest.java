package com.jd.mallcoo.custom.contract.base.bi;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class GetUserTagsRequest extends BaseUserIdRequest {
    private Boolean group;

    public Boolean getGroup() {
        return group;
    }

    public void setGroup(Boolean group) {
        this.group = group;
    }
}
