package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.contract.request.activitycycle.AddCycleSessionRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.activitycycle.DelCycleSessionRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.activitycycle.EditSingleCycleSessionRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.activitycycle.AddCycleSessionResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.activitycycle.EditSingleCycleSessionResponse;
import com.jd.mallcoo.mp.host.mp.model.ActivityCycleSessionModel;
import com.jd.mallcoo.mp.host.mp.model.ActivityCycleSessionModelList;
import com.jd.mallcoo.mp.host.mp.model.CycleSessionModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.bind.annotation.*;

import java.util.*;
import java.util.stream.Collectors;

/**
 * 活动周期控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ActivityCycleController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("ActivityCycle/")
@Tag(name = "活动周期管理")
public class ActivityCycleController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ActivityCycleController.class);

    /**
     * 添加循环周期场次
     *
     * @param request 添加循环周期场次请求
     * @return 更新后的周期场次列表
     */
    @PostMapping("AddCycleSession")
    @Operation(summary = "添加循环周期场次")
    public ApiResponse<AddCycleSessionResponse> addCycleSession(@RequestBody AddCycleSessionRequest request) {
        
        CycleSessionModel cycleSessionModel = request.getCycleSessionModel();
        List<ActivityCycleSessionModelList> cycleSessionItems = request.getCycleSessionItems();
        
        if (cycleSessionItems == null) {
            cycleSessionItems = new ArrayList<>();
        }

        ActivityCycleSessionModelList item = new ActivityCycleSessionModelList();
        item.setCycleActID(UUID.randomUUID().toString().replace("-", ""));
        item.setWeekNameList(cycleSessionModel.getWeekNameList());
        item.setWeekList(cycleSessionModel.getWeekIdList());
        item.setWeekIdStr(cycleSessionModel.getWeekIdStr());

        ActivityCycleSessionModel sessionModel = new ActivityCycleSessionModel();
        sessionModel.setSessionID(cycleSessionModel.getSessionID());
        sessionModel.setWeekList(cycleSessionModel.getWeekIdList());
        sessionModel.setWeekIdStr(cycleSessionModel.getWeekIdStr());
        sessionModel.setSessionTime(cycleSessionModel.getSessionStartTime() + "~" + cycleSessionModel.getSessionEndTime());
        sessionModel.setEnterTime(cycleSessionModel.getEnterStartTime() + "~" + cycleSessionModel.getEnterEndTime());
        sessionModel.setSingleCount(cycleSessionModel.getSingleCount());
        sessionModel.setCycleTotalCount(cycleSessionModel.getTotalCount());
        sessionModel.setCycleRemainCount(cycleSessionModel.getTotalRemaindCount());
        sessionModel.setUseRemaindCount(cycleSessionModel.getTotalRemaindCount());
        sessionModel.setNotUseCount(cycleSessionModel.getSingleCount());

        if (sessionModel.getSessionID() == 0) {
            sessionModel.setActivityCycleID(UUID.randomUUID().toString().replace("-", ""));
        }

        if (cycleSessionItems.isEmpty()) {
            item.getSessionList().add(sessionModel);
            cycleSessionItems.add(item);
        } else {
            ActivityCycleSessionModelList findEn = cycleSessionItems.stream()
                    .filter(x -> x.getWeekNameList().equals(cycleSessionModel.getWeekNameList()))
                    .findFirst()
                    .orElse(null);
            if (findEn != null) {
                findEn.getSessionList().add(sessionModel);
            } else {
                item.getSessionList().add(sessionModel);
                cycleSessionItems.add(item);
            }
        }

        cycleSessionItems = cycleSessionItems.stream()
                .sorted(Comparator.comparing(ActivityCycleSessionModelList::getWeekIdStr))
                .collect(Collectors.toList());

        AddCycleSessionResponse response = new AddCycleSessionResponse();
        response.setCycleItems(cycleSessionItems);
        
        Map<String, Object> sessionTupleItem = extractAssigned(cycleSessionItems);
        response.setTotalCount((Integer) sessionTupleItem.get("totalCount"));
        response.setData(cycleSessionItems);

        return ApiResponse.success(response);
    }

    /**
     * 删除场次数据
     *
     * @param requestParams 删除场次数据请求参数
     * @param cycleSessionItems 周期场次列表
     * @return 是否成功
     */
    @PostMapping("DelCycleSession")
    @Operation(summary = "删除场次数据")
    public ApiResponse<Boolean> delCycleSession(
            @ModelAttribute DelCycleSessionRequest requestParams,
            @RequestBody List<ActivityCycleSessionModelList> cycleSessionItems) {

        String parentCycleID = requestParams.getParentCycleID();
        Long sessionID = requestParams.getSessionID();
        String actCycleID = requestParams.getActCycleID();
        
        ActivityCycleSessionModelList findEn = cycleSessionItems.stream()
                .filter(x -> x.getCycleActID().equals(parentCycleID) && !x.getIsDel())
                .findFirst()
                .orElse(null);

        if (findEn != null) {
            ActivityCycleSessionModel delEn = findEn.getSessionList().stream()
                    .filter(x -> x.getSessionID().equals(sessionID) && x.getActivityCycleID().equals(actCycleID))
                    .findFirst()
                    .orElse(null);

            if (delEn != null) {
                if (sessionID == 0) {
                    findEn.getSessionList().remove(delEn);
                    if (findEn.getSessionList().isEmpty()) {
                        cycleSessionItems.remove(findEn);
                    }
                    if (cycleSessionItems.isEmpty()) {
                        cycleSessionItems = new ArrayList<>();
                    }
                } else {
                    delEn.setIsDel(true);
                    List<ActivityCycleSessionModel> sessionModelList = findEn.getSessionList().stream()
                            .filter(x -> !x.getIsDel())
                            .collect(Collectors.toList());
                    if (sessionModelList.isEmpty()) {
                        findEn.setIsDel(true);
                    }
                }
            }
        }

        cycleSessionItems = cycleSessionItems.stream()
                .sorted(Comparator.comparing(ActivityCycleSessionModelList::getWeekIdStr))
                .collect(Collectors.toList());

        return ApiResponse.success(true);
    }

    /**
     * 修改单个场次数据
     *
     * @param requestParams 修改单个场次数据请求参数
     * @param cycleSessionItems 周期场次列表
     * @return 更新后的周期场次列表
     */
    @PostMapping("EditSingleCycleSession")
    @Operation(summary = "修改单个场次数据")
    public ApiResponse<EditSingleCycleSessionResponse> editSingleCycleSession(
            @ModelAttribute EditSingleCycleSessionRequest requestParams,
            @RequestBody List<ActivityCycleSessionModelList> cycleSessionItems) {

        String parentCycleID = requestParams.getParentCycleID();
        Long sessionID = requestParams.getSessionID();
        String actCycleID = requestParams.getActCycleID();
        Boolean isOperateTotal = requestParams.getIsOperateTotal();
        Integer operateCount = requestParams.getOperateCount();

        ActivityCycleSessionModelList findEn = cycleSessionItems.stream()
                .filter(x -> x.getCycleActID().equals(parentCycleID) && !x.getIsDel())
                .findFirst()
                .orElse(null);

        if (findEn != null) {
            ActivityCycleSessionModel editEn = findEn.getSessionList().stream()
                    .filter(x -> x.getSessionID().equals(sessionID) && x.getActivityCycleID().equals(actCycleID))
                    .findFirst()
                    .orElse(null);

            if (editEn != null) {
                if (isOperateTotal) {
                    editEn.setCycleTotalCount(editEn.getCycleTotalCount() + operateCount);
                    editEn.setCycleOperateTotalCount(editEn.getCycleOperateTotalCount() + operateCount);
                    editEn.setCycleRemainCount(editEn.getCycleRemainCount() + operateCount);
                    editEn.setUseRemaindCount(editEn.getUseRemaindCount() + operateCount);
                } else {
                    editEn.setSingleCount(editEn.getSingleCount() + operateCount);
                    editEn.setSingleOperateCount(editEn.getSingleOperateCount() + operateCount);
                    editEn.setNotUseCount(editEn.getNotUseCount() + operateCount);
                }
            }
        }

        cycleSessionItems = cycleSessionItems.stream()
                .sorted(Comparator.comparing(ActivityCycleSessionModelList::getWeekIdStr))
                .collect(Collectors.toList());

        EditSingleCycleSessionResponse response = new EditSingleCycleSessionResponse();
        response.setCycleItems(cycleSessionItems);
        
        Map<String, Object> sessionTupleItem = extractAssigned(cycleSessionItems);
        response.setTotalCount((Integer) sessionTupleItem.get("totalCount"));
        response.setData(cycleSessionItems);

        return ApiResponse.success(response);
    }

    /**
     * 提取名额数据
     *
     * @param cycleSessionItemList 周期场次列表
     * @return 包含是否新增和总名额的Map
     */
    private Map<String, Object> extractAssigned(List<ActivityCycleSessionModelList> cycleSessionItemList) {
        Map<String, Object> result = new HashMap<>();
        boolean isNewAdd = false;
        int totalCount = 0;

        if (cycleSessionItemList != null && !cycleSessionItemList.isEmpty()) {
            List<ActivityCycleSessionModel> modelList = cycleSessionItemList.stream()
                    .flatMap(x -> x.getSessionList().stream())
                    .collect(Collectors.toList());
            
            isNewAdd = modelList.stream().anyMatch(x -> x.getSessionID() > 0);
            
            if (isNewAdd) {
                totalCount = modelList.stream()
                        .filter(x -> !x.getIsDel())
                        .mapToInt(ActivityCycleSessionModel::getCycleTotalCount)
                        .sum();
            } else {
                // 找之前存在且删除的数据
                List<ActivityCycleSessionModel> delCycleSessionList = modelList.stream()
                        .filter(x -> x.getSessionID() > 0 && x.getIsDel())
                        .collect(Collectors.toList());
                
                if (!delCycleSessionList.isEmpty()) {
                    totalCount -= delCycleSessionList.stream()
                            .mapToInt(ActivityCycleSessionModel::getCycleRemainCount)
                            .sum();
                }
                
                // 找到新增的
                List<ActivityCycleSessionModel> newAddCycleSessionList = modelList.stream()
                        .filter(x -> x.getSessionID() == 0 && !x.getIsDel())
                        .collect(Collectors.toList());
                
                if (!newAddCycleSessionList.isEmpty()) {
                    totalCount += newAddCycleSessionList.stream()
                            .mapToInt(ActivityCycleSessionModel::getCycleTotalCount)
                            .sum();
                }
                
                // 找到之前的且未删除的
                List<ActivityCycleSessionModel> modifyCycleSessionList = modelList.stream()
                        .filter(x -> x.getSessionID() > 0 && !x.getIsDel())
                        .collect(Collectors.toList());
                
                if (!modifyCycleSessionList.isEmpty()) {
                    totalCount += modifyCycleSessionList.stream()
                            .mapToInt(ActivityCycleSessionModel::getCycleOperateTotalCount)
                            .sum();
                }
            }
        }

        result.put("isNewAdd", isNewAdd);
        result.put("totalCount", totalCount);
        return result;
    }
}
