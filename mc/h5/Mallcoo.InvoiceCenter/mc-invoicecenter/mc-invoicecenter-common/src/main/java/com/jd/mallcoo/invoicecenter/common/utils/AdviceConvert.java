package com.jd.mallcoo.invoicecenter.common.utils;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:07
 * @desc : 文件描述
 */
@FunctionalInterface
public interface AdviceConvert<T1,T2> {
    public abstract void adviceConvert(T1 t1, T2 t2);
}
