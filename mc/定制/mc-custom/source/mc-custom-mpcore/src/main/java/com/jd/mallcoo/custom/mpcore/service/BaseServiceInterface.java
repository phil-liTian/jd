package com.jd.mallcoo.custom.mpcore.service;


import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

@FunctionalInterface
public interface BaseServiceInterface<RequestT extends ICustomValidate, T> {
    public abstract T result(RequestT request);
}