package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.dto.ArticleDTO;
import com.example.demo.mapstruct.ArticleMapper;
import com.example.demo.service.ArticleService;
import com.example.demo.vo.ArticleVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@Tag(name = "文章管理（MongoDB）", description = "演示 Spring Data MongoDB Repository 基本 CRUD")
@RestController
@RequestMapping("/articles")
public class ArticleController {

    @Autowired
    private ArticleService articleService;

    @Autowired
    private ArticleMapper articleMapper;

    @Operation(summary = "创建文章")
    @PostMapping("/create")
    public Result<ArticleVO> create(@Valid @RequestBody ArticleDTO dto) {
        return Result.success(articleMapper.toVO(articleService.create(dto)));
    }

    @Operation(summary = "查询所有文章")
    @GetMapping("/list")
    public Result<List<ArticleVO>> list() {
        return Result.success(articleMapper.toVOList(articleService.listAll()));
    }

    @Operation(summary = "按 ID 查询文章")
    @GetMapping("/detail")
    public Result<ArticleVO> detail(
            @Parameter(description = "文章 ID", example = "64f1a2b3c4d5e6f7a8b9c0d1")
            @RequestParam String id) {
        return Result.success(articleMapper.toVO(articleService.getById(id)));
    }

    @Operation(summary = "更新文章（DTO 中 id 必传）")
    @PutMapping("/update")
    public Result<ArticleVO> update(@Valid @RequestBody ArticleDTO dto) {
        return Result.success(articleMapper.toVO(articleService.update(dto)));
    }

    @Operation(summary = "删除文章")
    @DeleteMapping("/delete")
    public Result<Void> delete(
            @Parameter(description = "文章 ID", example = "64f1a2b3c4d5e6f7a8b9c0d1")
            @RequestParam String id) {
        articleService.deleteById(id);
        return Result.success();
    }
}
