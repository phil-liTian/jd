package com.jd.paas.custom.pojo.mongo.point;

import com.jd.paas.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 积分抵现 抵扣统计表
 * 用户当前卡级抵扣统计 次数
 * 商户抵扣统计 金额
 */
@Document(collection = "IntegralDeductionStatistics")
public class IntegralDeductionStatistics extends BaseStringEntity {

    @Field("MallID")
    private Long mallID;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    @Field("GroupID")
    private Long groupID;

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }

    /**
     * 统计类型: USER-用户统计, SHOP-店铺统计
     */
    @Field("Type")
    private String type;

    /**
     * 统计目标ID(用户ID或店铺ID)
     */
    @Field("TargetId")
    private Long targetId;

    /**
     * 统计年份
     */
    @Field("StatYear")
    private Integer statYear;

    /**
     * 统计月份(店铺统计必填，用户统计可选)
     */
    @Field("StatMonth")
    private Integer statMonth;

    // 统计数据
    /**
     * 抵扣次数(用户统计)
     */
    @Field("DeductionTimes")
    private int deductionTimes;

    /**
     * 抵扣金额(店铺统计)
     * 单位：分
     */
    @Field("DeductionAmount")
    private long deductionAmount;


    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long targetId) {
        this.targetId = targetId;
    }

    public Integer getStatYear() {
        return statYear;
    }

    public void setStatYear(Integer statYear) {
        this.statYear = statYear;
    }

    public Integer getStatMonth() {
        return statMonth;
    }

    public void setStatMonth(Integer statMonth) {
        this.statMonth = statMonth;
    }

    public int getDeductionTimes() {
        return deductionTimes;
    }

    public void setDeductionTimes(int deductionTimes) {
        this.deductionTimes = deductionTimes;
    }

    public long getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(long deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

}
