package com.jd.mallcoo.cardvoucher.contract.common;

import lombok.Data;

import java.util.List;

/**
 * 通用元组类
 */
@Data
public class Tuple<T1, T2> {
    private T1 item1;
    private T2 item2;

    public Tuple(T1 item1, T2 item2) {
        this.item1 = item1;
        this.item2 = item2;
    }

    public T1 getItem1() {
        return item1;
    }

    public T2 getItem2() {
        return item2;
    }

    public T1 getFirst() {
        return item1;
    }

    public T2 getSecond() {
        return item2;
    }

    public void setFirst(T1 first) {
        this.item1 = first;
    }

    public void setSecond(T2 second) {
        this.item2 = second;
    }

    @SuppressWarnings("unchecked")
    public <E> List<E> getList() {
        return (List<E>) item1;
    }

    public long getCount() {
        return toLong(item2);
    }

    public long getCount1() {
        return toLong(item1);
    }

    public long getCount2() {
        return toLong(item2);
    }

    public long getTicketID() {
        return toLong(item1);
    }

    public boolean isGenerated() {
        return toBoolean(item2);
    }

    public boolean isBoolValue() {
        return toBoolean(item2);
    }

    private long toLong(Object value) {
        if (value == null) {
            return 0L;
        }
        if (value instanceof Number number) {
            return number.longValue();
        }
        return 0L;
    }

    private boolean toBoolean(Object value) {
        if (value == null) {
            return false;
        }
        if (value instanceof Boolean bool) {
            return bool;
        }
        return false;
    }
}