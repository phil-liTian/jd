package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动场次
 */
@Data
@Document(collection = "PromotionSession")
public class PromotionSession implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 所在商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 所在商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 活动id
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 活动名称
     */
    @Field("PromotionName")
    private String promotionName;

    /**
     * 创建场次标识
     */
    @Field("FlagID")
    private String flagID;

    /**
     * 场次日期（开始）
     */
    @Field("SessionStartDate")
    private LocalDateTime sessionStartDate;

    /**
     * 场次日期（结束）
     */
    @Field("SessionEndDate")
    private LocalDateTime sessionEndDate;

    /**
     * 场次开始时间
     */
    @Field("SessionStartTime")
    private LocalDateTime sessionStartTime;

    /**
     * 场次结束时间
     */
    @Field("SessionEndTime")
    private LocalDateTime sessionEndTime;

    /**
     * 入场开始时间
     */
    @Field("EnterStartTime")
    private LocalDateTime enterStartTime;

    /**
     * 入场结束时间
     */
    @Field("EnterEndTime")
    private LocalDateTime enterEndTime;

    /**
     * 总名额
     */
    @Field("TotalCount")
    private Integer totalCount;

    /**
     * 剩余名额
     */
    @Field("RemainCount")
    private Integer remainCount;

    /**
     * 是否是多场次
     */
    @Field("IsMultiSession")
    private Boolean isMultiSession;

    /**
     * 场次类型 1|单场次 2|多场次 3|周期场次
     * <p>枚举类型: PromotionSessionType</p>
     */
    @Field("SessionType")
    private Integer sessionType;

    /**
     * 是否删除
     */
    @Field("IsDel")
    private Boolean isDel;

    /**
     * 是否预删除（页面操作尚未保存：清空场次、删除场次）
     */
    @Field("IsPreDel")
    private Boolean isPreDel;

    /**
     * 是否预编辑（修改库存）
     */
    @Field("IsPreEdit")
    private Boolean isPreEdit;

    /**
     * 库存调整数量（增加或减少库存量）
     */
    @Field("ChangeCount")
    private Integer changeCount;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 备注
     */
    @Field("Desc")
    private String desc;

    /**
     * 是否循环周期场次
     */
    @Field("IsCycleSession")
    private Boolean isCycleSession;

    /**
     * 循环周期性场次ID
     */
    @Field("CycleSessionID")
    private Long cycleSessionID;

    /**
     * 场次日期天数戳
     */
    @Field("DayTimeStamp")
    private Long dayTimeStamp;

    /**
     * 周几
     */
    @Field("WeekDay")
    private Integer weekDay;

    /**
     * 使用名额
     */
    @Field("UseCount")
    private Integer useCount;

    /**
     * 是否已过期
     */
    @Field("IsExpire")
    private Boolean isExpire;

    /**
     * 场次时间
     */
    @Field("SessionTime")
    private String sessionTime;

    /**
     * 入场时间
     */
    @Field("EnterTime")
    private String enterTime;

    /**
     * 循环周期状态[0、初始；1、删除（在循环周期中删除了）]
     */
    @Field("CycleStatus")
    private Integer cycleStatus;

    public PromotionSession() {
        this.createTime = LocalDateTime.now();
        this.sessionStartDate = LocalDateTime.now();
        this.sessionEndDate = LocalDateTime.now();
        this.isDel = false;
        this.isPreDel = false;
        this.isPreEdit = false;
        this.isCycleSession = false;
        this.isExpire = false;
        this.cycleStatus = 0;
    }
}
