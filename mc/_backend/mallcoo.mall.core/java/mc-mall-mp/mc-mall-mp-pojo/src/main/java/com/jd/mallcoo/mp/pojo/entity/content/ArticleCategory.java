package com.jd.mallcoo.mp.pojo.entity.content;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 内容管理分类
 */
@Data
@Document(collection = "ArticleCategory")
public class ArticleCategory implements IAutoIncr<Long> {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 分类
     */
    @Field("Title")
    private String title;

    /**
     * 分类的副标题
     */
    @Field("SubTitle")
    private String subTitle;

    /**
     * 分类图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 是否隐藏
     */
    @Field("IsHide")
    private Boolean isHide;

    /**
     * 是否显示标题
     */
    @Field("ISDisplayTitle")
    private Boolean isDisplayTitle;

    /**
     * 父级ID
     */
    @Field("ParentID")
    private Long parentID;

    /**
     * 排序
     */
    @Field("SortNum")
    private Integer sortNum;

    @Field("PhotoSmall")
    private String photoSmall;

    @Field("CategoryModel")
    private Integer categoryModel;

    @Field("ContentModel")
    private Integer contentModel;

    @Field("IsRoot")
    private Boolean isRoot;

    /**
     * 商场Id
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 发布人
     */
    @Field("Creator")
    private String creator;

    /**
     * 发布人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建时间
     */
    @Field("Createtime")
    private LocalDateTime createtime;

    /**
     * 修改者
     */
    @Field("UpdateUser")
    private String updateUser;

    /**
     * 修改者ID
     */
    @Field("UpdateUserID")
    private Long updateUserID;

    /**
     * 修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}