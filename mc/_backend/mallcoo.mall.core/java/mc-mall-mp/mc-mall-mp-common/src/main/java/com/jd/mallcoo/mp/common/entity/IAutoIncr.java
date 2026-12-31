package com.jd.mallcoo.mp.common.entity;

public interface IAutoIncr<T> extends IEntity<T> {

    T getId();


    void setId(T id);
}
