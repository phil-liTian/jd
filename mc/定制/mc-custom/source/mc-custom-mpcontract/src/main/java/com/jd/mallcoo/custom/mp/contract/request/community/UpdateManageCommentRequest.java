package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class UpdateManageCommentRequest extends IdRequest {

    @JsonProperty(value = "HasManageComment")
    private boolean hasManageComment;

    public boolean isHasManageComment() {
        return hasManageComment;
    }

    public void setHasManageComment(boolean hasManageComment) {
        this.hasManageComment = hasManageComment;
    }
}
