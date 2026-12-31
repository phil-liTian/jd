package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 查询停车费请求
 */
@Data
public class GetParkFeeRequest {
    private Long mallID;
    private String plateNo;
    private String barcode;
}