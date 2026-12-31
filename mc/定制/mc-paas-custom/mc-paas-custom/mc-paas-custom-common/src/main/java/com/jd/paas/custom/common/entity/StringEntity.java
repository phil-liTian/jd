package com.jd.paas.custom.common.entity;

import org.springframework.util.ObjectUtils;

public abstract class StringEntity extends AbsEntity<String>{

    @Override
    public boolean isNew() {
        return getId() == null || ObjectUtils.isEmpty(getIdVal());
    }
}
