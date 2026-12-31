package com.jd.mallcoo.mp.pojo.entity.ics;

import com.jd.mallcoo.mp.pojo.entity.bi.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 智能客服账号会话
 */
@Data
@Document(collection = "IcsSession")
public class IcsSession extends BaseEntity {

    /**
     * IcsAccountID
     */
    @Field("IcsAccountID")
    private Long icsAccountID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商户ID
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 应用类型
     */
    @Field("AppType")
    private Integer appType;

    /**
     * 机器人类型
     */
    @Field("RobotType")
    private Integer robotType;

    /**
     * 会话地址
     */
    @Field("SessionUrl")
    private String sessionUrl;

    /**
     * 同步状态 0|同步中 1|成功 2|失败
     */
    @Field("SyncStatus")
    private Integer syncStatus;

    /**
     * 同步错误信息
     */
    @Field("SyncMsg")
    private String syncMsg;
}