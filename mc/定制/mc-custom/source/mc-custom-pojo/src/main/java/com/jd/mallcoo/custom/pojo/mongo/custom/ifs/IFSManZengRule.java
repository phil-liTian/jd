package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Field;

public class IFSManZengRule extends BaseMallIdEntity {
    @Field("IbrId")
    private Long ibrId;
    @Field("ConfigName")
    private String configName;

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }

    public Long getIbrId() {
        return ibrId;
    }

    public void setIbrId(Long ibrId) {
        this.ibrId = ibrId;
    }
}
