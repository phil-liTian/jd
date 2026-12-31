import request from '@/utils/request'

const api = '/api/assistant'
const apiuser = '/api/user'
interface Response<T> {
  data: T
  bizCode: number,
  msg: string
}
// #################### 对话配置 #####################
// 获取对话内容配置
export function getPluginHoldListApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/plugin/getPluginHoldList`,
    data,
  })
}

// 对话技能开启(单个)
export function openPluginHoldApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/plugin/openPluginHold`,
    data,
  })
}

// 配置技能提示语
export function savePromptApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/plugin/savePrompt`,
    data,
  })
}

export function saveInteractConfig (data: any): Promise<unknown> {
  return request({
    url: `${api}/plugin/saveInteractConfig`,
    data,
  })
}

// #################### 对话配置 end #####################


// #################### 人工客服 #####################
// 获取坐席列表
export function getSeatListApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfAccount/getList`,
    data,
  })
}

// 新增修改坐席配置
export function addOrUpdateKfAccountApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfAccount/addOrUpdate`,
    data,
  })
}

// 获取关联账号列表
export function getUserListByMidApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfAccount/getUserListByMid`,
    data,
  })
}

// 获取坐席详情
export function getKfAccountApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfAccount/getDetail`,
    data,
  })
}

// 根据Id删除坐席
export function seatDeleteApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfAccount/delete`,
    data,
  })
}

// #################### 人工客服 end #####################



// #################### 基础配置 #####################

// 获取基础配置
export function getInfoApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/basicConfig/getInfo`,
    data,
  })
}

// 保存基础配置-常用功能
export function addOrUpdateApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/basicConfig/addOrUpdate`,
    data,
  })
}

//  删除基础配置-常用功能
export function deleteApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/basicConfig/delete`,
    data,
  })
}

//  保存基础配置-快捷回复
export function saveQuickReplyApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/basicConfig/saveQuickReply`,
    data,
  })
}

//  删除基础配置-快捷回复
export function deleteQuickReplyApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/basicConfig/deleteQuickReply`,
    data,
  })
}

//  删除基础配置-快捷回复
export function openApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/basicConfig/open`,
    data,
  })
}

// #################### 基础配置 end #####################




// #################### 数据统计 #####################
//  根据日期获取数据统计
export function getCountByDateApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/dataOverview/getCountByDate`,
    data,
  })
}
// #################### 数据统计 end #####################




// #################### 应用配置 #####################
//  获取消费助手或客服助理配置
export function getAssistantApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/consumerAssistant/get`,
    data,
  })
}

//  新增修改消费助手或客服助理配置
export function AssistantaddOrUpdateApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/consumerAssistant/addOrUpdate`,
    data,
  })
}

//  删除消费助手或客服助理-常用功能
export function deleteCommonFunctionApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/consumerAssistant/deleteCommonFunction`,
    data,
  })
}

//  保存消费助手或客服助理-常用功能
export function saveCommonFunctionApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/consumerAssistant/saveCommonFunction`,
    data,
  })
}

//  生成二维码
export function changecode (data: any): Promise<unknown> {
  return request({
    url: `${api}/consumerAssistant/getMiniProgramQrCodeUrl`,
    data,
  })
}

// #################### 应用配置 end #####################



// #################### 知识库管理 #####################

//  获取目录列表
export function getDirectoryListApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/knowledge/getDirectoryList`,
    data,
  })
}

//  获取问题列表
export function getListApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/knowledge/getList`,
    data,
  })
}

//  删除问题
export function kdeleteApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/knowledge/delete`,
    data,
  })
}

//  删除目录(同时删除问题)
export function deleteDirectoryApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/knowledge/deleteDirectory`,
    data,
  })
}

//  批量保存问题
export function ksaveApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/knowledge/saveBatch`,
    data,
  })
}

