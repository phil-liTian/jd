import { request } from "@/utils/request";
import { uploadFile } from "@/utils/index";

// 分页查询业务池列表
export function getMemberpoolList(data) {
  return request({
    url: "/businesspools/page",
    method: "post",
    data
  });
}

// 查询集团下的项目列表
export function getProjectOptions(data) {
  return request({
    url: "/project/baselist/bygroup",
    method: "get",
    params: data
  });
}

//获取集团下的项目列表（注册来源项目）
export function getGroupProjects(params) {
  return request({
    url: "/project/baselist/byproject",
    params,
    method: "get",
  });
}

// 查询会员
export function getMemberSet(data) {
  return request({
    url: "/memberpoolconfig/getwrapper",
    method: "get",
    params: data
  });
}

// 查询业务池详情（包含项目集合）
export function getMemberDetail(data) {
  return request({
    url: "/businesspool",
    method: "get",
    params: data
  });
}

// 更新会员池设置
export function updateMMPConfig(data) {
  return request({
    url: "/memberpoolconfig/update",
    method: "post",
    data
  });
}

// 查询会员池下的会员等级配置
export function getMemberCardLevel(data) {
  return request({
    // baseURL: "/api/crmext",
    url: "/membercardconfig/bypoolid",
    method: "get",
    params: data
  });
}

// 查询会员池下已删除的会员等级配置
export function getMemberCardDeleteLevel(data) {
  return request({
    url: "/membercardconfig/deleted/bypoolid",
    method: "get",
    params: data
  });
}

// 新增会员等级
export function addMemberLevel(data) {
  return request({
    url: "/membercardconfig/insert",
    method: "post",
    data
  });
}

// 编辑会员等级
export function editMemberLevel(data) {
  return request({
    url: "/membercardconfig/update",
    method: "post",
    data
  });
}

// 删除会员等级
export function deleteMemberLevel(data) {
  return request({
    url: "/membercardconfig/delete",
    method: "get",
    params: data
  });
}

// 查询会员池升降级规则
export function getLevelRules(data) {
  return request({
    url: "/gradechangerule/bymemberpoolid",
    method: "get",
    params: data
  });
}

// 查询升降级内容条件列表
export function getLevelLimitList(data) {
  return request({
    url: "/gradechangerule/contentcondition",
    method: "get",
    params: data
  });
}

// 查询升降级时间条件列表
export function getLevelTimeList(data) {
  return request({
    url: "/gradechangerule/timecondition",
    method: "get",
    params: data
  });
}

// 删除会员升降级规则
export function removeLevelRule(data) {
  return request({
    url: "/gradechangerule/delete",
    method: "get",
    params: data
  });
}

// 更新会员升降级规则
export function updateLevelRule(data) {
  return request({
    url: "/gradechangerule/update",
    method: "post",
    data
  });
}

// 查询会员池的会员升降级预提醒设置
export function getLevelWarning(data) {
  return request({
    url: "/memberupderemindsetting/getbybusinesspoolid",
    method: "get",
    params: data
  });
}

// 新增或更新升降级预提醒设置
export function updateLevelWarning(data) {
  return request({
    url: "/memberupderemindsetting/insertorupdate",
    method: "post",
    data
  });
}

// 分页查询会员列表
export function getMemberList(data) {
  return request({
    url: "/members/page",
    method: "post",
    data
  });
}

// 查询集团项目基础信息
export function getBaseSettings(data) {
  return request({
    url: "/setting/organizeproject",
    method: "get",
    params: data
  });
}

// 分页查询客服台积分
export function getBonusList(data) {
  return request({
    url: "/csticket/page",
    method: "post",
    data
  });
}

// 查询积分变更记录、超上限积分记录 筛选荐积分类型数据源
export function getBonusType(data) {
  return request({
    url: "/bonus/historyuser/bonusactions",
    method: "get",
    params: data
  });
}

// 查询项目（包含集团名称、会员池名称、积分池名称）
export function getProjecDetail(data) {
  return request({
    url: "/project/wrap",
    method: "get",
    params: data
  });
}

// 通过项目id和手机号查询会员简要信息
export function getMessageByMember(data) {
  return request({
    url: "/member/getbyprojectidmobilecardno",
    method: "get",
    params: data
  });
}

// 通过会员池id和手机号查询会员简要信息
export function getMessageByMemberPoolIdMember(data) {
  return request({
    url: "/member/getbymemberpoolidmobilecardno",
    method: "get",
    params: data
  });
}

// 手动调整用户积分
export function changeBonus(data) {
  return request({
    url: "/bonus/updateuserbonus",
    method: "post",
    data
  });
}

