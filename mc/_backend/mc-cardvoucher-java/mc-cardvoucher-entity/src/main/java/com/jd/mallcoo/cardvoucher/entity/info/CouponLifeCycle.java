package com.jd.mallcoo.cardvoucher.entity.info;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler;
import com.jd.mallcoo.cardvoucher.enums.Info.OperationMethod;
import com.mongodb.client.model.changestream.OperationType;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券生命周期表（V2版）
 */
@Data
@TableName(value = "CouponLifeCycle", autoResultMap = true)
public class CouponLifeCycle {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 操作商场ID【变更券生命的商场ID】
     */
    @Deprecated
    @TableField("OperatMallID")
    private long operatMallID;

    /**
     * 操作商场名称【变更券生命的商场名称】
     * 注：核销时此列一定要传值
     */
    @Deprecated
    @TableField("OperatMallName")
    private String operatMallName;

    /**
     * 集团ID【集团发券有值】
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 商户ID（没值是0）
     * 根据ChangeType来，比如核销时，此处是核销商户ID，撤销核销时，此处是核销方商户ID
     */
    @Deprecated
    @TableField("ShopID")
    private long shopID;

    /**
     * 操作方
     */
    @Deprecated
    @TableField("OperationType")
    private int operationType;

    /**
     * 操作方节点类型（OrgNodeType）
     */
    @TableField("OperateNodeType")
    private int operateNodeType;

    /**
     * 操作方节点ID
     */
    @TableField("OperateNodeID")
    private long operateNodeId;

    /**
     * 操作方节点名
     */
    @TableField("OperateNodeName")
    private String operateNodeName;

    /**
     * 卡券模板ID（新增）
     */
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 卡券ID
     */
    @TableField("CVIID")
    private long cardVoucherInfoID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 之前的用户ID
     */
    @TableField("UserIDOld")
    private long userIDOld;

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
     * 变更类型 领取/核销/过期/撤销核销/退回/冻结/删除
     */
    @TableField("ChangeType")
    private int changeType;

    /**
     * 变更时间
     */
    @TableField("ChangeTime")
    private LocalDateTime changeTime;

    /**
     * 变更渠道
     */
    @TableField("ChangeChannel")
    private int changeChannel;

    /**
     * 变更人ID
     */
    @TableField("ChangePeopleID")
    private long changePeopleID;

    /**
     * 变更人
     */
    @TableField("ChangePeople")
    private String changePeople;

    /**
     * 变更平台 Web/IOS/Adnroid
     */
    @TableField("ChangePlatform")
    private int changePlatform;
}
