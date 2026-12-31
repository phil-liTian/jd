# 测试生成

## 触发条件

当需要为 Java 代码生成测试用例时使用：
- 新增 Service 方法后编写单元测试
- 验证业务逻辑正确性
- 回归测试

## 测试框架

本项目使用 JUnit + Mockito。

## 测试模板

### Service 单元测试

```java
package com.jd.mallcoo.custom.core.service.custom;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class GHServiceTest {

    @InjectMocks
    private GHService ghService;

    @Mock
    private GHPetInfoMapper petInfoMapper;

    @Mock
    private GHPetBreedMapper petBreedMapper;

    @Test
    void getPetList_shouldReturnList() {
        // Arrange
        var request = new BaseUserIdRequest();
        request.setMallID(1L);
        request.setUserID(100L);
        when(petInfoMapper.selectByUserId(1L, 100L)).thenReturn(List.of(mockPet()));

        // Act
        var result = ghService.getPetList(request);

        // Assert
        assertNotNull(result);
        assertEquals(1, result.getList().size());
    }

    @Test
    void deletePet_shouldRemoveTagWhenNoPetsLeft() {
        // Arrange
        var request = new GHDeletePetRequest();
        request.setPetId(1L);
        request.setUserID(100L);
        request.setMallID(1L);
        when(petInfoMapper.selectById(1L)).thenReturn(mockPet());
        when(petInfoMapper.countByUserId(1L, 100L)).thenReturn(0);

        // Act
        var result = ghService.deletePet(request);

        // Assert
        assertTrue(result);
        verify(petInfoMapper).softDelete(1L);
    }

    private GHPetInfo mockPet() {
        var pet = new GHPetInfo();
        pet.setId(1L);
        pet.setUserId(100L);
        pet.setName("布丁");
        pet.setBreedName("金毛寻回犬");
        pet.setStatus(1);
        return pet;
    }
}
```

## 测试要求

- 覆盖正常路径和异常路径
- Mock 外部依赖（Mapper、ThirdApi）
- 测试方法命名：`methodName_shouldExpectedBehavior`
- 每个公共方法至少一个正向和一个反向测试
- 使用 `@Test` 注解，不使用 `@RunWith`（JUnit 5）
