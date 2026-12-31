package com.jd.mallcoo.custom.contract.dto.jinguanghua;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author lp
 * @date 2022-09-09
 */
public class CardExpirationNoticeRequest extends BaseMallIDRequest
{
     @ApiModelProperty(value = "交易列表",name = "TradeList")
     @JsonProperty(value = "TradeList")
     private List<TradeModel> tradeList;

    public List<TradeModel> getTradeList() {
        return tradeList;
    }

    public void setTradeList(List<TradeModel> tradeList) {
        this.tradeList = tradeList;
    }

    public static class TradeModel{

        @ApiModelProperty(value = "会员卡号",name = "MemberCardNo")
        @JsonProperty(value = "MemberCardNo")
        private String memberCardNo;

        @ApiModelProperty(value = "猫酷方唯一订单编号",name = "TradeNo")
        @JsonProperty(value = "TradeNo")
        private String tradeNo;

        @ApiModelProperty(value = "储值卡号",name = "StoreCardNo")
        @JsonProperty(value = "StoreCardNo")
        private String storeCardNo;

        public String getMemberCardNo() {
            return memberCardNo;
        }

        public void setMemberCardNo(String memberCardNo) {
            this.memberCardNo = memberCardNo;
        }

        public String getTradeNo() {
            return tradeNo;
        }

        public void setTradeNo(String tradeNo) {
            this.tradeNo = tradeNo;
        }

        public String getStoreCardNo() {
            return storeCardNo;
        }

        public void setStoreCardNo(String storeCardNo) {
            this.storeCardNo = storeCardNo;
        }
    }
}
