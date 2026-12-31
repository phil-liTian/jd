package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

/**
 * 券模板表实体
 * 主键类型从 IAutoIncr 变更为 "IEntity"，为了兼容有线上业务的投放接口还是用老的，并没有使用新版投放接口
 */
@Data
@TableName("CouponRule")
public class CouponRule {

    /**
     * 卡券模板ID（主键）
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 卡券模板编号（券中心）
     */
    @TableField("RuleNo")
    private String ruleNo;

    /**
     * 券模块的券模板ID
     */
    @TableField("PlatformID")
    private long platformID;

    /**
     * 卡券模板编号（各券模块自己的编号）
     */
    @TableField("PlatformRuleNo")
    private String platformRuleNo;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 集团ID（集团券有值）
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 商户ID（商户券有值）
     */
    @Deprecated
    @TableField("ShopID")
    private long shopID;

    /**
     * 券名称(标题)【临时】
     */
    @TableField("Name")
    private String name;

    /**
     * 副标题【临时】
     */
    @TableField("Subtitle")
    private String subtitle;

    /**
     * 券平台类别【猫酷券 = 1】
     */
    @TableField("PlatformType")
    private int platformType;

    /**
     * 卡券类型【临时】
     * 枚举类型 CardVoucherType 转换为 int
     */
    @TableField("`Type`")
    private int type;

    /**
     * 券所属层级
     */
    @TableField("LevelType")
    @Deprecated
    private int levelType;

    /**
     * 券层级创建类别
     */
    @TableField("CreateLevelType")
    private int createLevelType;
}