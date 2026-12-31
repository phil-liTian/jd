package com.jd.paas.custom.api.contract.request;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/7/8 15:02
 * @Desc TODO
 */
public class GetUserTagsRequest extends BaseMallIdRequest {
    private Boolean group;

    public Boolean getGroup() {
        return group;
    }

    public void setGroup(Boolean group) {
        this.group = group;
    }
}
