package com.jd.mallcoo.invoicecenter.mp.contract.response;

/**
 * @author : penghaiqing3
 * @date : 2023/8/15 11:53
 * @desc : 文件描述
 */
public class InvoiceProjectDto {
    /**
     * 商品名称 (必填)
     */
    private String spmc;

    /**
     * 商品数量
     */
    private int sl;

    /**
     * 单价
     */
    private double dj;

    /**
     * 金额 (必填)
     */
    private double je;

    /**
     * 税率 (必填)
     */
    private double slv;

    /**
     * 税额
     */
    private double se;

    public String getSpmc() {
        return spmc;
    }

    public void setSpmc(String spmc) {
        this.spmc = spmc;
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

    public double getSe() {
        return se;
    }

    public void setSe(double se) {
        this.se = se;
    }
}
