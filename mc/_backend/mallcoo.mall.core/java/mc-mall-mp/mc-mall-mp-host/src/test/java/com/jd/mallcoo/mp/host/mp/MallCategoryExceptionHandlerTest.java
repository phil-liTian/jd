package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.common.exception.BizException;
import com.jd.mallcoo.mp.host.mp.advice.GlobalExceptionHandler;
import com.jd.mallcoo.mp.host.mp.advice.MallCategoryExceptionHandler;
import com.jd.mallcoo.mp.host.mp.controller.MallCategoryController;
import com.jd.mallcoo.mp.host.mp.contract.response.mallcategory.EditAllIconResponse;
import com.jd.mallcoo.mp.host.mp.service.MallCategoryService;
import com.jd.mallcoo.mp.mp.contract.response.shop.MallCategoryDto;
import org.junit.jupiter.api.Test;
import org.springframework.http.MediaType;
import org.springframework.mock.web.MockHttpServletResponse;
import org.springframework.test.util.ReflectionTestUtils;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.test.web.servlet.request.MockHttpServletRequestBuilder;
import org.springframework.test.web.servlet.setup.MockMvcBuilders;

import java.util.List;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;
import static org.junit.jupiter.api.Assertions.assertNull;

/** 验证业态 异常不会落入旧接口的异常响应处理器。 */
public class MallCategoryExceptionHandlerTest {

