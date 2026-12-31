package com.jd.mallcoo.tuan.service.contract.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

@Data
public class GroupFoundExport {
    @ExcelProperty("拼单单号")
    private String groupOrderId;

    @ExcelProperty("开团时间")
    private String openGroupTimeDesc;

    @ExcelProperty("成团时间")
    private String foundGroupSuccessTimeDesc;

    @ExcelProperty("团购ID")
    private String tuanId;

    @ExcelProperty("拼团商品名称")
    private String tuanName;

    @ExcelProperty("拼主用户名")
    private String nickName;

    @ExcelProperty("拼主手机号")
    private String mobile;

    @ExcelProperty("成团所需人数")
    private String groupPeopleNumber;

    @ExcelProperty("参团人数")
    private String offeredNumber;

    @ExcelProperty("是否有拼主价")
    private String hasMasterPriceDesc;

    @ExcelProperty("成团方式")
    private String foundGroupWayDesc;

    @ExcelProperty("拼单状态")
    private String groupStatusDesc;
}
