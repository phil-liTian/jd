package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 图标
 */
@Data
@Document(collection = "Icon")
public class Icon implements IAutoIncr<Long> {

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
     * 图标名称（可重复，上传时的文件名）
     */
    @Field("Name")
    private String name;

    /**
     * 图标文件url
     */
    @Field("IconURL")
    private String iconURL;

    /**
     * 宽 像素
     */
    @Field("Width")
    private Integer width;

    /**
     * 高 像素
     */
    @Field("Height")
    private Integer height;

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