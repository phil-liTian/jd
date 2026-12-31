package com.jd.paas.custom.pojo.mongo.experience;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;

@Document(collection = "ExperienceRedemption")
public class ExperienceRedemption {

    @Id
    @AutoIncKey
    private long id;

    private String redemptionCode;

    /**
     * 状态：0-未占用，1-已占用，2-已导出，3-已使用，4-已作废
     */
    private int status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getRedemptionCode() {
        return redemptionCode;
    }

    public void setRedemptionCode(String redemptionCode) {
        this.redemptionCode = redemptionCode;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}