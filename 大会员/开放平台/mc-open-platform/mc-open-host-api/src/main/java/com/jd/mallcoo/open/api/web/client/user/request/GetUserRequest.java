package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class GetUserRequest {
    private Long mallID;
    private String mobile;
    private Long uid;
}