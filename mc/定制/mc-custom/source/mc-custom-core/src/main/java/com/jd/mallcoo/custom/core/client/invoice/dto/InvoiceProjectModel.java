package com.jd.mallcoo.custom.core.client.invoice.dto;

public class InvoiceProjectModel {
    public InvoiceProjectModel(){
    }
    
    public InvoiceProjectModel(String spmc, long spbm, String flbm, int sl, double dj, double je, double slv) {
        this.spmc = spmc;
        this.spbm = spbm;
        this.flbm = flbm;
        this.sl = sl;
        this.dj = dj;
        this.je = je;
        this.slv = slv;
    }
    public InvoiceProjectModel(String spmc, String spbm2, String flbm, int sl, double dj, double je, double slv) {
        this.spmc = spmc;
        this.spbm2 = spbm2;
        this.flbm = flbm;
        this.sl = sl;
        this.dj = dj;
        this.je = je;
        this.slv = slv;
    }
    public InvoiceProjectModel(int sl, double je) {
        this.sl = sl;
        this.dj = 0;
        this.je = je;
        this.slv = 0;
    }
    /**
     * （商品名称）【必填】
     */
    public String spmc;
    /**
     * 商品编码
     */
    public long spbm;
    public String spbm2;

    /**
     * 分类编码
     */
    public String flbm;
    /**
     * （规格型号）
     */
    public String ggxh;
    /**
     * （商品单位，如：件/个）
     */
    public String dw;
    /**
     * l(商品数量)
     */
    public int sl;
    /**
     * (单价)
     */
    public double dj;
    /**
     * (金额)【必填】
     */
    public double je;
    /**
     * (税率)【必填】
     */
    public double slv;
    /**
     * (税额)
     */
    public double se;
}
