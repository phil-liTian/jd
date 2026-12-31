package com.jd.mallcoo.cardvoucher.entity.info;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 撤销核销
 */
@Data
@TableName(value = "VerCancelRecord", autoResultMap = true)
public class VerCancelRecord {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 卡券模板ID
     */
    @TableField("CardVoucherRuleID")
    private long cardVoucherRuleID;

    /**
     * 卡券ID
     */
    @TableField("CardVoucherInfoID")
    private long cardVoucherInfoID;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;

    /**
     * 卡券模板编号
     */
    @TableField("RuleNo")
    private String ruleNo;

    /**
     * 卡券名称
     */
    @TableField("Name")
    private String name;

    /**
     * 验证码
     */
    @TableField("VCode")
    private String vCode;

    /**
     * 昵称
     */
    @TableField("NickName")
    private String nickName;

    /**
     * 手机号码
     */
    @TableField("Mobile")
    private String mobile;

    /**
     * 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
     */
    @TableField(value = "CancelTypeList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> cancelTypeList;

    /**
     * 撤销核销原因描述
     */
    @TableField("CancelDesc")
    private String cancelDesc;

    /**
     * 核销时间
     */
    @TableField("OperatorTime")
    private LocalDateTime operatorTime;

    /**
     * 撤销核销时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 操作人ID
     */
    @TableField("OperatorID")
    private long operatorID;

    /**
     * 操作方（商场Or商家）
     */
    @TableField("Verification")
    private String verification;

    /**
     * 操作人名称
     */
    @TableField("OperatorName")
    private String operatorName;
}