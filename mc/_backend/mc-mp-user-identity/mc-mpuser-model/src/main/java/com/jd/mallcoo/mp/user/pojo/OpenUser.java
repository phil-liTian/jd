package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 批量开户相关信息实体
 *
 * @author damon
 * @date 2020-08-12
 */

@Data
@Document(collection = "OpenUser")
public class OpenUser {
    /**
     * 主键
     */
    @Id
    private long id;
    /**
     * 批次
     */
    @Field("GUID")
    private String guid;

    /**
     * 商场id
     */
    @Field("MallID")
    private long mallId;

    /**
     * 商场或商家名称
     */
    @Field("Name")
    private String name;

    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;

    /**
     * 用户密码
     */
    @Field("UserPwd")
    private String userPwd;
}
