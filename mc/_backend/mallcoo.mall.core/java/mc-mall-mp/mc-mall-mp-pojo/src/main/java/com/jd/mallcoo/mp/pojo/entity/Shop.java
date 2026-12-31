package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import com.jd.mallcoo.mp.common.enums.ShopMode;
import com.jd.mallcoo.mp.common.enums.ShopType;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户实体类
 */
@Data
@Document(collection = "Shop")
public class Shop implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 获取ID
     *
     * @return ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置ID
     *
     * @param id ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }


    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 补充名称(门店名称)(别名)
     */
    @Field("SecondaryName")
    private String secondaryName;

    /**
     * 快速查询号
     */
    @Field("SearchNum")
    private String searchNum;

    /**
     * 所在商城ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 拼音
     */
    @Field("PinYin")
    private String pinYin;

    /**
     * 商家编号
     */
    @Field("ShopCode")
    private String shopCode;

    /**
     * 业态ID 一级
     */
    @Field("CommercialTypeID")
    private Integer commercialTypeID;

    /**
     * 业态名称 一级
     */
    @Field("CommercialTypeName")
    private String commercialTypeName;

    /**
     * 业态ID 二级
     */
    @Field("SubCommercialTypeID")
    private Integer subCommercialTypeID;

    /**
     * 业态名称 二级
     */
    @Field("SubCommercialTypeName")
    private String subCommercialTypeName;

    /**
     * 商户类型
     */
    @Field("ShopType")
    private Integer shopType;

    /**
     * 商户模式
     */
    @Field("ShopMode")
    private Integer shopMode;

    /**
     * 商户租赁方式
     */
    @Field("ShopLeaseType")
    private Integer shopLeaseType;

    /**
     * Logo
     */
    @Field("Logo")
    private String logo;

    /**
     * 商户、品牌宣传图片(头图)
     */
    @Field("Photo")
    private String photo;

    /**
     * 商户电话（建议弃用，改用TelphoneList）
     * @deprecated
     */
    @Field("Telphone")
    @Deprecated
    private String telphone;

    /**
     * 商户电话列表
     */
    @Field("TelphoneList")
    private List<TelPhone> telphoneList;

    /**
     * 简介
     */
    @Field("Desc")
    private String desc;

    /**
     * 人均消费
     */
    @Field("PerCost")
    private Double perCost;

    /**
     * 营业状态
     */
    @Field("OpStatus")
    private Integer opStatus;

    /**
     * 营业时间
     */
    @Field("BusinessHours")
    private String businessHours;

    /**
     * 街区ID
     */
    @Field("BlockID")
    private Integer blockID;

    /**
     * 街区名称
     */
    @Field("BlockName")
    private String blockName;

    /**
     * 商铺和楼层多对多关系列表
     */
    @Field("ShopFloorList")
    private List<ShopFloor> shopFloorList;

    /**
     * 排序字段、权重
     */
    @Field("Rank")
    private Integer rank;

    /**
     * 点赞总数
     */
    @Field("PraiseSum")
    private Integer praiseSum;

    /**
     * 评论数
     */
    @Field("CommentCount")
    private Integer commentCount;

    /**
     * 是否有优惠
     */
    @Field("HasPromotion")
    private Boolean hasPromotion = false;

    /**
     * 是否有团购
     */
    @Field("HasGroupon")
    private Boolean hasGroupon = false;

    /**
     * 是否有活动
     */
    @Field("HasActivity")
    private Boolean hasActivity = false;

    /**
     * 角标
     */
    @Field("Corner")
    private String corner;

    /**
     * 角标底色
     */
    @Field("ConerColor")
    private String conerColor;

    /**
     * 标签
     */
    @Field("TagList")
    private List<String> tagList;

    /**
     * 室内定位坐标（主入口）
     */
    @Field("InnerLocation")
    private InnerLoc innerLocation;

    /**
     * 铺位号
     */
    @Field("DoorNo")
    private String doorNo;

    /**
     * 面积
     */
    @Field("Area")
    private Double area;

    /**
     * 地址
     */
    @Field("Address")
    private String address;

    /**
     * 商户位置
     */
    @Field("Location")
    private ShopLocation location;

    /**
     * 卡优惠结束时间
     */
    @Field("PromotionEndTime")
    private LocalDateTime promotionEndTime;

    /**
     * 卡优惠内容
     */
    @Field("PromotionInfo")
    private String promotionInfo;

    /**
     * 商户状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 下架状态(true下架，false未下架)
     */
    @Field("ShelfOff")
    private Boolean shelfOff;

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
     * 是否有点菜
     */
    @Field("HasOrderDishes")
    private Boolean hasOrderDishes;

    /**
     * 关联ID
     */
    @Field("RefID")
    private String refID;

    /**
     * 主数据系统商家id
     */
    @Field("MainID")
    private String mainID;

    /**
     * 是否有积分换礼
     */
    @Field("HasGift")
    private Boolean hasGift;

    /**
     * 是否后台显示
     */
    @Field("IsShowMP")
    private Boolean isShowMP = true;

    public Shop() {
        this.shopMode = ShopMode.RealityShop.getCode();
        this.shopType = ShopType.Normal.getCode();
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.hasPromotion = false;
        this.hasGroupon = false;
        this.hasActivity = false;
        this.area = 0.0;
        this.isShowMP = true;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }
}
