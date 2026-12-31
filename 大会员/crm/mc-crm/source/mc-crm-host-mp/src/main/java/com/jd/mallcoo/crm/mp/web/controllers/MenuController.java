package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.response.dto.MenuBoxDTO;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.io.Resource;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

import java.io.File;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Paths;

/**
 * 菜单控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-24
 */
@RestController
@Api(tags = "菜单")
@CheckMaint("XTCRM3.0")
public class MenuController {
    @Value(value = "classpath:menu.json")
    private Resource menuData;

    /**
     * 获取当前用户菜单结构
     *
     * @return
     * @throws IOException
     */
    @GetMapping("/menus")
    @ApiOperation("获取当前用户菜单结构")
    public BizResult<MenuBoxDTO> listMenus() throws IOException {
        MenuBoxDTO menu = getMenus();
        return new BizResult<>(menu);
    }

    private MenuBoxDTO getMenus() throws IOException {
        String menuJson = readMenuJson();
        MenuBoxDTO result = JsonUtil.parseObject(menuJson, MenuBoxDTO.class);
        return result;
    }

    private String readMenuJson() throws IOException {
        File file = menuData.getFile();
        StringBuilder sb = new StringBuilder();
        Files.readAllLines(Paths.get(file.getAbsolutePath()), StandardCharsets.UTF_8)
                .stream().forEach(p -> sb.append(p));
        return sb.toString();
    }
}
