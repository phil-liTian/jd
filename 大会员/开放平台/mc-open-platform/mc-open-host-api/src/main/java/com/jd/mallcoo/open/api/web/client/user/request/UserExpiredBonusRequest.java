package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class UserExpiredBonusRequest {
    private Long mallID;
    private Long userID;
}