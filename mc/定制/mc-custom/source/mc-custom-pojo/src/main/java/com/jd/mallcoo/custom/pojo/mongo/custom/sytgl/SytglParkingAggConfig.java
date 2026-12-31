package com.jd.mallcoo.custom.pojo.mongo.custom.sytgl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 三亚太古里 车场聚合页配置
 */
@Document(collection = "SytglParkingAggConfig")
@CompoundIndexes({
        @CompoundIndex(name = "idx_sytgl_parkingagg_mallid_isdel_sortweight",
                def = "{'MallID': 1, 'IsDel': 1, 'SortWeight': 1}")
})
public class SytglParkingAggConfig extends BaseMallIdEntity {

    @Field(value = "ImageUrl")
    private String imageUrl;

    @Field(value = "Link")
    private String link;

    @Field(value = "SortWeight")
    private Integer sortWeight;

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public String getLink() {
        return link;
    }

    public void setLink(String link) {
        this.link = link;
    }

    public Integer getSortWeight() {
        return sortWeight;
    }

    public void setSortWeight(Integer sortWeight) {
        this.sortWeight = sortWeight;
    }
}
