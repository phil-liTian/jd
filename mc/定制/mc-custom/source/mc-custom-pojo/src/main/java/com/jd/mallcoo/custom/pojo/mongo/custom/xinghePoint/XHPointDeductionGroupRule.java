package com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 星河集团 积分抵现 集团规则
 */
@Document(collection = "XHPointDeductionGroupRule")
public class XHPointDeductionGroupRule extends BaseEntity {

    //
    // 摘要:
    //     集团ID
    @Field(value = "GroupID")
    private long groupID;

    /// <summary>
    /// 整单折扣比率
    /// </summary>
    @Field(value = "OrderDeductionRatio")
    private double orderDeductionRatio;

    /// <summary>
    /// 最低订单金额
    /// </summary>
    @Field(value = "MinOrderAmount")
    private double minOrderAmount;

    /// <summary>
    /// 等级规则
    /// </summary>
    @Field(value = "GroupCardRules")
    private List<PointDeductionGroupCardRuleModel> groupCardRules;


    public long getGroupID() {
        return groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public double getOrderDeductionRatio() {
        return orderDeductionRatio;
    }

    public void setOrderDeductionRatio(double orderDeductionRatio) {
        this.orderDeductionRatio = orderDeductionRatio;
    }

    public double getMinOrderAmount() {
        return minOrderAmount;
    }

    public void setMinOrderAmount(double minOrderAmount) {
        this.minOrderAmount = minOrderAmount;
    }

    public List<PointDeductionGroupCardRuleModel> getGroupCardRules() {
        return groupCardRules;
    }

    public void setGroupCardRules(List<PointDeductionGroupCardRuleModel> groupCardRules) {
        this.groupCardRules = groupCardRules;
    }
}
