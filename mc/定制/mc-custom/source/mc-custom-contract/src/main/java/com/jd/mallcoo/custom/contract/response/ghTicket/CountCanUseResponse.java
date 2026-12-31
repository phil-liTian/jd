package com.jd.mallcoo.custom.contract.response.ghTicket;

public class CountCanUseResponse {
    private int orderCount ;
    private int canUseCount;

    public int getOrderCount() {
        return orderCount;
    }

    public void setOrderCount(int orderCount) {
        this.orderCount = orderCount;
    }

    public int getCanUseCount() {
        return canUseCount;
    }

    public void setCanUseCount(int canUseCount) {
        this.canUseCount = canUseCount;
    }
}
