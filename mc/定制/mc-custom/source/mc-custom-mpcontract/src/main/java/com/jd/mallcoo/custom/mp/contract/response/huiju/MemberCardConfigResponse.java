package com.jd.mallcoo.custom.mp.contract.response.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;

public class MemberCardConfigResponse {

    //
    // 摘要:
    //     主键
    @JsonProperty("ID")
    private long id;
    //
    // 摘要:
    //     会员卡名称
    @JsonProperty("Title")
    private String title;
    //
    // 摘要:
    //     会员卡等级 [0~10 数字越大等级越高]
    @JsonProperty("CardLevel")
    private Integer cardLevel;
    //
    // 摘要:
    //     第三方卡关联代码
    @JsonProperty("Code")
    private String code;

    @JsonProperty("Photo")
    private String photo;


    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }


}
