package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.*;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.use.VerificationModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Response;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.MallVerificationV2Request;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleV2Service;
import com.jd.mallcoo.cardvoucher.mp.service.use.CheckVCodeV2Service;
import com.jd.mallcoo.cardvoucher.mp.service.use.UseCouponV2Service;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新券模板管理控制器（V2）
 * <p>
 * 对应 V1: CardVoucherController
 * V2 变化: 使用 CardVoucherRuleV2Service（MySQL/MyBatis-Plus），
 * 组织架构通过 CardVoucherRuleOrg 管理
 */
@RestController
@RequestMapping("CardVoucher/V2")
@Tag(name = "新券模板管理")
public class CardVoucherV2Controller extends BaseController {

    @Autowired
    private CardVoucherRuleV2Service cvrV2Service;

    @Autowired
    private CheckVCodeV2Service checkVCodeV2Service;

    @Autowired
    private UseCouponV2Service useCouponV2Service;

    /**
     * 创建券模板（V2）
     * <p>
     * 支持 7 种券类型：代金券、折扣券、兑换券、优惠券、停车券、团购券、入场券
     * 使用策略模式按类型区分校验和转换逻辑
     */
    @Operation(summary = "创建券模板（V2）")
    @PostMapping("add")
    @CheckPermission(PermissionList.CV_RULE_EDIT)
    public BizResult<?> cardVoucherAdd(@RequestBody CardVoucherRuleV2DTO dto) {
        return cvrV2Service.add(dto);
    }

    /**
     * 编辑券模板（V2）
     * <p>
     * 无草稿 → 直接更新主表；有草稿 → 更新草稿表
     * 通过 RuleNo 定位模板
     */
    @Operation(summary = "编辑券模板（V2）")
    @PostMapping("modify")
    @CheckPermission(PermissionList.CV_RULE_EDIT)
    public BizResult<?> cardVoucherModify(@RequestBody CardVoucherRuleV2DTO dto) {
        return cvrV2Service.modify(dto);
    }

    /**
     * 提交审核（V2）
     * <p>
     * 仅当模板存在草稿（hasDraft=true）且审核状态为"待提交审核"或"审核驳回"时可提交；
     * 已删除模板不支持操作。
     */
    @Operation(summary = "提交审核（V2）")
    @PostMapping("submitaudit")
    @CheckPermission(PermissionList.CV_RULE_SUBMIT_AUDIT)
    public BizResult<?> cardVoucherSubmitAudit(@RequestBody CardVoucherAuditDTO dto) {
        return cvrV2Service.submitAudit(dto);
    }

    /**
     * 撤销审核（V2）
     * <p>
     * 仅当审核状态为"审核中"时可撤销；已删除模板不支持操作。
     */
    @Operation(summary = "撤销审核（V2）")
    @PostMapping("revokeaudit")
    @CheckPermission(PermissionList.CV_RULE_REVOKE_AUDIT)
    public BizResult<?> cardVoucherRevokeAudit(@RequestBody CardVoucherAuditDTO dto) {
        return cvrV2Service.revokeAudit(dto);
    }

    /**
     * 审核驳回（V2）
     * <p>
     * 仅当审核状态为"审核中"时可驳回；已删除模板不支持操作。
     */
    @Operation(summary = "审核驳回（V2）")
    @PostMapping("rejectaudit")
    @CheckPermission(PermissionList.CV_RULE_REJECT_AUDIT)
    public BizResult<?> cardVoucherRejectAudit(@RequestBody CardVoucherAuditDTO dto) {
        return cvrV2Service.rejectAudit(dto);
    }

    /**
     * 审核通过（V2）
     * <p>
     * 仅当审核状态为"审核中"时可审核通过；已删除模板不支持操作。
     * 无草稿 → 插入券中心冗余 + 核销规则 + 组织 MD5；有草稿 → 草稿覆盖主表并激活。
     */
    @Operation(summary = "审核通过（V2）")
    @PostMapping("approveaudit")
    @CheckPermission(PermissionList.CV_RULE_APPROVE_AUDIT)
    public BizResult<?> cardVoucherApproveAudit(@RequestBody CardVoucherAuditDTO dto) {
        return cvrV2Service.approveAudit(dto);
    }

    /**
     * 删除模板（V2）
     * <p>
     * 仅当模板状态为"待激活"且审核状态为"待提交审核"或"审核驳回"时可删除；
     * 已删除模板不支持重复操作。
     */
    @Operation(summary = "删除模板（V2）")
    @PostMapping("delete")
    @CheckPermission(PermissionList.CV_RULE_DELETE)
    public BizResult<?> delete(@RequestBody CardVoucherAuditDTO dto) {
        return cvrV2Service.delete(dto);
    }

    /**
     * 删除草稿（V2）
     * <p>
     * 判断模板是否存在未删除的草稿，若存在则软删除草稿并清除主表草稿标记。
     */
    @Operation(summary = "删除草稿（V2）")
    @PostMapping("deletedraft")
    @CheckPermission(PermissionList.CV_RULE_DELETE_DRAFT)
    public BizResult<?> deleteDraft(@RequestBody CardVoucherAuditDTO dto) {
        return cvrV2Service.deleteDraft(dto);
    }

    /**
     * 查询券模板详情（V2）
     * <p>
     * 返回模板全部字段 + 对应的组织架构列表（按 OrgType 区分发放/核销方）
     */
    @Operation(summary = "查询券模板详情（V2）")
    @PostMapping("getdetail")
    @CheckPermission(PermissionList.CV_RULE_VIEW)
    public BizResult<CardVoucherRuleV2DetailDTO> getDetail(@RequestBody CardVoucherRuleNoDTO dto) {
        return cvrV2Service.getDetail(dto);
    }

