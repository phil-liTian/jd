const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      activeIndex: 0,
      bgImgUrl: '',
      bgLinkUrl: '',
      activityList: [],
      consultationList: [],
      dataList: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.getModule()
    },

    // 获取定制模块
    getModule () {
      wx.showLoading()
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '太古里-潮流社区首页_1',
      }
      let bgImgUrl = ''
      let bgLinkUrl = ''
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          const data = res.d.data
          data?.forEach(item => {
            item.dataList = []
            if (item.show) {
              if (item.moduleId === 'module1') {
                bgImgUrl = common.formatImgUrl(item.elementList[0].property.imgUrl.value)
                bgLinkUrl = item.elementList[0].linkConfig?.url
              } else{
                item.elementList?.forEach(v => {
                  const startDate = v.property?.startDate?.value
                  const endDate = v.property?.endDate?.value
                  const autoStart = v.property?.autoStart?.value
                  let startTime = startDate ?  +new Date(startDate) : ''
                  let endTime = endDate ? +new Date(endDate) : ''
                  let currentTime = +new Date()

                  let status = 'NEWS'
                  if(item.moduleId === 'module2') {
                    if (currentTime < startTime) {
                      status = '即将开始'
                    } else if (currentTime < endTime || (!endTime && (!startTime || currentTime >= startTime))) {
                      status = '进行中'
                    } else {
                      status = '已结束'
                    }
                  }
                  /* 开启自动上下架 且 开始时间存在且还未开始 或者 结束时间存在且已过结束时间 */
                  if(!(autoStart === '1' && ((startTime && startTime > currentTime) || (endTime && endTime < currentTime)))) {
                    const isSameDay = common.dateFormat(endDate || '', 'yyyy.MM.dd') === common.dateFormat(startDate || '', 'yyyy.MM.dd')
                    item.dataList.push({
                      trendName: v.property.trendName.value,
                      startDate:startDate ? common.dateFormat(startDate, 'MM.dd') : '',
                      endDate: !isSameDay ? common.dateFormat(endDate || '', 'MM.dd') : common.dateFormat(startDate || '', 'yyyy'),
                      imgUrl: common.formatImgUrl(v.property?.imgUrl?.value),
                      linkUrl: v.linkConfig?.url,
                      status: status,
                    })
                  }

                })
              }
            }
          })
          const tabList = data?.filter(n => n.moduleId !== 'module1' && n.show)?.map(n => ({
            name: n.name,
            dataList: n.dataList,
            moduleId: n.moduleId,
          }))

          this.setData({
            bgImgUrl,
            bgLinkUrl,
            tabList: tabList,
          })
        },
      })
      wx.hideLoading()
    },

    // 活动/咨询切换
    checkRaido (e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        activeIndex: index,
      })

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      console.log('页面上拉触底事件的处理函数')
    },

    /**
   * 用户点击右上角分享
   */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: this.data.title,
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.title,
      }
    },
  })
)
