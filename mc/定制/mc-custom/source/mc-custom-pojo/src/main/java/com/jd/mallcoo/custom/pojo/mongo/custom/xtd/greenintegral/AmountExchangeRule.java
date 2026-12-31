package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 能量值和积分的兑换比例
 * @author liuxiaoqing45
 * @date 2022-10-14
 */
@Document(collection = "AmountExchangeRule")
public class AmountExchangeRule  extends BaseMallIdEntity {
    /**
     * 比例
     */
    @Field(value = "Proportion")
    private int proportion;

    public int getProportion() {
        return proportion;
    }

    public void setProportion(int proportion) {
        this.proportion = proportion;
    }
}
