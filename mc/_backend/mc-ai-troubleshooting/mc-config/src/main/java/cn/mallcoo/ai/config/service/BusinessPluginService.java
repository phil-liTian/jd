package cn.mallcoo.ai.config.service;

import cn.mallcoo.ai.storage.document.BusinessPlugin;
import cn.mallcoo.ai.storage.repository.BusinessPluginRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.List;
import java.util.Optional;

/**
 * 业务插件配置服务。
 * 从 MongoDB mc_business_plugin 读取/写入自定义 HTTP 端点配置。
 */
@Slf4j
@Service
public class BusinessPluginService {

    @Autowired
    private BusinessPluginRepository pluginRepository;

    /** 按 pluginCode 取单个已启用插件（供 dispatch 调用） */
    public Optional<BusinessPlugin> getPlugin(String pluginCode) {
        if (pluginCode == null || pluginCode.isBlank()) return Optional.empty();
        try {
            return pluginRepository.findByPluginCodeAndEnabledTrue(pluginCode);
        } catch (Exception e) {
            log.error("Failed to load plugin code={}: {}", pluginCode, e.getMessage(), e);
            return Optional.empty();
        }
    }

    /** 查询某业务下所有已启用插件（供 PromptMiddleware 注入系统提示词） */
    public List<BusinessPlugin> findByBusinessTag(String businessTag) {
        if (businessTag == null || businessTag.isBlank()) return List.of();
        return pluginRepository.findByBusinessTagAndEnabledTrue(businessTag);
    }

    /** 查询所有插件（含禁用） */
    public List<BusinessPlugin> findAll() {
        return pluginRepository.findAll();
    }

    /** 按 pluginCode 查单个插件（含禁用） */
    public Optional<BusinessPlugin> findByCode(String pluginCode) {
        return pluginRepository.findByPluginCode(pluginCode);
    }

    /** 保存（新建或更新） */
    public BusinessPlugin save(BusinessPlugin plugin) {
        Instant now = Instant.now();
        if (plugin.getCreatedAt() == null) plugin.setCreatedAt(now);
        plugin.setUpdatedAt(now);
        return pluginRepository.save(plugin);
    }

    /** 按 pluginCode 删除 */
    public void delete(String pluginCode) {
        pluginRepository.findByPluginCode(pluginCode).ifPresent(p -> pluginRepository.delete(p));
    }
}

