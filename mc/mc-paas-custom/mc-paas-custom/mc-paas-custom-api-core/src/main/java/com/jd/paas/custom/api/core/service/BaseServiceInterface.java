package com.jd.paas.custom.api.core.service;

import com.jd.paas.custom.common.utils.ICustomValidate;

@FunctionalInterface
public interface BaseServiceInterface<RequestT extends ICustomValidate, T> {
    public abstract T result(RequestT request);
}
