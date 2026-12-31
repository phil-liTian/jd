package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:19
 * @desc : 文件描述
 */
public class InvoiceProject {
    /**
     * 商品名称 (必填)
     */
    @Field("spmc")
    private String spmc;

    /**
     * 商品编码 (19位编码)
     */
    @Field("spbm")
    private long spbm;

    /**
     * 商品编码 (非19位编码)
     */
    @Field("spbm2")
    private String spbm2;

    /**
     * 分类编码
     */
    @Field("flbm")
    private String flbm;

    /**
     * 规格型号
     */
    @Field("ggxh")
    private String ggxh;

    /**
     * 商品单位，如：件/个
     */
    @Field("dw")
    private String dw;

    /**
     * 商品数量
     */
    @Field("sl")
    private int sl;

    /**
     * 单价
     */
    @Field("dj")
    private double dj;

    /**
     * 金额 (必填)
     */
    @Field("je")
    private double je;

    /**
     * 税率 (必填)
     */
    @Field("slv")
    private double slv;

    /**
     * 增值税税率 (必填,不开具该类型发票传入0)
     */
    @Field("zzslv")
    private double zzslv = 0;

    /**
     * 税额
     */
    @Field("se")
    private double se;

    public String getSpmc() {
        return spmc;
    }

    public void setSpmc(String spmc) {
        this.spmc = spmc;
    }

    public long getSpbm() {
        return spbm;
    }

    public void setSpbm(long spbm) {
        this.spbm = spbm;
    }

    public String getSpbm2() {
        return spbm2;
    }

    public void setSpbm2(String spbm2) {
        this.spbm2 = spbm2;
    }

    public String getFlbm() {
        return flbm;
    }

    public void setFlbm(String flbm) {
        this.flbm = flbm;
    }

    public String getGgxh() {
        return ggxh;
    }

    public void setGgxh(String ggxh) {
        this.ggxh = ggxh;
    }

    public String getDw() {
        return dw;
    }

    public void setDw(String dw) {
        this.dw = dw;
    }

    public int getSl() {
        return sl;
    }

    public void setSl(int sl) {
        this.sl = sl;
    }

    public double getDj() {
        return dj;
    }

    public void setDj(double dj) {
        this.dj = dj;
    }

    public double getJe() {
        return je;
    }

    public void setJe(double je) {
        this.je = je;
    }

    public double getSlv() {
        return slv;
    }

    public void setSlv(double slv) {
        this.slv = slv;
    }

    public double getZzslv() {
        return zzslv;
    }

    public void setZzslv(double zzslv) {
        this.zzslv = zzslv;
    }

    public double getSe() {
        return se;
    }

    public void setSe(double se) {
        this.se = se;
    }
}
