package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-11
 */
public class BindWeChatDataRequest extends BaseMallIDRequest {
    //region 获取运动步数
    @ApiModelProperty(value = "小程序AppId",name = "AppId")
    @JsonProperty("AppId")
    private String appId;

    @ApiModelProperty(value = "包括敏感数据在内的完整用户信息的加密数据",name = "encryptedData")
    @JsonProperty("EncryptedData")
    private String encryptedData;

    @ApiModelProperty(value = "加密算法的初始向量",name = "IV")
    @JsonProperty("IV")
    private String iv;

    @ApiModelProperty(value = "解密code",name = "Code")
    @JsonProperty("Code")
    private String code;
    //endregion
    /**
     * 经度
     */
    @ApiModelProperty(value = "经度",name = "Longitude")
    @JsonProperty(value = "Longitude")
    private double longitude;
    /**
     * 纬度
     */
    @ApiModelProperty(value = "纬度",name = "Latitude")
    @JsonProperty(value = "Latitude")
    private double latitude;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getEncryptedData() {
        return encryptedData;
    }

    public void setEncryptedData(String encryptedData) {
        this.encryptedData = encryptedData;
    }

    public String getIv() {
        return iv;
    }

    public void setIv(String iv) {
        this.iv = iv;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public double getLongitude() {
        return longitude;
    }

    public void setLongitude(double longitude) {
        this.longitude = longitude;
    }

    public double getLatitude() {
        return latitude;
    }

    public void setLatitude(double latitude) {
        this.latitude = latitude;
    }
}
