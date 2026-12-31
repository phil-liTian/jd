package com.jd.mallcoo.mp.common.client.mall.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * MallInfoModel
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class MallInfoModel {

    /** MallID */
    private Long MallID;

    /** MallName */
    private String MallName;

    /** MainID */
    private String MainID;

    /** MallLogo */
    private String MallLogo;

    /** Address */
    private String Address;

    /** Province */
    private String Province;

    /** ProvinceID */
    private Long ProvinceID;

    /** City */
    private String City;

    /** CityID */
    private Long CityID;

    /** District */
    private String District;

    /** DistrictID */
    private Long DistrictID;

    /** Telphone */
    private String Telphone;

    /** Status */
    private Integer Status;

    /** IsGroup */
    private Boolean IsGroup;

    /** GroupID */
    private Long GroupID;

    /** CreateTime */
    private String CreateTime;

}