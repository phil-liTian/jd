package com.jd.mallcoo.cardvoucher.entity.rule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.enums.State;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 投放券管理实体【券中心投放表实体】
 */
@Data
@TableName("PutInCouponManage")
public class PutInCouponManage {

    /**
     * 投放券模板ID
     */
    public static final String PICMID = "PICMID";

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)
     */
    public static final String TPIID = "TPIID";

    /**
     * 投放券模板ID
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 卡券模板ID
     */
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券模板ID（券中心的卡券模板ID）
     */
    @TableField("CouponCenterRuleID")
    private long couponCenterRuleID;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;

    /**
     * 节点ID
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 商场ID【商场投放有值】【已废弃】
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 商场名【商场投放有值】【已废弃】
     */
    @Deprecated
    @TableField("MallName")
    private String mallName;

    /**
     * 投放渠道ID
     */
    @TableField("PICID")
    private long putInChannelID;

    /**
     * 投放渠道编号
     */
    @TableField("PutInChannelNo")
    private String putInChannelNo;

    /**
     * 投放渠道名称
     */
    @TableField("PutInChannelName")
    private String putInChannelName;

    /**
     * 库存总数(大于等于0)【已废弃】
     */
    @Deprecated
    @TableField("StoreCount")
    private int storeCount;

    /**
     * 剩余库存【已废弃】
     */
    @Deprecated
    @TableField("StoreOverGount")
    private int storeOverGount;

    /**
     * 撤销数量【已废弃】
     */
    @Deprecated
    @TableField("CancelCount")
    private int cancelCount;

    /**
     * 第三方ID
     */
    @TableField("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方名称
     */
    @TableField("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)
     */
    @TableField("TPIID")
    private String thirdPartyItemID;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @TableField("EPMaxGet")
    private int epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    @TableField("IsEPMaxGetInfinite")
    private boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @TableField("EDMaxGet")
    private int edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    @TableField("IsEDMaxGetInfinite")
    private boolean isEDMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    @TableField("EPEDMaxGet")
    private int epedMaxGet;

    /**
     * 是否开启每人每日无限领取（加"?"是为了兼容老的数据和操作）
     */
    @TableField("IsEPEDMaxGetInfinite")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 券平台类别（猫酷券、微信券、……）
     */
    @TableField("PlatformType")
    private int platformType;

    /**
     * 集团ID【集团券投放有值】【已废弃】
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【集团券分配至商场投放有值】【已废弃】
     */
    @Deprecated
    @TableField("GroupRuleID")
    private long groupRuleID;

    /**
     * 券所属层级【冗余券模板】【已废弃】
     */
    @Deprecated
    @TableField("LevelType")
    private int levelType;

    /**
     * 券层级创建类别【冗余券模板】【已废弃】
     */
    @Deprecated
    @TableField("CreateLevelType")
    private int createLevelType;

    /**
     * 券投放主体类型【已废弃】
     */
    @Deprecated
    @TableField("PutInLevelType")
    private int putInLevelType;

    /**
     * 商户ID（商户券有值）【已废弃】
     */
    @Deprecated
    @TableField("ShopID")
    private long shopID;

    /**
     * 商户券模板ID【商户券赠与商场投放有值】【已废弃】
     */
    @Deprecated
    @TableField("ShopRuleID")
    private long shopRuleID;

    /**
     * 创建人ID
     */
    @TableField("CreateID")
    private long createID;

    /**
     * 创建人名称
     */
    @TableField("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID[后台用户]
     */
    @TableField("UpdateID")
    private long updateID;

    /**
     * 最后修改人名称[后台用户]
     */
    @TableField("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 状态
     */
    @TableField("State")
    private int state;

    /**
     * 默认构造函数
     */
    public PutInCouponManage() {
        this.state = State.Normal.getCode();
    }
}
