package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.mp.contract.request.MemberBizStatusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.UserBizStatusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberBizStatusHistoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserBizStatusHistoryDTO;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.objmapping.BizStatusHistoryMapping;
import com.jd.mallcoo.crm.mp.service.BizStatusHistoryService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

/**
 * 冻结解冻记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@RestController
@Api(tags = "冻结解冻记录")
@CheckMaint("XTCRM3.0")
public class BizStatusHistoryController {

    @Resource
    private BizStatusHistoryService bizStatusHistoryService;

    /**
     * 分页查询用户冻结解冻记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bizstatushistory/page/user")
    //@CheckPermission(PermissionList.USER_LIST)
    @ApiOperation("分页查询用户冻结解冻记录")
    @Desensitized
    public BizResult<Page<UserBizStatusHistoryDTO>> getUserBizStatusHistories(@RequestBody @Validated UserBizStatusHistoryPageQueryRequest request) {
        UserBizStatusHistoryPageQueryParam param = BizStatusHistoryMapping.INSTANCE.toParam(request);
        Page<UserBizStatusHistory> data = bizStatusHistoryService.getUserBizStatusHistories(param);

        Page<UserBizStatusHistoryDTO> dto = BizStatusHistoryMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询会员冻结解冻记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bizstatushistory/page/member")
    @CheckPermission({PermissionList.MEMBER_LIST,PermissionList.MSD_SHOW})
    @ApiOperation("分页查询会员冻结解冻记录")
    @Desensitized
    public BizResult<Page<MemberBizStatusHistoryDTO>> getMemberBizStatusHistories(@RequestBody @Validated MemberBizStatusHistoryPageQueryRequest request) {
        MemberBizStatusHistoryPageQueryParam param = BizStatusHistoryMapping.INSTANCE.toMemberParam(request);
        Page<MemberBizStatusHistory> data = bizStatusHistoryService.getMemberBizStatusHistories(param);

        Page<MemberBizStatusHistoryDTO> dto = BizStatusHistoryMapping.INSTANCE.toMemberPageDTO(data);
        return new BizResult<>(dto);
    }
}
