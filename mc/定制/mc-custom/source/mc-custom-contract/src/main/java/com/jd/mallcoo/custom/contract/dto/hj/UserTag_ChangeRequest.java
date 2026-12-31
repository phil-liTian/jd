package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class UserTag_ChangeRequest extends BaseUserIdRequest {

    private String TagGroup;
    private String TagName;

    public String getTagGroup() {
        return TagGroup;
    }

    public void setTagGroup(String tagGroup) {
        TagGroup = tagGroup;
    }

    public String getTagName() {
        return TagName;
    }

    public void setTagName(String tagName) {
        TagName = tagName;
    }
}

