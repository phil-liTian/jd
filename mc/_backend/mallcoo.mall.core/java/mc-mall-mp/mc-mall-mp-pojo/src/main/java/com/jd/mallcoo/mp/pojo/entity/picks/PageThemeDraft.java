package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 页面配色草稿
 */
@Data
@Document(collection = "PageThemeDraft")
public class PageThemeDraft implements IAutoIncr<Long>, IDraft {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 所在商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 皮肤code：1是默认皮肤1，2是默认皮肤2，依此3、4，x是自定义皮肤
     */
    @Field("ThemeCode")
    private String themeCode;

    @Field("ThemeCssURL")
    private String themeCssURL;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    private Integer publishState;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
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
}