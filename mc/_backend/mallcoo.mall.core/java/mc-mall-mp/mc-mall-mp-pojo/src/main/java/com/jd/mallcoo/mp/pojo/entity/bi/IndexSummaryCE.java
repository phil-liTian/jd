package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 指标汇总实体
 * 对应 .NET: IndexSummary_CE
 *
 * @author mallcoo
 */
@Data
@Document(collection = "IndexSummary_CE")
public class IndexSummaryCE implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    private String id;

    @Field("MallID")
    private Long mallID;

    @Field("IndexType")
    private Integer indexType;

    @Field("IndexValue")
    private String indexValue;

    @Field("IndexDate")
    private String indexDate;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // ==================== 统计字段 ====================

    /**
     * 上线至今-净关注用户数(新)
     */
    @Field("TillNow_WXCount")
    private Integer tillNowWXCount;

    /**
     * 本年-新增粉丝数
     */
    @Field("ThisYear_FollowCount")
    private Integer thisYearFollowCount;

    /**
     * 上线至今-新增会员数
     */
    @Field("TillNow_MemberCount")
    private Long tillNowMemberCount;

    /**
     * 本年-新增会员数
     */
    @Field("ThisYear_MemberCount")
    private Long thisYearMemberCount;

    /**
     * 本年-会员增加积分数
     */
    @Field("ThisYear_AddBonus")
    private Long thisYearAddBonus;

    /**
     * 本年-会员使用积分数
     */
    @Field("ThisYear_UseBonus")
    private Long thisYearUseBonus;

    /**
     * 本年-券领取数
     */
    @Field("ThisYear_RecieveCount")
    private Integer thisYearRecieveCount;

    /**
     * 本年-券核销数
     */
    @Field("ThisYear_VerificateCount")
    private Integer thisYearVerificateCount;

    /**
     * 本年-券核销率
     */
    @Field("ThisYear_VerificateRate")
    private BigDecimal thisYearVerificateRate;

    /**
     * 本年-团购购买笔数
     */
    @Field("ThisYear_SaleCount")
    private Integer thisYearSaleCount;

    /**
     * 本年-团购购买金额
     */
    @Field("ThisYear_SaleAmount")
    private BigDecimal thisYearSaleAmount;

    /**
     * 本年-停车缴费成功笔数
     */
    @Field("ThisYear_AmontTimes")
    private Integer thisYearAmontTimes;

    /**
     * 本年-实缴停车费金额
     */
    @Field("ThisYear_OrderPrice")
    private BigDecimal thisYearOrderPrice;

    /**
     * 本年-积分兑换使用积分数
     */
    @Field("ThisYear_GiftBonus")
    private Long thisYearGiftBonus;

    /**
     * 本年-线上礼品兑换笔数
     */
    @Field("ThisYear_GiftNumber")
    private Long thisYearGiftNumber;
}
