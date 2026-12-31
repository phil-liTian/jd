package com.jd.paas.custom.common.utils;

/**
 * @author : penghaiqing3
 * @date : 2024/12/4 12:44
 * @desc : 文件描述
 */
@FunctionalInterface
public interface AdviceConvert<T1,T2> {
    public abstract void adviceConvert(T1 t1, T2 t2);
}
