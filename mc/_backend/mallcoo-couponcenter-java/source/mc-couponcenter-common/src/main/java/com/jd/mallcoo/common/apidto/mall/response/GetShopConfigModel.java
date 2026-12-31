package com.jd.mallcoo.common.apidto.mall.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户配置 返回Model
 */
@ApiModel("商户配置 返回Model")
public class GetShopConfigModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    @ApiModelProperty(value = "核销口令(不可重复,字母加数字，最多12个)", required = false)
    private String PasswordForVerify;

    @ApiModelProperty(value = "是否开启评论", required = false)
    private boolean IsComment;
//
//    @ApiModelProperty(value = "微信转发", required = false)
//    private int WeixinRelay;

    public GetShopConfigModel() {
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public String getPasswordForVerify() {
        return PasswordForVerify;
    }

    public void setPasswordForVerify(String PasswordForVerify) {
        this.PasswordForVerify = PasswordForVerify;
    }

    public boolean getIsComment() {
        return IsComment;
    }

    public void setIsComment(boolean IsComment) {
        this.IsComment = IsComment;
    }
//
//    public int getWeixinRelay() {
//        return WeixinRelay;
//    }
//
//    public void setWeixinRelay(int WeixinRelay) {
//        this.WeixinRelay = WeixinRelay;
//    }
}
