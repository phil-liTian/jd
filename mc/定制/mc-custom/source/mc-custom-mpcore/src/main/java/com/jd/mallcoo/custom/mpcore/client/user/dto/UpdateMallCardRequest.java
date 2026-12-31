package com.jd.mallcoo.custom.mpcore.client.user.dto;

import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class UpdateMallCardRequest {

    private long mallId ;
    private long uId ;
    private String mobile ;
    private String refID_get ;
    private String cardNO_get ;
    private long updterID ;
    private String updator ;
    private Map<String, String> updateDic ;
    private String desc ;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getuId() {
        return uId;
    }

    public void setuId(long uId) {
        this.uId = uId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getRefID_get() {
        return refID_get;
    }

    public void setRefID_get(String refID_get) {
        this.refID_get = refID_get;
    }

    public String getCardNO_get() {
        return cardNO_get;
    }

    public void setCardNO_get(String cardNO_get) {
        this.cardNO_get = cardNO_get;
    }

    public long getUpdterID() {
        return updterID;
    }

    public void setUpdterID(long updterID) {
        this.updterID = updterID;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public Map<String, String> getUpdateDic() {
        return updateDic;
    }

    public void setUpdateDic(Map<String, String> updateDic) {
        this.updateDic = updateDic;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}
