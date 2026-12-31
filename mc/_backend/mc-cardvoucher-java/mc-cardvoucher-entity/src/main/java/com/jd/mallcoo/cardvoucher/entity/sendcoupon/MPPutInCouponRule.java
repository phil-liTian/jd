package com.jd.mallcoo.cardvoucher.entity.sendcoupon;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.MPPutInInfoListTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 后台发券模板表
 */
@Data
@TableName(value = "MPPutInCouponRule", autoResultMap = true)
public class MPPutInCouponRule {

    /**
     * 后台发券模板ID
     */
    public static final String MPPICRID = "MPPICRID";

    /**
     * 后台发券模板ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 发券标题
     */
    @TableField("Title")
    private String title;

    /**
     * 投放对象
     */
    @TableField("PutInObject")
    private int putInObject;

    // region 投放会员对象相关参数

    /**
     * 会员卡类型ID集合
     */
    @Deprecated
    @TableField(value = "CardTypeIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> cardTypeIDList;

    /**
     * 性别 [-1:全部] [0:不明的] [1:男] [2:女]
     */
    @Deprecated
    @TableField("Sex")
    private int sex;

    /**
     * 是否全部年龄段
     */
    @Deprecated
    @TableField("isAllAge")
    private boolean isAllAge;

    /**
     * 年龄段开始
     */
    @Deprecated
    @TableField("AgeBeng")
    private int ageBeng;

    /**
     * 年龄段结束
     */
    @Deprecated
    @TableField("AgeEnd")
    private int ageEnd;

    // endregion

    /**
     * 是否立刻发送
     */
    @Deprecated
    @TableField("IsRightAway")
    private Boolean isRightAway;

    /**
     * 定时发送时间
     */
    @Deprecated
    @TableField("RightAwayTime")
    private LocalDateTime rightAwayTime;

    /**
     * 投放ID集合
     */
    @TableField(value = "PICMList", typeHandler = MPPutInInfoListTypeHandler.class)
    private List<MPPutInInfo> picmList;

    /**
     * 投放状态
     */
    @TableField("PutInState")
    private int putInState;

    /**
     * 投放开始时间
     */
    @TableField("PutInTimeBegin")
    private LocalDateTime putInTimeBegin;

    /**
     * 投放结束时间
     */
    @TableField("PutInTimeEnd")
    private LocalDateTime putInTimeEnd;

    /**
     * 总的需要发放的券数量
     */
    @TableField("SumSendCount")
    private int sumSendCount;

    /**
     * 投放成功的数量
     */
    @TableField("SuccessCount")
    private int successCount;

   /**
     * 投放失败的数量
     */
    @TableField("FailCount")
    private int failCount;

    /**
     * 异常数据数量
     */
    @TableField("ExceptionCount")
    private int exceptionCount;

    /**
     * 备注（MySQL 保留字，需反引号）
     */
    @TableField("`Desc`")
    private String desc;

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
     * 最后修改人ID
     */
    @TableField("UpdateID")
    private long updateID;

    /**
     * 最后修改人名称
     */
    @TableField("UpdateName")
    private String updateName;

    /**
     * 最后修改人时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * BI的Code
     */
    @Deprecated
    @TableField("ThirdCode")
    private String thirdCode;

    /**
     * 卡券推送类型（后台发券的渠道分类）
     */
    @Deprecated
    @TableField("ThirdType")
    private int thirdType;

    //#region 发放方
    /**
     * 发放方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @TableField("SendNodeType")
    private int sendNodeType;

    /**
     * 发放方节点ID
     */
    @TableField("SendNodeID")
    private long sendNodeId;

    /**
     * 发放方节点名
     */
    @TableField("SendNodeName")
    private String sendNodeName;
    //#endregion

    /**
     * 默认构造函数
     */
    public MPPutInCouponRule() {
        cardTypeIDList = new ArrayList<>();
        picmList = new ArrayList<>();
        successCount = 0;
        failCount = 0;
        exceptionCount = 0;
    }
}