package com.jd.mallcoo.custom.contract.response.hjLease;

import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;

import java.util.List;

public class CreateDeviceOrderResponse {
    // 设备订单编号
    private CreateDeviceOrderRes t1;

    // 设备编号
    private List<ConciseOperateLog> t2;

    /**
     * 0: 失败
     * 1: 开锁成功、使用中
     * 2: 已归还
     * 3: 开锁中，待查询
     * 4: 接口超时
     */
    private int t3;

    public CreateDeviceOrderRes getT1() {
        return t1;
    }

    public void setT1(CreateDeviceOrderRes t1) {
        this.t1 = t1;
    }

    public List<ConciseOperateLog> getT2() {
        return t2;
    }

    public void setT2(List<ConciseOperateLog> t2) {
        this.t2 = t2;
    }

    public int getT3() {
        return t3;
    }

    public void setT3(int t3) {
        this.t3 = t3;
    }
}
