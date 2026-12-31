package com.jd.mallcoo.cardvoucher.entity.rule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 投放券管理实体【猫酷券结构备份】
 */
@Data
@TableName("PutInCouponManage")
public class PutInCouponManageBackup {

    /**
     * 投放券规则ID常量
     */
    public static final String PICMID = "PICMID";

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)常量
     */
    public static final String TPIID = "TPIID";

    /**
     * 投放券规则ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 卡券规则ID
     */
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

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
     * 库存总数(大于等于0)
     */
    @TableField("StoreCount")
    private int storeCount;

    /**
     * 剩余库存
     */
    @TableField("StoreOverGount")
    private int storeOverGount;

    /**
     * 撤销数量
     */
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
    public PutInCouponManageBackup() {
        this.state = 0;
    }
}
