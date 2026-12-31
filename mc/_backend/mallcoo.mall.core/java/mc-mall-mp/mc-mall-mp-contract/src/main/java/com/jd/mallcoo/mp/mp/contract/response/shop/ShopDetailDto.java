package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户详情DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户详情")
public class ShopDetailDto {

    @JsonProperty("ID")
    @Schema(description = "商户ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "商户名称")
    private String name;

    @JsonProperty("SecondaryName")
    @Schema(description = "商户别名")
    private String secondaryName;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ShopType")
    @Schema(description = "商户类型")
    private Integer shopType;

    @JsonProperty("ShopTypeDesc")
    @Schema(description = "商户类型描述")
    private String shopTypeDesc;

    @JsonProperty("ShopMode")
    @Schema(description = "商户模式")
    private Integer shopMode;

    @JsonProperty("ShopModeDesc")
    @Schema(description = "商户模式描述")
    private String shopModeDesc;

    @JsonProperty("ShopLeaseType")
    @Schema(description = "商户租赁方式")
    private Integer shopLeaseType;

    @JsonProperty("ShopLeaseTypeDesc")
    @Schema(description = "商户租赁方式描述")
    private String shopLeaseTypeDesc;

    @JsonProperty("CommercialTypeID")
    @Schema(description = "业态ID")
    private Integer commercialTypeID;

    @JsonProperty("CommercialTypeName")
    @Schema(description = "业态名称")
    private String commercialTypeName;

    @JsonProperty("SubCommercialTypeID")
    @Schema(description = "二级业态ID")
    private Integer subCommercialTypeID;

    @JsonProperty("SubCommercialTypeName")
    @Schema(description = "二级业态名称")
    private String subCommercialTypeName;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态描述")
    private String statusDesc;

    @JsonProperty("ShopFloorList")
    @Schema(description = "楼层铺位列表")
    private List<ShopFloorDto> shopFloorList;

    @JsonProperty("DoorNo")
    @Schema(description = "铺位号")
    private String doorNo;

    @JsonProperty("PerCost")
    @Schema(description = "人均消费")
    private Integer perCost;

    @JsonProperty("TelphoneList")
    @Schema(description = "电话列表")
    private List<TelPhoneDto> telphoneList;

    @JsonProperty("Telphone")
    @Schema(description = "旧电话字段（兼容）")
    private String telphone;

    @JsonProperty("PromotionInfo")
    @Schema(description = "卡优惠信息")
    private String promotionInfo;

    @JsonProperty("PromotionEndTime")
    @Schema(description = "卡优惠结束时间")
    private LocalDateTime promotionEndTime;

    @JsonProperty("OpStatus")
    @Schema(description = "运营状态")
    private Integer opStatus;

    @JsonProperty("OpStatusDesc")
    @Schema(description = "运营状态描述")
    private String opStatusDesc;

    @JsonProperty("BusinessHours")
    @Schema(description = "营业时间")
    private String businessHours;

    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    @JsonProperty("ShopCode")
    @Schema(description = "商户编码")
    private String shopCode;

    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    @JsonProperty("SearchNum")
    @Schema(description = "快速查询号")
    private String searchNum;

    @JsonProperty("Area")
    @Schema(description = "营业面积")
    private Double area;

    @JsonProperty("TagList")
    @Schema(description = "标签列表")
    private List<String> tagList;

    @JsonProperty("Corner")
    @Schema(description = "角标")
    private String corner;

    @JsonProperty("CornerColor")
    @Schema(description = "角标颜色")
    private String cornerColor;

    @JsonProperty("PraiseSum")
    @Schema(description = "点赞数")
    private Integer praiseSum;

    @JsonProperty("Rank")
    @Schema(description = "排序权重")
    private Integer rank;

    @JsonProperty("PinYin")
    @Schema(description = "名称拼音")
    private String pinYin;

    @JsonProperty("CommentCount")
    @Schema(description = "评论数")
    private Integer commentCount;

    @JsonProperty("MainID")
    @Schema(description = "主数据系统ID")
    private String mainID;

    @JsonProperty("ShelfOff")
    @Schema(description = "是否下架")
    private Boolean shelfOff;

    @JsonProperty("Logo")
    @Schema(description = "Logo")
    private String logo;

    @JsonProperty("Photo")
    @Schema(description = "头图")
    private String photo;

    @JsonProperty("BlockID")
    @Schema(description = "区块ID")
    private Integer blockID;

    @JsonProperty("BlockName")
    @Schema(description = "区块名称")
    private String blockName;

    @JsonProperty("InnerLocation")
    @Schema(description = "室内位置")
    private InnerLocDto innerLocation;

    @JsonProperty("Location")
    @Schema(description = "全球经纬度位置")
    private ShopLocationDto location;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("Updator")
    @Schema(description = "更新人")
    private String updator;

    @JsonProperty("UpdatorID")
    @Schema(description = "更新人ID")
    private Long updatorID;
}
