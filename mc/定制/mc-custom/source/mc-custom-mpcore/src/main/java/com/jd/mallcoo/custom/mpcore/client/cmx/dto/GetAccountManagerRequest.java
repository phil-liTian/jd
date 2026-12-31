package com.jd.mallcoo.custom.mpcore.client.cmx.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:11
 * @desc : 文件描述
 */
public class GetAccountManagerRequest {

    public GetAccountManagerRequest(){
        this.IsOnlyManager = true;
    }

    public GetAccountManagerRequest(long mallId,boolean isOnly){
        this.MallID = mallId;
        this.IsOnlyManager = isOnly;
    }

    private Long MallID;
    @JsonProperty("IsOnlyManager")
    private boolean IsOnlyManager =true;

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public boolean isOnlyManager() {
        return IsOnlyManager;
    }

    public void setOnlyManager(boolean onlyManager) {
        IsOnlyManager = onlyManager;
    }
}
