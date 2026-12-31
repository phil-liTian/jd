package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券码导出任务明细表
 * 每行对应一张待发券码；TPIID = 明细自增主键 id。
 * 数据库: Coupon_Ext.CouponCodeExportDetail
 */
@Data
@TableName("CouponCodeExportDetail")
public class CouponCodeExportDetail {

    /**
     * 主键（发券时作为二级渠道 TPIID）
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 券码导出任务ID（=一批 ThirdPartyID）
     */
    @TableField("TaskID")
    private long taskID;

    /**
     * 三级渠道ID（UUID去掉字符）
     */
    @TableField("BusinessID")
    private String businessID;

    /**
     * 四级渠道ID（UUID去掉字符，全表唯一，保证发券幂等）
     */
    @TableField("TraceID")
    private String traceID;

    /**
     * 发券成功后写入券码
     */
    @TableField("VCode")
    private String vCode;

    /**
     * 明细状态（CouponCodeExportDetailState：未发送0/发送成功1/发送失败2）
     */
    @TableField("SendState")
    private int sendState;

    /**
     * 已重试次数（≤3，超过报废）
     */
    @TableField("RetryCount")
    private int retryCount;

    /**
     * 最后一次失败原因
     */
    @TableField("FailReason")
    private String failReason;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 默认构造函数
     */
    public CouponCodeExportDetail() {
        this.createTime = LocalDateTime.now();
    }
}
