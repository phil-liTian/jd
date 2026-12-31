package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 预定
 */
@Data
@Document(collection = "Book")
public class Book {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商户端主键ID
     */
    @Field("ShopBookID")
    private Long shopBookID;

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
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 第三方商户ID
     */
    @Field("ThirdPartyShopID")
    private String thirdPartyShopID;

    /**
     * 状态
     * <p>枚举类型: BookStatus</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 预定位置
     * <p>枚举类型: BookPosition</p>
     */
    @Field("Position")
    private Integer position;

    /**
     * 预定时间(毫秒)
     */
    @Field("MillisecondsTime")
    private Long millisecondsTime;

    /**
     * 预定时间
     */
    @Field("BookingTime")
    private LocalDateTime bookingTime;

    /**
     * 姓名
     */
    @Field("Name")
    private String name;

    /**
     * 性别
     * <p>枚举类型: GenderType</p>
     */
    @Field("Gender")
    private Integer gender;

    /**
     * 人数
     */
    @Field("PeopleNumber")
    private Integer peopleNumber;

    /**
     * 电话
     */
    @Field("Phone")
    private String phone;

    /**
     * 市别
     */
    @Field("APM")
    private Integer apm;

    /**
     * 预付定金
     */
    @Field("PrepayAmount")
    private BigDecimal prepayAmount;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 用户主动更新，还是推送更新
     */
    @Field("UpdateParty")
    private String updateParty;

    /**
     * 是否成功
     */
    @Field("IsSuccess")
    private Boolean isSuccess;

    /**
     * 积分信息
     */
    @Field("BonusRecord")
    private BonusRecord bonusRecord;

    /**
     * 来源平台的订单ID
     */
    @Field("PartyBookID")
    private String partyBookID;

    /**
     * 排号平台
     * <p>枚举类型: QueuePlatForm</p>
     */
    @Field("BookPlatForm")
    private Integer bookPlatForm;

    /**
     * 商户状态
     */
    @Field("OnlineStatus")
    private String onlineStatus;

    public Book() {
        this.bookPlatForm = 0; // QueuePlatForm.MeiWeiBuYongDeng
    }
}
