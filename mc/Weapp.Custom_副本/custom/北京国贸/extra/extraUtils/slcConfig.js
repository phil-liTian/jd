/**
 * 香格里拉会小程序授权联登配置
 * 当前为 Beta 联调参数（clientId: cwtc，后端走 auth.beta / openapi.beta.shangri-la.com）
 * 上线前需与香格里拉侧确认正式环境参数
 */
const slcConfig = {
  appId: 'wxeb543d7b22f00e10',
  clientId: 'cwtc',
  authPath: 'pages/third_party/authorize/index',
  // 香格里拉侧支持的授权 scope（均为 Optional，按业务需要申请）：
  // user.account#bind 用户绑定 / user.account#unbind 用户解绑
  // user.level#read 会员等级 / user.point#read 积分信息
  // user.point#add 增加积分 / user.pointResult#read 扣减/归还/赚取结果
  scope: [
    'user.account#bind',
    'user.account#unbind',
    'user.level#read',
    'user.point#read',
    'user.point#add',
    'user.pointResult#read',
  ],
  // 拉起香格里拉小程序的版本：
  // 默认按当前小程序运行版本映射（develop→develop、trial→trial、release→release）；
  // 如需强制指定版本，改为 'develop' / 'trial' / 'release'
  envVersion: null,
}

export default slcConfig

/**
 * 获取拉起香格里拉小程序的版本
 * 联调阶段当前包为开发版/体验版时拉起对应版本（需香格里拉侧把联调人员加为开发者/体验成员）
 */
export function getEnvVersion () {
  let version = slcConfig.envVersion
  if (!version) {
    try {
      version = wx.getAccountInfoSync().miniProgram.envVersion
    } catch (e) {
      version = ''
    }
  }
  return ['develop', 'trial', 'release'].includes(version) ? version : 'release'
}