//  保存目录
export function saveDirectoryApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/knowledge/saveDirectory`,
    data,
  })
}

// #################### 知识库管理 end #####################



// #################### 会话记录 #####################

//  获取客户列表
export function getCustomerListApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/customer/getList`,
    data,
  })
}
export function getMessageSessionListApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/message/getSessionList`,
    data,
  })
}

//  获取客户会话记录
export function getSessionListApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/customer/getSessionList`,
    data,
  })
}
export function getSessionDetail (data: any): Promise<unknown> {
  return request({
    url: `${api}/message/getSessionDetail`,
    data,
  })
}
export function exportSessionList (data: any): Promise<unknown> {
  return request({
    url: `${api}/message/exportMessageRecord`,
    data,
  })
}
export function exportSessionDetail (data: any): Promise<unknown> {
  return request({
    url: `${api}/message/exportSessionDetail`,
    data,
  })
}

//  获取聊天记录跟踪
export function getMessageTracingApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/customer/getMessageTracing`,
    data,
  })
}

// #################### 会话记录 end #####################

// 获取高级配置
export function getAdvancedConfig (data: any): Promise<unknown> {
  return request({
    url: `${api}/advancedConfig/getAdvancedConfig`,
    data,
  })
}
// 保存高级配置
export function saveAdvancedConfig (data: any): Promise<unknown> {
  return request({
    url: `${api}/advancedConfig/saveAdvancedConfig`,
    data,
  })
}
// 获取常见问题列表
export function getCommonProblemsList (data: any): Promise<unknown> {
  return request({
    url: `${api}/faqConfig/getList`,
    data,
  })
}
// 新增/编辑常见问题
export function saveCommonProblems (data: any): Promise<unknown> {
  return request({
    url: `${api}/faqConfig/save`,
    data,
  })
}
// 删除常见问题
export function deleteCommonProblems (data: any): Promise<unknown> {
  return request({
    url: `${api}/faqConfig/delete`,
    data,
  })
}
// 常见问题排序
export function sortCommonProblems (data: any): Promise<unknown> {
  return request({
    url: `${api}/faqConfig/sort`,
    data,
  })
}
// 获取客服默认回复
export function getDefaultReplyList (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfConfig/getList`,
    data,
  })
}
// 获取客服默认回复编辑
export function defaultReplySave (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfConfig/save`,
    data,
  })
}
// 删除客服默认回复
export function deleteKfConfig (data: any): Promise<unknown> {
  return request({
    url: `${api}/kfConfig/deleteKfConfig`,
    data,
  })
}
// 获取对话推荐列表
export function getRecommendList<T> (data: any): Promise<Response<T>> {
  return request({
    url: `${api}/plugin/getRecommendList`,
    data,
  }) as Promise<Response<T>>
}
// 删除对话推荐列表
export function deleteRecommendList<T> (data: any): Promise<Response<T>> {
  return request({
    url: `${api}/plugin/deleteRecommendList`,
    data,
  }) as Promise<Response<T>>
}
// 获取可配置的活动优惠团购列表
export function getPromotionList<T> (data: any): Promise<Response<T>> {
  return request({
    url: `${api}/plugin/getPromotionList`,
    data,
  }) as Promise<Response<T>>
}
// 保存推荐活动优惠列表
export function saveRecommendList<T> (data: any): Promise<Response<T>> {
  return request({
    url: `${api}/plugin/saveRecommendList`,
    data,
  }) as Promise<Response<T>>
}
// 查询会话记录列表
export function getMessageRecord<T> (data: any): Promise<Response<T>> {
  return request({
    url: `${api}/message/getMessageRecord`,
    data,
  }) as Promise<Response<T>>
}
// 查询会话记录列表
export function exportMessageRecord<T> (data: any): Promise<Response<T>> {
  return request({
    url: `${api}/message/exportMessageRecord`,
    data,
  }) as Promise<Response<T>>
}
// 会话枚举
export function getEnums<T> (data: any): Promise<Response<T>> {
  return request({
    url: `${api}/message/getEnums`,
    data,
  }) as Promise<Response<T>>  
}

// #################### 工单 start #####################
// 获取所有商场
export function getOrderConfigApi (data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrderConfig/getByMallId`,
    data,
  })
}

