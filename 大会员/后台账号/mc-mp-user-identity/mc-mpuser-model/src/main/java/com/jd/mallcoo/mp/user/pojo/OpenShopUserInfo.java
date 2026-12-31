package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 存储以商家ID开户的信息实体
 *
 * @author damon
 * @date 2020-08-12
 */

@Data
@Document(collection = "OpenShopUserInfo")
public class OpenShopUserInfo {

    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.Mallcoo, sequenceTable = "Sequence")
    private long id;
    /**
     * 商场id
     */
    @Field("MallID")
    private long mallId;

    /**
     * 以商家id开户的次数
     */
    @Field("OpenCount")
    private int openCount;
}
