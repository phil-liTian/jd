package cn.mallcoo.ai.storage.document;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.Instant;

/**
 * 运营人员个人偏好（per-operator），以 operatorId 为键
 * Collection: mc_user_preference
 */
@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document("mc_user_preference")
public class UserPreference {

    @Id
    private String id;                 // = operatorId

    @Indexed(unique = true)
    private String operatorId;

    /** "light" | "dark"，默认 "light" */
    private String themeMode;

    /** 一期无推送通道，仅持久化开关 */
    private Boolean notificationEnabled;

    private Instant updatedAt;
}
