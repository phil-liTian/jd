package com.jd.mallcoo.custom.core.client.thirdapi.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
public class SendSMSCodeRequest {
    /**
     * mallId
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 业主类型
     */
    @JsonProperty("BusinessType")
    private String businessType;
    /**
     * 内容   {0}占位
     * 默认内容：尊敬的用户，您的验证码是{0}，30分钟内有效。为保障账户安全，请勿泄露。
     */
    @JsonProperty("Content")
    private String content;

    /**
     * 验证码数量
     * 默认 4
     */
    @JsonProperty("CodeNumber")
    private Integer codeNumber;
    /**
     * 过期时间
     * 不传默认就是当前时间加30分钟
     */
    @JsonProperty("ExpireTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime expireTime;

    public Integer getCodeNumber() {
        return codeNumber==null?4:codeNumber;
    }

    public void setCodeNumber(Integer codeNumber) {
        this.codeNumber = codeNumber;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBusinessType() {
        return businessType;
    }

    public void setBusinessType(String businessType) {
        this.businessType = businessType;
    }

    public String getContent() {
        return StringUtils.isEmpty(content)?"尊敬的用户，您的验证码是{0}，30分钟内有效。为保障账户安全，请勿泄露":content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public LocalDateTime getExpireTime() {
        return expireTime==null?LocalDateTime.now().plusMinutes(30):expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }
}
