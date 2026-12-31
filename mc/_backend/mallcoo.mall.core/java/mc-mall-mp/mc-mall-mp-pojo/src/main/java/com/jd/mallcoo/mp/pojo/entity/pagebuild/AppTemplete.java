package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 应用模板实体
 */
@Data
@Document(collection = "AppTemplete")
public class AppTemplete {

    /**
     * 编号
     *
     * <p>主键字段，使用 @Id 注解标识</p>
     */
    @Id
    @AutoIncKey
    @JsonProperty("ID")
    private Long id;

    /**
     * 所属商场（45：为猫酷模板，通用；其它值，是商场特有）
     */
    @Field("MallID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 所属商场列表（45：为猫酷模板，通用；其它值，是商场特有）
     */
    @Field("MallIDList")
    @JsonProperty("MallIDList")
    private List<Long> mallIDList;

    /**
     * 模板编号
     */
    @Field("TemplateID")
    @JsonProperty("TemplateID")
    private String templateID;

    /**
     * 模板指定class，用于模板样式控制，如temp1
     */
    @Field("TmplClass")
    @JsonProperty("TmplClass")
    private String tmplClass;

    /**
     * 模板名称
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 模板缩略图
     */
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 模板Html源码
     */
    @Field("HtmlCode")
    @JsonProperty("HtmlCode")
    private String htmlCode;

    /**
     * 行配置，配置了可编辑项及相关约束
     */
    @Field("RowConfig")
    @JsonProperty("RowConfig")
    private Row rowConfig;

    /**
     * 模板分类列表，一个模板可以有多种分类，比如可以是三图又可以是动态模板
     *
     * <p>枚举类型: TemplateType</p>
     */
    @Field("TypeList")
    @JsonProperty("TypeList")
    private List<Integer> typeList;

    /**
     * 行组件的列表类型
     *
     * <p>枚举类型: RowListType</p>
     */
    @Field("RowListType")
    @JsonProperty("RowListType")
    private Integer rowListType;

    /**
     * 排序权重
     */
    @Field("Rank")
    @JsonProperty("Rank")
    private Integer rank;

    /**
     * 状态
     *
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    @JsonProperty("Status")
    private Integer status;

    /**
     * 描述
     */
    @Field("Desc")
    @JsonProperty("Desc")
    private String desc;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    @JsonProperty("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    @JsonProperty("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    @JsonProperty("Updator")
    private String updator;

    /**
     * 构造函数
     */
    public AppTemplete() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = 1; // Status.Normal
        this.mallIDList = new ArrayList<>();
    }
}
