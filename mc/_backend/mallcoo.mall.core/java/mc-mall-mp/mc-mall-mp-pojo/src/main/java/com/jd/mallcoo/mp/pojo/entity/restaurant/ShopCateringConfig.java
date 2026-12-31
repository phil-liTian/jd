package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户餐饮配置
 */
@Data
@Document(collection = "ShopCateringConfig")
public class ShopCateringConfig {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("ShopID")
    private Long shopID;

    @Field("ShopName")
    private String shopName;

    @Field("ThirdPartyShopID")
    private String thirdPartyShopID;

    @Field("OperationTime1")
    private String operationTime1;

    @Field("OperationTime2")
    private String operationTime2;

    @Field("OperatingType")
    private Integer operatingType;

    @Field("Status")
    private Integer status;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("CreatorID")
    private Long creatorID;

    @Field("Creator")
    private String creator;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Field("UpdatorID")
    private Long updatorID;

    @Field("Updator")
    private String updator;

    @Field("QueueUpUpdateTime")
    private LocalDateTime queueUpUpdateTime;

    @Field("QueueUpUpdatorID")
    private Long queueUpUpdatorID;

    @Field("QueueUpUpdator")
    private String queueUpUpdator;

    @Field("BookUpdateTime")
    private LocalDateTime bookUpdateTime;

    @Field("BookUpdatorID")
    private Long bookUpdatorID;

    @Field("BookUpdator")
    private String bookUpdator;

    @Field("OrderDishesUpdateTime")
    private LocalDateTime orderDishesUpdateTime;

    @Field("OrderDishesUpdatorID")
    private Long orderDishesUpdatorID;

    @Field("OrderDishesUpdator")
    private String orderDishesUpdator;

    @Field("CategoryName")
    private String categoryName;

    @Field("CategoryID")
    private Long categoryID;

    @Field("ThirdPartyName")
    private String thirdPartyName;

    @Field("IsQueueUp")
    private Boolean isQueueUp;

    @Field("QueueUpQualification")
    private Qualification queueUpQualification;

    @Field("QueueUpBonusSetting")
    private BonusQualification queueUpBonusSetting;

    @Field("QueueUpNotice")
    private String queueUpNotice;

    @Field("QueueUpGuide")
    private String queueUpGuide;

    @Field("QueueUnit")
    private String queueUnit;

    @Field("VIPQueueUnit")
    private String vipQueueUnit;

    @Field("IsVIPQueueUp")
    private Boolean isVIPQueueUp;

    @Field("VIPQueueUpQualification")
    private Qualification vipQueueUpQualification;

    @Field("VIPQueueUpBonusSetting")
    private BonusQualification vipQueueUpBonusSetting;

    @Field("VIPQueueUpNotice")
    private String vipQueueUpNotice;

    @Field("VIPQueueUpGuide")
    private String vipQueueUpGuide;

    @Field("IsBook")
    private Boolean isBook;

    @Field("BookQualification")
    private Qualification bookQualification;

    @Field("BookBonusSetting")
    private BonusQualification bookBonusSetting;

    @Field("BookNotice")
    private String bookNotice;

    @Field("BookGuide")
    private String bookGuide;

    @Field("IsHidePeopleNum")
    private Boolean isHidePeopleNum;

    @Field("IsOrderDishes")
    private Boolean isOrderDishes;

    @Field("LineUpPeopleCount")
    private List<Integer> lineUpPeopleCount;

    @Field("BookPeopleCount")
    private List<Integer> bookPeopleCount;

    @Field("IsVipHidePeopleNum")
    private Boolean isVipHidePeopleNum;

    @Field("VipLineUpPeopleCount")
    private List<Integer> vipLineUpPeopleCount;

    public ShopCateringConfig() {
        this.queueUpQualification = new Qualification();
        this.queueUpBonusSetting = new BonusQualification();
        this.vipQueueUpQualification = new Qualification();
        this.vipQueueUpBonusSetting = new BonusQualification();
        this.bookQualification = new Qualification();
        this.bookBonusSetting = new BonusQualification();
    }

    public Boolean getIsQueueUp() {
        return this.isQueueUp;
    }

    public Boolean getIsVIPQueueUp() {
        return this.isVIPQueueUp;
    }

    public Boolean getIsBook() {
        return this.isBook;
    }

    public Boolean getIsOrderDishes() {
        return this.isOrderDishes;
    }

    public Boolean getIsHidePeopleNum() {
        return this.isHidePeopleNum;
    }

    public Boolean getIsVipHidePeopleNum() {
        return this.isVipHidePeopleNum;
    }
}
