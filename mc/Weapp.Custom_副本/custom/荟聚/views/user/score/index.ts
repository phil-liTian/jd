// @ts-ignore
const master = require('../../../utils/app/master.js')
import { getCommentLabel, submitComment, getCommentRecordByDay } from '../../../extra/apis/user/score'
import { getForOpenCard } from '../../../extra/apis/user/index'
// @ts-ignore
import common from '../../../utils/common'
const starStatusList = ['很不满', '不满', '一般', '满意', '很满意']
const starStatusListColor = ['#5D130E', '#5D130E', '#474747', '#EF9617', '#EF9617']

Page(
  master.build({
    data: {
      IsRegisterOpenCard: false,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      tagList: <{ ID: number; Name: string; selected: boolean }[]>[],
      starList: [false, false, false, false, false],
      showPop: false,
      starNumber: '',
      inputValue: '',
      buttonStatus: false,
      degreeOfSatisfaction: '',
      hasGetCardStatus: false,
    },
    onLoad() {
      const { domain, mallId } = getApp().globalData
      this.setData({
        obcUrl: `${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(`${domain}a/custom/${mallId}/hj/userScore`)}`,
      })
      this.getCommentLabel()
    },
    autologinCallback() {
      if (common.isLogin()) {
        this.getForOpenCard()
        this.getSubmitStatus()
      }
    },
    gotoOpenCard() {
      if (common.isLogin()) {
        common.goRoutePage(this.data.obcUrl)
      } else {
        const { domain, mallId } = getApp().globalData
        common.goAuthPage(`${domain}a/custom/${mallId}/hj/userScore`)
      }
    },
    onShow() {
      if (common.isLogin()) {
        this.getForOpenCard()
      }
      if (common.isLogin()) {
        this.getSubmitStatus()
      }
    },
    getSubmitStatus() {
      getCommentRecordByDay({}).then(res => {
        if (res.data) {
          const { Content, LabelId, StarLevel } = res.data
          const { starList } = this.data
          const starNumber = StarLevel - 1
          this.setData({
            hasSubmitToday: res.data,
            inputValue: Content,
            selectedLabelId: +LabelId,
            starList: starList?.map((n, i) => i <= starNumber),
            starNumber,
            degreeOfSatisfaction: starStatusList[starNumber],
            degreeOfSatisfactionColor: starStatusListColor[starNumber],
          })
        }
      })
    },
    /* 获取标签 */
    getCommentLabel() {
      getCommentLabel({}).then(res => {
        if (res.data) {
          this.setData({
            tagList: res.data || [],
          })
        }
      })
    },
    /* 获取开卡状态 */
    async getForOpenCard() {
      this.getForOpenCardPromise = getForOpenCard({})
      this.getForOpenCardPromise.then(res => {
        if (res.d) {
          this.data.hasGetCardStatus = true
          this.setData({
            IsRegisterOpenCard: res.d.IsRegisterOpenCard,
          })
        }
      })
    },
    /* tag tap handler */
    async tagTap(e) {
      if (!this.data.hasGetCardStatus && this.getForOpenCardPromise) {
        wx.showLoading({
          icon: 'none',
          title: '',
        })
        await this.getForOpenCardPromise
        wx.hideLoading()
      }

      const { IsRegisterOpenCard, selectedLabelId, tagList } = this.data
      const { index } = e.currentTarget.dataset
      if (!IsRegisterOpenCard) {
        this.setData({
          showPop: true,
        })
        return
      }
      const nextId = tagList[index].ID
      this.setData({
        selectedLabelId: nextId !== selectedLabelId && nextId,
      })
      this.setBottomButtonStatus()
    },
    /* star tap */
    async starTap(e) {
      if (!this.data.hasGetCardStatus && this.getForOpenCardPromise) {
        wx.showLoading({
          icon: 'none',
          title: '',
        })
        await this.getForOpenCardPromise
        wx.hideLoading()
      }
      const { IsRegisterOpenCard, starList } = this.data
      const { index } = e.currentTarget.dataset
      if (!IsRegisterOpenCard) {
        this.setData({
          showPop: true,
        })
        return
      }
      this.setData({
        starList: starList?.map((n, i) => i <= index),
        starNumber: index,
        degreeOfSatisfaction: starStatusList[index] || '',
        degreeOfSatisfactionColor: starStatusListColor[index] || '',
      })
      this.setBottomButtonStatus()
    },
    /* textarea input */
    inputHandler(e) {
      this.setData({
        inputValue: e.detail.value,
      })
      this.setBottomButtonStatus()
    },
    async validUser() {
      if (!this.data.hasGetCardStatus && this.getForOpenCardPromise) {
        wx.showLoading({
          icon: 'none',
          title: '',
        })
        await this.getForOpenCardPromise
        wx.hideLoading()
      }

      const { IsRegisterOpenCard } = this.data
      if (!IsRegisterOpenCard) {
        this.setData({
          showPop: true,
        })
        return false
      }
    },
    closePop() {
      this.setData({
        showPop: false,
      })
    },
    submit() {
      const { selectedLabelId, starNumber, inputValue } = this.data
      if (!selectedLabelId && inputValue) {
        common.showToast('请选择一个标签')
        return
      }
      submitComment({
        LabelId: selectedLabelId,
        StarLevel: starNumber + 1,
        Content: inputValue,
      }).then(res => {
        if (res.bizCode) {
          this.setData({
            hasSubmitToday: true,
          })
          wx.hideToast()
          setTimeout(() => {
            common.showToast('提交成功')
          }, 200)
        }
        this.getSubmitStatus()
      })
    },
    /**
     * @describe: 设置按钮状态
     * @user: holmes
     * @date: 2022/7/29
     * @return:
     */
    setBottomButtonStatus() {
      const { starList } = this.data
      // const { starList, inputValue, selectedLabelId } = this.data
      const hasStarValue = starList.some(n => n)
      // const hasTagValue = !!selectedLabelId
      // if (inputValue) {
      //   this.setData({
      //     buttonStatus: !!hasTagValue && hasStarValue,
      //   })
      //   return
      // }
      this.setData({
        buttonStatus: hasStarValue,
      })
    },
  }),
)
