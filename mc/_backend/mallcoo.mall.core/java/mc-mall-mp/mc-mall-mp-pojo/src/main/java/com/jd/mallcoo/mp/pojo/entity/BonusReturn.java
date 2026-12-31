package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 积分退还任务表
 */
@Data
@Document(collection = "BonusReturn")
public class BonusReturn {

    @Id
    private String id;

    /**
     * 积分操作标识（GUID）
     */
    @Field("IdentityID")
    private String identityID;

    /**
     * 对应商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * UID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 需要归还的积分（大于0的正数）
     */
    @Field("Bonus")
    private BigDecimal bonus;

    /**
     * 积分动作（与ClientUser.Enum.BonusAction一致，但此实体类库中无法引用User枚举库，所以此处直接用其int值表示）
     */
    @Field("BonusAction")
    private Integer bonusAction;

    /**
     * 积分操作时间
     */
    @Field("BonusTime")
    private LocalDateTime bonusTime;

    /**
     * 积分原因
     */
    @Field("Reason")
    private String reason;

    /**
     * 请求参数
     */
    @Field("Request")
    private String request;

    /**
     * 返回参数
     */
    @Field("Response")
    private String response;

    /**
     * 是否已处理（true：已处理）
     */
    @Field("IsProcess")
    private Boolean isProcess;

    /**
     * 执行次数
     */
    @Field("ExcuteCount")
    private Integer excuteCount;

    /**
     * 任务更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    public BonusReturn() {
        this.excuteCount = 0;
        this.updateTime = LocalDateTime.now();
        this.isProcess = false;
        this.bonusTime = LocalDateTime.now();
        this.status = 1; // Status.Normal
    }
}
