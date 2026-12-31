import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getMallCardInfo} from '../../../extra/apis/user/index'
import {doubleMemberUrl, setLevelList, upLevel, getItemDetail} from './config'
import { leaseItem} from '../apis/index'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'

Page(master.build({
  data: {
    detail: {},
    isShowPay: false,
    title: '',
    levelList: [],
    currentLevel: 0,
    selectedType: 0,
    subscribeMessageConfig: [
      {
        msgkey: 10009,
        template: null,
      },
    ],
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'hardwareLease/orderResult?id=',
        name: 'orderResult',
      },
      {
        pre: 'custom',
        next: 'hardwareLease/orderList',
        name: 'orderList',
      },
      {
        pre: 'custom',
        next: 'hardwareLease/orderConfirm?id=',
        name: 'orderConfirm',
      },
    ]),
  },
  onLoad () {
    this.setData({
      doubleMemberUrl: doubleMemberUrl({ opsId: 20047, routeType: 'back', origin: 'ab4e2f',appName: '第三方租赁' }),
    })

  },
  getItemDetail,

  async autologinCallback () {
    if(common.isLogin()){
      try{
        await this.getUser()
      }catch(e){
        console.warn(e)
      }
    }
    this.getItemDetail()
  },
  getUser () {
    return getMallCardInfo().then(res =>{
      if(res.m !== 1){
        return
      }
      const {CardLevel} = res.d
      this.setData({
        cardLevel: CardLevel,
      })
    })
  },
  showCheckPack () {
    this.setData({
      isShowCheckPack: true,
    })
  },
  changeCheckbox () {
    this.setData({
      agreePact: !this.data.agreePact,
    })
  },
  closePop () {
    this.setData({
      agreePact: false,
      isShowCheckPack: false,
    })
  },
  confirmPop () {
    this.setData({
      agreePact: true,
      isShowCheckPack: false,
    })
  },
  goOrder () {
    if(this.data.buying) {
      return
    }
    if(!this.data.agreePact) {
      this.setData({
        isShowCheckPack: true,
      })
      return
    }
    this.data.buying = true
    const {id} = this.options
    const { detail: { deviceType }, orderResultUrl, orderConfirmUrl, serviceChargeList, selectedType } = this.data
    leaseItem({
      deviceNo:id,
      deviceType: deviceType,
      uuid: common.getLigthUID(),
      cabinetType: serviceChargeList[selectedType]?.lockerType,
      callbackUrl: orderResultUrl,
    }).then(res => {
      this.data.buying = false
      if(res.bizCode !== 1) {
        return
      }
      const { payOrderID, orderNo, orderStatus } = res.data
      if (payOrderID) {
        this.setData({
          isShowPay: true,
        })
        this.selectComponent('#popPay')?.accquireOrderInfo(payOrderID)

      }else {
        if (orderStatus === 4) {
          common.goRoutePage(orderConfirmUrl + orderNo, 'redirectTo')
        }else{
          common.goRoutePage(orderResultUrl + orderNo, 'redirectTo')
        }
      }
    }).catch((res) => {
      this.data.buying = false
      if (res.bizCode === 10000) {
        this.closePal()
        this.setData({
          errorContent: '请先处理您的待支付订单',
          isShowError: true,
        })
      }else{
        common.showToast(res.msg)
      }
    })
  },
  closePal () {
    this.setData({
      isShowPay: false,
    })
  },
  selectTypeHandler (e) {
    const {currentTarget: {dataset: {index}}} = e
    this.setData({
      selectedType: index,
    })
    this.setTypeLevelList()
  },
  setTypeLevelList () {
    const { levelList, serviceChargeList, selectedType } = this.data
    const { serviceAmountConfigs } = serviceChargeList[selectedType]
    levelList.map(n => {
      const item = serviceAmountConfigs.find(m => n.level === m.cardLevel) || -1
      return {
        ...n,
        rule: item?.allowMemberDeduction ? `享${item.amount ? `${item.amount}元` : `${parseFloat((item.timeMinute / 60).toFixed(1))}小时`}免费` : '',
      }
    })
    this.setData({
      levelList,
    })
  },
  setLevelList, 
  upLevel,
  cancelHandler () {
    this.setData({
      isShowError: false,
    })
  },
  confrimHandler () {
    this.setData({
      isShowError: false,
    })
    common.goRoutePage(this.data.orderListUrl)
  },
}))



// 用Javascript生成一个冒泡排序