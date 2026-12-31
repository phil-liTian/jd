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

export interface StatusType {  // 状态变更 类型
  lingQuState: string, // 领取状态
  lphone: string,// 领取人手机
  lName: string// 领取人
  idCard: string, // 身份证
  order: string // 匹配失物订单
}

export type InfoType = FormType & StatusType


export const form = {
  fuwu: '',
  fenlei: '',
  time: '',
  address: '',
  desc: '',
  // image: [] as string[],
  image: [
    {
      name: 'food.jpeg',
      url: 'https://fuss10.elemecdn.com/3/63/4e7f3a15429bfda99bce42a18cdd1jpeg.jpeg?imageMogr2/thumbnail/360x360/format/webp/quality/100',
    },
    {
      name: 'plant-1.png',
      url: '/images/plant-1.png',
    },
    {
      name: 'food.jpeg',
      url: 'https://fuss10.elemecdn.com/3/63/4e7f3a15429bfda99bce42a18cdd1jpeg.jpeg?imageMogr2/thumbnail/360x360/format/webp/quality/100',
    },
  ],
  cImg: '',
  name: '',
  phone: ''
}

