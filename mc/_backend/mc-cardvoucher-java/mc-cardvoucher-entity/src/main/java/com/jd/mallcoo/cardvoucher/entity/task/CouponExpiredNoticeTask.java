package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.MapTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Map;

/**
 * 券过期后通知相关业务系统 任务
 */
@Data
@TableName(value = "CouponExpiredNoticeTask", autoResultMap = true)
public class CouponExpiredNoticeTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID
     *
     * @deprecated 改用 {@link #nodeID}（组织架构核销方节点ID）
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 核销方节点ID（组织架构）
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 券ID
     */
    @TableField("CVIID")
    private long cviiD;

    /**
     * 渠道分类ID
     */
    @TableField("PutInChannelID")
    private long putInChannelID;

    /**
     * 事务ID【三级渠道ID】
     */
    @TableField("BussinessID")
    private String bussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @TableField("TraceID")
    private String traceID;

    /**
     * 过期时间
     */
    @TableField("OverdueTime")
    private LocalDateTime overdueTime;

    /**
     * 执行次数
     */
    @TableField("ExecuteCount")
    private int executeCount;

    /**
     * 是否已处理（true：已处理）
     */
    @TableField("IsProcess")
    private boolean isProcess;

    /**
     * 请求结果
     * Key：请求的业务系统标识（团购、……）
     * Value：请求的业务系统是否成功（True：成功）
     * 注：做简单的任务分发，如果有部分业务系统调用失败，则下次只调用失败的部分业务系统
     */
    @TableField(value = "RequestResult", typeHandler = MapTypeHandler.class)
    private Map<String, Boolean> requestResult;

    /**
     * 请求描述
     * 格式：{调用批次（1,2,3,……）}_{RequestResult.Key（业务标识）_请求参数}
     */
    @TableField("Request")
    private String request;

    /**
     * 响应描述
     * 格式：{调用批次（1,2,3,……）}_{RequestResult.Key（业务标识）_响应参数}
     */
    @TableField("Response")
    private String response;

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
     * 构造函数初始化基础参数值
     */
    public CouponExpiredNoticeTask() {
        var nowTime = LocalDateTime.now();
        createTime = nowTime;
        updateTime = nowTime;
        isProcess = false;
    }

    public boolean getIsProcess() {
        return this.isProcess;
    }

    public void setIsProcess(boolean process) {
        this.isProcess = process;
    }
}
