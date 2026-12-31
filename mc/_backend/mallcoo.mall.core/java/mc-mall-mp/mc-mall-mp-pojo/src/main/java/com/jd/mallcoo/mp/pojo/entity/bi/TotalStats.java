package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员统计
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class TotalStats extends BaseBiEntity {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 会员总数
     */
    @Field("MemberCount")
    private Long memberCount;

    /**
     * 当前年份会员数
     */
    @Field("MemberCountCurrentYear")
    private Long memberCountCurrentYear;

    /**
     * 总用户数
     */
    @Field("UserCount")
    private Long userCount;

    /**
     * 当年总用户数
     */
    @Field("UserCountCurrentYear")
    private Long userCountCurrentYear;

    /**
     * 本年发券数
     */
    @Field("CardVoucherRecieveCountCurrentYear")
    private Long cardVoucherRecieveCountCurrentYear;

    /**
     * 本年发券核券数
     */
    @Field("CardVoucherVerificateCountCurrentYear")
    private Long cardVoucherVerificateCountCurrentYear;
}
