package com.jd.mallcoo.mp.service;

import com.alibaba.excel.cache.ReadCache;
import com.alibaba.excel.context.AnalysisContext;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.io.IOException;
import java.io.RandomAccessFile;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.Arrays;

/**
 * EasyExcel 共享字符串磁盘缓存。
 *
 * <p>EasyExcel 2.2.8 对较大的 sharedStrings.xml 默认使用 Ehcache。Ehcache 的对象大小估算会在
 * Java 17 下反射访问 JDK 集合私有字段并产生 InaccessibleObjectException。这里仅在内存保存
 * offset/length 索引，字符串正文写入临时文件，避免 Ehcache 反射和全量字符串驻留堆内存。</p>
 */
final class EvaluationSetDiskReadCache implements ReadCache {
    private static final Logger logger = LoggerFactory.getLogger(EvaluationSetDiskReadCache.class);
    private static final int INITIAL_CAPACITY = 1024;

    private long[] offsets = new long[INITIAL_CAPACITY];
    private int[] lengths = new int[INITIAL_CAPACITY];
    private int size;
    private Path cachePath;
    private RandomAccessFile cacheFile;

    @Override
    public void init(AnalysisContext analysisContext) {
        try {
            cachePath = Files.createTempFile("evaluation-set-shared-strings-", ".cache");
            cacheFile = new RandomAccessFile(cachePath.toFile(), "rw");
        } catch (IOException exception) {
            throw new IllegalStateException("创建 Excel 共享字符串缓存失败", exception);
        }
    }

    @Override
    public void put(String value) {
        ensureInitialized();
        ensureCapacity(size + 1);
        try {
            offsets[size] = cacheFile.getFilePointer();
            if (value == null) {
                lengths[size] = -1;
            } else {
                var bytes = value.getBytes(StandardCharsets.UTF_8);
                lengths[size] = bytes.length;
                cacheFile.write(bytes);
            }
            size++;
        } catch (IOException exception) {
            throw new IllegalStateException("写入 Excel 共享字符串缓存失败", exception);
        }
    }

    @Override
    public String get(Integer index) {
        if (index == null || index < 0 || index >= size) {
            return null;
        }
        ensureInitialized();
        var length = lengths[index];
        if (length < 0) {
            return null;
        }
        try {
            var bytes = new byte[length];
            cacheFile.seek(offsets[index]);
            cacheFile.readFully(bytes);
            return new String(bytes, StandardCharsets.UTF_8);
        } catch (IOException exception) {
            throw new IllegalStateException("读取 Excel 共享字符串缓存失败", exception);
        }
    }

    @Override
    public void putFinished() {
        // sharedStrings.xml 已经按顺序写完，无需额外刷新或构建索引。
    }

    @Override
    public void destroy() {
        if (cacheFile != null) {
            try {
                cacheFile.close();
            } catch (IOException exception) {
                logger.warn("关闭 Excel 共享字符串缓存失败 path={}", cachePath, exception);
            } finally {
                cacheFile = null;
            }
        }
        if (cachePath != null) {
            try {
                Files.deleteIfExists(cachePath);
            } catch (IOException exception) {
                logger.warn("删除 Excel 共享字符串缓存失败 path={}", cachePath, exception);
            } finally {
                cachePath = null;
            }
        }
        offsets = new long[0];
        lengths = new int[0];
        size = 0;
    }

    private void ensureInitialized() {
        if (cacheFile == null) {
            throw new IllegalStateException("Excel 共享字符串缓存尚未初始化");
        }
    }

    private void ensureCapacity(int requiredCapacity) {
        if (requiredCapacity <= offsets.length) {
            return;
        }
        var newCapacity = Math.max(requiredCapacity, offsets.length + (offsets.length >> 1));
        offsets = Arrays.copyOf(offsets, newCapacity);
        lengths = Arrays.copyOf(lengths, newCapacity);
    }
}
