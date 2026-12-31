export const PrivacyType = {
  1: '平台模板',
  2: '自定义',
}

export const MiniAppType = {
  1: '微信小程序',
  2: '支付宝小程序',
  3: '云闪付小程序',
}

export const ConcatOptions = [
  { value: 1, name: '邮箱' },
  { value: 2, name: '手机号' },
  { value: 3, name: 'QQ号' },
  { value: 4, name: '微信号' },
]

export const OpenStatusOptions = [
  { value: 1, name: '正常' },
  //{ value: 3, name: '禁用' },
  { value: 2, name: '冻结' },
]

export const OpenStatus = {
  1: '正常',
  //3: '禁用',
  2: '冻结',
}

export const mSysfunction = {
  //使用已有项目隐私协议
  customPrivacyType: 2,
}

export function to(promise: Promise<any>): Promise<any> {
  return promise
    .then((data) => {
      return [null, data]
    })
    .catch((err) => [err])
}
