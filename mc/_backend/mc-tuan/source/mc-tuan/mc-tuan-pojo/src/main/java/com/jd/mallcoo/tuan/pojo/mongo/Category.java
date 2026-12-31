package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;


/**
 * 团购分类
 */
@Document(collection = "Category")
public class Category extends IncBaseEntity {

    /**
     * 父分类Id
     */
    @Field("ParentId")
    private int parentId;

    /**
     * 商城ID
     */
    @Field("MallId")
    private long mallId;

    /**
     * 分类名称
     */
    @Field("Name")
    private String name;

    /**
     * 团购数量
     */
    @Field("TuanCount")
    private int tuanCount;

    /**
     * 是否列表内显示
     */
    @Field("InList")
    private boolean inList;

    /**
     * 排序权重
     */
    @Field("Weight")
    private int weight;

    /**
     * 推荐图片地址
     * @deprecated
     */
    @Deprecated
    @Field("Image")
    private String image;

    /**
     * 描述
     */
    @Field("Des")
    private String des;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 默认构造函数
     */
    public Category() {
        this.parentId = 0;
        this.inList = true;
        this.status = BizStatusEnum.NORMAL.getCode();
    }

    public int getParentId() {
        return parentId;
    }

    public void setParentId(int parentId) {
        this.parentId = parentId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getTuanCount() {
        return tuanCount;
    }

    public void setTuanCount(int tuanCount) {
        this.tuanCount = tuanCount;
    }

    public boolean getInList() {
        return inList;
    }

    public void setInList(boolean inList) {
        this.inList = inList;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    @Deprecated
    public String getImage() {
        return image;
    }

    @Deprecated
    public void setImage(String image) {
        this.image = image;
    }

    public String getDes() {
        return des;
    }

    public void setDes(String des) {
        this.des = des;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}