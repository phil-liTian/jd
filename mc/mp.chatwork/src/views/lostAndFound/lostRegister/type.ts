export interface FormType { // 编辑类型
  fuwu: string,
  fenlei: string,
  time: string,
  address: string,
  desc: string,
  image: { name: string, url: string }[],
  cImg: string,
  name: string,
  phone: string
}

export interface SearchType { // 搜索
  fuwu: string,
  fenlei: string,
  phone: string,
  status: string,
  orderStatus: string,
  times: string[]
}

export interface StatusType {  // 状态变更 类型
  lingQuState: string, // 领取状态
  lphone: string,// 领取人手机
  lName: string// 领取人
  idCard: string, // 身份证
  order: string // 匹配失物订单
}

export type InfoType = FormType & StatusType

