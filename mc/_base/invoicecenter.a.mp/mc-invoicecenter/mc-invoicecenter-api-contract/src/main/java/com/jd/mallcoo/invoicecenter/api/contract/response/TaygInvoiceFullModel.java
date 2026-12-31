package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonIdentityInfo;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.annotation.ObjectIdGenerators;

import java.math.BigDecimal;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 14:00
 * @desc : 天安云谷开票明细
 */
public class TaygInvoiceFullModel
{
    @JsonProperty("REQUEST_COMMON_FPKJ")
    public TaygInvoiceModel REQUEST_COMMON_FPKJ;

    public static class TaygInvoiceModel {
        @JsonProperty("FPQQLSH")
        private String fpqqlsh;

        @JsonProperty("BMB_BBH")
        private String bmbBbh;

        @JsonProperty("ZSFS")
        private String zsfs;

        @JsonProperty("KPLX")
        private String kplx;

        @JsonProperty("XSF_NSRSBH")
        private String xsfNsrsbh;

        @JsonProperty("XSF_MC")
        private String xsfMc;

        @JsonProperty("XSF_DZDH")
        private String xsfDzdh;

        @JsonProperty("XSF_YHZH")
        private String xsfYhzh;

        @JsonProperty("GMF_NSRSBH")
        private String gmfNsrsbh;

        @JsonProperty("GMF_MC")
        private String gmfMc;

        @JsonProperty("GMF_DZDH")
        private String gmfDzdh;

        @JsonProperty("GMF_YHZH")
        private String gmfYhzh;

        @JsonProperty("GMF_SJH")
        private String gmfSjh;

        @JsonProperty("GMF_DZYX")
        private String gmfDzyx;

        @JsonProperty("FPT_ZH")
        private String fptZh;

        @JsonProperty("WX_OPENID")
        private String wxOpenid;

        @JsonProperty("KPR")
        private String kpr;

        @JsonProperty("SKR")
        private String skr;

        @JsonProperty("FHR")
        private String fhr;

        @JsonProperty("YFP_DM")
        private String yfpDm;

        @JsonProperty("YFP_HM")
        private String yfpHm;

        @JsonProperty("JSHJ")
        private BigDecimal jshj;

        @JsonProperty("HJJE")
        private String hjje;

        @JsonProperty("HJSE")
        private String hjse;

        @JsonProperty("KCE")
        private String kce;

        @JsonProperty("BZ")
        private String bz;

        @JsonProperty("HYLX")
        private String hylx;

        @JsonProperty("BY1")
        private String by1;

        @JsonProperty("BY2")
        private String by2;

        @JsonProperty("BY3")
        private String by3;

        @JsonProperty("BY4")
        private String by4;

        @JsonProperty("BY5")
        private String by5;

        @JsonProperty("BY6")
        private String by6;

        @JsonProperty("BY7")
        private String by7;

        @JsonProperty("BY8")
        private String by8;

        @JsonProperty("BY9")
        private String by9;

        @JsonProperty("BY10")
        private String by10;

        @JsonProperty("COMMON_FPKJ_XMXXS")
        private CommonFpkjXmxxs commonFpkjXmxxs;




        public String getFpqqlsh() {
            return fpqqlsh;
        }

        public void setFpqqlsh(String fpqqlsh) {
            this.fpqqlsh = fpqqlsh;
        }

        public String getBmbBbh() {
            return bmbBbh;
        }

        public void setBmbBbh(String bmbBbh) {
            this.bmbBbh = bmbBbh;
        }

        public String getZsfs() {
            return zsfs;
        }

        public void setZsfs(String zsfs) {
            this.zsfs = zsfs;
        }

        public String getKplx() {
            return kplx;
        }

        public void setKplx(String kplx) {
            this.kplx = kplx;
        }

        public String getXsfNsrsbh() {
            return xsfNsrsbh;
        }

        public void setXsfNsrsbh(String xsfNsrsbh) {
            this.xsfNsrsbh = xsfNsrsbh;
        }

        public String getXsfMc() {
            return xsfMc;
        }

        public void setXsfMc(String xsfMc) {
            this.xsfMc = xsfMc;
        }

        public String getXsfDzdh() {
            return xsfDzdh;
        }

        public void setXsfDzdh(String xsfDzdh) {
            this.xsfDzdh = xsfDzdh;
        }

        public String getXsfYhzh() {
            return xsfYhzh;
        }

        public void setXsfYhzh(String xsfYhzh) {
            this.xsfYhzh = xsfYhzh;
        }

        public String getGmfNsrsbh() {
            return gmfNsrsbh;
        }

        public void setGmfNsrsbh(String gmfNsrsbh) {
            this.gmfNsrsbh = gmfNsrsbh;
        }

