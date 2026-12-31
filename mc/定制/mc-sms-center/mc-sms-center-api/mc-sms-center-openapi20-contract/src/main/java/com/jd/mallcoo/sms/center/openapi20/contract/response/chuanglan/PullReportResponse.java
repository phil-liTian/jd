package com.jd.mallcoo.sms.center.openapi20.contract.response.chuanglan;

/**
 * @author liuxiaoqing45
 * @date 2024-06-25
 */
public class PullReportResponse {
    private String clcode;

    public PullReportResponse(){
        this.clcode = "000000";
    }

    public PullReportResponse(String clcode) {
        this.clcode = clcode;
    }

    public String getClcode() {
        return clcode;
    }

    public void setClcode(String clcode) {
        this.clcode = clcode;
    }
}