export function getCustomerComplaintApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrderConfig/getCustomerComplain`,
    data,
  })
}
export function saveCustomerComplainApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrderConfig/saveCustomerComplain`,
    data,
  })
}
export function saveWorkOrderConfigApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrderConfig/save`,
    data,
  })
}
export function updateCustomerComplainApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrderConfig/update/customerComplain`,
    data,
  })
}
export function getUserListByMidApiNew(data: any): Promise<unknown> {
  return request({
    url: `${api}/user/getAllUserListByMid`,
    data,
  })
}
export function getPageListApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/getPageList`,
    data,
  })
}
//查询工单详情
export function getByIdApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/getById`,
    data,
  })
}

//下载附件
export function downLoadAttachmentApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/downLoadAttachment`,
    data,
    responseType: 'arraybuffer',
  })
}



//处理工单
export function workOrderhandleApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/handle`,
    data,
  })
}

//导出工单
export function workOrderExportApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/export`,
    data,
  })
}

//认领工单
export function workOrderClaimApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/claim`,
    data,
  })
}

//获取会员等级
export function getCardLevelApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/user/cardLevel`,
    data,
  })
}

//导出消息列表
export function difyMessageExportApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/difyMessage/export`,
    data,
  })
}

//获取消息列表
export function difyMessageListApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/difyMessage/getMessageList`,
    data,
  })
}

export function getDifySettingsApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/difyMessage/getDifySettings`,
    data,
  })
}

export function addOrEditDifyApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/difyMessage/addOrEditDify`,
    data,
  })
}

export function orderCreateApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/create`,
    data,
  })
}

export function createAiOrder(data: any): Promise<unknown> {
  return request({
    url: `${api}/workOrder/chatAi`,
    data,
  })
}

export function userQueryApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/user/query`,
    data,
  })
}

export function getUserInfoApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/user/MemberServiceDesk/MemberSearch`,
    data,
  })
}

export function getMessageListApi(data: any): Promise<unknown> {
  return request({
    url: `${api}/message/getPageList`,
    data,
  })
}

export function MemberSearchApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/MemberServiceDesk/MemberSearch`,
    data,
  })
}

export function TableSearchApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/MemberServiceDesk/TableSearch`,
    data,
  })
}

export function GetMallCardUpDeConditionApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/MemberServiceDesk/GetMallCardUpDeCondition`,
    data,
  })
}

//注销用户
export function DoLoginOffUserApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/DoLoginOffUser`,
    data,
  })
}

//启用用户
export function ChangeEnabledApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/ChangeEnabledStatus_User`,
    data,
  })
}

//冻结用户
export function ChangeDisabledApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/ChangeDisabledStatus_User`,
    data,
  })
}

//国际区号
export function MallConfigGetApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/MemberServiceDesk/MallConfigGet`,
    data,
  })
}

//发送验证码
export function PostSendCodeApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/PostSendCode`,
    data,
  })
}

//修改手机号
export function PostChangeMobileApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/PostChangeMobile`,
    data,
  })
}

//注销会员
export function DoLoginOffMallCardApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/DoLoginOffMallCard`,
    data,
  })
}

//启用会员
export function ChangeEnabledMApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/ChangeEnabledStatus_Member`,
    data,
  })
}

//冻结会员
export function ChangeDisabledMApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/ChangeDisabledStatus_Member`,
    data,
  })
}

//会员等级变更
export function ChangeCardTypeMApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/ChangeCardType`,
    data,
  })
}

//会员卡等级列表
export function MemberCardConfigGetApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/MemberServiceDesk/MemberCardConfigGet`,
    data,
  })
}

//升降级默认备注
export function GetGradeCommentConfigApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/MemberServiceDesk/GetGradeCommentConfig`,
    data,
  })
}

//调整积分备注配置
export function BonusRemarkConfigGetApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/MemberServiceDesk/BonusRemarkConfigGet`,
    data,
  })
}

//积分调整
export function DoUserBonusAddApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Bonus/DoUserBonusAdd`,
    data,
  })
}

//用户资料修改记录明细
export function UserInfoChangeHistoryDetailApi(data: any): Promise<unknown> {
  return request({
    url: `${apiuser}/Member/UserInfoChangeHistoryDetail`,
    data,
  })
}
// #################### 工单 end #####################