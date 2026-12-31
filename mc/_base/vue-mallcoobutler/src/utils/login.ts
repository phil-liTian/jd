import config from '@/utils/config'

const gotoLoginUrl = () => {
  // openNewPage(`${config.local}/a/passport/Login?callbackUrl=${encodeURIComponent(window.location.href)}`)
  openNewPage(`${config.m2Domain}/Login?callbackUrl=${encodeURIComponent(window.location.href)}`)
}

// 检测是否登录
export function gotoLogin() {
  gotoLoginUrl()
}
