package com.jd.mallcoo.invitelease.common.utils;

/**
 * @author yeshuaihui
 */
@FunctionalInterface
public interface AdviceConvert<T1,T2> {
    public abstract void adviceConvert(T1 t1, T2 t2);
}
