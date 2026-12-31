package com.jd.mallcoo.custom.contract.dto.pj;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 磐基-函云 街区销售上报配置
 * 对应商场扩展配置 PJ_HY_BlockSaleConfig，格式为 街区ID -> 配置 的JSON，例如：
 * {"1":{"CashDeskNo":"920","SaleChannel":"2"},"2":{"CashDeskNo":"030","SaleChannel":"3"},
 *  "3":{"CashDeskNo":"920","SaleChannel":"4"},"4":{"CashDeskNo":"030","SaleChannel":"5"}}
 * 商户无街区或街区未配置时不做兜底，收款台与门店ID直接传空
 *
 * @author liupeng
 */
public class PJBlockSaleConfig {

    /**
     * 收款台 CASHDESK_NO
     */
    @JsonProperty("CashDeskNo")
    private String cashDeskNo;

    /**
     * 门店ID SALE_CHANNEL
     */
    @JsonProperty("SaleChannel")
    private String saleChannel;

    public String getCashDeskNo() {
        return cashDeskNo;
    }

    public void setCashDeskNo(String cashDeskNo) {
        this.cashDeskNo = cashDeskNo;
    }

    public String getSaleChannel() {
        return saleChannel;
    }

    public void setSaleChannel(String saleChannel) {
        this.saleChannel = saleChannel;
    }
}