// 根据项目获取所有可用商户基础信息列表
export function getStoresList(data) {
  return request({
    url: "/shop/getbaselist",
    method: "post",
    data
  });
}

// 查询集团下的可用商户基础信息列表
export function getGroupShopList(data) {
  return request({
    url: "/shop/getbaselist/group",
    method: "post",
    data
  });
}

// 新增客服台积分
export function addCsBonus(data) {
  return request({
    url: "/csticket/insert",
    method: "post",
    data
  });
}

// 查询客服台积分详情
export function getBonusDetail(data) {
  return request({
    url: "/csticket/detail",
    method: "get",
    params: data
  });
}

// 更新客服台积分
export function updateCsBonus(data) {
  return request({
    url: "/csticket/update",
    method: "post",
    data
  });
}

// 查询退货退积分步骤
export function getReturnsBonusSteps(data) {
  return request({
    url: "/returnbonushistory/getprocess",
    method: "get",
    params: data
  });
}

// 退货退积分
export function checkBonus(data) {
  return request({
    url: "/bonus/returnconsume",
    method: "post",
    data
  });
}

// 分页查询消费积分记录
export function getBonusLogList(data) {
  return request({
    url: "/consbonushistory/page",
    method: "post",
    data
  });
}

// 获取消费积分汇总数据
export function getConsBonusSum(data) {
  return request({
    url: "/consbonushistory/getConsBonusSum",
    method: "post",
    data
  });
}

// 查询消费积分记录详情
export function getBonusLogDetail(data) {
  return request({
    url: "/consbonushistory/detail",
    method: "get",
    params: data
  });
}

// 分页查询退货退积分记录
export function getReturnBonusLogList(data) {
  return request({
    url: "/returnbonushistory/page",
    method: "post",
    data
  });
}

// 补差价（ALIPAY专用）
export function handleDiffAmount(data) {
  return request({
    url: "/returnbonushistory/updatebonusamountdifference",
    method: "post",
    data
  });
}

// 退货退积分ALIPAY补差价
export function returnbonusdifference(data) {
  return request({
    url: "/bonus/returnbonusdifference",
    method: "post",
    data
  });
}

// 分页查询异常积分列表
export function getAbnormalList(data) {
  return request({
    url: "/bonushistoryuser/audit/page",
    method: "post",
    data
  });
}

// 异常积分审核
export function checkAbnormal(data) {
  return request({
    url: "/bonushistoryuser/audit",
    method: "post",
    data
  });
}

// 通过项目id查询业务池详情（包含项目集合）
export function getMemberpoolDetailByProjectid(data) {
  return request({
    url: "/businesspool/byprojectid",
    method: "get",
    params: data
  });
}

// 分页查询会员列表（项目层的会员列表）
export function getMembersList(data) {
  return request({
    url: "/members/projectlevel/page",
    data
  });
}

// 获取项目层会员详情页 消费积分记录里的商户下拉数据
export function getShopsList(data) {
  return request({
    url: "/shop/getbaselist",
    data
  });
}

// 通过项目id和手机号查询会员简要信息
export function getMemberMsg(data) {
  return request({
    url: "/member/getbyprojectidmobile",
    method: "get",
    params: data
  });
}

// 通过项目id和用户id查询会员简要信息
export function getMemberMsgByUserId(data) {
  return request({
    url: "/member/getbyprojectiduserid",
    method: "get",
    params: data
  });
}

// 通过商户名或快速查询号查询商户列表
export function getMallsByKey(data) {
  return request({
    url: "/shop/byshpnameorsearchnum",
    method: "get",
    params: data
  });
}

// 删除会员升降级条件
export function deleteGradeRow(data) {
  return request({
    url: "/gradechangerule/gradecondition/delete",
    method: "get",
    params: data
  });
}

// 获取异常消费积分可得到的最大积分
export function getMaxAuditBonus(data) {
  return request({
    url: "/bonushistoryuser/getMaxAuditBonus",
    method: "get",
    params: data
  });
}
// 导出会员列表（项目层的会员列表）
export function exportMembers(data) {
  return request({
    url: "/members/projectlevel/export",
    data
  });
}
// 导出消费积分记录列表（集团层）
export function exportGroupConsBonusHistorys(data) {
  return request({
    url: "/consbonushistory/group/export",
    data
  });
}
// 导出消费积分记录列表（项目层）
export function exportProjectConsBonusHistorys(data) {
  return request({
    url: "/consbonushistory/project/export",
    data
  });
}
// 导出退货退积分记录列表（项目层）
export function exportProjectReturnBonusHistorys(data) {
  return request({
    url: "/returnbonushistory/project/export",
    data
  });
}
// 导出异常积分审核记录列表（项目层）
export function exportBonusHistoryAudits(data) {
  return request({
    url: "/bonushistoryuser/audit/export",
    data
  });
}
// 导出客服台积分记录列表（项目层）
export function exportCsTicketBonus(data) {
  return request({
    url: "/csticket/export",
    data
  });
}

