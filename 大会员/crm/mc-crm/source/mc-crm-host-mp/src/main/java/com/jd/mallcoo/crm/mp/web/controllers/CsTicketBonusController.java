package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.CsTicketBonusInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.CsTicketBonusPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.CsTicketBonusDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CsTicketBonusDetailDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusInsertParam;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusPageQueryParam;
import com.jd.mallcoo.crm.mp.objmapping.CsTicketBonusMapping;
import com.jd.mallcoo.crm.mp.service.CsTicketBonusService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.CsTicketBonus;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * 客服台积分
 *
 * @author YUANCHENGMAN
 * @date 2020-09-19
 */
@RestController
@Api(tags = "客服台积分")
@CheckMaint("XTCRM3.0")
public class CsTicketBonusController {

    private static final Logger LOGGER = LoggerFactory.getLogger(CsTicketBonusController.class);

    @Resource
    private CsTicketBonusService csTicketBonusService;

    /**
     * 新增客服台积分
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/csticket/insert")
    @CheckPermission(PermissionList.CONS_BONUS_HISTORY_INSERT)
    @ApiOperation(value = "新增客服台积分")
    public BizResult insertCsTicketBonus(@RequestBody @Validated({CsTicketBonusInsertRequest.Insert.class}) CsTicketBonusInsertRequest request) {
        checkParam(request);
        CsTicketBonusInsertParam param = CsTicketBonusMapping.INSTANCE.toInsertParam(request);
        return csTicketBonusService.insertOrUpdateCsTicketBonus(param);
    }

    /**
     * 更新客服台积分
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/csticket/update")
    @CheckPermission(PermissionList.CONS_BONUS_HISTORY_EDIT)
    @ApiOperation("更新客服台积分")
    public BizResult updateCsTicketBonus(@RequestBody @Validated({CsTicketBonusInsertRequest.Update.class}) CsTicketBonusInsertRequest request) {
        CsTicketBonusInsertParam param = CsTicketBonusMapping.INSTANCE.toInsertParam(request);
        return csTicketBonusService.insertOrUpdateCsTicketBonus(param);
    }

    /**
     * 分页查询客服台积分
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/csticket/page")
    @CheckPermission(PermissionList.CS_TICKET_BONUS_LIST)
    @ApiOperation("分页查询客服台积分")
    @Desensitized
    public BizResult<Page<CsTicketBonusDTO>> listSimple(@RequestBody @Validated CsTicketBonusPageQueryRequest request) {
        CsTicketBonusPageQueryParam param = CsTicketBonusMapping.INSTANCE.toParam(request);
        if (param.getApprovedTimeEnd() != null) {
            param.setApprovedTimeEnd(param.getApprovedTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        Page<CsTicketBonus> data = csTicketBonusService.getPage(param);
        Page<CsTicketBonusDTO> dto = CsTicketBonusMapping.INSTANCE.toPageDTO(data);

        return new BizResult<>(dto);
    }

    /**
     * 查询客服台积分详情
     *
     * @param id 客服台积分id
     * @return
     */
    @GetMapping("/csticket/detail")
    @CheckPermission(PermissionList.CS_TICKET_BONUS_LIST)
    @ApiOperation("查询客服台积分详情")
    @ApiImplicitParam(dataType = "query", name = "id", value = "客服台积分id", required = true)
    @Desensitized
    public BizResult<CsTicketBonusDetailDTO> getDetail(@RequestParam Long id) {
        CsTicketBonusDetailDTO dto = csTicketBonusService.getDetail(id);
        return new BizResult<>(dto);
    }

    private void checkParam(CsTicketBonusInsertRequest request) {
        LocalDateTime now = LocalDateTime.now();
        if (request.getTradeTime().isAfter(now)) {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss.SSS");
            LOGGER.error(MessageFormat.format("客服台积分消费时间不能大于当前时间，消费时间：{0}，当前时间：{1}",
                    request.getTradeTime().format(formatter), now.format(formatter)));
            throw new BizException(MpBizCodeEnum.TRADE_TIME_MUST_BE_LESS_THAN_TWO_DAYS);
        }
    }

    /**
     * 导出客服台积分列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/csticket/export")
    @CheckPermission(PermissionList.CS_TICKET_BONUS_LIST_EXPORT)
    @ApiOperation("导出客服台积分列表")
    public BizResult ExportCsTicketBonusList(@RequestBody @Validated CsTicketBonusPageQueryRequest request) {
        CsTicketBonusPageQueryParam param = CsTicketBonusMapping.INSTANCE.toParam(request);
        if (param.getApprovedTimeEnd() != null) {
            param.setApprovedTimeEnd(param.getApprovedTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        var success = csTicketBonusService.ExportCsTicketBonusList(param);
        return new BizResult(success);
    }
}
