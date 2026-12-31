package com.jd.mallcoo.sms.center.openapi20.contract.request.youxuntong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/9/25
 */
public class PullReportRequest {
    /**
     * 表示网关返回的原始值
     */
     private String wgcode;

    /**
     * 状态报告接收时间 格式为 yyyyMMddHHmmss
     */
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern="yyyyMMddHHmm")
    private LocalDateTime time;
    /**
     * 下行手机号码
     */
    private String phone;
    /**
     * 短信编号
     */
    private String msgid;
    /**
     * 备注
     */
    private String desc;
    /**
     * 状态
     */
    private  String status;

    public String getWgcode() {
        return wgcode;
    }

    public void setWgcode(String wgcode) {
        this.wgcode = wgcode;
    }

    public LocalDateTime getTime() {
        return time;
    }

    public void setTime(LocalDateTime time) {
        this.time = time;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getMsgid() {
        return msgid;
    }

    public void setMsgid(String msgid) {
        this.msgid = msgid;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }
}
