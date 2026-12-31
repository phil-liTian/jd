package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.mp.service.log.OpeLogService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import com.alibaba.fastjson.JSONObject;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 日志查询控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/OpeLog/")
@Tag(name = "日志查询")
public class OpeLogController extends BaseController {

    @Autowired
    private OpeLogService opeLogService;

    /**
     * 日志查询列表页面
     *
     * @param mallID 商场ID
     * @return 页面基础数据
//     */
//    @GetMapping("List")
//    @Operation(summary = "日志查询列表页面")
//    public Result<Long> list(@RequestParam Long mallID) {
//        return Result.success(mallID);
//    }

    /**
     * 通过查询条件查询日志列表
     *
     * @param mallID            商场ID
     * @param type              日志类型
     * @param tableName         查询表
     * @param operatingName     操作人
     * @param operatingTimeBegin 操作时间开始
     * @param operatingTimeEnd   操作时间结束
     * @param jsFunc            方法
     * @param pageIndex         当前页
     * @param pageSize          每页显示
     * @return 分页结果
     */
    @GetMapping("ListView")
    @Operation(summary = "日志查询列表")
    public Result<Map<String, Object>> listView(
            @RequestParam(required = false) Long mallID,
            @RequestParam int type,
            @RequestParam(required = false) String tableName,
            @RequestParam(required = false) String operatingName,
            @RequestParam(required = false) LocalDateTime operatingTimeBegin,
            @RequestParam(required = false) LocalDateTime operatingTimeEnd,
            @RequestParam String jsFunc,
            @RequestParam(defaultValue = "1") int pageIndex,
            @RequestParam(defaultValue = "10") int pageSize) {
        
        // 构建查询条件
        JSONObject query = new JSONObject();
        
        if (mallID != null && mallID > 0) {
            query.put("MallID", mallID);
        }
        
        if ( type > 0) {
            query.put("Type", type);
        }
        
        if (tableName != null && !tableName.isEmpty()) {
            query.put("TableName", tableName);
        }
        
        if (operatingName != null && !operatingName.isEmpty()) {
            query.put("OperatingName", operatingName);
        }
        
        // 时间范围查询
        if (operatingTimeBegin != null || operatingTimeEnd != null) {
            JSONObject timeQuery = new JSONObject();
            if (operatingTimeBegin != null) {
                timeQuery.put("$gte", operatingTimeBegin.toString());
            }
            if (operatingTimeEnd != null) {
                timeQuery.put("$lt", operatingTimeEnd.toString());
            }
            query.put("OperatingTime", timeQuery);
        }
        
        long count = 0;
        List<OperatingLog> opelist = null;
        var result = opeLogService.getList(query.toJSONString(),"","",0,0, pageIndex, pageSize,0,0,null,new ArrayList<>());
        Map<String, Object> map=new HashMap<>();
        map.put("List",result.getOpeList());
        map.put("Total",result.getCount());
        map.put("PageIndex",pageIndex);
        map.put("PageSize",pageSize);
        return ResultBuilder.success(map);
    }

    /**
     * 获取单条日志数据
     *
     * @param id 日志ID
     * @return 日志详情
     */
    @GetMapping("GetData")
    @Operation(summary = "获取单条日志数据")
    public Result getData(@RequestParam Long id) {
        JSONObject query = new JSONObject();
        if (id != null && id > 0) {
            query.put("id", id);
        }

        var list = opeLogService.getBsonById(query.toJSONString());
        return ResultBuilder.success(list);
    }
}
