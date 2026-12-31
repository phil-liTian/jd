package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.response.todo.TodoDoEditResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.todo.TodoListResponse;
import com.jd.mallcoo.mp.mp.contract.request.todo.TodoDoEditRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.todo.TodoListViewResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.Basic.BasicDataDict;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.TodoRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.TodoStatisticsRepo;
import com.jd.mallcoo.mp.pojo.dto.TodoDTO;
import com.jd.mallcoo.mp.pojo.dto.TodoMapper;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.pojo.entity.index.Todo;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 待处理事项控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.TodoController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Todo/")
@Tag(name = "待处理事项管理")
public class TodoController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(TodoController.class);

    @Autowired
    private TodoRepo todoRepo;

    @Autowired
    private TodoStatisticsRepo todoStatisticsRepo;

    @Autowired
    private BasicDataDict basicDataDict;

    /**
     * 待处理事项列表页面
     *
     * @return 页面数据
     */
    @GetMapping("List")
    @Operation(summary = "待处理事项列表页面")
    @CheckPermission(Permission.TODO_LIST)
    public ApiResponse<TodoListResponse> list() {
        try {
            List<BasicData> basicDataList = basicDataDict.getBasicDictOptions("2");
            List<TodoListResponse.TodoType> todoList = new ArrayList<>();

            if (basicDataList != null) {
                for (BasicData item : basicDataList) {
                    TodoListResponse.TodoType todoType = new TodoListResponse.TodoType();
                    todoType.setCode(item.getCode());
                    todoType.setName(item.getName());
                    todoType.setSort(item.getSortNum() != null ? item.getSortNum().intValue() : null);
                    todoList.add(todoType);
                }
            }

            TodoListResponse response = new TodoListResponse();
            response.setTodoList(todoList);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取待处理事项列表失败", ex);
            return ApiResponse.fail("获取待处理事项列表失败: " + ex.getMessage());
        }
    }

    /**
     * 获取待处理事项列表视图
     *
     * @param jsFunc 回调方法
     * @param pageIndex 页数
     * @param pageSize 数量
     * @return 列表数据
     */
    @GetMapping("ListView")
    @Operation(summary = "获取待处理事项列表")
    @CheckPermission(Permission.TODO_LIST)
    public ApiResponse<Pager<TodoDTO>> listView(
            @RequestParam(required = false, defaultValue = "",name = "jsFunc") @Parameter(description = "回调方法") String jsFunc,
            @RequestParam(required = false, defaultValue = "1" ,name = "pageIndex") @Parameter(description = "页数" ) Integer pageIndex,
            @RequestParam(required = false, defaultValue = "20",name = "pageSize") @Parameter(description = "数量") Integer pageSize) {
        try {
            List<Todo> todoList = todoRepo.findList(pageIndex, pageSize);
            long totalCount = todoRepo.count();

            TodoListViewResponse response = new TodoListViewResponse();
            Pager<TodoDTO> pager = new Pager<>(pageIndex, pageSize, totalCount, TodoMapper.INSTANCE.toDTOList(todoList));
            response.setPager(pager);

            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取待处理事项列表视图失败", ex);
            return ApiResponse.fail("获取待处理事项列表视图失败: " + ex.getMessage());
        }
    }

    /**
     * 待处理事项新增/编辑-保存
     *
     * @param request 编辑请求
     * @return 操作结果
     */
    @PostMapping("TodoDoEdit")
    @Operation(summary = "待处理事项新增/编辑")
    @CheckPermission(Permission.TODO_EDIT)
    public ApiResponse<TodoDoEditResponse> todoDoEdit(@RequestBody TodoDoEditRequest request) {

        if (request == null || request.getPostData() == null) {
            return ApiResponse.success(TodoDoEditResponse.fail("参数不能为空"));
        }

        Long updateID = getCurrentUserId();
        String updateName = getCurrentUserName();

        try {
            TodoDoEditRequest.TodoData todoData = request.getPostData();
            TodoDTO todoDTO = new TodoDTO();
            todoDTO.setId(todoData.getId());
            todoDTO.setCode(todoData.getCode());
            todoDTO.setName(todoData.getName());
            todoDTO.setDesc(todoData.getDesc());
            todoDTO.setUrl(todoData.getUrl());

            Todo model = TodoMapper.INSTANCE.toEntity(todoDTO);
            if (model == null) {
                return ApiResponse.success(TodoDoEditResponse.fail("转换参数失败"));
            }
            TodoDTO todoDict = null;
            boolean flag = false;

            if (model.getId() != null && model.getId() > 0) {
                // 编辑
                if (Boolean.FALSE.equals(request.getSimilarCode())) {
                    boolean isExistsCode = todoRepo.existsByCode(model.getCode());
                    if (isExistsCode) {
                        return ApiResponse.success(TodoDoEditResponse.fail("保存失败,所属类型重复"));
                    }
                }
                if (Boolean.FALSE.equals(request.getSimilarName())) {
                    boolean isExistsName = todoRepo.existsByName(model.getName());
                    if (isExistsName) {
                        return ApiResponse.success(TodoDoEditResponse.fail("保存失败,名称重复"));
                    }
                }

                model.setUpdatorId(updateID);
                model.setUpdator(updateName);
                model.setUpdateTime(LocalDateTime.now());
                boolean result = todoRepo.update(model);
                todoDict = TodoMapper.INSTANCE.toDTO(model);
                flag = result;
            } else {
                // 新增
                // 验证code格式：只能包含数字和字母
                String pattern = "^[0-9a-zA-Z]*$";
                if (!Pattern.matches(pattern, model.getCode())) {
                    return ApiResponse.success(TodoDoEditResponse.fail("code 请输入数字或者字母"));
                }

                boolean isExistsCode = todoRepo.existsByCode(model.getCode());
                if (isExistsCode) {
                    return ApiResponse.success(TodoDoEditResponse.fail("保存失败,所属类型重复"));
                }

                boolean isExistsName = todoRepo.existsByName(model.getName());
                if (isExistsName) {
                    return ApiResponse.success(TodoDoEditResponse.fail("保存失败,名称重复"));
                }

                model.setStatus(Status.Normal.getCode());
                model.setCreaterId(updateID);
                model.setCreater(updateName);
                model.setCreateTime(LocalDateTime.now());
                todoRepo.insert(model);
                flag = true;
                todoDict = TodoMapper.INSTANCE.toDTO(model);
            }

            if (flag) {
                return ApiResponse.success(TodoDoEditResponse.success(todoDict));
            } else {
                return ApiResponse.success(TodoDoEditResponse.fail("保存失败"));
            }
        } catch (Exception ex) {
            logger.error("待处理事项编辑失败", ex);
            return ApiResponse.success(TodoDoEditResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 逻辑删除，修改状态为-1
     *
     * @param id 唯一号ID
     * @return 操作结果
     */
    @PostMapping("UpdateStatus")
    @Operation(summary = "逻辑删除待处理事项")
    @CheckPermission(Permission.TODO_EDIT)
    public ApiResponse<Boolean> updateStatus(
            @RequestParam(name = "id") @Parameter(description = "唯一号ID") Long id) {
        try {
            Long updateID = getCurrentUserId();
            String updateName = getCurrentUserName();

            todoRepo.deleteById(id, updateID, updateName);
            todoStatisticsRepo.updateStatus(id);

            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("逻辑删除待处理事项失败", ex);
            return ApiResponse.fail("删除失败: " + ex.getMessage());
        }
    }
}