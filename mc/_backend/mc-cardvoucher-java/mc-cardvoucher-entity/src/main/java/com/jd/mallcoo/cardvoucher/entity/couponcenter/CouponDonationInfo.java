package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.enums.State;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券转赠记录信息表
 */
@Data
@TableName("CouponDonationInfo")
public class CouponDonationInfo {

    /**
     * 主键ID
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 转赠标识号（全表唯一，GUID）
     */
    @TableField("DonationNo")
    private String donationNo;

    /**
     * 节点ID
     */
    @TableField("NodeID")
    private Long nodeId;

    /**
     * 商场ID
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 券模板ID[CardVoucherInfo.CVRID]
     */
    @TableField("CVRID")
    private long cvrid;

    /**
     * 券ID[CardVoucherInfo.ID]
     */
    @TableField("CVIID")
    private long cviid;

    /**
     * 卡券类型[CardVoucherInfo.Type]
     */
    @TableField("Type")
    private int type;

    /**
     * 赠与人UID
     */
    @TableField("BestowUserID")
    private long bestowUserID;

    /**
     * 赠与人姓名[CardVoucherInfo.UserName]
     */
    @TableField("BestowName")
    private String bestowName;

    /**
     * 赠与人手机号[CardVoucherInfo.Mobile]
     */
    @TableField("BestowMobile")
    private String bestowMobile;

    /**
     * 受赠人UID
     */
    @TableField("AcceptUserID")
    private long acceptUserID;

    /**
     * 受赠人姓名
     */
    @TableField("AcceptName")
    private String acceptName;

    /**
     * 受赠人手机号
     */
    @TableField("AcceptMobile")
    private String acceptMobile;

    /**
     * 受赠领取时间
     */
    @TableField("AcceptTime")
    private LocalDateTime acceptTime;

    /**
     * 转赠状态
     */
    @TableField("DonationState")
    private int donationState;

    /**
     * 券平台类别（1：猫酷券）
     */
    @TableField("PlatformType")
    private int platformType;

    /**
     * 集团ID【集团券有值】
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【集团券有值】
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField("GroupRuleID")
    private long groupRuleID;

    /**
     * 券所属层级
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField("LevelType")
    private int levelType;

    /**
     * 券层级创建类别【冗余券】
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField("CreateLevelType")
    private int createLevelType;

    /**
     * 状态
     */
    @TableField("State")
    private int state;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 构造函数
     */
    public CouponDonationInfo() {
        this.state = State.Normal.getCode();
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }
}