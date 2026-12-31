package com.jd.mallcoo.custom.pojo.mongo.base;

import java.time.LocalDateTime;

 public interface IBaseMallIdEntity {
     void setMallid(Long mallid);

     void setId(long id);

     Long getId();

     void setId(Long id);

     Long getCreatorId();

     void setCreatorId(Long creatorId);

     String getCreator();

     void setCreator(String creator);

     LocalDateTime getCreateTime();

     void setCreateTime(LocalDateTime createTime);

     Long getUpdatorId();

     void setUpdatorId(Long updatorId);

     String getUpdator();

     void setUpdator(String updator);

     LocalDateTime getUpdateTime();

     void setUpdateTime(LocalDateTime updateTime);

     int getBizStatus();

     void setBizStatus(int bizStatus);

     Boolean getIsDel();

     void setIsDel(Boolean isDel);

     void delChange(String... delKey);

 }
