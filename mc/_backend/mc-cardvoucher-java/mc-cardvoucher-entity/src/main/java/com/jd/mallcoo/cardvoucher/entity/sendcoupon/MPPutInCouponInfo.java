package com.jd.mallcoo.cardvoucher.entity.sendcoupon;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

/**
 * 后台发券详情表
 */
@Data
@TableName("MPPutInCouponInfo")
public class MPPutInCouponInfo {

    /**
     * 后台发券详情ID
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField(value = "MallID",exist = false)
    private long mallID;

    /**
     * 组织架构节点Id
     */
    @TableField(value = "NodeID")
    private long nodeID;

    /**
     * 后台发券模板ID
     */
    @TableField("MPPICRID")
    private long mpPutInCouponRuleID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 手机号码
     */
    @TableField("PhoneNumber")
    private String phoneNumber;

    /**
     * 会员卡号
     */
    @TableField("CardNumber")
    private String cardNumber;

    /**
     * 昵称
     */
    @TableField("NickName")
    private String nickName;

    /**
     * 是否启用（当判断数据有问题时(重复、无效)则状态改为false，当值为false时代表check失败不会发送券）
     */
    @TableField("IsEnable")
    private Boolean isEnable;

    /**
     * 是否已经发送
     */
    @TableField("IsSend")
    private Boolean isSend;

    /**
     * 是否成功
     */
    @TableField("IsSuccess")
    private Boolean isSuccess;

    /**
     * 描述（重复用户、无效用户）
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 券ID
     */
    @TableField("CVIID")
    private long cardVoucherInfoID;

    /**
     * 券模板ID
     */
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 排序（MySQL 8 保留字，需反引号）
     */
    @TableField("`Rank`")
    private int rank;

    /**
     * 默认构造函数
     */
    public MPPutInCouponInfo() {
        this.rank = 1;
    }

    public MPPutInCouponInfo(Long mallID, Long mpPutInCouponRuleID) {
        this.mallID = mallID;
        this.mpPutInCouponRuleID = mpPutInCouponRuleID;
    }
}