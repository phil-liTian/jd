package com.jd.mallcoo.custom.core.service;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

@FunctionalInterface
public interface BaseServiceInterface<RequestT extends ICustomValidate, T> {
    public abstract T result(RequestT request);
}
