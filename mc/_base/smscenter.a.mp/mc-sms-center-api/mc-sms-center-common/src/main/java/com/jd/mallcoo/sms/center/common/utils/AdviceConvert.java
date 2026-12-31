package com.jd.mallcoo.sms.center.common.utils;

/**
 * @author lxq
 * @date 2023-05-30
 */
@FunctionalInterface
public interface AdviceConvert<T1,T2> {
    public abstract void adviceConvert(T1 t1, T2 t2);
}
