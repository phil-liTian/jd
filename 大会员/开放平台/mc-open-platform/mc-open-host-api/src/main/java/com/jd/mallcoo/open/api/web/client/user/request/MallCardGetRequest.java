package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class MallCardGetRequest {
    private Long mallID;
    private String mobile;
    private String cardNO;
    private Boolean isCardDegree;
    private Boolean isRealBonus;
}