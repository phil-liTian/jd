package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategoryPageRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategorySaveRequest;
import com.jd.mallcoo.mp.host.mp.service.MallCategoryService;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.AutoIncrementedRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryPageCondition;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.mp.core.service.MalllService;
import com.jd.mallcoo.mp.mp.core.service.ShopService;
import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.test.util.ReflectionTestUtils;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyInt;
import static org.mockito.ArgumentMatchers.anyLong;
import static org.mockito.ArgumentMatchers.anyString;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

/** 业态 V2 服务的关键业务约束。 */
public class MallCategoryServiceTest {
    private MallCategoryService service;
    private MallCategoryRepo categoryRepo;
    private AutoIncrementedRepo incrementedRepo;
    private ShopService shopService;

    @BeforeEach
    public void setUp() {
        categoryRepo = mock(MallCategoryRepo.class);
        incrementedRepo = mock(AutoIncrementedRepo.class);
        shopService = mock(ShopService.class);
        service = new MallCategoryService();
        ReflectionTestUtils.setField(service, "categoryRepo", categoryRepo);
        ReflectionTestUtils.setField(service, "incrementedRepo", incrementedRepo);
        ReflectionTestUtils.setField(service, "shopService", shopService);
        ReflectionTestUtils.setField(service, "mallService", mock(MalllService.class));
    }

    @Test
    public void shouldInsertNormalCategory_whenStatusIsAbsent() {
        when(incrementedRepo.getIncValue(anyLong(), anyString(), anyString(), anyInt(), anyLong()))
                .thenReturn(100L);

        service.save(saveRequest(null, 0, "餐饮"), 7L, "操作员");

        ArgumentCaptor<MallCategory> inserted = ArgumentCaptor.forClass(MallCategory.class);
        verify(categoryRepo).insert(inserted.capture());
        assertEquals(Status.Normal.getCode(), inserted.getValue().getStatus());
        assertEquals(7L, inserted.getValue().getCreatorID());
        assertEquals(7L, inserted.getValue().getUpdatorID());
        assertEquals(1, inserted.getValue().getLevel());
    }

    @Test
    public void shouldRejectDeletion_whenShopUsesCategory() {
        MallCategory category = category(12L, 123, "餐饮");
        when(categoryRepo.findById(1L)).thenReturn(category);
        when(categoryRepo.findListByMallIDAndParentID(12L, 123)).thenReturn(List.of());
        when(shopService.hasShopUsingCategory(12L, 123)).thenReturn(true);

        IllegalArgumentException exception = assertThrows(IllegalArgumentException.class,
                () -> service.deleteById(1L, 7L, "操作员"));

        assertTrue(exception.getMessage().contains("商户使用"));
        verify(categoryRepo, never()).updateStatus(anyLong(), anyInt(), anyLong(), anyString());
    }

    @Test
    public void shouldSyncShopName_whenCategoryIsRenamed() {
        MallCategory category = category(12L, 123, "旧名称");
        when(categoryRepo.findById(1L)).thenReturn(category);

        service.save(saveRequest(1L, 0, "新名称"), 7L, "操作员");

        verify(categoryRepo).update(category);
        verify(shopService).syncCategoryName(12L, 123, "新名称", true, 7L, "操作员");
    }

    @Test
    public void shouldReturnEmptyPage_whenNoCategoryMatches() {
        MallCategoryPageRequest request = new MallCategoryPageRequest();
        request.setMallId(12L);
        request.setParentCode(100);
        when(categoryRepo.pageByCondition(any(MallCategoryPageCondition.class)))
                .thenReturn(new Pager<>(1, 10, 0, null));

        Pager<?> result = service.pageByCondition(request);

        assertEquals(0, result.getTotalCount());
        assertTrue(result.getData().isEmpty());
        ArgumentCaptor<MallCategoryPageCondition> condition =
                ArgumentCaptor.forClass(MallCategoryPageCondition.class);
        verify(categoryRepo).pageByCondition(condition.capture());
        assertEquals(100, condition.getValue().parentCode());
        assertEquals(1, condition.getValue().pageIndex());
        assertEquals(10, condition.getValue().pageSize());
    }

    @Test
    public void shouldRejectPageQuery_whenRequestIsNull() {
        assertThrows(IllegalArgumentException.class, () -> service.pageByCondition(null));
        verify(categoryRepo, never()).pageByCondition(any(MallCategoryPageCondition.class));
    }

    @Test
    public void shouldRejectPageQuery_whenPageIndexIsInvalid() {
        MallCategoryPageRequest request = new MallCategoryPageRequest();
        request.setMallId(12L);
        for (Integer pageIndex : new Integer[]{null, 0, -1}) {
            request.setPageIndex(pageIndex);
            assertThrows(IllegalArgumentException.class, () -> service.pageByCondition(request));
        }
        verify(categoryRepo, never()).pageByCondition(any(MallCategoryPageCondition.class));
    }

    @Test
    public void shouldRejectPageQuery_whenPageSizeIsInvalid() {
        MallCategoryPageRequest request = new MallCategoryPageRequest();
        request.setMallId(12L);
        for (Integer pageSize : new Integer[]{null, 0, -1}) {
            request.setPageSize(pageSize);
            assertThrows(IllegalArgumentException.class, () -> service.pageByCondition(request));
        }
        verify(categoryRepo, never()).pageByCondition(any(MallCategoryPageCondition.class));
    }

    private MallCategorySaveRequest saveRequest(Long id, int parentCode, String name) {
        MallCategorySaveRequest request = new MallCategorySaveRequest();
        request.setId(id);
        request.setMallId(12L);
        request.setParentCode(parentCode);
        request.setName(name);
        return request;
    }

    private MallCategory category(Long mallId, int code, String name) {
        MallCategory category = new MallCategory();
        category.setId(1L);
        category.setMallID(mallId);
        category.setCode(code);
        category.setParentID(0);
        category.setName(name);
        category.setStatus(Status.Normal.getCode());
        return category;
    }
}
