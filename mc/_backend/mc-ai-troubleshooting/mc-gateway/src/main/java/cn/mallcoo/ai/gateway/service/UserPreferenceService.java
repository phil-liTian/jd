package cn.mallcoo.ai.gateway.service;

import cn.mallcoo.ai.storage.document.UserPreference;
import cn.mallcoo.ai.storage.repository.UserPreferenceRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

import java.time.Instant;

/**
 * 运营人员个人偏好读写。
 *
 * <p>按 operatorId 隔离：get 缺失时返回内存默认对象（不落库），save 才创建/覆盖文档。
 * 一期仅持久化主题与通知开关，无推送通道，notificationEnabled 仅作存储占位。
 */
@Service
@RequiredArgsConstructor
public class UserPreferenceService {

    private final UserPreferenceRepository repo;

    /**
     * 读取偏好；文档缺失时返回内存默认（themeMode=light、notificationEnabled=false），不写库。
     * 原因：避免无操作人意图的隐式写入污染 mc_user_preference。
     */
    public UserPreference get(String operatorId) {
        UserPreference p = repo.findByOperatorId(operatorId);
        if (p == null) {
            p = new UserPreference();
            p.setOperatorId(operatorId);
            p.setThemeMode("light");
            p.setNotificationEnabled(false);
        }
        return p;
    }

    /**
     * 部分更新偏好：仅覆盖非 null 字段，文档缺失时新建（id=operatorId）。
     */
    public UserPreference save(String operatorId, String themeMode, Boolean notificationEnabled) {
        // 文档缺失时新建，id 与 operatorId 一致以简化主键
        UserPreference p = repo.findByOperatorId(operatorId);
        if (p == null) {
            p = UserPreference.builder().operatorId(operatorId).id(operatorId).build();
        }
        if (themeMode != null) {
            p.setThemeMode(themeMode);
        }
        if (notificationEnabled != null) {
            p.setNotificationEnabled(notificationEnabled);
        }
        p.setUpdatedAt(Instant.now());
        return repo.save(p);
    }
}
