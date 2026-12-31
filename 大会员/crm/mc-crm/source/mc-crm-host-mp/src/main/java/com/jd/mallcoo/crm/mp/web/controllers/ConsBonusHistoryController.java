package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.contract.response.dto.Consume2DTO;
import com.jd.mallcoo.crm.mp.contract.request.ConsBonusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.DiscardConsBonusHistoryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.ConsBonusHistoryDetailDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ConsBonusHistoryWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryDetail;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.objmapping.ConsBonusHistoryMapping;
import com.jd.mallcoo.crm.mp.objmapping.ConsumeMapping;
import com.jd.mallcoo.crm.mp.service.ConsBonusHistoryService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.Consume;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;

/**
 * 消费积分记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
@RestController
@Api(tags = "消费积分记录")
@CheckMaint("XTCRM3.0")
public class ConsBonusHistoryController {

    @Resource
    private ConsBonusHistoryService consBonusHistoryService;

    /**
     * 分页查询消费积分记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/consbonushistory/page")
    @CheckPermission(PermissionList.CONS_BONUS_HISTORY_LIST)
    @ApiOperation("分页查询消费积分记录")
    @Desensitized
    public BizResult<Page<ConsBonusHistoryWrapperDTO>> getWrapperPage(@RequestBody @Validated ConsBonusHistoryPageQueryRequest request) {
        ConsBonusHistoryPageQueryParam param = ConsBonusHistoryMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        Page<ConsBonusHistoryWrapper> data = consBonusHistoryService.getWrapperPage(param);

        Page<ConsBonusHistoryWrapperDTO> dto = ConsBonusHistoryMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询消费积分记录（用户、会员详情页列表）
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/consbonushistory/user/page")
    @CheckPermission
    @ApiOperation("分页查询消费积分记录（用户、会员详情页列表）")
    @Desensitized
    public BizResult<Page<ConsBonusHistoryWrapperDTO>> getUserWrapperPage(@RequestBody @Validated ConsBonusHistoryPageQueryRequest request) {
        ConsBonusHistoryPageQueryParam param = ConsBonusHistoryMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        Page<ConsBonusHistoryWrapper> data = consBonusHistoryService.getWrapperPage(param);

        Page<ConsBonusHistoryWrapperDTO> dto = ConsBonusHistoryMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    @GetMapping("/consbonushistory/getconsume/byid")
    @ApiOperation("通过消费积分记录Id查询消费")
    @ApiImplicitParam(dataType = "query", name = "consBonusHistoryId", value = "消费积分记录id", required = true)
    public BizResult<Consume2DTO> getConsumeByConsBonusHistoryId(@RequestParam Long consBonusHistoryId) {
        Consume consume = consBonusHistoryService.getConsumeById(consBonusHistoryId);
        return new BizResult<>(ConsumeMapping.INSTANCE.toDTO(consume));
    }

    /**
     * 查询消费积分记录详情
     *
     * @param id 消费积分记录id
     * @return
     */
    @GetMapping("/consbonushistory/detail")
    @CheckPermission(PermissionList.CONS_BONUS_HISTORY_LIST)
    @ApiOperation("查询消费积分记录详情")
    @ApiImplicitParam(dataType = "query", name = "id", value = "消费积分记录id", required = true)
    @Desensitized
    public BizResult<ConsBonusHistoryDetailDTO> getDetail(@RequestParam Long id) {
        ConsBonusHistoryDetail detail = consBonusHistoryService.getDetail(id);
        ConsBonusHistoryDetailDTO dto = ConsBonusHistoryMapping.INSTANCE.toDetailDTOExt(detail);
        return new BizResult<>(dto);
    }

    /**
     * 导出消费积分记录-集团层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/consbonushistory/group/export")
    @CheckPermission(PermissionList.GROUP_CONS_BONUS_HISTORY_LIST_EXPORT)
    @ApiOperation("导出消费积分记录-集团层")
    public BizResult ExportGroupConsBonusHistoryList(@RequestBody @Validated ConsBonusHistoryPageQueryRequest request) {
        ConsBonusHistoryPageQueryParam param = ConsBonusHistoryMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        var success = consBonusHistoryService.ExportConsBonusHistoryList(param);
        return new BizResult(success);
    }

    /**
     * 导出消费积分记录-项目层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/consbonushistory/project/export")
    @CheckPermission(PermissionList.PROJECT_CONS_BONUS_HISTORY_LIST_EXPORT)
    @ApiOperation("导出消费积分记录-项目层")
    public BizResult ExportProjectConsBonusHistoryList(@RequestBody @Validated ConsBonusHistoryPageQueryRequest request) {
        ConsBonusHistoryPageQueryParam param = ConsBonusHistoryMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        var success = consBonusHistoryService.ExportConsBonusHistoryList(param);
        return new BizResult(success);
    }

    @PostMapping("/consbonushistory/discard")
    @CheckPermission(PermissionList.BONUS_DISCARD)
    @ApiOperation("消费积分作废")
    public BizResult discard(@RequestBody @Validated DiscardConsBonusHistoryRequest request) {
        consBonusHistoryService.discard(request);
        return new BizResult();
    }
}
