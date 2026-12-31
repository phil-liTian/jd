package com.jd.paas.custom.pojo.mongo.page;


import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.jd.paas.custom.common.annotation.AutoRepository;
import com.jd.paas.custom.common.entity.LongEntity;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(value = "CustomTemplateRequests")
@AutoRepository
public class CustomTemplateRequests extends LongEntity {
    @Id
    @AutoIncKey
    private Long id;
    @Field("Day")
    private String day;
    @Field("Count")
    private Long count;
    @Field("ConfigName")
    private String configName;
    @Field("ConfigNo")
    private String configNo;
    @Field("ConfigId")
    private Long configId;
    @Field("Mallid")
    private Long mallid;

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    @Override
    public Long getId() {
        return id;
    }

    @Override
    public void setId(Long id) {
        this.id = id;
    }

    public String getDay() {
        return day;
    }

    public void setDay(String day) {
        this.day = day;
    }

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }
}
