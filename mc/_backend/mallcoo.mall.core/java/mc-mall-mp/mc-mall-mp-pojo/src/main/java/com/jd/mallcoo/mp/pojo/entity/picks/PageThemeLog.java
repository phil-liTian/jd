package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 页面配色修改历史
 */
@Data
@Document(collection = "PageThemeLog")
public class PageThemeLog implements IAutoIncr<Long> {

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
     * 皮肤code
     */
    @Field("ThemeCode")
    private String themeCode;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    private Integer publishState;

    /**
     * 修改备注
     */
    @Field("Remark")
    private String remark;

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