package com.jd.mallcoo.tuan.service.contract.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

@Data
public class TuanListExport {

    @ExcelProperty("团购ID")
    private String tuanID;

    @ExcelProperty("团购名称")
    private String tuanName;

    @ExcelProperty("排序权重")
    private String weight;

    @ExcelProperty("团购分类")
    private String categoryName;

    @ExcelProperty("团购类型")
    private String tuanType;

    @ExcelProperty("团购价")
    private String price;

    @ExcelProperty("拼团价")
    private String groupPrice;

    @ExcelProperty("是否支持积分抵扣")
    private String isAllowScoreDeduct;

    @ExcelProperty("是否支持分账")
    private String enableShareProfit;

    @ExcelProperty("是否支持退款")
    private String canRefund;

    @ExcelProperty("库存")
    private String stock;

    @ExcelProperty("展示开始时间")
    private String showBeginTime;

    @ExcelProperty("展示结束时间")
    private String showEndTime;

    @ExcelProperty("团购生效时间")
    private String beginTime;

    @ExcelProperty("团购失效时间")
    private String endTime;

    @ExcelProperty("拼团有效期(分钟)")
    private String groupExpire;

    @ExcelProperty("特殊标签")
    private String remarks;
}
