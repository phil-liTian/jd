package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 14:46
 * @desc : 文件描述
 */
public class InvocieBillModel {
    /**
     * 备注
     */
    @JsonProperty("bz")
    public String bz;

    /**
     * 开票人
     */
    @JsonProperty("kpr")
    public String kpr;

    /**
     * 销方税号
     */
    @JsonProperty("xfsh")
    public String xfsh;

    /**
     * 销方名称
     */
    @JsonProperty("xfmc")
    public String xfmc;

    /**
     * 开票日期
     */
    @JsonProperty("kprq")
    public String kprq;

    /**
     * 发票代码
     */
    @JsonProperty("fpdm")
    public String fpdm;

    /**
     * 发票号码
     */
    @JsonProperty("fphm")
    public String fphm;

    /**
     * 购方名称
     */
    @JsonProperty("gfmc")
    public String gfmc;

    /**
     * 购方税号
     */
    @JsonProperty("gfsh")
    public String gfsh;

    /**
     * 发票金额
     */
    @JsonProperty("hjje")
    public String hjje;

    /**
     * 作废/红冲标志
     */
    @JsonProperty("zfhc")
    public String zfhc;

    /**
     * 金额合计
     */
    @JsonProperty("jehj")
    public String jehj;

    /**
     * 税额合计
     */
    @JsonProperty("sehj")
    public String sehj;

    /**
     * pdf文件路径
     */
    @JsonProperty("url")
    public String url;

    /**
     * 票通
     */
    @JsonProperty("pdfurl")
    public String pdfurl;

    /**
     * 文件类型 0:发票下载地址,1:发票文件-base64,2:发票下载地址
     */
    @JsonProperty("FileType")
    public int FileType;

    /**
     * 文件内容
     */
    @JsonProperty("FileContent")
    public String FileContent;

    /**
     * 是否使用开票日期
     */
    @JsonProperty("IsUsekprq")
    public boolean IsUsekprq;

    /**
     * 校验码
     */
    @JsonProperty("CheckCode")
    public String CheckCode;
}
