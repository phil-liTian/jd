package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import com.jd.mallcoo.mp.common.enums.StatusEnum;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * PageJson
 */
@Data
@Document(collection = "PageJson")
public class PageJson implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 配置应用于哪个平台
     *
     * <p>枚举类型: PlatForm</p>
     */
    @Field("PlatForm")
    private Integer platForm;

    /**
     * 页面类型：首页、个人中心
     *
     * <p>枚举类型: PageType</p>
     */
    @Field("PageType")
    private Integer pageType;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 页面ID
     */
    @Field("PageID")
    private long pageId;

    /**
     * 可不填
     */
    @Field("AppId")
    private String appId;

    /**
     * JSON内容
     */
    @Field("Json")
    private String json;

    /**
     * 草稿箱ID
     */
    @Field("DraftID")
    private Long draftID;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 状态
     * 枚举类型 Status 转换为 int
     */
    @Field("Status")
    private Integer status = StatusEnum.NORMAL.getCode();
}
