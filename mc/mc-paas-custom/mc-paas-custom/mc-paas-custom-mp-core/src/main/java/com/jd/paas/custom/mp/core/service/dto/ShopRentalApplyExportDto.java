package com.jd.paas.custom.mp.core.service.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 14:09
 * @Desc TODO
 */
@Data
public class ShopRentalApplyExportDto {
    /*id*/
    @ExcelProperty(order = 1, value = "申请ID")
    private long id;
    /*品牌公司名称*/
    @ExcelProperty(order = 2, value = "品牌公司名称")
    private String companyName;

    /*法人姓名*/
    @ExcelProperty(order = 3, value = "法人姓名")
    private String corporateName;

    /*法人身份证号*/
    @ExcelProperty(order = 4, value = "法人身份证号")
    private String corporateIDNum;

    /*股东姓名*/
    @ExcelProperty(order = 5, value = "股东姓名")
    private String shareholderName;

    /*股东结构*/
    @ExcelProperty(order = 6, value = "股东结构")
    private String shareholderStructure;

    /*全国核心商圈入驻情况*/
    @ExcelProperty(order = 7, value = "全国核心商圈入驻情况")
    private String businessDistrict;

    /*购物中心入驻情况*/
    @ExcelProperty(order = 8, value = "购物中心入驻情况")
    private String shoppingMall;

    /*北京区域店铺数量*/
    @ExcelProperty(order = 9, value = "北京区域店铺数量")
    private String shopNumber;

    /*品牌资料信息*/
    @ExcelProperty(order = 10, value = "品牌资料信息")
    private String brandInfo;

    /*是否有线上销售渠道*/
    @ExcelProperty(order = 11, value = "是否有线上销售渠道")
    private String onlineChannelInfo;

    /*关注类型描述*/
    @ExcelProperty(order = 12, value = "关注类型描述")
    private String followTypeDes;

    /*联系方式*/
    @ExcelProperty(order = 13, value = "联系方式")
    private String contactInfo;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    @ExcelProperty(order = 14, value = "记录创建时间")
    private String applyTimeStr;
}