// 消费积分记录作废
export function discard(data) {
  return request({
    url: "/consbonushistory/discard",
    data
  });
}

// 通过消费积分记录Id查询消费
export function getConsumeByConsBonusHistoryId(data) {
  return request({
    url: "/consbonushistory/getconsume/byid",
    method: "get",
    params: data
  });
}

// 新增冻结备注
export function insertFreezeReason(data) {
  return request({
    url: "/memberfreezereasonconfig/create",
    data
  });
}

// 编辑冻结备注
export function updateFreezeReason(data) {
  return request({
    url: "/memberfreezereasonconfig/update",
    data
  });
}

// 更新会员冻结原因逻辑状态
export function updateFreezeReasonBizStatus(data) {
  return request({
    url: "/memberfreezereasonconfig/update/bizstatus",
    data
  });
}

// 查询会员冻结原因配置列表
export function getFreezeReasonList(data) {
  return request({
    url: "/memberfreezereasonconfig/getlist",
    params: data,
    method: "GET"
  });
}

// 更新降级白名单开关
export function switchGradeWhite(data) {
  return request({
    url: "/gradewhite/switch",
    data
  });
}

// 新增降级白名单
export function addGradeWhite(data) {
  return request({
    url: "/gradewhite/add",
    data
  });
}

// 移除降级白名单
export function removeGradeWhite(data) {
  return request({
    url: "/gradewhite/remove",
    data
  });
}

// 降级白名单导出
export function gradewhiteExport(data) {
  return request({
    url: "/gradewhite/export",
    data
  });
}

// 降级白名单列表
export function getGradeWhiteList(data) {
  return request({
    url: "/gradewhite/list",
    data
  });
}

// 降级白名单移除记录列表
export function getGradeWhiteOpLogList(data) {
  return request({
    url: "/gradewhite/oplog/list",
    data
  });
}

// 通过会员池id查询会员池设置
export function getMemberBasicSet(data) {
  return request({
    url: "/memberpoolconfig/get",
    method: "get",
    params: data
  });
}

// 上传降级白名单
export function uploadGradeWhite(groupId, data) {
  return uploadFile("/gradewhite/upload?groupId=" + groupId, data);
}

// 上传降级白名单
export function logDeleteGradeWhite(groupId, data) {
  return uploadFile("/gradewhite/removelist?groupId=" + groupId, data);
}

// 更新升降级配置开关
export function switchGradeComment(data) {
  return request({
    url: "/gradecomment/switch",
    data
  });
}

// 新增升降级配置
export function saveGradeComment(data) {
  return request({
    url: "/gradecomment/save",
    data
  });
}

// 移除升降级配置
export function removeGradeComment(data) {
  return request({
    url: "/gradecomment/remove",
    data
  });
}

// 升降级配置列表
export function getGradeCommentConfigList(data) {
  return request({
    url: "/gradecomment/list",
    data
  });
}
// 新增或修改成长值规则
export function saveOrUpdate(data) {
  return request({
    url: "/gvRules/saveOrUpdate",
    data
  });
}
// 获取成长值发放规则-主页查询
export function rulesPageList(data) {
  return request({
    url: "/gvRules/page",
    data
  });
}
// 获取会员池下所有可用的业态列表
export function getbaselist(data) {
  return request({
    url: "/gvRules/category/getListByBusinessPoolId",
    data
  });
}

// 获取会员池下所有可用的业态列表
export function changeStatus(data) {
  return request({
    url: "/gvRules/changeStatus",
    data
  });
}

// 成长值发放设置
export function settingSaveOrUpdate(data) {
  return request({
    url: "/gvRulesSetting/saveOrUpdate",
    data
  });
}
// 成长值发放查询
export function settingPage(data) {
  return request({
    url: "/gvRulesSetting/page",
    data
  });
}

// 成长规则列表
export function gvGradeRulesPage(data) {
  return request({
    url: "/gvGradeRules/page",
    data
  });
}
// 新增成长规则
export function gvGradeRulesSave(data) {
  return request({
    url: "/gvGradeRules/saveOrUpdate",
    data
  });
}
// 对比规则明细
export function gvGradeRulesComparison(data) {
  return request({
    url: "/gvGradeRules/comparison",
    data
  });
}
// 查询规则明细
export function gvGradeRulesDetail(data) {
  return request({
    url: "/gvGradeRules/detail",
    data
  });
}
