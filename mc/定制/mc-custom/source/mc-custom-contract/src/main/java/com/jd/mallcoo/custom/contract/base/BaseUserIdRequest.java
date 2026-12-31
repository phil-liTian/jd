package com.jd.mallcoo.custom.contract.base;

import com.fasterxml.jackson.annotation.JsonIgnore;

public class BaseUserIdRequest extends BaseMallIDRequest {
    public BaseUserIdRequest(){

    }
    public BaseUserIdRequest(Long UserId,Long mallid){
        setUserId(UserId);
        setMallID(mallid);
    }
    
    /**
     * 用户id
     */
    @JsonIgnore
    private long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }


}
