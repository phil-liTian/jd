package com.jd.mallcoo.custom.pojo.mongo.custom.shjl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Autor： ygm
 * @date： 2022/2/21
 * @description：商户激励基本配置实体类
 */
@Document(collection = "SHJLBaseConfig")
public class SHJLBaseConfig extends BaseMallIdEntity {

    /**
     * 提现说明设置
     */
    @Field(value = "WithdrawalDescription")
    private String withdrawalDescription;

    /**
     * 金币兑换比例
     */
    @Field(value = "GoldCoinsRatio")
    private Integer goldCoinsRatio;

    public String getWithdrawalDescription() {
        return withdrawalDescription;
    }

    public void setWithdrawalDescription(String withdrawalDescription) {
        this.withdrawalDescription = withdrawalDescription;
    }

    public Integer getGoldCoinsRatio() {
        return goldCoinsRatio;
    }

    public void setGoldCoinsRatio(Integer goldCoinsRatio) {
        this.goldCoinsRatio = goldCoinsRatio;
    }
}
