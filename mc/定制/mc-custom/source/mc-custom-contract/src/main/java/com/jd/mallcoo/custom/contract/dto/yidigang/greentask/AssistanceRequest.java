package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;

import java.util.Objects;

public class AssistanceRequest extends IdRequest {
    private Long shareUserId;

    public Long getShareUserId() {
        return shareUserId;
    }

    public void setShareUserId(Long shareUserId) {
        this.shareUserId = shareUserId;
    }

    @Override
    public String validate() {
        if(Objects.equals(shareUserId, getUserId())){
            return "不能给自己助力";
        }
        return super.validate();
    }
}
