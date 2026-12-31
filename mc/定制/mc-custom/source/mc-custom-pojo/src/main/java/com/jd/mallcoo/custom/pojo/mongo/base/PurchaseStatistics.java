package com.jd.mallcoo.custom.pojo.mongo.base;


/**
 * @author mallcoo
 */
public class PurchaseStatistics extends BaseStringEntity {

    /**
     * 当前购买数量
     */
    private long count;


    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }
}
