package com.example.demo.service;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.impl.OptimisticLockServiceImpl;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.Optional;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;
import static org.mockito.ArgumentMatchers.*;

@ExtendWith(MockitoExtension.class)
class OptimisticLockServiceTest {

    @Mock
    private ProductMapper productMapper;

    @InjectMocks
    private OptimisticLockServiceImpl optimisticLockService;

    @Test
    void deductStock_whenVersionMatches_succeeds() {
        Product p = new Product();
        p.setId(1L); p.setStock(5); p.setVersion(3);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));
        when(productMapper.updateStockByVersion(1L, 3)).thenReturn(1);

        assertDoesNotThrow(() -> optimisticLockService.deductStock(1L));
        verify(productMapper).updateStockByVersion(1L, 3);
    }

    @Test
    void deductStock_whenVersionMismatch_throwsException() {
        Product p = new Product();
        p.setId(1L); p.setStock(5); p.setVersion(3);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));
        when(productMapper.updateStockByVersion(1L, 3)).thenReturn(0);

        RuntimeException ex = assertThrows(RuntimeException.class,
                () -> optimisticLockService.deductStock(1L));
        assertTrue(ex.getMessage().contains("库存竞争失败"));
    }

    @Test
    void deductStock_whenStockIsZero_throwsException() {
        Product p = new Product();
        p.setId(1L); p.setStock(0); p.setVersion(3);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        RuntimeException ex = assertThrows(RuntimeException.class,
                () -> optimisticLockService.deductStock(1L));
        assertTrue(ex.getMessage().contains("库存不足"));
        verify(productMapper, never()).updateStockByVersion(anyLong(), anyInt());
    }
}
