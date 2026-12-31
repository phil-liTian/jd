package com.jd.mallcoo.open.api.web.client.park.response;

import lombok.Data;

/**
 * 车辆位置模型
 */
@Data
public class CarLocationModel {
    private String parkCode;
    private String parkName;
    private String areaCode;
    private String areaName;
    private String spaceNo;
    private String floor;
    private String imageUrl;
}