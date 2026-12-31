package com.jd.mallcoo.mp.common.client.pms.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 更新商场请求
 * 对应 C#: UpdateMallRequest
 */
/**
 * UpdateMallRequest
 */
@Data
@Accessors(chain = true)
public class UpdateMallRequest {

    private Integer onlineStatus;

    /** Mall Type */
    private Integer mallType;

    /** Status */
    private Integer status;

    /** Mall Name */
    private String mallName;

    /** En Name */
    private String enName;

    /** Address */
    private String address;

    /** Province */
    private String province;

    /** Province ID */
    private Long provinceID;

    /** City */
    private String city;

    /** City ID */
    private Long cityID;

    /** City Level */
    private Integer cityLevel;

    /** District */
    private String district;

    /** District ID */
    private Long districtID;

    /** Longitude */
    private Double longitude;

    /** Latitude */
    private Double latitude;

    /** Update */
    private String update;

    /** Update ID */
    private Long updateID;

    /** Mall ID */
    private Long mallID;

}