package com.jd.mallcoo.mp.pojo.entity.picks;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 个人中心配置日志
 */
@Data
@Document(collection = "UserCenterSettingLog")
public class UserCenterSettingLog extends UserCenterSetting {

    /**
     * 修改备注
     */
    @Field("Remark")
    private String remark;
}