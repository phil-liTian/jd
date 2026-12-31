// components/mc-head/mc-head.js
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {},

  data: {
    showProgress: false,
    cardIndex: 0,
    levelCss: getApp().globalData.mallId == 13000 ? 'jlc' : '',
  },
  ready () {
    this.getMallCard()
  },
  methods: {
    getMemberModuls () {
      const memberData = this.data.memberData
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`,
        {
          MallID: getApp().globalData.mallId,
          templateName: '会员进度&权益模块配置',
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d.bizCode === 1 && res.d.data) {
              let memberCardList = res.d.data.find(
                f => f.name == '会员等级卡片&图标'
              )?.elementList
              let invitationIndex = memberCardList.findIndex(
                f => f.property.ifinvitation.value == 1
              )
              let invitationLevel =
                memberCardList[invitationIndex]?.property.levelid.value
              let preInvitationLevel =
                memberCardList[invitationIndex - 1]?.property.levelid.value
              let cardIndex = 0
              memberCardList?.forEach((ele, index) => {
                ele.property.levelcard.value = common.formatImgUrl(
                  ele.property.levelcard.value,
                  610,
                  223,
                  0,
                  80,
                  '_raw'
                )
                let level = ele.property.levelid.value
                ele.nameStyle =
                  getApp().globalData.mallId == 13000 ? '_jlc' : ''
                ele.levelStyle = 'dis'
                if (Number(level) < Number(memberData.cardLevel)) {
                  ele.topTxt = '已达成'
                  ele.btmTxt = '您已超越该等级'
                }
                if (Number(level) == Number(memberData.cardLevel)) {
                  cardIndex = index
                  ele.topTxt =
                    level == preInvitationLevel || level == invitationLevel
                      ? '已达成'
                      : `再消费${memberData.GradeCondition?.ConditionValueOrigin}元升级${memberData.NextMemberCardName}等级`
                  if (
                    invitationIndex == -1 &&
                    index == memberCardList.length - 1
                  ) {
                    ele.topTxt = '已达成'
                  }
                  ele.btmTxt = '您已解锁该等级'
                  ele.canOpenQRCode = true
                  ele.levelStyle = 'point'
                }
                if (Number(level) > Number(memberData.cardLevel)) {
                  ele.topTxt = level == invitationLevel ? '特邀级' : '未达成'
                  ele.btmTxt = '未解锁'
                }
                ele.txtColor = ele.property.fontColor.value
                ele.qrImg = common.formatImgUrl(
                  ele.property.qrCodeIcon.value,
                  48,
                  48,
                  0,
                  80,
                  '_raw'
                )
              })
              this.setData({
                memberCardList,
                cardIndex,
              })
              this.draw()
            }
          },
          errorCallback: res => {},
        }
      )
    },
    draw () {
      const {memberData, memberCardList} = this.data
      if(!memberData || !memberCardList) {
        return
      }
      let slice = 0.2/(memberCardList.length - 1)
      let level = memberData.cardLevel
      let progress =
        slice * (Number(level) - 1) +
        (memberData.GradeCondition?.ProgressRate
          ? slice * (memberData.GradeCondition.ProgressRate / 100)
          : 0)
      const ctx = wx.createCanvasContext('arcProgressBar', this)
      let windowWidth = getApp().globalData.windowWidth
      const circleR = windowWidth * 1.4
      ctx.beginPath()
      var grd = ctx.createLinearGradient(0, 0, windowWidth * 0.93, 0)
      grd.addColorStop(0, '#000000')
      grd.addColorStop(0.1, '#2F231E')
      grd.addColorStop(0.9, '#2F231E')
      grd.addColorStop(1, '#000000')
      ctx.strokeStyle = grd
      ctx.lineWidth = 2
      ctx.lineCap = 'round' // 设置圆环端点的形状
      ctx.arc(
        circleR - windowWidth * 0.9,
        circleR + windowWidth * 0.1,
        circleR,
        Math.PI * 1.4,
        Math.PI * 1.6,
        false
      ) // 设置弧形
      ctx.stroke()
      ctx.closePath()
      // 进度
      ctx.beginPath()
      ctx.lineWidth = 2
      ctx.lineCap = 'round'
      ctx.arc(
        circleR - windowWidth * 0.9,
        circleR + windowWidth * 0.1,
        circleR,
        Math.PI * 1.4,
        Math.PI * (1.4 + progress),
        false
      ) // 设置进度弧形
      var grd2 = ctx.createLinearGradient(0, 0, windowWidth, 0)
      grd2.addColorStop(0, '#000000')
      grd2.addColorStop(0.5, '#E4BA7C')
      grd2.addColorStop(1, '#FFE0B1')
      ctx.strokeStyle = grd2
      ctx.stroke()

      // 渲染memberCardList中的name
      let {cardLevel} = memberData
      memberCardList.forEach((item, index) => {
        ctx.font = '17px sans-serif'
        ctx.fillStyle = '#d3ab5d'
        if(cardLevel !== (index + 1)) {
          ctx.globalAlpha = 0.4 
        } else {
          ctx.globalAlpha = 1
        }
      
        const angle = Math.PI * (1.4 + slice * index)
        const x = circleR - windowWidth * 0.9 + Math.cos(angle) * circleR - 10
        const y = circleR + windowWidth * 0.1 + Math.sin(angle) * circleR - 20
        ctx.fillText(item.name, x, y)

        // 当cardLevel === index + 1 时，在文字下画个5*5的小圆点
        if (cardLevel === index + 1) {
          ctx.beginPath()
          ctx.arc(x + 17 - 7.5, y + 10, 2.5, 0, Math.PI * 2)
          ctx.fillStyle = '#d3ab5d'
          ctx.fill()
        }
      })
      ctx.globalAlpha = 1

      ctx.draw(false, () => {
        wx.canvasToTempFilePath({
          canvasId: 'arcProgressBar',
          success: (res) => {
            this.setData({
              generatedImagePath: res.tempFilePath,
            })
            console.log('生成的图片路径:', res.tempFilePath)
          },
          fail: (error) => {
            console.error('生成图片失败:', error)
          },
        }, this)
      })
    },
    getMallCard: function () {
      let self = this
      common.invokeAPI(
        `${getApp().globalData.domain}/api/custom/Common/GetUserAndMallCard`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            let cardLevel = res.m == 1 && res.d ? res.d.CardLevel : null
            self.getMemberRaidersCard(cardLevel)
          },
          errorCallback: function (res) {
            self.getMemberRaidersCard()
          },
        }
      )
    },
    // 获取会员等级
    getMemberRaidersCard (cardLevel) {
      let self = this
      common.invokeAPI(
        `${
          getApp().globalData.domain
        }api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res.m == 1 && res.d.bizCode == 1) {
              let result = res.d.data
              if (result.MemberCardConfigId != null) {
                // 该用户已开卡
                let GradeConditionList = result.GradeConditionList
                let memberData = {}
                memberData.GradeCondition = GradeConditionList.length
                  ? GradeConditionList[GradeConditionList.length - 1]
                  : null
                memberData.MemberCardName = result.MemberCardName
                memberData.NextMemberCardName = result.NextMemberCardName
                memberData.cardLevel = cardLevel
                self.setData({
                  showProgress: true,
                  memberData,
                })
                self.draw()
                self.getMemberModuls()
              }
            }
          },
        }
      )
    },
    gotoCardCode (e) {
      let item = e.currentTarget.dataset.item
      if (item.canOpenQRCode) {
        const { domain, mallId } = getApp().globalData
        common.goRoutePage(`${domain}a/custom/${mallId}/cardQrCode`)
      }
    },
  },
})
