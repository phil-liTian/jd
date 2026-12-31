package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
public class GetUserRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 手机号(标准版通过手机号方式查询暂不支持)
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    private Long uid;


//    @JsonProperty("CardNO")
//    private String cardNO;


    public GetUserRequest(long mallId, String mobile, Long uId) {
        this.mallId = mallId;
        this.mobile = mobile;
        this.uid = uId;
    }

    public GetUserRequest(long mallId, String mobile) {
        this.mallId = mallId;
        this.mobile = mobile;
    }

//    public GetUserRequest(long mallId, String mobile, String cardNO) {
//        this.mallId = mallId;
//        this.mobile = mobile;
//        this.cardNO = cardNO;
//    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUid() {
        return uid;
    }

    public void setUid(Long uid) {
        this.uid = uid;
    }

//    public String getCardNO() {
//        return cardNO;
//    }
//
//    public void setCardNO(String cardNO) {
//        this.cardNO = cardNO;
//    }
}
