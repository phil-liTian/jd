package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.employee;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-04-07
 */
@Document(collection = "XTDEmployee")
public class Employee extends BaseMallIdEntity {
    /**
     * 员工工号
     */
    @Field("WorkNumber")
    private  String workNumber;

    /**
     * 身份证后六位
     */
    @Field("IDCardLastSixDigits")
    private String  idCardLastSixDigits;

    public String getWorkNumber() {
        return workNumber;
    }

    public void setWorkNumber(String workNumber) {
        this.workNumber = workNumber;
    }

    public String getIdCardLastSixDigits() {
        return idCardLastSixDigits;
    }

    public void setIdCardLastSixDigits(String idCardLastSixDigits) {
        this.idCardLastSixDigits = idCardLastSixDigits;
    }
}
