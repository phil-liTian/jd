package com.jd.mallcoo.cardvoucher.entity.info;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 第三方VCode实体
 */
@Data
@TableName("ThirdPartyVCode")
public class ThirdPartyVCode {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 批次编号
     */
    @TableField("BatchNumber")
    private String batchNumber;

    /**
     * 卡券模板ID
     */
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券模板编号
     */
    @TableField("RuleNo")
    private String ruleNo;

    /**
     * 卡券ID
     */
    @TableField("CVIID")
    private long cardVoucherInfoID;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 验证码
     */
    @TableField("VCode")
    private String vCode;

    /**
     * 导入时间
     */
    @TableField("ImportTime")
    private LocalDateTime importTime;

    /**
     * 导入者ID
     */
    @TableField("ImportID")
    private long importID;

    /**
     * 导入者姓名
     */
    @TableField("ImportName")
    private String importName;

    /**
     * 使用时间
     */
    @TableField("UsageTime")
    private LocalDateTime usageTime;

    /**
     * 使用状态 
     */
    @TableField("UseState")
    private int useState;

    /**
     * 状态
     */
    @TableField("State")
    private int state;

    /**
     * 删除者ID
     */
    @TableField("DeleteID")
    private long deleteID;

    /**
     * 删除者姓名
     */
    @TableField("DeleteName")
    private String deleteName;

    /**
     * 删除时间
     */
    @TableField("DeleteTime")
    private LocalDateTime deleteTime;

    /**
     * 券名称（来自 CardVoucherInfo.Name / CardVoucherRule.Name，由列表查询 LEFT JOIN 补全，非表列）
     */
    @TableField(exist = false)
    private String name;

    /**
     * 三方名（来自 CardVoucherInfo.ThirdPartyName / CardVoucherRule.TprName，由 LEFT JOIN 补全，非表列）
     */
    @TableField(exist = false)
    private String thirdPartyName;

    /**
     * 三方券模板编号（来自 CardVoucherRule.TprNo，由 LEFT JOIN 补全，非表列）
     */
    @TableField(exist = false)
    private String tprNo;

    /**
     * 三方名（模板侧，来自 CardVoucherRule.TprName，由 LEFT JOIN 补全，非表列）
     */
    @TableField(exist = false)
    private String tprName;

    /**
     * 三方券业务参数（来自 CardVoucherRule.TprCustomParam，由 LEFT JOIN 补全，非表列）
     */
    @TableField(exist = false)
    private String tprCustomParam;
}
