package com.jd.mallcoo.custom.mp.contract.request.zhuoyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-04-07
 */
public class UserTagsRequest extends BaseIdRequest {
    private boolean isGroup;

    public boolean isGroup() {
        return isGroup;
    }

    public void setGroup(boolean group) {
        isGroup = group;
    }
}
