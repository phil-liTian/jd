package com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.dto;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 17:51
 * @desc : 文件描述
 */
public class SignTokenDto {
    private String nsrmc;
    private String nsrsbh;

    public String getNsrmc() {
        return nsrmc;
    }

    public void setNsrmc(String nsrmc) {
        this.nsrmc = nsrmc;
    }

    public String getNsrsbh() {
        return nsrsbh;
    }

    public void setNsrsbh(String nsrsbh) {
        this.nsrsbh = nsrsbh;
    }
}
