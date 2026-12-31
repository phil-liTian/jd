package com.jd.paas.custom.pojo.mongo;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @author : penghaiqing3
 * @date : 2024/12/4 14:26
 * @desc : 文件描述
 */
@Document(collection = "AutoIncremented")
@Data
public class AutoIncremented {
    /**
     * 主键（一般为CollectionName+FieldName）
     */
    @Id
    private String id;

    /**
     * 增长值
     */
    private long incrementID;
}
