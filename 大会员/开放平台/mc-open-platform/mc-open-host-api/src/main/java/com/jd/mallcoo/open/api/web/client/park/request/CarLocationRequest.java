package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 寻车请求
 */
@Data
public class CarLocationRequest {
    private Long mallID;
    private String plateNo;
    private Integer pageIndex = 1;
    private Integer pageSize = 20;
}