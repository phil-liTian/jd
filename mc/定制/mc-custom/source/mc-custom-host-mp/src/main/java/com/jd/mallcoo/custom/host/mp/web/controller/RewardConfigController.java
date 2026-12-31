package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.StatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.rewardcenter.*;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.GreenActiveRewardlistRequest;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.GreenActiveRewardlistResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.EditEventConfigRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.RewardConfigService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("RewardConfig")
public class RewardConfigController extends BaseController {
    @Autowired
    private RewardConfigService rewardConfigService;

    //region 奖励配置
    @ApiOperation("奖励配置列表")
    @PostMapping(value = "/searchRewardList")
    @CheckPermission(PermissionList.Reward_Config)
    public BizResult<Pager<SaveRewardConfigData>> searchRewardList(@RequestBody SearchRewardRequest request) {
        return getResult(x -> rewardConfigService.searchRewardList(x), request);
    }

    @ApiOperation("奖励配置列表")
    @PostMapping(value = "/searchRewardBRList")
    public BizResult<List<SaveRewardConfigData>> searchRewardBRList(@RequestBody SearchRewardRequest request) {
        request.cancelPage();
        return getResult(x -> rewardConfigService.searchRewardBRList(x), request);
    }


    @ApiOperation("保存奖励配置")
    @PostMapping(value = "/saveRewardConfig")
    @CheckPermission(PermissionList.Reward_Config)
    public BizResult<Boolean> saveRewardConfig(@RequestBody SaveRewardConfigRequest request) {
        return getResult(x -> rewardConfigService.saveRewardConfig(x), request);
    }


    @ApiOperation("更新奖励状态")
    @PostMapping(value = "/changeStatus")
    @CheckPermission(PermissionList.Reward_Config)
    public BizResult<Boolean> changeStatus(@RequestBody StatusRequest request) {
        return getResult(x -> rewardConfigService.changeStatus(x), request);
    }

    @ApiOperation("奖励详情")
    @PostMapping(value = "/searchReward")
    @CheckPermission(PermissionList.Reward_Config)
    public BizResult<SaveRewardConfigData> searchReward(@RequestBody IdRequest request) {
        return getResult(x -> rewardConfigService.searchReward(x), request);
    }


    @PostMapping(value = "/RewardConfigList")
    @CheckPermission(PermissionList.Reward_Grant)
    public BizResult<Pager<RewardConfigResponse>> RewardConfigList(@RequestBody RewardConfigRequest request) {
        return getResult(x -> rewardConfigService.RewardConfigList(x), request);
    }


    @GetMapping(value = "/DownloadRewardConfigList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.Reward_Grant)
    public ResponseEntity<byte[]> DownloadRewardConfigList(RewardConfigRequest request) throws Exception {
        return easyExcelexport(x->rewardConfigService.RewardConfigList(x),request,"奖励记录");
    }
    //endregion

    //region 券渠道配置

    @PostMapping(value = "/CouponChannelList")
    @CheckPermission(PermissionList.Reward_CouponChannel)
    public BizResult<Pager<CouponChannelListResponse>> CouponChannelList(@RequestBody CouponChannelListRequest request) {
        return getResult(x -> rewardConfigService.CouponChannelList(x), request);
    }
    @PostMapping(value = "/CouponChannelBRList")
    public BizResult<List<CouponChannelListResponse>> CouponChannelBRList(@RequestBody CouponChannelListRequest request) {
        request.cancelPage();
        return getResult(x -> rewardConfigService.CouponChannelBRList(x), request);
    }


    @PostMapping(value = "/SaveCouponChannel")
    @CheckPermission(PermissionList.Reward_CouponChannel)
    public BizResult<Boolean> SaveCouponChannel(@RequestBody SaveCouponChannelRequest request) {
        return getResult(x -> rewardConfigService.SaveCouponChannel(x), request);
    }
    //endregion
}
