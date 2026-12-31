package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

@Data
public class MemberCardConfigModel {
    private Long id;
    private String title;
    private String code;
    private String photo;
    private Boolean isDefault;
    private Integer cardLevel;
}