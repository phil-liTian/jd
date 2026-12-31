enum fromType {
  '客户' = 1,
  'AI' = 2,
  '客服' = 3,
  '系统' = 4,
  '固定回复' = 5,
  '内部人员' = 6,
}
enum messageType {
  '智能客服' = 0,
  '人工客服	' = 1,
}
enum contentCategory {
  '正常问答' = 0,
  '留言' = 1,
  '智能欢迎语' = 2,
  '客服欢迎语' = 3,
  '客服结束语' = 4,
  'AI答复' = 100,
}
enum contentType {
  '文本' = 1,
  '服务异常卡片' = 1000,
  '人工客服接入中' = 1001,
  '人工客服卡片' = 1002,
  '消费积分卡片' = 1003,
  '停车缴费卡片' = 1004,
  '商场内导航卡片' = 1005,
  '商户详情卡片' = 1006,
  '活动优惠卡片' = 1007,
  '公共设施卡片' = 1008,
  '智能欢迎语卡片' = 1010,
  '图片' = 1300,
  '视频' = 1302,
}
enum customerAction {
  '点赞' = 1,
  '踩' = 2,
}
enum customerType {
  '游客' = 1,
  '普通用户' = 2,
  '会员' = 3,
  '后台用户' = 4,
}
enum origin {
  '键盘输入' = 1,
  '语音转文字输入' = 2,
  '常用功能输入' = 3,
  '大家都在问输入' = 4,
  '车牌组件输入' = 5,
  '停车卡片按钮去积分' = 6,
}
enum scene {
  '消费助手' = 1,
  '客服助理' = 2,
}
enum contentCategoryType {
  '文本' = 0,
  '人工客服接入中卡片' = 6,
  '人工客服卡片' = 5,
  '人工服务评价卡' = 7,
  '工单卡片' = 8,
}
enum appCodeType {
  '客户助理' = 2,
  '猫小哥' = 3,
}
export default {
  fromType,
  messageType,
  contentCategory,
  contentType,
  customerAction,
  customerType,
  origin,
  scene,
  contentCategoryType,
  appCodeType,
}
