package com.jd.mallcoo.custom.contract.dto.zhonghai;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:15
 */
public class GetMemberCodeResponse {

    @ApiModelProperty(value = "用户动态二维码")
    private String qrCode;


    @ApiModelProperty(value = "动态码过期时间")
    private String qrcodeExpireTime;

    @ApiModelProperty(value = "会员状态")
    private Integer status;

    @ApiModelProperty(value = "系统时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime systemTime;

    /**
     * 有效期(s)
     * @return
     */
    private Integer validSecs;


    public Integer getValidSecs() {
        return validSecs;
    }

    public void setValidSecs(Integer validSecs) {
        this.validSecs = validSecs;
    }

    public LocalDateTime getSystemTime() {
        return systemTime;
    }

    public void setSystemTime(LocalDateTime systemTime) {
        this.systemTime = systemTime;
    }

    public String getQrCode() {
        return qrCode;
    }

    public void setQrCode(String qrCode) {
        this.qrCode = qrCode;
    }

    public String getQrcodeExpireTime() {
        return qrcodeExpireTime;
    }

    public void setQrcodeExpireTime(String qrcodeExpireTime) {
        this.qrcodeExpireTime = qrcodeExpireTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
