package com.jd.mallcoo.open.api.web.model.message;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.math.BigDecimal;
import java.util.Date;

/**
 * 消费积分变更参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ConsumeChangeScoreParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 消费时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("TradeTime")
    private Date tradeTime;

    /**
     * 消费金额
     */
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 该商户在猫酷系统中的唯一编号（与CrmShopID、DevShopID任其选一必填）
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * 该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 当前积分
     */
    @JsonProperty("CurScore")
    private BigDecimal curScore;

    /**
     * 变动积分
     */
    @JsonProperty("ChangeScore")
    private BigDecimal changeScore;

    /**
     * 变更备注
     */
    @JsonProperty("ChangeRemark")
    private String changeRemark;

    /**
     * 商店名称
     */
    @JsonProperty("ShopName")
    private String shopName;

}
