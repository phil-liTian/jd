import { request } from "@/utils/request";

// 获取用户列表
export function getUsers(data) {
  return request({
    url: "/users/page",
    data
  });
}

// 创建用户
export function addUser(data) {
  return request({
    url: "/project/insert",
    data
  });
}

// 获取用户激活项目
export function getUserActiveProjects(params) {
  return request({
    url: "/useractive/list",
    params,
    method: "get"
  });
}

// 获取会员卡列表
export function getMembers(data) {
  return request({
    url: "/members/page",
    data
  });
}

// 获取会员卡等级（会员卡列表里）
export function getMemberCard(params) {
  return request({
    url: "/membercardconfig/bygroupid",
    params,
    method: "get"
  });
}

// 判断是否是会员
export function getIsMember(params) {
  return request({
    url: "/member/state",
    params,
    method: "get"
  });
}

// 已是会员去激活
export function activeMember(data) {
  return request({
    url: "/useractive/insert",
    data
  });
}

// export function getIsMember(params) {
//   return request({
//     url: "/member/isexistbymobile",
//     params,
//     method: "get",
//   });
// }

// 获取用户可用积分
export function getPoints(data) {
  return request({
    url: "/bonus/page",
    data
  });
}

// 新增会员
export function addMember({ url, data }) {
  return request({
    url,
    data
  });
}

// 获取会员信息
export function getMemberDetail(params) {
  return request({
    url: "/member/detail",
    params,
    method: "get"
  });
}

// 获取用户信息
export function getUserDetail(params) {
  return request({
    url: "/user",
    params,
    method: "get"
  });
}

// 获取会员（或者用户）等级变更记录
export function getMemberGradeRecord(data) {
  return request({
    url: "/graderecord/user/page",
    data
  });
}

// 获取会员冻结解冻记录
export function getMemberBizRecord(data) {
  return request({
    url: "/bizstatushistory/page/member",
    data
  });
}

// 冻结和恢复会员
export function bizMember(data, url) {
  return request({
    url,
    data
  });
}

// 会员池下的会员等级配置
export function getMemberCardConfig(params) {
  return request({
    url: "/membercardconfig/bypoolid",
    params,
    method: "get"
  });
}

// 调整会员等级
export function changeCardLevel(data) {
  return request({
    url: "/member/changecardlevel",
    data
  });
}

// 会员降级进度
export function getMemberPrede(data) {
  return request({
    url: "/memberprede/page",
    data
  });
}

// 获取用户资料
export function getUserInfo(params) {
  return request({
    url: "/userinfo/byuserid",
    params,
    method: "get"
  });
}

// 获取用户资料，不脱敏
export function getUserInfoUnDesensitized(params) {
  return request({
    url: "/userinfo/byuserid2",
    params,
    method: "get"
  });
}

// 冻结和恢复用户
export function bizUser(data, url) {
  return request({
    url,
    data
  });
}

// 获取用户积分变更记录
export function getBonusHistory(data) {
  return request({
    url: "/bonushistoryuser/user/page",
    data
  });
}

// 获取积分类型下拉数据源
export function getBonusActions(params) {
  return request({
    url: "/bonus/historyuser/bonusactions",
    params,
    method: "get"
  });
}

// 获取用户消费积分记录
export function getConsBonusHistory(data) {
  return request({
    url: "/consbonushistory/user/page",
    data
  });
}

// 获取手机变更记录
export function getChangeMobileHistory(data) {
  return request({
    url: "/user/changemobilehistory/page",
    data
  });
}

// 获取用户冻结/解冻记录
export function getUserBizRecord(data) {
  return request({
    url: "/bizstatushistory/page/user",
    data
  });
}

// 获取用户业务池列表
export function getUserPool(data) {
  return request({
    url: "/businesspool/getuserwrapperpool",
    data
  });
}

// 修改手机号发送验证码
export function sendSmsCode(data) {
  return request({
    url: "/smscode/send",
    data
  });
}

// 修改手机号
export function updateMobile(data) {
  return request({
    url: "/user/changemobile",
    data
  });
}

// 编辑更新用户资料
export function updateUserInfo(data) {
  return request({
    url: "/member/update",
    data
  });
}

// 通过手机号获取用户资料
export function getUserInfoByMobile(params) {
  return request({
    url: "/userinfo/bymobile",
    params,
    method: "get"
  });
}
// 导出用户列表
export function exportUsers(data) {
  return request({
    url: "/users/export",
    data
  });
}
// 导出会员卡列表(集团)
export function exportMembers(data) {
  return request({
    url: "/members/export",
    data
  });
}
// 导出用户可用积分列表(集团)
export function exportPoints(data) {
  return request({
    url: "/bonus/export",
    data
  });
}

// 导出会员降级进度查询列表(集团)
export function exportMemberDemotionList(data) {
  return request({
    url: "/memberprede/export",
    data
  });
}

// 查询用户资料修改记录
export function getUserInfoChangeHistory(data) {
  return request({
    url: "/userinfo/getChangeHistory",
    data
  });
}


// 查询用户资料修改记录明细
export function getUserInfoChangeItems(data) {
  return request({
    url: "/userinfo/getChangeItems",
    data
  });
}

// 获取用户中心用户信息
export function getUserCenterUser(data) {
  return request({
    url: "/users/getUserCenterUser",
    data
  });
}

// 获取CDP用户标签
export function getCdpUserTags(data) {
  return request({
    url: "/users/getCdpUserTags",
    data
  });
}
