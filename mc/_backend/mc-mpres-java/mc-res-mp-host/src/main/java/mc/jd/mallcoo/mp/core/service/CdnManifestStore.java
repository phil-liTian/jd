package mc.jd.mallcoo.mp.core.service;

import jakarta.annotation.PostConstruct;
import mc.jd.mallcoo.mp.core.config.CdnManifestProperties;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@Component
public class CdnManifestStore {

    private static final int MAX_HISTORY = 20;
    private static final Logger log = LoggerFactory.getLogger(CdnManifestStore.class);

    private final CdnManifestProperties properties;
    private final ManifestPersistence persistence;
    private volatile Map<String, Object> manifestData = new LinkedHashMap<>();
    private volatile String persistError;
    private final Deque<Map<String, List<String>>> history = new ArrayDeque<>();

    public CdnManifestStore(CdnManifestProperties properties, ManifestPersistence persistence) {
        this.properties = properties;
        this.persistence = persistence;
    }

    @PostConstruct
    public synchronized void init() {
        Optional<ManifestSnapshot> snapshot = persistence.load();
        if (snapshot.isPresent()) {
            restoreHistory(snapshot.get().history());
            replace(normalize(snapshot.get().resources()), false);
        } else {
            replace(properties.toResources(), false);
            persist();
        }
    }

    public Map<String, Object> getManifest() {
        return manifestData;
    }

    public Map<String, List<String>> getResources() {
        @SuppressWarnings("unchecked")
        Map<String, List<String>> data = (Map<String, List<String>>) manifestData.get("data");
        return copyResources(data);
    }

    public String getPersistError() {
        return persistError;
    }

    public String getStorageFile() {
        return persistence.getFile().toString();
    }

    public synchronized void updateManifest(Map<String, List<String>> newResources) {
        pushHistory();
        replace(normalize(newResources), true);
        persist();
    }

    public synchronized Map<String, Object> rollbackAll() {
        if (history.isEmpty()) {
            throw new IllegalStateException("没有可回滚的历史配置");
        }
        Map<String, List<String>> previous = history.removeLast();
        replace(previous, true);
        persist();
        return manifestData;
    }

    public synchronized Map<String, Object> rollbackResource(String category, String urlContains, String timestamp) {
        Map<String, List<String>> current = getResources();
        List<String> urls = current.get(category);
        if (urls == null) {
            throw new IllegalArgumentException("未知分类: " + category);
        }
        boolean replaced = false;
        List<String> next = new ArrayList<>();
        for (String url : urls) {
            if (urlContains != null && url.contains(urlContains)) {
                next.add(replaceTimestamp(url, timestamp));
                replaced = true;
            } else {
                next.add(url);
            }
        }
        if (!replaced) {
            throw new IllegalArgumentException("未找到匹配资源: " + urlContains);
        }
        current.put(category, next);
        pushHistory();
        replace(current, true);
        persist();
        return manifestData;
    }

    public synchronized List<Map<String, List<String>>> historySnapshot() {
        return new ArrayList<>(history);
    }

    private void persist() {
        try {
            persistence.save(new ManifestSnapshot(getResources(), new ArrayList<>(history), System.currentTimeMillis()));
            persistError = null;
        } catch (IOException e) {
            persistError = e.getMessage();
            log.error("持久化配置失败，重启后将丢失本次变更: {}", persistence.getFile(), e);
        }
    }

    private void restoreHistory(List<Map<String, List<String>>> restored) {
        history.clear();
        if (restored == null) {
            return;
        }
        for (Map<String, List<String>> item : restored) {
            history.addLast(copyResources(item));
        }
        while (history.size() > MAX_HISTORY) {
            history.removeFirst();
        }
    }

    private void pushHistory() {
        history.addLast(getResources());
        while (history.size() > MAX_HISTORY) {
            history.removeFirst();
        }
    }

    private void replace(Map<String, List<String>> resources, boolean updated) {
        Map<String, Object> next = new LinkedHashMap<>();
        next.put("code", 0);
        next.put("updated", updated);
        next.put("ts", System.currentTimeMillis());
        next.put("data", copyResources(resources));
        this.manifestData = next;
    }

    private Map<String, List<String>> normalize(Map<String, List<String>> incoming) {
        Map<String, List<String>> resources = new LinkedHashMap<>();
        resources.put("styles", copyList(incoming.get("styles")));
        resources.put("headScripts", copyList(incoming.get("headScripts")));
        resources.put("bodyScripts", copyList(incoming.get("bodyScripts")));
        return resources;
    }

    private Map<String, List<String>> copyResources(Map<String, List<String>> source) {
        Map<String, List<String>> copy = new LinkedHashMap<>();
        if (source == null) {
            copy.put("styles", new ArrayList<>());
            copy.put("headScripts", new ArrayList<>());
            copy.put("bodyScripts", new ArrayList<>());
            return copy;
        }
        copy.put("styles", copyList(source.get("styles")));
        copy.put("headScripts", copyList(source.get("headScripts")));
        copy.put("bodyScripts", copyList(source.get("bodyScripts")));
        return copy;
    }

    private List<String> copyList(List<String> source) {
        return source == null ? new ArrayList<>() : new ArrayList<>(source);
    }

    private String replaceTimestamp(String url, String timestamp) {
        if (timestamp == null || timestamp.isBlank()) {
            throw new IllegalArgumentException("timestamp 不能为空");
        }
        if (url.contains("_t=")) {
            return url.replaceAll("([?&]_t=)[^&]*", "$1" + timestamp);
        }
        return url + (url.contains("?") ? "&" : "?") + "_t=" + timestamp;
    }
}
