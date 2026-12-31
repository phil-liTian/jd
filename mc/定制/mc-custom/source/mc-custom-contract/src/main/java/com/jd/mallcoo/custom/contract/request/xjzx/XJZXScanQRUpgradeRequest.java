package com.jd.mallcoo.custom.contract.request.xjzx;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

/**
 * 新嘉中心 - C 端扫码升级会员等级请求
 */
public class XJZXScanQRUpgradeRequest extends BaseUserIdRequest {

    /**
     * 二维码验证码（VCode）
     */
    @JsonProperty("VCode")
    private String vCode;

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }
}