    /**
     * 获取编辑数据（V2）
     * <p>
     * 有草稿 → 返回草稿数据；无草稿 → 返回主表数据
     */
    @Operation(summary = "获取编辑数据（V2）")
    @PostMapping("geteditdata")
    @CheckPermission(PermissionList.CV_RULE_EDIT)
    public BizResult<CardVoucherRuleV2DetailDTO> getEditData(@RequestBody CardVoucherRuleNoDTO dto) {
        return cvrV2Service.getEditData(dto);
    }

    /**
     * 停用券模板（V2）
     * <p>
     * 仅已激活状态的模板可停用，停用后模板状态变为手动停用
     */
    @Operation(summary = "停用券模板（V2）")
    @PostMapping("disable")
    @CheckPermission(PermissionList.CV_RULE_DISABLE)
    public BizResult<?> disable(@RequestBody CardVoucherRuleNoDTO dto) {
        return cvrV2Service.disable(dto);
    }

    /**
     * 启用券模板（V2）
     * <p>
     * 仅手动停用状态的模板可启用，启用后模板状态变为已激活
     */
    @Operation(summary = "启用券模板（V2）")
    @PostMapping("enable")
    @CheckPermission(PermissionList.CV_RULE_ENABLE)
    public BizResult<?> enable(@RequestBody CardVoucherRuleNoDTO dto) {
        return cvrV2Service.enable(dto);
    }

    /**
     * 复制券模板（V2）
     * <p>
     * 根据源模板编号复制主表数据及关联的组织架构记录，重置 VerifiRuleVersionID、orgSendMd5、orgVerifyMd5、
     * ccRuleID、vrID。仅已激活和手动停用状态的模板支持复制。
     */
    @Operation(summary = "复制券模板（V2）")
    @PostMapping("copy")
    @CheckPermission(PermissionList.CV_RULE_COPY)
    public BizResult<?> copy(@RequestBody CardVoucherRuleNoDTO dto) {
        return cvrV2Service.copy(dto);
    }

    /**
     * 分页查询券模板列表（V2）
     * <p>
     * 支持按券模板编号、券名称、券类型、券模板状态、是否存在草稿、券审批状态、
     * 券码来源、转赠功能状态、创建主体类型、创建主体、可发放方、可核销方、
     * 三方名称、创建时间范围、最后修改时间范围、是否有可用库存等条件筛选。
     */
    @Operation(summary = "分页查询券模板列表（V2）")
    @PostMapping("list")
    @CheckPermission(PermissionList.CV_RULE_LIST)
    public BizResult<?> list(@RequestBody CardVoucherRuleV2ListRequest req) {
        return cvrV2Service.getList(req);
    }

    /**
     * 选券组件分页查询（V2）
     * <p>
     * 调用 coupon-api getRules；nodeIDList 取当前登录账号组织节点；
     * 不传 mallID/shopID/mgroupID。筛选条件均可空。
     */
    @Operation(summary = "选券组件分页查询（V2）")
    @PostMapping("selectlist")
    @CheckPermission(PermissionList.CV_RULE_LIST)
    public BizResult<CardVoucherRuleV2SelectResponse> selectList(@RequestBody CardVoucherRuleV2SelectRequest req) {
        return cvrV2Service.selectList(req);
    }

    /**
     * 库存调整（新增/减少）
     * <p>
     * 新增库存：StoreOverCount 和 StoreCount 同时增加
     * 减少库存：原子操作，可用库存不足时返回错误
     */
    @Operation(summary = "库存调整（V2）")
    @PostMapping("adjuststock")
    @CheckPermission(PermissionList.CV_RULE_ADJUST_STOCK)
    public BizResult<?> adjustStock(@RequestBody StockAdjustRequest req) {
        return cvrV2Service.adjustStock(req);
    }

    /**
     * 减少第三方 VCode 库存（V2）
     * <p>
     * 逻辑删除未使用三方码，并同时扣减 StoreCount / StoreOverCount。
     * 仅 isThirdVCode=true 的模板可用；与 adjuststock（仅内部券）互补。
     */
    @Operation(summary = "减少第三方VCode库存（V2）")
    @PostMapping("lessenstorecount")
    @CheckPermission(PermissionList.CV_RULE_ADJUST_STOCK)
    public BizResult<Integer> lessenStoreCount(@RequestBody LessenStoreCountV2Request req) {
        return cvrV2Service.lessenStoreCount(req);
    }

    /**
     * 券核销前校验（V2）
     * <p>
     * 调用 coupon-api CheckVCode；NodeIDList 取当前登录账号组织节点。
     * 出参对齐 UE「券核销 → 点击校验」展示。
     */
    @Operation(summary = "券核销前校验（V2）")
    @PostMapping("checkvcode")
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION_PAGE)
    public BizResult<CheckVCodeV2Response> checkVCode(@RequestBody CheckVCodeV2Request req) {
        return checkVCodeV2Service.checkVCode(req);
    }

    /**
     * 券核销（V2）
     * <p>
     * 调用 coupon-api Use；核销方使用组织架构 NodeID/NodeType/NodeName，不再传商场/商户 ID。
     */
    @Operation(summary = "券核销（V2）")
    @PostMapping("mallverification")
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION)
    public BizResult<VerificationModel> mallVerification(@RequestBody MallVerificationV2Request req) {
        return useCouponV2Service.mallVerification(req);
    }
}
