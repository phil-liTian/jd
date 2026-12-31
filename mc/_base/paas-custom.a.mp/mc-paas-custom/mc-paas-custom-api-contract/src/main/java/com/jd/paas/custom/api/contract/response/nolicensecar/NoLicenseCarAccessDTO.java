package com.jd.paas.custom.api.contract.response.nolicensecar;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2023/7/10
 * @Desc 无牌车出入场响应
 */
@Data
@ApiModel(value = "无牌车出入场响应")
public class NoLicenseCarAccessDTO {

    /**
     * 项目ID
     */
    private long mallId;

    /**
     * 车牌号码。
     */
    @JsonProperty("Plate")
    private String plate;

    /**
     * 进出场记录的唯一标识符。
     */
    private String recordID;

    /**
     * 车场Id
     */
    @JsonProperty("ParkID")
    @ApiModelProperty(value = "车场Id", required = true)
    private long parkId;

    /**
     * 标识车辆是否直接放行，默认为 false。
     */
    @JsonProperty("IsFree")
    @ApiModelProperty(value = "是否免费直接放行")
    private boolean isFree = false;

    /**
     * 车牌类型。
     * 2：无牌车
     * 1：有牌车
     * 默认为无牌车（2）。
     */
    @ApiModelProperty(value = "车牌类型 1：有牌车,2：无牌车")
    @JsonProperty("LicenseType")
    private int licenseType = 2;
}
