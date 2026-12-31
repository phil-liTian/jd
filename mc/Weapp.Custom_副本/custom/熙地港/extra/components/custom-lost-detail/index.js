
import common from '../common'
import { getLostArticleRegistrationRecord, getServiceRegisterConfig, updateLostArticleStatus, getRecruitmentOrderNoByOrderNo } from '../../../extra/apis/lost/index'
Component({
  /**
   * 组件的属性列表
   */
  externalClasses: ['my-class'],
  options: {
    multipleSlots: true,
  },
  properties: {
    orderId: {
      type: String,
      value: '',
      observer: 'getLostArticleRegistrationRecord'
    },
  },
  lifetimes: {
    detached() {},
    created() {
      this.getServiceRegisterConfig()
      this.getRecruitmentOrderNoByOrderNoDebounce = this.debounce(this.getRecruitmentOrderNoByOrderNo, 200)
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    orderInfo: {},
    serviceInfo: {},
    showPopup: false,
    showCancelPopup: false,
    editOrderStatus: null,
    RecruitmentOrderNo: '',
    orderNos: [],
    inputBottom: 0,
    photos:[]
  },
  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
    cardClick(e) {
      this.triggerEvent('cardClick')
      this.tapProxy(e)
    },
    async getLostArticleRegistrationRecord(id) {
      const data = {
        ID: id
      }
      const resD = await getLostArticleRegistrationRecord(data)
      const res = resD.d
      console.log('orderInfo',res.data)
      let photos = res?.data?.Photos
      const imgs = []
      for (let item of photos) {
        imgs.push({
          imgUrl:item
        })
      }
      for (const item of imgs) {
        item.imgUrl = common.formatImgUrl( item.imgUrl , 128, 128, 0, 100, '_raw')
      }
      this.setData({
        photos:imgs,
        orderInfo: res?.data || {}
      })
    },
    async getServiceRegisterConfig() {
      const resD = await getServiceRegisterConfig({ Type: 4 })
      const res = resD.d
      if (Array.isArray(res?.data?.Categories)) {
        res.data.Categories.forEach(categorie => {
          categorie.label = categorie.Name
          categorie.value = categorie.ID
        })
      }
      this.setData({
        serviceInfo: res?.data||{},
      })
    },
    showPopup(e) {
      const { status } = e.currentTarget.dataset
      if (status === '1') {
        this.setData({
          showCancelPopup: true,
          editOrderStatus: parseInt(status),
        })
      } else {
        this.setData({
          showPopup: true,
          editOrderStatus: parseInt(status),
        })
      }
    },
    closePopup() {
      this.setData({
        showPopup: false,
        editOrderStatus: null,
        showCancelPopup: false,
      })
    },
    setItemValue(e) {
      const { value } = e.detail
      this.setData({
        RecruitmentOrderNo: value,
      })
      this.getRecruitmentOrderNoByOrderNoDebounce()
    },
    async bindConfirm() {
      // if (this.data.editOrderStatus === 2 && !this.data.RecruitmentOrderNo) {
      //   common.showToast('请输入招领登记列表订单编号')
      //   return
      // }
      const data = {
        RecruitmentOrderNo: this.data.RecruitmentOrderNo,
        Status: this.data.editOrderStatus,
        ID: this.data.orderInfo.ID
      }
      this.closePopup()
      await updateLostArticleStatus(data)
      wx.showToast({
        title: '修改成功',
        icon: 'success',
        duration: 1500,
        success: () => {
          setTimeout(() => {
            this.getLostArticleRegistrationRecord(data.ID)
          }, 1500)
        }
      })
    },
    async getRecruitmentOrderNoByOrderNo() {
      const data = {
        OrderNo: this.data.RecruitmentOrderNo
      }
      const resD = await getRecruitmentOrderNoByOrderNo(data)
      const res = resD.d
      let orderNos = res?.data||[]
      const regExp = new RegExp(data.OrderNo, 'g')
      orderNos = orderNos.map(no => {
        return {
          no: no,
          noText: no.replace(regExp, ` ${data.OrderNo} `).split(' ')
        }
      })
      this.setData({
        orderNos
      })
    },
    //输入搜索防抖
    debounce(fn, delay) {
      var timer
      return () => {
        timer && clearTimeout(timer)
        timer = setTimeout(() => {
          fn.apply(this)
        }, delay)
      }
    },
    changeRecruitmentOrderNo(e) {
      this.setData({
        RecruitmentOrderNo: e.currentTarget.dataset.no
      })
      // this.getRecruitmentOrderNoByOrderNo()
    },
    clearRecruitmentOrderNo() {
      this.setData({
        RecruitmentOrderNo: ''
      })
      if(!this.data.RecruitmentOrderNo) {
        this.setData({
          orderNos: []
        })
        return
      }
      this.getRecruitmentOrderNoByOrderNo()
    },
    inputFocus(e) {
      this.setData({
        inputBottom: e.detail.height
      })
    },
    inputBlur() {
      this.setData({
        inputBottom: 0
      })
    },
  },
})
