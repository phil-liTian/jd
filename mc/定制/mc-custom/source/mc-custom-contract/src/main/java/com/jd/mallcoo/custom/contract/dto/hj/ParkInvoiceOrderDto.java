package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.core.JsonGenerator;
import com.fasterxml.jackson.databind.JsonSerializer;
import com.fasterxml.jackson.databind.SerializerProvider;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;

import java.io.IOException;
import java.math.BigDecimal;
import java.text.DecimalFormat;
import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/3/28 15:30
 * @desc : 荟聚车场订单for开票
 */
public class ParkInvoiceOrderDto {

    /**
     * 账单id
     */
    private String bill_id;

    /**
     * 账单编号
     */
    private String bill_code;

    /**
     * 车牌号
     */
    private String car_no;

    /**
     * 进入时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime enter_time;

    /**
     * 发票状态 0:未开票 1:开票中 2:开票成功
     */
    private int invoice_status = 0; // 发票状态

    /**
     * 发票状态描述
     */
    private String invoice_status_desc = "未开票";

    /**
     * 离开时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime leave_time;

    /**
     * 付款金额
     */
    @JsonSerialize(using = CustomDoubleSerializer.class)
    private double pay_value;

    /**
     * 车场名称
     */
    private String park_name;

    public String getBill_code() {
        return bill_code;
    }

    public void setBill_code(String bill_code) {
        this.bill_code = bill_code;
    }

    public String getCar_no() {
        return car_no;
    }

    public void setCar_no(String car_no) {
        this.car_no = car_no;
    }

    public LocalDateTime getEnter_time() {
        return enter_time;
    }

    public void setEnter_time(LocalDateTime enter_time) {
        this.enter_time = enter_time;
    }

    public int getInvoice_status() {
        return invoice_status;
    }

    public void setInvoice_status(int invoice_status) {
        this.invoice_status = invoice_status;
    }

    public String getInvoice_status_desc()  {
        if(invoice_status == 0)
            invoice_status_desc = "未开票";
        else if(invoice_status == 1)
            invoice_status_desc = "开票中";
        else if(invoice_status == 2)
            invoice_status_desc = "开票成功";
        return invoice_status_desc;
    }

    public void setInvoice_status_desc(String invoice_status_desc) {
        this.invoice_status_desc = invoice_status_desc;
    }

    public LocalDateTime getLeave_time() {
        return leave_time;
    }

    public void setLeave_time(LocalDateTime leave_time) {
        this.leave_time = leave_time;
    }

    public double getPay_value() {
        return pay_value;
    }

    public void setPay_value(double pay_value) {
        this.pay_value = pay_value;
    }

    public String getPark_name() {
        return park_name;
    }

    public void setPark_name(String park_name) {
        this.park_name = park_name;
    }

    public String getBill_id() {
        return bill_id;
    }

    public void setBill_id(String bill_id) {
        this.bill_id = bill_id;
    }

    // 自定义序列化器
    public static class CustomDoubleSerializer extends JsonSerializer<Double> {
        @Override
        public void serialize(Double value, JsonGenerator gen, SerializerProvider serializers){
            if (value != null) {
                // 不是整数，保留至多两位小数
                DecimalFormat formatter = new DecimalFormat("0.00");
                var formatStr= "";
                try {
                    // 如果金额是整数，则不保留小数位
                    if (value == (long) value.doubleValue()) {
                        formatStr = String.format("%d", (long)value.doubleValue());
                    } else {
                        formatStr = formatter.format(value.doubleValue());
                    }
                    gen.writeString(formatStr);
                } catch (IOException e) {
                }
            }
        }
    }
}
