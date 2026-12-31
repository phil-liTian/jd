package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class OpenByMobileRequest {
    private Long mallID;
    private String mobile;
    private String wxOpenID;
    private String userInfo;
    private Integer dataSource;
}