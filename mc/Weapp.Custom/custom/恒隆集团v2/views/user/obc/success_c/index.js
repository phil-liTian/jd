import master from '../../../../utils/app/master'
Page(master.build({
  data: {
    ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
        cardInfoInfo: `${domain}a/user/${mallId}/cardinfo?isSleep=1`,
        homeUrl:  `${domain}a/home/${mallId}`,
      }
    }()),
  },
  onLoad () {
    this.setData({
      mallId: getApp().globalData.mallId,
    })
  },
}))
