package com.jd.mallcoo.common.utils;

/**
 * @author gelian
 * @date 2025/1/16
 */
public class TupleThree<T1, T2, T3> {
    private final T1 item1;
    private final T2 item2;
    private final T3 item3;

    public TupleThree(T1 item1, T2 item2, T3 item3) {
        this.item1 = item1;
        this.item2 = item2;
        this.item3 = item3;
    }

    public T1 getItem1() {
        return item1;
    }

    public T2 getItem2() {
        return item2;
    }

    public T3 getItem3() {
        return item3;
    }
}
