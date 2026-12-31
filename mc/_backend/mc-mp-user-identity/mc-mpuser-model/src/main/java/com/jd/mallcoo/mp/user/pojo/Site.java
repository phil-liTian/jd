package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 站点实体类
 *
 * @author damon
 * @date 2020-08-12
 */
@Data
@Document(collection = "Site")
public class Site extends EntityBase {

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 域名
     */
    @Field("DomainName")
    private String domainName;
}
