package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 用户临时表
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 10:20
 */
@Data
@Document(collection = "CmsUserTemporary")
public class CmsUserTemporary {

    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.Mallcoo, sequenceTable = "Sequence")
    private long id;

    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;

    /**
     * 密码
     */
    @Field("UserPwd")
    private String userPwd;

    /**
     * 所属商场
     */
    @Field("MallIDList")
    private List<Long> mallIdList;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 邮箱
     */
    @Field("Email")
    private String email;

    /**
     * 所属区域
     */
    @Field("Company")
    private String company;
}
