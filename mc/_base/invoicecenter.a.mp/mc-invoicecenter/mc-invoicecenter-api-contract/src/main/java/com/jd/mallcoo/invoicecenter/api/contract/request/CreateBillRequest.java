package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseTrdRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.GoodsItemModel;
import com.jd.mallcoo.invoicecenter.api.contract.response.RealPropertyRentInfoDto;
import com.jd.mallcoo.invoicecenter.api.contract.response.SaleCompanyModel;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 17:33
 * @desc : 文件描述
 */
public class CreateBillRequest extends BaseTrdRequest {
    /**
     * 业务单号
     */
    @JsonProperty("OrderNo")
    public String OrderNo;

    /**
     * 购方纳税人识别号(非必填)
     */
    @JsonProperty("gfnsrsbh")
    public String gfnsrsbh;

    /**
     * 购方纳税人名称(必填)
     */
    @JsonProperty("gfmc")
    public String gfmc;

    /**
     * 购方银行名称帐号(非必填)
     */
    @JsonProperty("gfyhmczh")
    public String gfyhmczh;

    /**
     * 购方银行名称(非必填)
     */
    @JsonProperty("gfyhmc")
    public String gfyhmc;

    /**
     * 购方银行帐号(非必填)
     */
    @JsonProperty("gfyhzh")
    public String gfyhzh;

    /**
     * 购方地址电话(非必填)
     */
    @JsonProperty("gfdzdh")
    public String gfdzdh;

    /**
     * 价税金额合计(必填)
     */
    @JsonProperty("jehj")
    public double jehj;

    /**
     * 商品列表(必填)
     */
    @JsonProperty("spobjs")
    public List<GoodsItemModel> spobjs;

    /**
     * 购方电话(必填)
     */
    @JsonProperty("phone")
    public String phone;

    /**
     * 购方邮箱地址(非必填)
     */
    @JsonProperty("email")
    public String email;

    /**
     * 购方微信用户号(非必填)
     */
    @JsonProperty("wechat")
    public String wechat;

    /**
     * 开票人(非必填)
     */
    @JsonProperty("kpr")
    public String kpr;

    /**
     * 收款人(非必填)
     */
    @JsonProperty("skr")
    public String skr;

    /**
     * 复核人(非必填)
     */
    @JsonProperty("fhr")
    public String fhr;

    /**
     * 备注(非必填)
     */
    @JsonProperty("memo")
    public String memo;

    /**
     * 发票类型(必填 默认 00XX0200)
     */
    @JsonProperty("type")
    public String type = "00XX0200";

    /**
     * 是否开含税票(必填 默认不含税传0  要开含税票1)
     */
    @JsonProperty("taxType")
    public int taxType = 0;

    /**
     * 区分网点开票人 标识(需要反馈是必传)
     */
    @JsonProperty("kprId")
    public String kprId;

    /**
     * 开票成功需要推送的地址
     */
    @JsonProperty("sendUrl")
    public String sendUrl;

    /**
     * 销售方信息
     */
    @JsonProperty("SaleCompany")
    public SaleCompanyModel SaleCompany;

    /**
     * 开票备注
     */
    @JsonProperty("InvoiceDesc")
    public String InvoiceDesc;

    /**
     * 税收分类编码版本号
     */
    @JsonProperty("TaxVersion")
    public String TaxVersion;

    @JsonProperty("InvoiceType")
    public Integer InvoiceType;

    /**
     * 线下车场订单号
     */
    @JsonProperty("OfflineOrderNos")
    public List<String> OfflineOrderNos;

    /**
     * 猫酷车场订单号
     */
    @JsonProperty("McOrderNos")
    public List<String> McOrderNos;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    public String Mobile;

    /**
     * 订单时间
     */
    @JsonProperty("OrderTime")
    public LocalDateTime OrderTime;

    /**
     * 订单结束时间
     */
    @JsonProperty("OrderEndTime")
    public LocalDateTime OrderEndTime;

    /**
     * 照片
     */
    @JsonProperty("Photo")
    public String Photo;

    /**
     * 照片Base64
     */
    @JsonProperty("PhotoBase64")
    public String PhotoBase64;

    /**
     * 发票类型
     */
    @JsonProperty("InvoicingType")
    public Integer InvoicingType = 1;

    /**
     * 业务类型
     */
    @JsonProperty("BusinessType")
    public int BusinessType;

    /**
     * 不动产信息
     */
    public RealPropertyRentInfoDto realPropertyRentInfo;
}
