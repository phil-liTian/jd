package com.jd.mallcoo.custom.mp.contract.dto.jm;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class AddBounActionMappingRequest extends BaseMallIDRequest {

    private String mallcooActionName;
    private Integer mallcooActionKey;
    private Integer changeMethod;
    private Integer channelId;
    private String channelName;

    public String getMallcooActionName() {
        return mallcooActionName;
    }

    public void setMallcooActionName(String mallcooActionName) {
        this.mallcooActionName = mallcooActionName;
    }

    public Integer getMallcooActionKey() {
        return mallcooActionKey;
    }

    public void setMallcooActionKey(Integer mallcooActionKey) {
        this.mallcooActionKey = mallcooActionKey;
    }

    public Integer getChangeMethod() {
        return changeMethod;
    }

    public void setChangeMethod(Integer changeMethod) {
        this.changeMethod = changeMethod;
    }

    public Integer getChannelId() {
        return channelId;
    }

    public void setChannelId(Integer channelId) {
        this.channelId = channelId;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    @Override
    public String validate() {
        if(mallcooActionKey==null|| mallcooActionKey<=0){
            return "猫酷积分类型错误";
        }
        if(changeMethod==null){
            changeMethod=0;
        }
        return super.validate();
    }
}
