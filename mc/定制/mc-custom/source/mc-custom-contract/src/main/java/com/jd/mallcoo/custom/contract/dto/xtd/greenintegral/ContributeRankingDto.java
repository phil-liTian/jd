package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
public class ContributeRankingDto {
    @ApiModelProperty(value = "昵称",name = "NickName")
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 证书数量
     */
    @ApiModelProperty(value = "证书数量",name = "CertificateNum")
    @JsonProperty("CertificateNum")
    private long certificateNum;

    /**
     * 证书数量
     */
    @ApiModelProperty(value = "捐献积分",name = "ContributeIntegral")
    @JsonProperty("ContributeIntegral")
    private long contributeIntegral;

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public long getCertificateNum() {
        return certificateNum;
    }

    public void setCertificateNum(long certificateNum) {
        this.certificateNum = certificateNum;
    }

    public long getContributeIntegral() {
        return contributeIntegral;
    }

    public void setContributeIntegral(long contributeIntegral) {
        this.contributeIntegral = contributeIntegral;
    }
}
