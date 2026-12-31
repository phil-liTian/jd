package com.jd.paas.custom.api.contract.request.nolicensecar;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * @Author penghaiqing3
 * @Date 2023/7/10
 * @Desc 无牌车出入场请求
 */
@Data
@ApiModel(value = "无牌车出入场请求")
public class NoLicenseCarAccessRequest extends BaseMallIdRequest {

    /**
     * 车场Code
     */
    @ApiModelProperty(value = "车场Code", required = true)
    private String parkCode;

    /**
     * 用户openid
     */
    @ApiModelProperty(value = "用户openid", required = true)
    private String openid;

    /**
     * 闸机号
     */
    @ApiModelProperty(value = "闸机号", required = true)
    private String deviceId;

    /**
     * 扫码方式
     * 1：入场
     * 2：出场
     */
    @ApiModelProperty(value = "扫码方式 1：入场,2：出场", required = true)
    private int type = 1;

    /**
     * 供应商
     */
    @ApiModelProperty(value = "供应商")
    private String supplier;
}
