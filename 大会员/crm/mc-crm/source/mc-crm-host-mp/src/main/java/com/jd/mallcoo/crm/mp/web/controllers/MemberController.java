package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.MemberMapping;
import com.jd.mallcoo.crm.mp.service.MemberService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;
import java.util.List;

/**
 * 会员控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@RestController
@Api(tags = "会员")
@CheckMaint("XTCRM3.0")
public class MemberController {

    @Resource
    private MemberService memberService;

    /**
     * 查询会员详情
     *
     * @param id 会员id
     * @return
     */
    @GetMapping("/member/detail")
    @CheckPermission
    @ApiOperation("查询会员详情")
    @ApiImplicitParams({
            @ApiImplicitParam(paramType = "query", name = "id", value = "会员id", required = true),
            @ApiImplicitParam(paramType = "query", name = "projectId", value = "项目id", required = false)
    })
    @Desensitized
    public BizResult<MemberDetailDTO> getMember(@RequestParam @Min(1) Long id, Long projectId) {
        MemberDetail memberDetail = memberService.getMemberDetail(id, projectId);
        MemberDetailDTO dto = MemberMapping.INSTANCE.toDetail(memberDetail);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询会员列表（集团层）
     *
     * @param request 分页查询参数
     * @return
     */
    @PostMapping("/members/page")
    @CheckPermission(PermissionList.MEMBER_LIST)
    @ApiOperation("分页查询会员列表（集团层）")
    @Desensitized
    public BizResult<Page<MemberWrapperDTO>> listPage(@RequestBody @Validated MemberPageQueryRequest request) {
        MemberPageQueryParam param = MemberMapping.INSTANCE.toParam(request);
        Page<MemberWrapper> members = memberService.listWrapperMembers(param);
        List<MemberWrapperDTO> list = MemberMapping.INSTANCE.toDTO(members.getList());
        Page<MemberWrapperDTO> data = new Page<>(request.getPageIndex(), request.getPageSize(), members.getTotalCount(), list);

        return new BizResult<>(data);
    }

    /**
     * 分页查询会员列表（集团层）[新鸿基]
     *
     * @param request 分页查询参数
     * @return
     */
    @PostMapping("/members/page/v2")
    @CheckPermission(PermissionList.MEMBER_LIST)
    @ApiOperation("分页查询会员列表（集团层）[新鸿基]")
    @Desensitized
    public BizResult<Page<MemberWrapperDTO>> listPageV2(@RequestBody @Validated MemberPageQueryRequestV2 request) {
        MemberPageQueryParamV2 param = MemberMapping.INSTANCE.toParam(request);
        Page<MemberWrapper> members = memberService.listWrapperMembersV2(param);
        List<MemberWrapperDTO> list = MemberMapping.INSTANCE.toDTO(members.getList());
        Page<MemberWrapperDTO> data = new Page<>(request.getPageIndex(), request.getPageSize(), members.getTotalCount(), list);

        return new BizResult<>(data);
    }

    /**
     * 分页查询会员列表（项目层）
     *
     * @param request 分页查询参数
     * @return
     */
    @PostMapping("/members/projectlevel/page")
    @CheckPermission(PermissionList.PROJECT_MEMBER_LIST)
    @ApiOperation("分页查询会员列表（项目层）")
    @Desensitized
    public BizResult<Page<MemberWrapperDTO>> listPageOfProjectLevel(@RequestBody @Validated MemberOfProjectPageQueryRequest request) {
        MemberPageQueryParam param = MemberMapping.INSTANCE.toParamOfProject(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getUpdateTimeEnd() != null) {
            param.setUpdateTimeEnd(param.getUpdateTimeEnd().plusSeconds(1));
        }
        Page<MemberWrapper> members = memberService.listWrapperMembersOfProjectLevel(param);

        List<MemberWrapperDTO> list = MemberMapping.INSTANCE.toDTO(members.getList());
        Page<MemberWrapperDTO> data = new Page<>(request.getPageIndex(), request.getPageSize(), members.getTotalCount(), list);

        return new BizResult<>(data);
    }

    /**
     * 分页查询会员列表（项目层）[新鸿基]
     *
     * @param request 分页查询参数
     * @return
     */
    @PostMapping("/members/projectlevel/page/v2")
    @CheckPermission(PermissionList.PROJECT_MEMBER_LIST)
    @ApiOperation("分页查询会员列表（项目层）[新鸿基]")
    @Desensitized
    public BizResult<Page<MemberWrapperDTO>> listPageOfProjectLevelV2(@RequestBody @Validated MemberOfProjectPageQueryRequestV2 request) {
        MemberPageQueryParamV2 param = MemberMapping.INSTANCE.toParamOfProject(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getUpdateTimeEnd() != null) {
            param.setUpdateTimeEnd(param.getUpdateTimeEnd().plusSeconds(1));
        }
        Page<MemberWrapper> members = memberService.listWrapperMembersOfProjectLevel(param);

        List<MemberWrapperDTO> list = MemberMapping.INSTANCE.toDTO(members.getList());
        Page<MemberWrapperDTO> data = new Page<>(request.getPageIndex(), request.getPageSize(), members.getTotalCount(), list);

        return new BizResult<>(data);
    }

    /**
     * 判断会员是否存在
     *
     * @param projectId 项目id
     * @param mobile    会员手机号
     * @return
     */
    @GetMapping("/member/isexistbymobile")
    @CheckPermission
    @ApiOperation("判断会员是否存在")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "会员手机号", required = true)}
    )
    public BizResult isExistByProjectIdAndMobile(@RequestParam Long projectId, @RequestParam String mobile) {
        boolean isExist = memberService.isExistByProjectIdAndMobile(projectId, mobile);
        return new BizResult(isExist);
    }

    /**
     * 通过手机号查询项目所在会员池下的会员状态
     *
     * @param projectId 项目id
     * @param mobile    会员手机号
     * @return
     */
    @GetMapping("/member/state")
    @CheckPermission
    @ApiOperation("通过手机号查询项目所在会员池下的会员状态，1：不存在，2：在本项目中已激活，3：在本项目中未激活，4：会员已冻结")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "会员手机号", required = true)}
    )
    public BizResult<MemberStateDTO> getMemberState(@RequestParam Long projectId, @RequestParam String mobile) {
        MemberState memberState = memberService.getMemberState(projectId, mobile);
        MemberStateDTO dto = MemberMapping.INSTANCE.toMemberStateDTO(memberState);
        return new BizResult<>(dto);
    }

    /**
     * 通过项目id和手机号或会员卡号查询会员简要信息
     *
     * @param projectId      项目id
     * @param mobileOrCardNo 会员手机号或会员卡号
     * @return
     */
    @GetMapping("/member/getbyprojectidmobilecardno")
    @CheckPermission
    @ApiOperation("通过项目id和手机号或会员卡号查询会员简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true),
            @ApiImplicitParam(dataType = "query", name = "mobileOrCardNo", value = "会员手机号或会员卡号", required = true)}
    )
    @Desensitized
    public BizResult<MemberSimpleDTO> getMemberByProjectIdAndMobileCardNo(@RequestParam Long projectId, String mobileOrCardNo) {
        MemberSimple member = memberService.getMemberByProjectIdAndMobileCardNo(projectId, mobileOrCardNo);
        MemberSimpleDTO dto = MemberMapping.INSTANCE.toSimpleDTO(member);
        return new BizResult<>(dto);
    }

    @GetMapping("/member/getbymemberpoolidmobilecardno")
    @CheckPermission
    @ApiOperation("通过会员池id和手机号或会员卡号查询会员简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "memberPoolId", value = "会员池id", required = true),
            @ApiImplicitParam(dataType = "query", name = "mobileOrCardNo", value = "会员手机号或会员卡号", required = true)}
    )
    @Desensitized
    public BizResult<MemberSimpleDTO> getMemberByMemberPoolIdAndMobileCardNo(@RequestParam Long memberPoolId, String mobileOrCardNo) {
        MemberSimple member = memberService.getMemberByMemberPoolIdAndMobileCardNo(memberPoolId, mobileOrCardNo);
        MemberSimpleDTO dto = MemberMapping.INSTANCE.toSimpleDTO(member);
        return new BizResult<>(dto);
    }

    /**
     * 通过项目id和手机号查询会员简要信息
     *
     * @param projectId 项目id
     * @param mobile    会员手机号
     * @return
     */
    @GetMapping("/member/getbyprojectidmobile")
    @CheckPermission
    @ApiOperation("通过项目id和手机号查询会员简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "会员手机号", required = true)}
    )
    @Desensitized
    public BizResult<MemberSimpleDTO> getMemberByProjectIdAndMobile(@RequestParam Long projectId, String mobile) {
        MemberSimple member = memberService.getMemberByProjectIdAndMobile(projectId, mobile);
        MemberSimpleDTO dto = MemberMapping.INSTANCE.toSimpleDTO(member);
        return new BizResult<>(dto);
    }

    /**
     * 通过项目id和用户id查询会员简要信息
     *
     * @param projectId 项目id
     * @param userId    用户id
     * @return
     */
    @GetMapping("/member/getbyprojectiduserid")
    @CheckPermission
    @ApiOperation("通过项目id和用户id查询会员简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true),
            @ApiImplicitParam(dataType = "query", name = "userId", value = "用户id", required = true)}
    )
    @Desensitized
    public BizResult<MemberSimpleDTO> getMemberByProjectIdUserId(@RequestParam Long projectId, @RequestParam Long userId) {
        MemberSimple member = memberService.getMemberByProjectIdUserId(projectId, userId);
        MemberSimpleDTO dto = MemberMapping.INSTANCE.toSimpleDTO(member);
        return new BizResult<>(dto);
    }

    /**
     * 新增会员
     *
     * @param request 新增会员参数
     * @return
     */
    @PostMapping("/member/insert")
    @CheckPermission({PermissionList.MEMBER_INSERT,PermissionList.MSD_OP})
    @ApiOperation("新增会员")
    public BizResult insert(@RequestBody @Validated MemberInsertRequest request) {
        MemberInsertParam param = MemberMapping.INSTANCE.toParam(request);
        boolean success = memberService.insert(param);
        return new BizResult(success);
    }

    /**
     * 新增会员（指定卡号）
     *
     * @param request 新增会员参数
     * @return
     */
    @PostMapping("/member/insertwithcardno")
    @CheckPermission(PermissionList.MEMBER_INSERT_WITH_CARDNO)
    @ApiOperation("新增会员（指定卡号）")
    public BizResult insertWithCardNo(@RequestBody @Validated MemberInsertWithCardNoRequest request) {
        MemberInsertParam param = MemberMapping.INSTANCE.toParam(request);
        boolean success = memberService.insert(param);
        return new BizResult(success);
    }

    /**
     * 更新会员
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/member/update")
    @CheckPermission({PermissionList.MEMBER_EDIT,PermissionList.MSD_OP})
    @ApiOperation("更新会员")
    public BizResult updateMember(@RequestBody @Validated MemberUpdateRequest request) {
        return memberService.update(request);
    }

    /**
     * 解冻会员
     *
     * @param request 解冻参数
     * @return
     */
    @PostMapping("/member/enable")
    @CheckPermission({PermissionList.MEMBER_ENABLE_DISABLE,PermissionList.MSD_OP})
    @ApiOperation("解冻会员")
    public BizResult enable(@RequestBody @Validated MemberEnableRequest request) {
        return memberService.enable(request.getId(), request.getUserId(), request.getMemberPoolId(), request.getRemark());
    }

    /**
     * 冻结会员
     *
     * @param request 冻结参数
     * @return
     */
    @PostMapping("/member/disable")
    @CheckPermission({PermissionList.MEMBER_ENABLE_DISABLE,PermissionList.MSD_OP})
    @ApiOperation("冻结会员")
    public BizResult disable(@RequestBody @Validated MemberDisableRequest request) {
        boolean success = memberService.disable(request.getId(), request.getRemark());
        return new BizResult(success);
    }

    /**
     * 修改会员等级
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/member/changecardlevel")
    @CheckPermission({PermissionList.MEMBER_CARD_CONFIG_LEVEL_EDIT,PermissionList.MSD_OP})
    @ApiOperation("修改会员等级")
    public BizResult changeMemberCardLevel(@RequestBody @Validated MemberCardLevelChangeRequest request) {
        boolean success = memberService.changeMemberCardLevel(request.getId(), request.getMemberCardConfigId(), request.getProjectId(), request.getRemark());
        return new BizResult(success);
    }

    /**
     * 导出会员列表（集团层）
     *
     * @param request 导出会员列表查询参数
     * @return
     */
    @PostMapping("/members/export")
    @CheckPermission(PermissionList.GROUP_MEMBER_LIST_EXPORT)
    @ApiOperation("导出会员列表（集团层）")
    public BizResult ExportListByGroup(@RequestBody @Validated MemberPageQueryRequest request) {
        MemberPageQueryParam param = MemberMapping.INSTANCE.toParam(request);
        var success = memberService.ExportListByGroup(param);
        return new BizResult(success);
    }

    /**
     * 导出会员列表（集团层）[新鸿基]
     *
     * @param request 导出会员列表查询参数
     * @return
     */
    @PostMapping("/members/export/v2")
    @CheckPermission(PermissionList.GROUP_MEMBER_LIST_EXPORT)
    @ApiOperation("导出会员列表（集团层）[新鸿基]")
    public BizResult ExportListByGroupV2(@RequestBody @Validated MemberPageQueryRequestV2 request) {
        MemberPageQueryParamV2 param = MemberMapping.INSTANCE.toParam(request);
        var success = memberService.ExportListByGroup(param);
        return new BizResult(success);
    }

    /**
     * 导出会员列表（项目层）
     *
     * @param request 导出会员列表查询参数
     * @return
     */
    @PostMapping("/members/projectlevel/export")
    @CheckPermission(PermissionList.PROJECT_MEMBER_LIST_EXPORT)
    @ApiOperation("导出会员列表（项目层）")
    public BizResult ExportListByProject(@RequestBody @Validated MemberOfProjectPageQueryRequest request) {
        MemberPageQueryParam param = MemberMapping.INSTANCE.toParamOfProject(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getUpdateTimeEnd() != null) {
            param.setUpdateTimeEnd(param.getUpdateTimeEnd().plusSeconds(1));
        }
        var success = memberService.ExportListByProject(param);
        return new BizResult(success);
    }

    /**
     * 导出会员列表（项目层）[新鸿基]
     *
     * @param request 导出会员列表查询参数
     * @return
     */
    @PostMapping("/members/projectlevel/export/v2")
    @CheckPermission(PermissionList.PROJECT_MEMBER_LIST_EXPORT)
    @ApiOperation("导出会员列表（项目层）[新鸿基]")
    public BizResult ExportListByProjectV2(@RequestBody @Validated MemberOfProjectPageQueryRequestV2 request) {
        MemberPageQueryParamV2 param = MemberMapping.INSTANCE.toParamOfProject(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getUpdateTimeEnd() != null) {
            param.setUpdateTimeEnd(param.getUpdateTimeEnd().plusSeconds(1));
        }
        var success = memberService.ExportListByProjectV2(param);
        return new BizResult(success);
    }
}
