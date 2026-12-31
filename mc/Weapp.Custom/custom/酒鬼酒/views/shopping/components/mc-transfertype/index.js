// views/storedCard/component/mc_alertDialog/mc_alertDialog.js
import common from '../../../../utils/common.js'
const api = require('../../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    transferData: {
      type: Object,
      value: {},
      observer: function(newVal, oldVal) {
        this.setData({
          _isShow: newVal.isShow,
          shopID: newVal.shopID,
        })
        if (newVal.isShow) {
          this.getSetData()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _contentObj: {
      tit: '选择收货方式',
      subtit: '',
      cancleBtn: '', //为空时候不显示
      confirmBtn: '确认提交',
      isShowBottomBtn: true, //显示底部按钮
      isShowClose: true, //是否展示X 关闭
      backgroundcolor: '#f7f7f7',
    },
    _isShow: false,
    shopID: '',
    list: {},
    currentTab: 0,
    showinfoPopConten: {
      tit: '存酒权益及规则',
      subtit: '',
      cancleBtn: '', //为空时候不显示
      confirmBtn: '知道了',
      isShowBottomBtn: true, //显示底部按钮
      isShowClose: true, //是否展示X 关闭
      height: '50%',
    },
    isShowRefundInfo: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //获取后台配置简介数据
    preventTouchMove() {},
    getSetData() {
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}CustomConfig/GetDepositConfig`,
        { MallID: getApp().globalData.mallId, ShopID: this.data.shopID },
        {
          successCallback: res => {
            if (res?.m == 1 && res?.d) {
              let result = res.d.Items
              res.d.RuleDesc = common.isNullOrEmpty(res.d.RuleDesc) ? '' : common.formatRichText(res.d.RuleDesc)
              result.forEach(item => {
                item.Intro = common.isNullOrEmpty(item.Intro) ? '' : common.formatRichText(item.Intro)
                item.Photo = common.formatImgUrl(item.Photo, 500, 168, 0, 100, 'png')
                item.UnitFeeShow = item.UnitFee > 0 ? `${item.UnitFee}元/年` : '限时免费'
                item.itemtype = 'store'
                let tpimg = ''
                if (item.Name?.indexOf('窖藏') > -1) {
                  tpimg = 'https://i1.mallcoo.cn/sp_mall/78a3w9a7-3013-46f0-9358-2da7c809b006.png'
                } else if (item.Name?.indexOf('库藏') > -1) {
                  tpimg = 'https://i1.mallcoo.cn/sp_mall/73aaw73b-b243-450b-9ca9-900eb0367dc7.png'
                } else if (item.Name?.indexOf('洞藏') > -1) {
                  tpimg = 'https://i1.mallcoo.cn/sp_mall/70aewb6d-2334-4a56-b45f-3f0dcd7d724c.png'
                }
                item.tpimg = tpimg
              })
              result = result.splice(result.length, 0, {
                Photo: 'https://i1.mallcoo.cn/sp_mall/7174y553-9e4e-4775-8a92-913e623c8660.png',
                UnitFeeShow: '免费',
                itemtype: 'transfer',
                Name: '立即配送',
              })
              this.setData({
                list: res.d,
              })
            }
          },
        },
      )
    },
    HandleClose() {
      this.setData({
        _isShow: false,
      })
      this.triggerEvent('HandleCanle')
    },
    handleConfirm() {
      let transfertype = this.data.list.Items[this.data.currentTab].itemtype
      this.triggerEvent('HandleConfirm', { transfer: transfertype, UniqueID: this.data.list.Items[this.data.currentTab].UniqueID })
    },
    handleLeftItem(e) {
      let curIndex = e.currentTarget.dataset.current
      this.setData({
        currentTab: curIndex,
      })
      if (curIndex == 0) {
        this.setData({
          [`list.Items[${curIndex}].leftClass`]: 'border-radius: 32rpx 0 0 32rpx;',
          [`list.Items[${curIndex + 1}].leftClass`]: 'border-radius:0 32rpx 0 0 0;',
          [`list.Items[${curIndex}].rightClass`]: 'border-radius:0 32rpx 32rpx 32rpx;',
        })
      } else if (curIndex == 1 || curIndex == 2) {
        this.setData({
          [`list.Items[${curIndex - 1}].leftClass`]: 'border-radius: 0 0 32rpx 0;',
          [`list.Items[${curIndex}].leftClass`]: 'border-radius: 32rpx 0 0 32rpx;',
          [`list.Items[${curIndex + 1}].leftClass`]: 'border-radius:0 32rpx 0 0 ;',
          [`list.Items[${curIndex}].rightClass`]: 'border-radius: 32rpx;',
        })
      } else {
        this.setData({
          [`list.Items[${curIndex}].leftClass`]: 'border-radius: 32rpx 0 0 32rpx;',
          [`list.Items[${curIndex - 1}].leftClass`]: 'border-radius:0 0 32rpx 0 ;',
          [`list.Items[${curIndex}].rightClass`]: 'border-radius: 32rpx 32rpx 32rpx 0;',
        })
      }
    },
    closeinfopop() {
      this.setData({
        isShowRefundInfo: false,
      })
    },
    showInfoDiolog() {
      this.setData({
        isShowRefundInfo: true,
        _isShow: false,
      })
    },
  },
})
