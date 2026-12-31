package com.jd.mallcoo.custom.core.service;

@FunctionalInterface
public interface BaseServiceInterfaceV3<TP,TR> {
    public abstract TR result(TP t);
}
