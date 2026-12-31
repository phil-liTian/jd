const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
import {getGiftPackageConfig, receiveGiftCoupon} from '../../../extra/apis/newMemberGift'

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    buttenTitle: '领取全部',
    btnShow: true,
    disabled: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad () {
    if(common.isLogin()) {
      this.getConfig()
    }
  },
  clickReceiveAll () {
    receiveGiftCoupon({
      RuleNo: this.data.ruleNo,
    }).then(res => {
      if(res.d?.bizCode) {
        common.showToast('领取成功')
        this.setData({
          disabled: true,
          buttenTitle: '已领取',
        })
      }else {
        common.showToast(res.d.msg)
      }
    })
  },
  getConfig () {
    getGiftPackageConfig().then(res => {
      if(res?.d?.data) {
        const {couponInfoList, hasOpenPackage, hasGift,info,ruleNo} = res.d.data
        this.setData({
          info,
          ruleNo,
          couponInfoList, hasOpenPackage, hasGift,
          customQuanData: {
            quanList: couponInfoList?.map(n => ({
              ...n,
              ID: n.putID,
            })),
            isCanReceive: true,
            isDiscount: true,
          },
        })
      }
    })
  },
  onShow () {

  },

  /**
   * 初始化优惠详情
   */
}))
