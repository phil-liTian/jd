const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pgArr: [
        { img: 'https://i1.mallcoo.cn/sp_mall/7bfdy4c8-0737-498e-a3ed-c4894d3b4de2.png', btnTit: '下一步', tit: '选择主题' },
        { img: 'https://i1.mallcoo.cn/sp_mall/70ffy4fb-c292-4f0e-8e07-7d76082be40c.png', btnTit: '下一步', tit: '配置酒标' },
        { img: 'https://i1.mallcoo.cn/sp_mall/75f5y2de-6c6a-405f-bc8f-c2a007f3357e.png', btnTit: '下一步', tit: '配置文字' },
        { img: 'https://i1.mallcoo.cn/sp_mall/74f2yb4d-d9c5-4f7d-910b-5017d982b664.png', btnTit: '下一步', tit: '选择酒体' },
        { img: 'https://i1.mallcoo.cn/sp_mall/70f9ya1f-5217-4ff6-8847-a8a5ebc13e77.png', btnTit: '下一步', tit: '选择风格' },
      ],
      curIndex: 0,
      ucode: '', // 上一个落地页传
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(Option) {
      this.setData({
        ucode: Option?.ucode || '',
      })
    },
    handleBtmBtn() {
      if (this.data.curIndex === this.data.pgArr.length - 1) {
        common.goRoutePage(`${this.domain}a/roles/${getApp().globalData.mallId}/firstBillReward/rewarded?ucode=${this.data.ucode}`)
      }
      let index = (this.data.curIndex += 1)
      this.setData({
        curIndex: index > this.data.pgArr.length - 1 ? this.data.pgArr.length - 1 : index,
      })
    },
    handleHeaderBack() {
      let index = (this.data.curIndex -= 1)
      if (index < 0) {
        wx.navigateBack({
          delta: 1,
        })
      } else {
        this.setData({
          curIndex: index,
        })
      }
    },
    onShow() {},
  }),
)
