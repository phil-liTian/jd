package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 运营管理导出 DTO
 * 用于 Excel 导出
 */
@Data
public class OperationExportDto {

    @ExcelProperty("商场ID")
    private Long id;

    @ExcelProperty("商场名称")
    private String name;

    @ExcelProperty("省市")
    private String province;

    @ExcelProperty("城市")
    private String city;

    @ExcelProperty("城市等级")
    private String cityLevel;

    @ExcelProperty("区县")
    private String district;

    @ExcelProperty("商场地址")
    private String address;

    @ExcelProperty("签约区域")
    private String signAreaName;

    @ExcelProperty("签约片区")
    private String signCityAreaName;

    @ExcelProperty("运营区域")
    private String areaName;

    @ExcelProperty("运营片区")
    private String cityAreaName;

    @ExcelProperty("项目分级")
    private String projectTypeName;

    @ExcelProperty("项目能级")
    private String projectLevelName;

    @ExcelProperty("购买产品线")
    private String product;

    @ExcelProperty("续费情况")
    private String maintenanceRenewal;

    @ExcelProperty("系统上线时间")
    private String maintenanceOnlineTime;

    @ExcelProperty("服务到期时间")
    private LocalDateTime serviceEndTime;

    @ExcelProperty("商务经理")
    private String businessManager;

    @ExcelProperty("项目经理")
    private String projectManager;

    @ExcelProperty("客户经理")
    private String customerManager;

    @ExcelProperty("客户负责人")
    private String manager;

    @ExcelProperty("负责人职位")
    private String managerPosition;

    @ExcelProperty("负责人电话")
    private String managerMobile;

    @ExcelProperty("负责人邮箱")
    private String managerEmail;

    @ExcelProperty("客户对接人")
    private String contacts;

    @ExcelProperty("对接人职位")
    private String contactsPosition;

    @ExcelProperty("对接人电话")
    private String contactsMobile;

    @ExcelProperty("对接人邮箱")
    private String contactsEmail;

    @ExcelProperty("商场面积")
    private String mallArea;

    @ExcelProperty("开业时间")
    private String openTime;

    @ExcelProperty("流失情况")
    private String loss;

    @ExcelProperty("流失时间")
    private String lossTime;

    @ExcelProperty("流失原因")
    private String lossReason;

    @ExcelProperty("流失原因分类")
    private String lossType;

    @ExcelProperty("第三方供应商")
    private String thirdSupplier;
}
