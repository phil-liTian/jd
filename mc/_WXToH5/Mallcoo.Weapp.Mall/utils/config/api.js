const globalData = getApp().globalData
const common = require('../util/util.js')
const cDomain = common.getDomainArr(globalData.domain)
let first_domain = cDomain.f_domain
let env = cDomain.env

const ApiRootUrl_LiteApp = globalData.domain + 'a/liteapp/api/'
const ApiRootUrl_User = globalData.domain + 'api/user/'
const ApiRootUrl_GoldParadise = globalData.domain + 'api/goldpark/'
const ApiRootUrl_Home = globalData.domain + 'api/home/'
const ApiRootUrl_Hui = `https://huiapi${env}.${first_domain}/`
const ApiRootUrl_Tuan = `https://tuanapi${env}.${first_domain}/`
module.exports = {
  IndexUrl: ApiRootUrl_LiteApp + 'lapp/gethomepage', //首页
  LiteAppGetMall: ApiRootUrl_Home + 'mall/get', //获取商场信息
  LiteAPPGetWeChatMiniProgramOpenID: ApiRootUrl_LiteApp + 'identitys/GetWeChatMiniProgramOpenID',
  LiteAppCheckUserByMobileForOBC: ApiRootUrl_LiteApp + 'user/CheckUserByMobileForOBCV2', //根据手机号查该用户是否存在
  LiteAppMergeWX: ApiRootUrl_LiteApp + 'identitys/MergeWX', //合并用户积分
  LiteAppCheckTokenAndLogin: ApiRootUrl_LiteApp + 'identitys/CheckTokenAndLogin', //判断token是否正确，并且登录
  LiteAppChangeAccount: ApiRootUrl_LiteApp + 'identitys/ChangeAccount', //切换账号
  LiteAppGetLightUID: ApiRootUrl_LiteApp + 'identitys/GetLightUID', //获取轻用户的UID
  LiteAppOAuthGetTicket: ApiRootUrl_LiteApp + 'OAuth/GetTicket', //生成oauth的临时票据
  LiteAppCheckIsUserAuthored: ApiRootUrl_LiteApp + 'Oauth/CheckIsUserAuthored', //检查对应的用户是否已做过授权

  TuanIndex: ApiRootUrl_Tuan + 'Tuan/List', //团购首页
  UserGetMallCardSetting: ApiRootUrl_User + 'MallCardSetting/GetForOpenCard', //用户 注册 协议内容
  UserGetMallMemberCardSetting: ApiRootUrl_User + 'mallcardsetting/GetForMemberCard', //完善会员资料字段
  UserGetGraphicVcode: ApiRootUrl_User + 'GraphicVcode/Get', //用户 获取图形验证码
  UserGetCode: ApiRootUrl_User + 'User/GetCode', //获取短信验证码
  UserUpdateUser: ApiRootUrl_User + 'User/UpdateUser', //修改用户信息
  UserGetUser: ApiRootUrl_User + 'User/GetUser', //获取用户信息
  UserGetThirdCardList: ApiRootUrl_User + 'MallCard/GetThirdList', //获取第三方会员卡信息
  UserOpenOrBindCard: ApiRootUrl_User + 'user/OpenOrBindCard', //开卡、绑卡
  UserCheckMallCard: ApiRootUrl_User + 'user/CheckMallCard', //验证卡信息
  UserGetUserGiftPackage: ApiRootUrl_User + 'user/GetUserGiftPackage',
  UserMergeWX: ApiRootUrl_User + 'user/MergeWX', //合并积分
  UserChangeCard: ApiRootUrl_User + 'user/ChangeCard', //换卡
  UserGetMallCardForMember: ApiRootUrl_User + 'user/GetMallCardForMember', //根据UID获取会员卡

  GoldMemberRegister: ApiRootUrl_GoldParadise + 'Member/Register', //金币乐园会员注册
  GoldMemberGetAgreement: ApiRootUrl_GoldParadise + 'Member/GetAgreement', //金币乐园用户协议接口
  GoldMemberIsAgreement: ApiRootUrl_GoldParadise + 'Member/IsAgreementV2', //金币乐园会员是否已授权接口
  GoldMemberConfrimAgreement: ApiRootUrl_GoldParadise + 'Member/ConfrimAgreement ', //金币乐园确认授权

  HomeGetMallConfig: ApiRootUrl_Home + 'MallConfig/GetByMallID', //获取商场配置信息

  ApiRootUrl_Shopping: globalData.domain + 'api/shopping/',
  ApiRootUrl_Tuan: `https://tuanapi${env}.${first_domain}/`,
  ApiRootUrl_Home: globalData.domain + 'api/home/',
  ApiRootUrl_storedCard: globalData.domain + 'api/prevaluecard/', //储值卡
  ApiRootUrl_Content: globalData.domain + 'api/content/',
  ApiRootUrl_Custom: globalData.domain + 'api/custom/',
  ApiRootUrl_LiteApp: globalData.domain + 'a/liteapp/api/',
  ApiRootUrl_Hui_Activity: ApiRootUrl_Hui + 'Activity/',
  ApiRootUrl_Hui_Promotion: ApiRootUrl_Hui + 'Promotion/',
  ApiRootUrl_Hui_Common: ApiRootUrl_Hui + 'Common/',
  ApiRootUrl_Gift: globalData.domain + 'api/gift/',
  ApiRootUrl_Invoicecenter: globalData.domain + 'api/invoicecenter/',
  ApiRootUrl_User: globalData.domain + 'api/user/',
  ApiRoutUrl_MallcooPay: globalData.domain + 'api/mallcoopay/',
  ApiRootUrl_Cougethub: globalData.domain + 'api/cougethub/',
  ApiRoutUrl_MallcooTranfer: globalData.domain + 'a/transfer/',
  ApiRootUrl_Pay: globalData.domain + 'api/pay/',
  ApiRoutUrl_Medal: globalData.domain + 'api/medal/',
  ApiRootUrl_Aim: globalData.domain + 'api/aim/',
  ApiRoutUrl_Msg2: globalData.domain + 'api/msg2/',
  ApiRoutUrl_Enterprisewx: globalData.domain + 'api/enterprisewx/',
  ApiRootUrl_Businesscircle: globalData.domain + 'api/businesscircle/',
}
