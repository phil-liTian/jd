package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.shop.InnerLocDto;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopFloorDto;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopLocationDto;
import com.jd.mallcoo.mp.mp.contract.response.shop.TelPhoneDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户DTO（用于接收前端JSON）
 * 使用 @JsonProperty 保持大驼峰命名
 */
@Data
@Schema(description = "商户DTO")
public class ShopDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "补充名称(门店名称)(别名)")
    @JsonProperty("SecondaryName")
    private String secondaryName;

    @Schema(description = "快速查询号")
    @JsonProperty("SearchNum")
    private String searchNum;

    @Schema(description = "所在商城ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "拼音")
    @JsonProperty("PinYin")
    private String pinYin;

    @Schema(description = "商家编号")
    @JsonProperty("ShopCode")
    private String shopCode;

    @Schema(description = "业态ID 一级")
    @JsonProperty("CommercialTypeID")
    private Integer commercialTypeID;

    @Schema(description = "业态名称 一级")
    @JsonProperty("CommercialTypeName")
    private String commercialTypeName;

    @Schema(description = "业态ID 二级")
    @JsonProperty("SubCommercialTypeID")
    private Integer subCommercialTypeID;

    @Schema(description = "业态名称 二级")
    @JsonProperty("SubCommercialTypeName")
    private String subCommercialTypeName;

    @Schema(description = "商户类型")
    @JsonProperty("ShopType")
    private Integer shopType;

    @Schema(description = "商户模式")
    @JsonProperty("ShopMode")
    private Integer shopMode;

    @Schema(description = "商户租赁方式")
    @JsonProperty("ShopLeaseType")
    private Integer shopLeaseType;

    @Schema(description = "Logo")
    @JsonProperty("Logo")
    private String logo;

    @Schema(description = "商户、品牌宣传图片(头图)")
    @JsonProperty("Photo")
    private String photo;

    @Schema(description = "商户电话")
    @JsonProperty("Telphone")
    private String telphone;

    @Schema(description = "商户电话列表")
    @JsonProperty("TelphoneList")
    private List<TelPhoneDto> telphoneList;

    @Schema(description = "简介")
    @JsonProperty("Desc")
    private String desc;

    @Schema(description = "人均消费")
    @JsonProperty("PerCost")
    private Double perCost;

    @Schema(description = "营业状态")
    @JsonProperty("OpStatus")
    private Integer opStatus;

    @Schema(description = "营业时间")
    @JsonProperty("BusinessHours")
    private String businessHours;

    @Schema(description = "街区ID")
    @JsonProperty("BlockID")
    private Integer blockID;

    @Schema(description = "街区名称")
    @JsonProperty("BlockName")
    private String blockName;

    @Schema(description = "商户楼层列表")
    @JsonProperty("ShopFloorList")
    private List<ShopFloorDto> shopFloorList;

    @Schema(description = "排序字段、权重")
    @JsonProperty("Rank")
    private Integer rank;

    @Schema(description = "点赞总数")
    @JsonProperty("PraiseSum")
    private Integer praiseSum;

    @Schema(description = "评论数")
    @JsonProperty("CommentCount")
    private Integer commentCount;

    @Schema(description = "是否有优惠")
    @JsonProperty("HasPromotion")
    private Boolean hasPromotion;

    @Schema(description = "是否有团购")
    @JsonProperty("HasGroupon")
    private Boolean hasGroupon;

    @Schema(description = "是否有活动")
    @JsonProperty("HasActivity")
    private Boolean hasActivity;

    @Schema(description = "角标")
    @JsonProperty("Corner")
    private String corner;

    @Schema(description = "角标底色")
    @JsonProperty("ConerColor")
    private String conerColor;

    @Schema(description = "标签")
    @JsonProperty("TagList")
    private List<String> tagList;

    @Schema(description = "室内定位坐标")
    @JsonProperty("InnerLocation")
    private InnerLocDto innerLocation;

    @Schema(description = "铺位号")
    @JsonProperty("DoorNo")
    private String doorNo;

    @Schema(description = "面积")
    @JsonProperty("Area")
    private Double area;

    @Schema(description = "地址")
    @JsonProperty("Address")
    private String address;

    @Schema(description = "商户位置")
    @JsonProperty("Location")
    private ShopLocationDto location;

    @Schema(description = "卡优惠结束时间")
    @JsonProperty("PromotionEndTime")
    private LocalDateTime promotionEndTime;

    @Schema(description = "卡优惠内容")
    @JsonProperty("PromotionInfo")
    private String promotionInfo;

    @Schema(description = "商户状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "下架状态")
    @JsonProperty("ShelfOff")
    private Boolean shelfOff;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "创建人ID")
    @JsonProperty("CreatorID")
    private Long creatorID;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "修改时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "修改人ID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    @Schema(description = "修改人")
    @JsonProperty("Updator")
    private String updator;

    @Schema(description = "是否有点菜")
    @JsonProperty("HasOrderDishes")
    private Boolean hasOrderDishes;

    @Schema(description = "关联ID")
    @JsonProperty("RefID")
    private String refID;

    @Schema(description = "主数据系统商家id")
    @JsonProperty("MainID")
    private String mainID;

    @Schema(description = "是否有积分换礼")
    @JsonProperty("HasGift")
    private Boolean hasGift;

    @Schema(description = "是否后台显示")
    @JsonProperty("IsShowMP")
    private Boolean isShowMP;
}