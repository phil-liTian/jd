package com.jd.mallcoo.mp.pojo.entity.excel;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;

@Data
@Accessors(chain = true)
public class ExcelModeItem {

    @ExcelProperty("业务订单号")
    private String orderNo;

    @ExcelProperty("支付中心订单号")
    private String payCenterOrderID;

    @ExcelProperty("支付金额")
    private BigDecimal amount;
}
