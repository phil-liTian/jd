package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 11:33
 * @Desc 积分兑券-兑换配置分组
 */
@Document(collection = "PointExchangeCouponSettingGroup")
public class PointExchangeCouponSettingGroup extends BaseMallIdEntity {

    /**
     * 分组编码
     */
    private String groupCode;

    /**
     * 关联礼品
     */
    private List<CustomGroup> gifts;

    public static class CustomGroup {
        private String label;
        private String value;

        public String getLabel() {
            return label;
        }

        public void setLabel(String label) {
            this.label = label;
        }

        public String getValue() {
            return value;
        }

        public void setValue(String value) {
            this.value = value;
        }
    }

    public String getGroupCode() {
        return groupCode;
    }

    public void setGroupCode(String groupCode) {
        this.groupCode = groupCode;
    }

    public List<CustomGroup> getGifts() {
        return gifts;
    }

    public void setGifts(List<CustomGroup> gifts) {
        this.gifts = gifts;
    }
}
