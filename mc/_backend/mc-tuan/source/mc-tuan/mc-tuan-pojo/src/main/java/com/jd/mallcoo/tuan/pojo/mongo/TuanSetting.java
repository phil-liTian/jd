package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 团购配置
 */
@Data
@Document(collection = "TuanSetting")
public class TuanSetting extends IncBaseEntity {

    /**
     * 使用支付中心
     */
    @Field("UsePayCenter")
    private boolean usePayCenter;

    /**
     * 使用老支付流程的商场
     */
    @Field("UseOldPayMalls")
    private List<Long> useOldPayMalls;
}