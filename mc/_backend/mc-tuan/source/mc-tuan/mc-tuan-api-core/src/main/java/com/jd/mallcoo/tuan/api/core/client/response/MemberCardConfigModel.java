package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class MemberCardConfigModel {

    /**
     * 主键
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * 会员卡名称
     */
    @JsonProperty("Title")
    private String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @JsonProperty("CardLevel")
    private Integer cardLevel;

    /**
     * 第三方卡关联代码
     */
    @JsonProperty("Code")
    private String code;

    @JsonProperty("Photo")
    private String photo;

    /**
     * 设为新会员等级
     */
    @JsonProperty("IsDefault")
    private Boolean isDefault;
}