        public String getGmfMc() {
            return gmfMc;
        }

        public void setGmfMc(String gmfMc) {
            this.gmfMc = gmfMc;
        }

        public String getGmfDzdh() {
            return gmfDzdh;
        }

        public void setGmfDzdh(String gmfDzdh) {
            this.gmfDzdh = gmfDzdh;
        }

        public String getGmfYhzh() {
            return gmfYhzh;
        }

        public void setGmfYhzh(String gmfYhzh) {
            this.gmfYhzh = gmfYhzh;
        }

        public String getGmfSjh() {
            return gmfSjh;
        }

        public void setGmfSjh(String gmfSjh) {
            this.gmfSjh = gmfSjh;
        }

        public String getGmfDzyx() {
            return gmfDzyx;
        }

        public void setGmfDzyx(String gmfDzyx) {
            this.gmfDzyx = gmfDzyx;
        }

        public String getFptZh() {
            return fptZh;
        }

        public void setFptZh(String fptZh) {
            this.fptZh = fptZh;
        }

        public String getWxOpenid() {
            return wxOpenid;
        }

        public void setWxOpenid(String wxOpenid) {
            this.wxOpenid = wxOpenid;
        }

        public String getKpr() {
            return kpr;
        }

        public void setKpr(String kpr) {
            this.kpr = kpr;
        }

        public String getSkr() {
            return skr;
        }

        public void setSkr(String skr) {
            this.skr = skr;
        }

        public String getFhr() {
            return fhr;
        }

        public void setFhr(String fhr) {
            this.fhr = fhr;
        }

        public String getYfpDm() {
            return yfpDm;
        }

        public void setYfpDm(String yfpDm) {
            this.yfpDm = yfpDm;
        }

        public String getYfpHm() {
            return yfpHm;
        }

        public void setYfpHm(String yfpHm) {
            this.yfpHm = yfpHm;
        }

        public BigDecimal getJshj() {
            return jshj;
        }

        public void setJshj(BigDecimal jshj) {
            this.jshj = jshj;
        }

        public String getHjje() {
            return hjje;
        }

        public void setHjje(String hjje) {
            this.hjje = hjje;
        }

        public String getHjse() {
            return hjse;
        }

        public void setHjse(String hjse) {
            this.hjse = hjse;
        }

        public String getKce() {
            return kce;
        }

        public void setKce(String kce) {
            this.kce = kce;
        }

        public String getBz() {
            return bz;
        }

        public void setBz(String bz) {
            this.bz = bz;
        }

        public String getHylx() {
            return hylx;
        }

        public void setHylx(String hylx) {
            this.hylx = hylx;
        }

        public String getBy1() {
            return by1;
        }

        public void setBy1(String by1) {
            this.by1 = by1;
        }

        public String getBy2() {
            return by2;
        }

        public void setBy2(String by2) {
            this.by2 = by2;
        }

        public String getBy3() {
            return by3;
        }

        public void setBy3(String by3) {
            this.by3 = by3;
        }

        public String getBy4() {
            return by4;
        }

        public void setBy4(String by4) {
            this.by4 = by4;
        }

        public String getBy5() {
            return by5;
        }

        public void setBy5(String by5) {
            this.by5 = by5;
        }

        public String getBy6() {
            return by6;
        }

        public void setBy6(String by6) {
            this.by6 = by6;
        }

        public String getBy7() {
            return by7;
        }

        public void setBy7(String by7) {
            this.by7 = by7;
        }

        public String getBy8() {
            return by8;
        }

        public void setBy8(String by8) {
            this.by8 = by8;
        }

        public String getBy9() {
            return by9;
        }

        public void setBy9(String by9) {
            this.by9 = by9;
        }

        public String getBy10() {
            return by10;
        }

        public void setBy10(String by10) {
            this.by10 = by10;
        }

        public CommonFpkjXmxxs getCommonFpkjXmxxs() {
            return commonFpkjXmxxs;
        }

        public void setCommonFpkjXmxxs(CommonFpkjXmxxs commonFpkjXmxxs) {
            this.commonFpkjXmxxs = commonFpkjXmxxs;
        }
    }

    public static class CommonFpkjXmxxs {
        @JsonProperty("COMMON_FPKJ_XMXX")
        private List<TaygInvoiceItemModel> commonFpkjXmxx;

        public List<TaygInvoiceItemModel> getCommonFpkjXmxx() {
            return commonFpkjXmxx;
        }

        public void setCommonFpkjXmxx(List<TaygInvoiceItemModel> commonFpkjXmxx) {
            this.commonFpkjXmxx = commonFpkjXmxx;
        }
    }
}


