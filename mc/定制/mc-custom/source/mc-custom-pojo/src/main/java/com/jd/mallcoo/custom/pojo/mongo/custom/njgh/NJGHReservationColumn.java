package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 南京光环来宾楼 - 参观预约栏目配置（最多2个）
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationColumn")
public class NJGHReservationColumn extends BaseIDEntity {

    /**
     * 栏目名称（≤10字）
     */
    @Field("ColumnName")
    private String columnName;

    /**
     * 栏目配图地址
     */
    @Field("ImageUrl")
    private String imageUrl;

    /**
     * 参观须知内容（≤5000字，多行文本）
     */
    @Field("VisitNotice")
    private String visitNotice;

    /**
     * 排序权重（越小越靠前）
     */
    @Field("SortWeight")
    private Integer sortWeight;

    /**
     * 状态：1=启用，0=禁用
     */
    @Field("Status")
    private Integer status;

    public String getColumnName() {
        return columnName;
    }

    public void setColumnName(String columnName) {
        this.columnName = columnName;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public String getVisitNotice() {
        return visitNotice;
    }

    public void setVisitNotice(String visitNotice) {
   this.visitNotice = visitNotice;
    }

    public Integer getSortWeight() {
        return sortWeight;
    }

    public void setSortWeight(Integer sortWeight) {
        this.sortWeight = sortWeight;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}