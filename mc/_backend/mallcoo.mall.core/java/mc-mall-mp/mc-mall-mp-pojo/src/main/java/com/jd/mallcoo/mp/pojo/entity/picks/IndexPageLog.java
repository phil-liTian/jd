package com.jd.mallcoo.mp.pojo.entity.picks;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 首页模块配置日志
 */
@Data
@Document(collection = "IndexPageLog")
public class IndexPageLog extends IndexPage {

    /**
     * 修改备注
     */
    @Field("Remark")
    private String remark;
}