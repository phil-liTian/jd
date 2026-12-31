package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动分类实体(新实体：20160314)
 */
@Data
@Document(collection = "PromotionCategory")
public class PromotionCategory implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名字
     */
    @Field("MallName")
    private String mallName;

    /**
     * 分类名称
     */
    @Field("Name")
    private String name;

    /**
     * 废弃掉，新版的活动优惠展示模式改用PromotionDisplayStyle表示
     */
    @Field("IsSmallType")
    private Boolean isSmallType;

    /**
     * 优惠活动展示类型
     * <p>枚举类型: PromotionDisplayStyle</p>
     */
    @Field("PromotionDisplayStyle")
    private Integer promotionDisplayStyle;

    /**
     * 分类用途
     * <p>枚举类型: PromotionUsedForType</p>
     */
    @Field("UsedForType")
    private Integer usedForType;

    /**
     * 是否在活动优惠首页和列表页展示往期回顾（True：展示，False：不展示，默认True）（以根结点为准）
     */
    @Field("IsLookBackShow")
    private Boolean isLookBackShow;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 父分类ID
     * 根节点的ParentID=-1
     */
    @Field("ParentID")
    private Long parentID;

    /**
     * 分类图标
     */
    @Field("TypeIcon")
    private String typeIcon;

    /**
     * 头图
     */
    @Field("Photo")
    private String photo;

    /**
     * 日历背景图【小程序】
     */
    @Field("CalendarBGImg")
    private String calendarBGImg;

    /**
     * 是否开启防刷验证
     */
    @Field("IsAntiBrushing")
    private Boolean isAntiBrushing;

    /**
     * 排序
     */
    @Field("Rank")
    private Integer rank;

    /**
     * 不在分类列表中展示（true不展示，false才展示）
     */
    @Field("NotShowInList")
    private Boolean notShowInList;

    /**
     * 分类层级：根节点第0级，一级菜单为1，二级菜单为2
     */
    @Field("Level")
    private Integer level;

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
     * 消息推送类型【0、按活动开始前多少小时；1、按活动开始前多少天】
     */
    @Field("SendTimeType")
    private Integer sendTimeType;

    /**
     * 提前多少天
     */
    @Field("PreDays")
    private Integer preDays;

    /**
     * 什么时间推送
     */
    @Field("PreTime")
    private LocalDateTime preTime;

    /**
     * 提前多少小时推送【默认24小时】
     */
    @Field("PreHours")
    private Integer preHours;

    /**
     * 首页不展示[隐藏首页分类按钮展示]
     */
    @Field("IsNotShowInHome")
    private Boolean isNotShowInHome;

    /**
     * 是否支持开票
     */
    @Field("IsSupportBilling")
    private Boolean isSupportBilling;

    /**
     * 商品分类编码
     */
    @Field("GoodsClassifyNo")
    private String goodsClassifyNo;

    /**
     * 商品编码
     */
    @Field("GoodsNo")
    private Long goodsNo;

    /**
     * 商品名称
     */
    @Field("GoodsName")
    private String goodsName;

    /**
     * 税率
     */
    @Field("GoodsRate")
    private Integer goodsRate;

    /**
     * 规格名称
     */
    @Field("NormsName")
    private String normsName;

    /**
     * 单位
     */
    @Field("Unit")
    private String unit;

    /**
     * 头图宽
     */
    @Field("PhotoWidth")
    private Integer photoWidth;

    /**
     * 头图高
     */
    @Field("PhotoHeight")
    private Integer photoHeight;

    /**
     * 列表中图宽
     */
    @Field("MidPhotoForListWidth")
    private Integer midPhotoForListWidth;

    /**
     * 列表中图高
     */
    @Field("MidPhotoForListHeight")
    private Integer midPhotoForListHeight;

    /**
     * 是否支持商户创建活动
     */
    @Field("IsSupportMerchantCreation")
    private Boolean isSupportMerchantCreation;

    /**
     * 是否开启商户审核
     */
    @Field("IsOpenMerchantReview")
    private Boolean isOpenMerchantReview;

    public PromotionCategory() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.isLookBackShow = true;
    }
}
