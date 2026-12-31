package com.example.demo.service;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.impl.CacheConsistencyDemoServiceImpl;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.data.redis.core.ValueOperations;

import java.util.Optional;
import java.util.concurrent.TimeUnit;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;
import static org.mockito.Mockito.lenient;

@ExtendWith(MockitoExtension.class)
class CacheConsistencyDemoServiceTest {

    @Mock
    private StringRedisTemplate redis;

    @Mock
    private ValueOperations<String, String> valueOps;

    @Mock
    private ProductMapper productMapper;

    @InjectMocks
    private CacheConsistencyDemoServiceImpl service;

    private final ObjectMapper objectMapper = new ObjectMapper();

    @BeforeEach
    void setUp() {
        lenient().when(redis.opsForValue()).thenReturn(valueOps);
        // 将真实 ObjectMapper 注入 service（绕过 @InjectMocks 不注入非 @Mock 对象的限制）
        service.objectMapper = objectMapper;
    }

    // ===== getProduct =====

    @Test
    void getProduct_cacheHit_returnsFromRedis() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(valueOps.get("demo:cs:1")).thenReturn(objectMapper.writeValueAsString(p));

        Product result = service.getProduct(1L);

        assertEquals(10, result.getStock());
        verify(productMapper, never()).findById(anyLong());
    }

    @Test
    void getProduct_cacheMiss_queriesDbAndStoresCache() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(valueOps.get("demo:cs:1")).thenReturn(null);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        Product result = service.getProduct(1L);

        assertEquals(10, result.getStock());
        verify(valueOps).set(eq("demo:cs:1"), anyString(), eq(60L), eq(TimeUnit.SECONDS));
    }

    // ===== updateBad =====

    @Test
    void updateBad_failDb_true_cacheIsPolluted() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        assertThrows(RuntimeException.class, () -> service.updateBad(1L, 999, true));

        // 缓存已被写入（脏数据）
        verify(valueOps).set(eq("demo:cs:1"), anyString(), eq(60L), eq(TimeUnit.SECONDS));
        // DB 未被更新
        verify(productMapper, never()).updateStock(anyLong(), anyInt());
    }

    @Test
    void updateBad_failDb_false_cacheAndDbBothUpdated() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));
        when(productMapper.updateStock(1L, 999)).thenReturn(1);

        Product result = service.updateBad(1L, 999, false);

        assertEquals(999, result.getStock());
        verify(valueOps).set(eq("demo:cs:1"), anyString(), eq(60L), eq(TimeUnit.SECONDS));
        verify(productMapper).updateStock(1L, 999);
    }

    // ===== updateGood =====

    @Test
    void updateGood_failDb_true_cacheUntouched() {
        assertThrows(RuntimeException.class, () -> service.updateGood(1L, 999, true));

        // 缓存未被修改（也未被删除）
        verify(valueOps, never()).set(anyString(), anyString(), anyLong(), any());
        verify(redis, never()).delete(anyString());
        verify(productMapper, never()).updateStock(anyLong(), anyInt());
    }

    @Test
    void updateGood_failDb_false_dbWrittenAndCacheEvicted() throws Exception {
        Product p = product(1L, "商品A", 999);
        when(productMapper.updateStock(1L, 999)).thenReturn(1);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        Product result = service.updateGood(1L, 999, false);

        assertEquals(999, result.getStock());
        verify(productMapper).updateStock(1L, 999);
        verify(redis).delete("demo:cs:1");
    }

    // ===== evict =====

    @Test
    void evict_deletesRedisKey() {
        service.evict(1L);
        verify(redis).delete("demo:cs:1");
    }

    // ===== 工具方法 =====

    private Product product(Long id, String name, int stock) {
        Product p = new Product();
        p.setId(id);
        p.setName(name);
        p.setStock(stock);
        p.setVersion(1);
        return p;
    }
}
