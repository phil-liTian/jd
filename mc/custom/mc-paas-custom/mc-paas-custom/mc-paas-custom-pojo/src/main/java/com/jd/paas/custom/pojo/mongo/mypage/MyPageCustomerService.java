package com.jd.paas.custom.pojo.mongo.mypage;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * "我的"页客服信息配置
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "MyPageCustomerService")
public class MyPageCustomerService extends BaseEntity {

    /**
     * 客服电话
     */
    @Field("ServicePhone")
    private String servicePhone;

    /**
     * 工作时间
     */
    @Field("WorkingHours")
    private String workingHours;

    /**
     * 数据状态
     */
    @Field("Status")
    private Integer status;
}
