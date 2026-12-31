package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.member.BonusChangeBatchDto;
import com.jd.mallcoo.custom.mp.contract.dto.member.BonusChangeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.common.BatchImportRequest;
import com.jd.mallcoo.custom.mp.contract.request.common.ReChangeBonusChangeRequest;
import com.jd.mallcoo.custom.mp.contract.request.member.getBonusChangeBatchListRequest;
import com.jd.mallcoo.custom.mp.contract.request.member.getBonusChangeRecordListRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.BatchImportCommunityRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.IFSService;
import com.jd.mallcoo.custom.mpcore.service.member.MemberService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("Member")
@Api(tags = "会员相关定制")
public class MemberController extends BaseController {
    @Autowired
    private MemberService memberService;


    @ApiOperation("批量导入记录")
    @RequestMapping(value = "/getBonusChangeBatchList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.Member_ChangeBonus)
    public BizResult<Pager<BonusChangeBatchDto>> getBonusChangeBatchList(@RequestBody getBonusChangeBatchListRequest request) {
        return getResult(x -> memberService.getBonusChangeBatchList(x), request);
    }

    @ApiOperation("会员积分调整记录")
    @RequestMapping(value = "/getBonusChangeRecordList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.Member_ChangeBonusRecords)
    public BizResult<Pager<BonusChangeRecordDto>> getBonusChangeRecordList(@RequestBody getBonusChangeRecordListRequest request) {
        return getResult(x -> memberService.getBonusChangeRecordList(x), request);
    }

    @ApiOperation("批量导入积分调整数据")
    @PostMapping(value = "/importBonusChangeData")
    @CheckPermission(PermissionList.Member_ChangeBonus)
    public BizResult importBonusChangeData(@RequestBody BatchImportRequest request) {
        return memberService.importBonusChangeData(request);
    }

    @ApiOperation("重试积分调整数据")
    @PostMapping(value = "/reChangeBonusChange")
    @CheckPermission(PermissionList.Member_ChangeBonus)
    public BizResult reChangeBonusChange(@RequestBody ReChangeBonusChangeRequest request) {
        return memberService.reChangeBonusChange(request);
    }

}
