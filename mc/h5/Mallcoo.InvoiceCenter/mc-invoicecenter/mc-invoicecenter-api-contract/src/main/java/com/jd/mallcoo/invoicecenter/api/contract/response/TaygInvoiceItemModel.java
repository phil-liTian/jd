package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonAutoDetect;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 14:00
 * @desc : 天安云谷开票明细
 */
@JsonAutoDetect(getterVisibility = JsonAutoDetect.Visibility.NONE)
public class TaygInvoiceItemModel {
    @JsonProperty("FPHXZ")
    private String FPHXZ;

    @JsonProperty("SPBM")
    private String SPBM;

    @JsonProperty("ZXBM")
    private String ZXBM;

    @JsonProperty("YHZCBS")
    private String YHZCBS;

    @JsonProperty("LSLBS")
    private String LSLBS;

    @JsonProperty("ZZSTSGL")
    private String ZZSTSGL;

    @JsonProperty("XMMC")
    private String XMMC;

    @JsonProperty("GGXH")
    private String GGXH;

    @JsonProperty("DW")
    private String DW;

    @JsonProperty("XMSL")
    private String XMSL;

    @JsonProperty("XMDJ")
    private String XMDJ;

    @JsonProperty("XMJE")
    private String XMJE;

    @JsonProperty("SL")
    private String SL;

    @JsonProperty("SE")
    private String SE;

    @JsonProperty("BY1")
    private String BY1;

    @JsonProperty("BY2")
    private String BY2;

    @JsonProperty("BY3")
    private String BY3;

    @JsonProperty("BY4")
    private String BY4;

    @JsonProperty("BY5")
    private String BY5;

    public String getFPHXZ() {
        return FPHXZ;
    }

    public void setFPHXZ(String FPHXZ) {
        this.FPHXZ = FPHXZ;
    }

    public String getSPBM() {
        return SPBM;
    }

    public void setSPBM(String SPBM) {
        this.SPBM = SPBM;
    }

    public String getZXBM() {
        return ZXBM;
    }

    public void setZXBM(String ZXBM) {
        this.ZXBM = ZXBM;
    }

    public String getYHZCBS() {
        return YHZCBS;
    }

    public void setYHZCBS(String YHZCBS) {
        this.YHZCBS = YHZCBS;
    }

    public String getLSLBS() {
        return LSLBS;
    }

    public void setLSLBS(String LSLBS) {
        this.LSLBS = LSLBS;
    }

    public String getZZSTSGL() {
        return ZZSTSGL;
    }

    public void setZZSTSGL(String ZZSTSGL) {
        this.ZZSTSGL = ZZSTSGL;
    }

    public String getXMMC() {
        return XMMC;
    }

    public void setXMMC(String XMMC) {
        this.XMMC = XMMC;
    }

    public String getGGXH() {
        return GGXH;
    }

    public void setGGXH(String GGXH) {
        this.GGXH = GGXH;
    }

    public String getDW() {
        return DW;
    }

    public void setDW(String DW) {
        this.DW = DW;
    }

    public String getXMSL() {
        return XMSL;
    }

    public void setXMSL(String XMSL) {
        this.XMSL = XMSL;
    }

    public String getXMDJ() {
        return XMDJ;
    }

    public void setXMDJ(String XMDJ) {
        this.XMDJ = XMDJ;
    }

    public String getXMJE() {
        return XMJE;
    }

    public void setXMJE(String XMJE) {
        this.XMJE = XMJE;
    }

    public String getSL() {
        return SL;
    }

    public void setSL(String SL) {
        this.SL = SL;
    }

    public String getSE() {
        return SE;
    }

    public void setSE(String SE) {
        this.SE = SE;
    }

    public String getBY1() {
        return BY1;
    }

    public void setBY1(String BY1) {
        this.BY1 = BY1;
    }

    public String getBY2() {
        return BY2;
    }

    public void setBY2(String BY2) {
        this.BY2 = BY2;
    }

    public String getBY3() {
        return BY3;
    }

    public void setBY3(String BY3) {
        this.BY3 = BY3;
    }

    public String getBY4() {
        return BY4;
    }

    public void setBY4(String BY4) {
        this.BY4 = BY4;
    }

    public String getBY5() {
        return BY5;
    }

    public void setBY5(String BY5) {
        this.BY5 = BY5;
    }
}
