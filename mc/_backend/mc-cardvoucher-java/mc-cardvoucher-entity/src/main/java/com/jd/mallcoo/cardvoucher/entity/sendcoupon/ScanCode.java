package com.jd.mallcoo.cardvoucher.entity.sendcoupon;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 扫码信息表
 */
@Data
@TableName("ScanCode")
public class ScanCode {

    /**
     * 扫码ID
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 发券ID
     */
    @TableField("SendCouponInfoID")
    private String sendCouponInfoID;

    /**
     * 小票二维码详情ID
     */
    @TableField("SmallTicketQrCodeInfoID")
    private String smallTicketQrCodeInfoID;

    /**
     * 扫描用户ID
     */
    @TableField("UID")
    private long uiD;

    /**
     * 微信OpenID
     */
    @TableField("WXOpenID")
    private String wxOpenID;

    /**
     * 扫码时间
     */
    @TableField("ScanCodeTime")
    private LocalDateTime scanCodeTime;

    /**
     * 默认构造函数
     */
    public ScanCode() {
        this.scanCodeTime = LocalDateTime.now();
    }
}