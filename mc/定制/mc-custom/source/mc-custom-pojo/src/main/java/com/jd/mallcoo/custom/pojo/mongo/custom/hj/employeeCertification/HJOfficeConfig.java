package com.jd.mallcoo.custom.pojo.mongo.custom.hj.employeeCertification;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "HJOfficeConfig")
@AutoRepository
public class HJOfficeConfig extends BusinessLongEntity {
    @Field("OfficeName")
    private String officeName;

    public String getOfficeName() {
        return officeName;
    }

    public void setOfficeName(String officeName) {
        this.officeName = officeName;
    }
}
