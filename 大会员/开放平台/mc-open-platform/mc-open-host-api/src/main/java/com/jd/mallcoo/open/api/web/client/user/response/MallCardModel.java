package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

@Data
public class MallCardModel {
    private Long uid;
    private String cardNo;
    private String mobile;
    private String nickName;
    private Integer cardDegree;
    private Double bonus;
}