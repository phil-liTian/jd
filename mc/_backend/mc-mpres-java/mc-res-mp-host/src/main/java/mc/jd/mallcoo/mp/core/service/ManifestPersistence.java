package mc.jd.mallcoo.mp.core.service;

import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.nio.file.AtomicMoveNotSupportedException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.nio.file.StandardCopyOption;
import java.util.Optional;

@Component
public class ManifestPersistence {

    private static final Logger log = LoggerFactory.getLogger(ManifestPersistence.class);

    private final ObjectMapper objectMapper;
    private final Path file;

    public ManifestPersistence(ObjectMapper objectMapper, @Value("${cdn.storage.file}") String file) {
        this.objectMapper = objectMapper;
        this.file = Paths.get(file).toAbsolutePath();
    }

    public Path getFile() {
        return file;
    }

    public Optional<ManifestSnapshot> load() {
        if (!Files.isRegularFile(file)) {
            log.info("未找到持久化配置 {}，使用 application 基线清单", file);
            return Optional.empty();
        }
        try {
            ManifestSnapshot snapshot = objectMapper.readValue(file.toFile(), ManifestSnapshot.class);
            if (snapshot == null || snapshot.resources() == null) {
                throw new IOException("文件内容缺少 resources 字段");
            }
            log.info("已从 {} 恢复配置", file);
            return Optional.of(snapshot);
        } catch (Exception e) {
            log.error("读取持久化配置失败，回退到 application 基线清单: {}", file, e);
            quarantine();
            return Optional.empty();
        }
    }

    public void save(ManifestSnapshot snapshot) throws IOException {
        Path parent = file.getParent();
        if (parent != null) {
            Files.createDirectories(parent);
        }
        Path tmp = file.resolveSibling(file.getFileName() + ".tmp");
        objectMapper.writerWithDefaultPrettyPrinter().writeValue(tmp.toFile(), snapshot);
        try {
            Files.move(tmp, file, StandardCopyOption.REPLACE_EXISTING, StandardCopyOption.ATOMIC_MOVE);
        } catch (AtomicMoveNotSupportedException e) {
            Files.move(tmp, file, StandardCopyOption.REPLACE_EXISTING);
        }
    }

    private void quarantine() {
        try {
            Files.move(file, file.resolveSibling(file.getFileName() + ".corrupt-" + System.currentTimeMillis()));
        } catch (IOException e) {
            log.warn("重命名损坏的配置文件失败: {}", file, e);
        }
    }
}
