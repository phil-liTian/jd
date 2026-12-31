package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.dto.UserDTO;
import com.example.demo.entity.User;
import com.example.demo.mapstruct.UserMapper;
import com.example.demo.service.UserService;
import com.example.demo.vo.UserVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@Tag(name = "用户管理", description = "用户 CRUD 接口")
@RestController
@RequestMapping("/api/users")
public class UserController {

    @Autowired
    private UserService userService;

    @Autowired
    private UserMapper userMapper;

    @Operation(summary = "创建用户")
    @PostMapping
    public Result<UserVO> create(@Valid @RequestBody UserDTO dto) {
        return Result.success(userMapper.toVO(userService.create(toEntity(dto))));
    }

    @Operation(summary = "查询所有用户")
    @GetMapping("/list")
    public Result<List<UserVO>> list() {
        return Result.success(userMapper.toVOList(userService.findAll()));
    }

    @Operation(summary = "查询单个用户")
    @GetMapping("/detail")
    public Result<UserVO> detail(@Parameter(description = "用户 ID", example = "1") @RequestParam Long id) {
        return Result.success(userMapper.toVO(userService.findById(id)));
    }

    @Operation(summary = "更新用户")
    @PutMapping
    public Result<UserVO> update(@Valid @RequestBody UserDTO dto) {
        return Result.success(userMapper.toVO(userService.update(toEntity(dto))));
    }

    @Operation(summary = "删除用户")
    @DeleteMapping
    public Result<Void> delete(@Parameter(description = "用户 ID", example = "1") @RequestParam Long id) {
        userService.deleteById(id);
        return Result.success();
    }

    @Operation(summary = "批量创建用户")
    @PostMapping("/batch")
    public Result<List<UserVO>> batchCreate(@RequestBody List<UserDTO> dtos) {
        List<User> users = dtos.stream().map(this::toEntity).collect(java.util.stream.Collectors.toList());
        return Result.success(userMapper.toVOList(userService.batchCreate(users)));
    }

    private User toEntity(UserDTO dto) {
        User user = new User();
        user.setId(dto.getId());
        user.setUsername(dto.getUsername());
        user.setEmail(dto.getEmail());
        user.setPhone(dto.getPhone());
        user.setAge(dto.getAge());
        return user;
    }
}
