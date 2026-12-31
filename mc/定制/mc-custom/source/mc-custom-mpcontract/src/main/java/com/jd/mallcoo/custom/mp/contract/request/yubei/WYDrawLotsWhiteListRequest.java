package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class WYDrawLotsWhiteListRequest extends BaseMallIDRequest {

    private Long recordID;

    private Long itemID;

    private Long userID;

    //设置白名单
    private Boolean hasWhiteList;

    public Long getRecordID() {
        return recordID;
    }

    public void setRecordID(Long recordID) {
        this.recordID = recordID;
    }

    public Long getItemID() {
        return itemID;
    }

    public void setItemID(Long itemID) {
        this.itemID = itemID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Boolean getHasWhiteList() {
        return hasWhiteList;
    }

    public void setHasWhiteList(Boolean hasWhiteList) {
        this.hasWhiteList = hasWhiteList;
    }
}
