package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/3/28 16:38
 * @desc : 文件描述
 */
public class PreOpenInvoiceOrderRequest extends BaseMallIDRequest {
    /**
     * 账单id
     */
    private String bill_id;

    /**
     * 账单单号
     */
    private String bill_code;

    /**
     * 合并开票
     */
    private List<BillOrderModel> bill_order_list;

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
     * 离开时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime leave_time;

    /**
     * 付款金额
     */
    private double pay_value;

    /**
     * 客户端唯一ID
     */
    private String uuid;

    public String getBill_id() {
        return bill_id;
    }

    public void setBill_id(String bill_id) {
        this.bill_id = bill_id;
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

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public String getBill_code() {
        return bill_code;
    }

    public void setBill_code(String bill_code) {
        this.bill_code = bill_code;
    }

    public static class BillOrderModel {
        /**
         * 账单id
         */
        private String bill_id;

        /**
         * 账单单号
         */
        private String bill_code;

        /**
         * 车牌号
         */
        private String car_no;

        /**
         * 付款金额
         */
        private double pay_value;

        /**
         * 进入时间
         */
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime enter_time;

        /**
         * 离开时间
         */
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime leave_time;

        public String getBill_id() {
            return bill_id;
        }

        public void setBill_id(String bill_id) {
            this.bill_id = bill_id;
        }

        public String getCar_no() {
            return car_no;
        }

        public void setCar_no(String car_no) {
            this.car_no = car_no;
        }

        public String getBill_code() {
            return bill_code;
        }

        public void setBill_code(String bill_code) {
            this.bill_code = bill_code;
        }

        public double getPay_value() {
            return pay_value;
        }

        public void setPay_value(double pay_value) {
            this.pay_value = pay_value;
        }

        public LocalDateTime getEnter_time() {
            return enter_time;
        }

        public void setEnter_time(LocalDateTime enter_time) {
            this.enter_time = enter_time;
        }

        public LocalDateTime getLeave_time() {
            return leave_time;
        }

        public void setLeave_time(LocalDateTime leave_time) {
            this.leave_time = leave_time;
        }
    }

    public List<BillOrderModel> getBill_order_list() {
        return bill_order_list;
    }

    public void setBill_order_list(List<BillOrderModel> bill_order_list) {
        this.bill_order_list = bill_order_list;
    }
}
