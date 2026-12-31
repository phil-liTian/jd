package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 活动多场次的循环周期场次类型
 */
@Data
@Document(collection = "ActivityCycleSession")
public class ActivityCycleSession implements IAutoIncr<Long> {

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
     * 单个场次名额
     */
    @Field("SingleCount")
    private Integer singleCount;

    /**
     * 周集合
     */
    @Field("WeekList")
    private List<Integer> weekList;

    /**
     * 周展示循环周期[1-2-3-4-5-6-7]
     */
    @Field("WeekIdStr")
    private String weekIdStr;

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
     * 是否删除
     */
    @Field("IsDel")
    private Boolean isDel = false;

    /**
     * 是否已过期
     */
    @Field("IsExpire")
    private Boolean isExpire = false;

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
     * 原因
     */
    @Field("Remark")
    private String remark;

    /**
     * 多场次循环周期
     */
    public ActivityCycleSession() {
        this.createTime = LocalDateTime.now();
        this.isDel = false;
        this.isExpire = false;
        this.updateTime = LocalDateTime.now();
    }
}
