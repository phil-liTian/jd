let myCenter ={
  // 我的收集
  getMyProduction:'rest-api/my/production',
  // 我的关注
  myFollow:'rest-api/my/myFollow',
  // 我的粉丝
  myFans:'rest-api/my/fans',
  // 移除粉丝
  removeFans:'rest-api/my/removeFans',
  // 关注粉丝 
  followFans:'rest-api/my/follow',
  // 取消关注粉丝
  unfollowFans:'rest-api/my/unFollow',
  // 消息列表
  systemMessageList:'rest-api/member/systemMessageList',
  // 获取积分列表
  getMyIntegral:'rest-api/member/getMyIntegral',
  // 兑换me币
  exchangeIntegral:'rest-api/member/exchangeIntegral',
  //任务列表
  missionList:'rest-api/mission/list',
  //领取
  missionReceive:'rest-api/mission/receive',
}
export default {
  ...myCenter,
  //文件上传
  homeUpload:'rest-api/home/upload',
  //小程序登录
  loginMiniApp:'rest-api/login/miniapp',
  //获取隐私协议列表
  loginPrivacyPolicyList:'rest-api/login/privacyPolicyList',
  //获取隐私协议详情
  loginPrivacyPolicyDetail:'rest-api/login/privacyPolicyDetail',
  //发送短信验证码
  loginSendSmsCode:'rest-api/login/sendSmsCode',
  //获取用户信息
  homeMemberInfo:'rest-api/home/memberInfo',
  //获取模型
  homeModelList:'rest-api/home/model/list',
  //设置个人形象
  memberSetMemberImage:'rest-api/member/setMemberImage',
  //同意协议
  homeAgree:'rest-api/home/agree',
  //首页获取签到，首次登录任务
  missionHomeLogin:'rest-api/mission/homeLogin',
  //签到
  missionSign:'rest-api/mission/sign',
  //扫一扫 上屏
  scanUpScreen:'rest-api/scan/upScreen',
  //获取随机大屏背景
  scanUpScreenBackground:'rest-api/scan/upScreenBackground',
  //扫一扫 ar扫码
  scanAr:'rest-api/scan/ar',
  //获取分享后会得多少me币
  missionGetShareProdMeCoins:'rest-api/mission/getShareProdMeCoins',
  //合拍-合拍背景
  photoBackground:'rest-api/photo/backgroup',
  //合拍-贴纸
  shopStickers:'rest-api/shop/stickers',
  //单人合拍
  photoSingle:'rest-api/photo/single',
  // 双人合拍
  photoDouble:'rest-api/photo/double',
  //加入合拍
  photoJoinTogetherPhoto:'rest-api/photo/joinTogetherPhoto',
  // 选择合拍
  photoSelectTogetherPhoto:'rest-api/photo/selectTogetherPhoto',
  //通过id获取合拍数据
  photo:'rest-api/photo',
  //通过id获取合拍数据 单人
  photoProduction:'rest-api/photo/production',
  //阅读消息
  memberReadMessage:'rest-api/member/readMessage',
  //获取客服电话
  homeConfig:'rest-api/home/config',
  //获取券包地址
  getCardPath:'rest-api/home/getCardPath',
  //获取品牌分类
  shopCategory:'rest-api/shop/category',
  //获取商城服饰
  shopModel:'rest-api/shop/model',
  //下单
  shopOrder:'rest-api/shop/order',
  //获取生成作品me币
  missionGeneratorOrShar:'rest-api/mission/generatorOrShare',
  //分享获取me币
  missionShareProduction:'rest-api/mission/shareProduction',
  //获取未读消息数量
  homeNoReadCount:'rest-api/home/noReadCount',
  //设置是否更新形象
  shopIsUpdateMemberImage:'rest-api/shop/isUpdateMemberImage',
  //获取是否更新形象
  shopGetIsUpdateMemberImage:'rest-api/shop/getUpdateMemberImageTag',
  //实名认证
  myVerified:'rest-api/my/verified',
  //是否已认证
  myIsVerified:'rest-api/my/isVerified',
  //人脸识别
  scanFace:'rest-api/scan/face',
  //埋点
  eventTrack:'rest-api/event/tracking',
  
}

