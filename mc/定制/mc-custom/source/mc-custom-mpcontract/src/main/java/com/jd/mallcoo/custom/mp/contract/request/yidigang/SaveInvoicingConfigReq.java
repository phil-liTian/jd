package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

public class SaveInvoicingConfigReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "是否支持开票")
    private Boolean support;

    @ApiModelProperty(value = "商品分类编码")
    @NotBlank(message = "商品分类编码不能为空")
    private String goodsClassCode;

    @ApiModelProperty(value = "商品编码")
    @NotNull(message = "商品编码不能为空")
    private Long goodsCode;

    @ApiModelProperty(value = "商品名称")
    @NotBlank(message = "商品名称不能为空")
    private String goodsName;

    @ApiModelProperty(value = "税率")
    @NotNull(message = "税率不能为空")
    private Integer rate;

    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
        if (rate < 0){
            return "税率不能小于0";
        }
        return null;
    }

    public Boolean getSupport() {
        return support;
    }

    public void setSupport(Boolean support) {
        this.support = support;
    }

    public String getGoodsClassCode() {
        return goodsClassCode;
    }

    public void setGoodsClassCode(String goodsClassCode) {
        this.goodsClassCode = goodsClassCode;
    }

    public Long getGoodsCode() {
        return goodsCode;
    }

    public void setGoodsCode(Long goodsCode) {
        this.goodsCode = goodsCode;
    }

    public String getGoodsName() {
        return goodsName;
    }

    public void setGoodsName(String goodsName) {
        this.goodsName = goodsName;
    }

    public Integer getRate() {
        return rate;
    }

    public void setRate(Integer rate) {
        this.rate = rate;
    }
}
