package com.jd.paas.custom.api.contract.response.nolicensecar;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/6/17 14:06
 * @Desc 云盟智慧停车场
 */
@Data
public class YmzhLicenseCarOutDTO {
    /**
     * 请求是否成功 0成功
     */
    private int resCode;

    private String resMsg;

    /**
     * 是否是无牌车 1：无牌车 其他：有牌车
     */
    @JsonProperty("isWpc")
    private String isWpc;
    /**
     * 车牌号
     */
    private String  barcode;
}
