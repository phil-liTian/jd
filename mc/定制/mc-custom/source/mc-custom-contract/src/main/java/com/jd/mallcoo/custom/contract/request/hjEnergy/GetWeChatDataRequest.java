package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-11
 */
public class GetWeChatDataRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "任务ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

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

}
