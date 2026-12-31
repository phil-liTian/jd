package com.jd.mallcoo.pojo.mongo.eval;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;
import java.util.Map;

/**
 * 评测集样本及其唯一一份基线结果。
 */
@Document(collection = "model_eval_set_item")
public class EvaluationSetItem extends BaseEntity {

    /** 所属评测集 ID。 */
    @Field("set_id")
    private Long setId;

    /** 模型推理使用的图片地址。 */
    @Field("image_url")
    private String imageUrl;

    /** 唯一一份基线字段结果，必须为数组且不可为 null。 */
    @Field("baseline_values")
    private List<FieldValue> baselineValues;

    public Long getSetId() {
        return setId;
    }

    public void setSetId(Long setId) {
        this.setId = setId;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public List<FieldValue> getBaselineValues() {
        return baselineValues;
    }

    public void setBaselineValues(List<FieldValue> baselineValues) {
        this.baselineValues = baselineValues;
    }
}
