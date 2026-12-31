import master from '../../../utils/app/master.js'
import { getMyCollectionDetail, getDigitalConfig } from '../../../extra/apis/nft/index'
import { getNftRouteList } from '../../../extra/extraUtils/nftRoutes'
function addZero(num) {
  return num < 10 ? '0' + num : '' + num
}
function formatTime(time, formStr) {
  if (!formStr) {
    formStr = 'YYYY-MM-DD hh:mm:ss'
  }
  var timeObj = new Date(time)
  var year = timeObj.getFullYear() + ''
  var month = timeObj.getMonth() + 1 + ''
  var date = timeObj.getDate() + ''
  var hours = timeObj.getHours() + ''
  var min = timeObj.getMinutes() + ''
  var ss = timeObj.getSeconds() + ''

  return formStr
    .replace('YYYY', year)
    .replace('MM', addZero(month))
    .replace('M', month)
    .replace('DD', addZero(date))
    .replace('D', date)
    .replace('hh', addZero(hours))
    .replace('h', hours)
    .replace('mm', addZero(min))
    .replace('m', min)
    .replace('ss', addZero(ss))
    .replace('s', ss)
}
Page(
  master.build({
    data: {
      videoLoading: true,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/collectionDetail',
        _signid: 0,
        _tit: '藏品详情',
      },
      detailImageHeight: 642,
      nftRoutes: getNftRouteList(),
      config: {},
      itemKeyList: [
        { key: 'publisher', label: '发行方' },
        { key: 'time', label: '创建时间', filter: 'time' },
        { key: 'description', label: '创建作者' },
        { key: 'owner', label: '所有者地址' },
      ],
      detailInfo: {},
    },
    onLoad() {
      this.getDetail()
      this.getConfig()
    },
    getDetail() {
      getMyCollectionDetail({ tokenId: this.options.id }).then(res => {
        if (res.d) {
          this.setData({
            detailInfo: {
              ...res.d,
              time: formatTime(res.d.mintTime, 'YYYY-MM-DD hh:mm:ss'),
            },
          })
        }
      })
    },
    getConfig() {
      getDigitalConfig().then(res => {
        if (res.d) {
          this.setData({
            config: res.d,
          })
        }
      })
    },
    videoWaiting() {
      this.setData({
        videoLoading: true,
      })
    },
    videoMetaData(e) {
      const { width, height } = e.detail
      this.setData({
        videoLoading: false,
        detailImageHeight: (642 / width) * height,
      })
    },
    imageLoad(e) {
      const { width, height } = e.detail
      console.log(width, height)
      this.setData({
        detailImageHeight: (642 / width) * height,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
  }),
)
