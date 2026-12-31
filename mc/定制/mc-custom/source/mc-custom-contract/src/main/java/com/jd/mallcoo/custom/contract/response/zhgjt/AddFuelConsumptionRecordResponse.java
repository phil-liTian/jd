package com.jd.mallcoo.custom.contract.response.zhgjt;

/**
 * 新增消费记录响应
 * @author liuxiaoqing45
 * @date 2026-03-19
 */
public class AddFuelConsumptionRecordResponse {
    /**
     * 记录ID
     */
    private Long id;
    
    /**
     * 加油订单号
     */
    private String refuelOrderNo;
    
    /**
     * 处理结果
     */
    private Boolean success;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getRefuelOrderNo() {
        return refuelOrderNo;
    }

    public void setRefuelOrderNo(String refuelOrderNo) {
        this.refuelOrderNo = refuelOrderNo;
    }

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }
}