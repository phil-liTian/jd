package com.jd.paas.custom.common.entity;

public abstract class LongEntity extends AbsEntity<Long> {

    @Override
    public boolean isNew() {
        return getId() == null || getId() == 0;
    }
}
