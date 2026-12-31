package com.jd.paas.custom.mp.contract.response.rental;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
@Data
public class ShopRentalApplyResponse {

    /*id*/
    @ApiModelProperty(value = "申请ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    /*userid*/
    @ApiModelProperty(value = "UserID")
    private String userId;


    /*品牌公司名称*/
    @ApiModelProperty(value = "CompanyName")
    private String companyName;

    /*法人姓名*/
    @ApiModelProperty(value = "CorporateName")
    private String corporateName;

    /*法人身份证号*/
    @ApiModelProperty(value = "CorporateIDNum")
    private String corporateIDNum;

    /*股东姓名*/
    @ApiModelProperty(value = "ShareholderName")
    private String shareholderName;

    /*股东结构*/
    @ApiModelProperty(value = "ShareholderStructure")
    private String shareholderStructure;

    /*全国核心商圈入驻情况*/
    @ApiModelProperty(value = "BusinessDistrict")
    private String businessDistrict;

    /*购物中心入驻情况*/
    @ApiModelProperty(value = "ShoppingMall")
    private String shoppingMall;

    /*北京区域店铺数量*/
    @ApiModelProperty(value = "ShopNumber")
    private String shopNumber;

    /*品牌资料信息*/
    @ApiModelProperty(value = "BrandInfo")
    private String brandInfo;

    /*是否有线上销售渠道*/
    @ApiModelProperty(value = "OnlineChannelInfo")
    private String onlineChannelInfo;

    /*关注类型*/
    @ApiModelProperty(value = "FollowType")
    private List<Integer> followType;

    /*关注类型描述*/
    @ApiModelProperty(value = "FollowTypeDes")
    private String followTypeDes;

    /*联系方式*/
    @ApiModelProperty(value = "ContactInfo")
    private String contactInfo;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    private LocalDateTime createTime;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    private String applyTimeStr;
}