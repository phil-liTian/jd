package com.jd.mallcoo.auto.entity;


import java.time.LocalDateTime;
import java.util.HashMap;

public interface IBaseEntity {
    HashMap<String,Object> getChangeMap();
    Object getIdVal();

    void setUpdateTime(LocalDateTime now);

    void setCreateTime(LocalDateTime now);

    void setIsDel(Boolean b);
    boolean isNew();
}
