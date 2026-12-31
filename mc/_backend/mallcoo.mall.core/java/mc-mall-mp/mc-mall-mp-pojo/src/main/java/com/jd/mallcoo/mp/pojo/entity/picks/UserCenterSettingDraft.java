package com.jd.mallcoo.mp.pojo.entity.picks;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * 个人中心配置草稿
 */
@Data
@Document(collection = "UserCenterSettingDraft")
public class UserCenterSettingDraft extends UserCenterSetting {
}