package com.jd.mallcoo.cardvoucher.entity.sendcoupon;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 发券信息表(猫管家发券)
 */
@Data
@TableName("SendCouponInfo")
public class SendCouponInfo {

    /**
     * 发券ID常量
     */
    public static final String SCIID = "SCIID";

    /**
     * 发券ID
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 投放券模板ID
     */
    @TableField("PICMID")
    private long putInCouponManageID;

    /**
     * 投放渠道ID
     */
    @TableField("PICID")
    private long putInChannelID;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 微信带参二维码唯一ID
     */
    @TableField("QrID")
    private String qrID;

    /**
     * 微信带参二维码内容
     */
    @TableField("QrString")
    private String qrString;

    /**
     * 扫码状态
     */
    @TableField("ScanCodeState")
    private int scanCodeState;

    /**
     * 卡券ID
     */
    @TableField("CVIID")
    private long cardVoucherInfoID;

    /**
     * 领取用户ID
     */
    @TableField("ReceiveUserID")
    private long receiveUserID;

    /**
     * 领取状态
     */
    @TableField("ReceiveState")
    private int receiveState;

    /**
     * 领取时间
     */
    @TableField("ReceiveTime")
    private LocalDateTime receiveTime;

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
     * 默认构造函数
     */
    public SendCouponInfo() {
        this.scanCodeState = 0;
        this.receiveState = 0;
        this.createTime = LocalDateTime.now();
    }
}