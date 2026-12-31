package com.jd.mallcoo.InnerAuth;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 联登项目配置
 */
@Data
@Document(collection = "ProjectConfig")
public class ProjectConfig {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private long id;

    /**
     * 联登项目标识
     */
    @Field("IAuthID")
    private String iAuthID;

    /**
     * 项目编码
     */
    @Field("ProjectCode")
    private String projectCode;

    /**
     * 项目名称
     */
    @Field("ProjectName")
    private String projectName;

    /**
     * 项目类型
     */
    @Field("ProjectType")
    private Integer projectType;

    /**
     * 项目状态
     */
    @Field("ProjectStatus")
    private Integer projectStatus;

    /**
     * 第三方类型列表
     */
    @Field("ThirdType")
    private List<Integer> thirdType;

    /**
     * AppID
     */
    @Field("AppID")
    private String appID;

    /**
     * Secret
     */
    @Field("Secret")
    private String secret;

    /**
     * 公钥
     */
    @Field("PublicKey")
    private String publicKey;

    /**
     * 私钥
     */
    @Field("PrivateKey")
    private String privateKey;

    /**
     * 登录回调地址
     */
    @Field("AuthLogIn")
    private String authLogIn;

    /**
     * 登出回调地址
     */
    @Field("AuthLogOut")
    private String authLogOut;

    /**
     * 验证回调地址
     */
    @Field("AuthValidate")
    private String authValidate;

    /**
     * 是否允许 MP 登录
     */
    @Field("AllowMPLogin")
    private Boolean allowMPLogin;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private Long groupID;

    /**
     * 集团名称
     */
    @Field("GroupName")
    private String groupName;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场ID列表
     */
    @Field("MallIDList")
    private List<Long> mallIDList;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 商场名称（多个）
     */
    @Field("MallNames")
    private String mallNames;

    /**
     * 是否删除
     */
    @Field("IsDel")
    private Integer isDel;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 创建时间（冗余）
     */
    @Field("CreatorTime")
    private LocalDateTime creatorTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改时间（冗余）
     */
    @Field("UpdatorTime")
    private LocalDateTime updatorTime;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}