    @Test
    public void shouldReturnParentCategoriesDirectlyInDataArray() throws Exception {
        MallCategoryDto category = new MallCategoryDto();
        category.setCode(140);
        category.setName("停车");
        MallCategoryService service = new MallCategoryService() {
            @Override
            public List<MallCategoryDto> listParents(Long mallId) {
                return List.of(category);
            }
        };

        mockMvc(service)
                .perform(get("/mallCategory/listParentMallCategories").param("mallId", "10008"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.m").value(1))
                .andExpect(jsonPath("$.d").isArray())
                .andExpect(jsonPath("$.d[0].Code").value(140))
                .andExpect(jsonPath("$.d[0].Name").value("停车"))
                .andExpect(jsonPath("$.d.parentMallCategoryList").doesNotExist());
    }

    @Test
    public void shouldExposeCurrentRoute_whenLoadingImportContext() throws Exception {
        mockMvc(new MallCategoryService())
                .perform(get("/mallCategory/getMallCategoryImportContext").param("mallId", "10008"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.m").value(1))
                .andExpect(jsonPath("$.d.MallID").value(10008));
    }

    @Test
    public void shouldReturnMdeResponse_whenCategoryIsUsedByShop() throws Exception {
        MallCategoryService service = new MallCategoryService() {
            @Override
            public void deleteById(Long id, Long userId, String userName) {
                throw new IllegalArgumentException("该业态已被商户使用，无法删除");
            }
        };
        assertFailure(mockMvc(service), post("/mallCategory/deleteMallCategory").param("categoryId", "33120"),
                "该业态已被商户使用，无法删除");
    }

    @Test
    public void shouldReturnMdeResponse_forMissingParametersOnEveryParameterEndpoint() throws Exception {
        MockMvc mockMvc = mockMvc(new MallCategoryService());
        List<MockHttpServletRequestBuilder> requests = List.of(
                get("/mallCategory/listParentMallCategories"),
                get("/mallCategory/getMallCategoryEditData"),
                get("/mallCategory/getNextMallCategoryCode"),
                post("/mallCategory/changeMallCategoryStatus"),
                get("/mallCategory/checkMallCategoriesExist"),
                get("/mallCategory/getAllMallCategoryIcon"),
                get("/mallCategory/listChildMallCategoriesByParent"),
                post("/mallCategory/enableMallCategory"),
                post("/mallCategory/disableMallCategory"),
                post("/mallCategory/deleteMallCategory"),
                post("/mallCategory/exportMallCategories"),
                post("/mallCategory/changeMallCategoryRank"),
                get("/mallCategory/getMallCategoryImportContext"));
        for (MockHttpServletRequestBuilder request : requests) {
            mockMvc.perform(request)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.m").value(0))
                .andExpect(jsonPath("$.d").isEmpty())
                .andExpect(jsonPath("$.e").isNotEmpty())
                .andExpect(jsonPath("$.success").doesNotExist());
        }
    }

    @Test
    public void shouldReturnMdeResponse_forInvalidRequestParametersAndBodies() throws Exception {
        MockMvc mockMvc = mockMvc(new MallCategoryService());
        assertFailure(mockMvc, get("/mallCategory/getNextMallCategoryCode")
                .param("mallId", "10008").param("parentCode", "abc"), "参数格式错误：parentCode");
        assertFailure(mockMvc, get("/mallCategory/pageMallCategories")
                .param("mallId", "0"), "商场ID无效");
        assertFailure(mockMvc, get("/mallCategory/pageMallCategories")
                .param("mallId", "abc"), "参数格式错误：mallId");
        assertFailure(mockMvc, post("/mallCategory/saveMallCategory")
                .contentType(MediaType.APPLICATION_JSON).content("{坏的 JSON"), "请求数据格式错误");
        assertFailure(mockMvc, post("/mallCategory/saveMallCategory")
                .contentType(MediaType.APPLICATION_JSON).content("{\"mallId\":10008,\"parentCode\":0}"),
                "业态名称不能为空");
        assertFailure(mockMvc, post("/mallCategory/saveAllMallCategoryIcon")
                .contentType(MediaType.APPLICATION_JSON).content("{\"mallId\":0}"), "商场ID无效");
        assertFailure(mockMvc, post("/mallCategory/changeMallCategoryStatus")
                .param("categoryId", "1").param("status", "999"), "只能启用或禁用业态");
    }

    @Test
    public void shouldReturnMdeResponse_forBusinessAndUnexpectedExceptions() throws Exception {
        MallCategoryService service = new MallCategoryService() {
            @Override
            public EditAllIconResponse getAllIcon(Long mallId) {
                throw new BizException(5000, "图标不可用");
            }

            @Override
            public void changeRank(Long id, Integer rank, Long userId, String userName) {
                throw new IllegalStateException("数据库内部错误");
            }

            @Override
            public List<com.jd.mallcoo.mp.host.mp.contract.response.mallcategory.MallCategoryExportRow> exportRows(
                    Long mallId, String name, Integer parentId, Integer level, Integer status) {
                throw new IllegalStateException("导出内部错误");
            }
        };
        MockMvc mockMvc = mockMvc(service);
        assertFailure(mockMvc, get("/mallCategory/getAllMallCategoryIcon").param("mallId", "10008"),
                "图标不可用");
        assertFailure(mockMvc, post("/mallCategory/changeMallCategoryRank")
                .param("categoryId", "1").param("rank", "10"), "业态操作失败，请重试");
        assertFailure(mockMvc, post("/mallCategory/exportMallCategories")
                .param("mallId", "10008"), "业态操作失败，请重试");
    }

    @Test
    public void shouldClearExcelHeaders_whenExportFailsBeforeResponseIsCommitted() {
        MockHttpServletResponse response = new MockHttpServletResponse();
        response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        response.setHeader("Content-disposition", "attachment;filename=categories.xlsx");

        new MallCategoryExceptionHandler().handleException(new IllegalStateException("导出失败"), response);

        assertNull(response.getContentType());
        assertNull(response.getHeader("Content-disposition"));
    }

    private MockMvc mockMvc(MallCategoryService service) {
        MallCategoryController controller = new MallCategoryController();
        ReflectionTestUtils.setField(controller, "mallCategoryService", service);
        return MockMvcBuilders.standaloneSetup(controller)
                .setControllerAdvice(new MallCategoryExceptionHandler(), new GlobalExceptionHandler())
                .build();
    }

    private void assertFailure(MockMvc mockMvc, MockHttpServletRequestBuilder request, String message)
            throws Exception {
        mockMvc.perform(request)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.m").value(0))
                .andExpect(jsonPath("$.d").isEmpty())
                .andExpect(jsonPath("$.e").value(message))
                .andExpect(jsonPath("$.Code").doesNotExist())
                .andExpect(jsonPath("$.Message").doesNotExist())
                .andExpect(jsonPath("$.code").doesNotExist())
                .andExpect(jsonPath("$.data").doesNotExist())
                .andExpect(jsonPath("$.message").doesNotExist())
                .andExpect(jsonPath("$.success").doesNotExist());
    }
}
