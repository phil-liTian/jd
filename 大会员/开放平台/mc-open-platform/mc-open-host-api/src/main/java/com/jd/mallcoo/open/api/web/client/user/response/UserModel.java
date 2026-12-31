package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

@Data
public class UserModel {
    private Long id;
    private String mobile;
    private String nickName;
    private String avatar;
    private String cardNo;
    private Long cardID;
    private Double bonus;
}