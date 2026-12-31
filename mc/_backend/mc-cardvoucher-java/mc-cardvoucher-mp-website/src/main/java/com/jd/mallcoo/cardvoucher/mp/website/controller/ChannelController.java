package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelDisableRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.UseChannelListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.UseChannelListResponse;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.service.basic.PutInChannelService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UseChannelService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.HashMap;
import java.util.Map;

/**
 * 渠道管理Controller
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/Channel/")
@Tag(name = "渠道管理")
public class ChannelController extends BaseController {

    @Autowired
    private UseChannelService useChannelService;

    @Autowired
    private PutInChannelService dcService;

    @PostMapping("PutInChannelListView")
    @Operation(summary = "投放渠道页面分页查询")
    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_LIST)
    public BizResult<PutInChannelListResponse> putInChannelListView(@RequestBody PutInChannelListRequest req) {
        return dcService.getList(req);
    }

    @PostMapping("PutInChannelDisable")
    @Operation(summary = "投放渠道禁用/启用")
    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_EDIT)
    public BizResult<Void> putInChannelDisable(@RequestBody PutInChannelDisableRequest req) {
        if (req == null || req.getPicid() == null || req.getPicid() <= 0) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }
        Integer state = req.getState();
        if (state == null || (state != State.Normal.getCode() && state != State.Freezed.getCode())) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), "state 取值非法，仅支持 2=禁用(Freezed)、3=启用(Normal)");
        }
        var currentUser = AuthContextUtil.getCurrentUser();
        return dcService.disablePic(req.getPicid(), state, currentUser.getId(), currentUser.getName());
    }

    @GetMapping("PutInChannelEdit")
    @Operation(summary = "投放渠道编辑详情")
    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_EDIT)
    public BizResult<Map<String, Object>> putInChannelEdit(@RequestParam Long picid) {
        Map<String, Object> map = new HashMap<>();
        map.put("Title", "新增");
        if (picid != null && picid > 0) {
            BizResult<PutInChannel> res = dcService.getChannelByID(picid);
            map.put("picModel", res.getData());
            map.put("Title", "编辑");
        }
        return BizResultUtil.success(map);
    }

    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_EDIT)
    @PostMapping("PostPutInChannelEdit")
    @Operation(summary = "投放渠道新增/编辑")
    public BizResult<Void> postPutInChannelEdit(@RequestBody PutInChannel picModel) {
        return dcService.editPutInChannel(picModel);
    }

    @PostMapping("UseChannelListView")
    @Operation(summary = "使用渠道页面分页查询")
    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_LIST)
    public BizResult<UseChannelListResponse> useChannelListView(@RequestBody UseChannelListRequest req) {
        return useChannelService.getList(req);
    }

    @GetMapping("UseChannelEdit")
    @Operation(summary = "使用渠道编辑详情")
    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_EDIT)
    public BizResult<Map<String, Object>> useChannelEdit(@RequestParam Long ucid) {
        Map<String, Object> map = new HashMap<>();
        map.put("Title", "新增");
        if (ucid != null && ucid > 0) {
            BizResult<UseChannel> res = useChannelService.getByID(ucid);
            map.put("ucModel", res.getData());
            map.put("Title", "编辑");
        }
        return BizResultUtil.success(map);
    }

    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_EDIT)
    @PostMapping("PostUseChannelEdit")
    @Operation(summary = "使用渠道新增/编辑")
    public BizResult<Void> postUseChannelEdit(@RequestBody UseChannel ucModel) {
        return useChannelService.editUseChannel(ucModel);
    }
}
