package com.jd.mallcoo.open.api.web.model.customization.user;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.math.BigDecimal;

/**
 * 会员卡信息模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMemberCardInfoModel {
    /**
     * 会员卡ID
     */
    private Long memberCardID;

    /**
     * 会员卡号
     */
    private String mallCardNo;

    /**
     * 会员卡名称
     */
    private String cardName;

    /**
     * 会员卡等级
     */
    private String cardLevel;

    /**
     * 会员卡等级ID
     */
    private Long cardLevelID;

    /**
     * 折扣率
     */
    private BigDecimal discountRate;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员姓名
     */
    private String memberName;

    /**
     * 会员状态
     */
    private Integer status;
}
