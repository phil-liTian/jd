// aibee-vr/pages/parse-qrcode/index.js
Page({

  /**
   * 页面的初始数据
   */
  data: {

  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(query) {
    const q = decodeURIComponent(query.q) // 获取到二维码原始链接内容
    const [path, serachQuery] = q.split('?')
    const {type, project_id} = this.getQrType(path)
    const { qid, qrcode_id } = this.getSearchQuery(serachQuery)
    const baseStr = `project_id=${project_id}`
    switch (type) {
      case 'findcar':
        // 反寻
        return wx.redirectTo({
          url: `/aibee-vr/pages/map/index?qid=${qid}&${baseStr}`,
        })
      case 'image-guide':
        // 图片导览
        return wx.redirectTo({
          url: `/aibee-vr/pages/config/index?project_id=${project_id}&redirect=${encodeURIComponent('/aibee-vr/pages/image-guide/index?qrcode_id=' + qrcode_id || qid)}`,
        })
      default:
        return
    }
  },

  getQrType(url) {
    const lastIndex = url.lastIndexOf('/')
    const type = url.slice(lastIndex + 1)
    const projectIdIndex = url.lastIndexOf('/', lastIndex - 1)
    const projectId = url.slice(projectIdIndex + 1, lastIndex)
    return { type, project_id: projectId }
  },

  getSearchQuery(query) {
    const kvs = query.split('&')
    return kvs.reduce((res, cur) => {
      const [k, v] = cur.split('=')
      res[k] = v
      return res
    }, {})
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow() {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide() {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload() {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom() {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage() {

  }
})