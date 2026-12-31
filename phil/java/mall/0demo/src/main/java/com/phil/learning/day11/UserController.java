package com.phil.learning.day11;

import com.phil.learning.day12.*;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.validation.Valid;
import jakarta.validation.constraints.*;
import org.springframework.http.HttpStatus;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

@Tag(name = "用户 CRUD", description = "Day11–Day14 综合练习")
@RestController
@RequestMapping("/api/users")
@Validated
public class UserController {
    private final UserService service;
    public UserController(UserService service) { this.service = service; }
    @GetMapping @Operation(summary = "条件分页查询")
    public ApiResponse<PageResult<UserRow>> list(@RequestParam(defaultValue = "") String keyword,
            @RequestParam(defaultValue = "1") @Min(1) int page,
            @RequestParam(defaultValue = "10") @Min(1) @Max(100) int size) {
        return ApiResponse.success(service.list(keyword, page, size));
    }
    @GetMapping("/{id}") @Operation(summary = "查询一个用户")
    public ApiResponse<UserRow> get(@PathVariable @Positive long id) { return ApiResponse.success(service.get(id)); }
    @GetMapping("/plugin-page") @Operation(summary = "PageHelper 分页插件示例")
    public ApiResponse<PageResult<UserRow>> pluginPage(@RequestParam(defaultValue = "") String keyword,
            @RequestParam(defaultValue = "1") @Min(1) int page,
            @RequestParam(defaultValue = "10") @Min(1) @Max(100) int size) {
        return ApiResponse.success(service.listWithPlugin(keyword, page, size));
    }
    @GetMapping("/{id}/detail") @Operation(summary = "查询用户及角色（一对多 XML 映射）")
    public ApiResponse<UserDetail> detail(@PathVariable @Positive long id) { return ApiResponse.success(service.detail(id)); }
    @GetMapping("/{id}/assignments") @Operation(summary = "查询角色分配（多对一 association 映射）")
    public ApiResponse<java.util.List<UserRoleAssignment>> assignments(@PathVariable @Positive long id) {
        return ApiResponse.success(service.assignments(id));
    }
    @PostMapping @ResponseStatus(HttpStatus.CREATED) @Operation(summary = "创建用户")
    public ApiResponse<UserRow> create(@RequestBody @Valid UserRequest request) { return ApiResponse.success(service.create(request)); }
    @PutMapping("/{id}") @Operation(summary = "更新用户")
    public ApiResponse<UserRow> update(@PathVariable @Positive long id, @RequestBody @Valid UserRequest request) {
        return ApiResponse.success(service.update(id, request));
    }
    @DeleteMapping("/{id}") @Operation(summary = "逻辑删除用户")
    public ApiResponse<Void> delete(@PathVariable @Positive long id) { service.delete(id); return ApiResponse.success(null); }
}
