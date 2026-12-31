// pages/mall.js
const master = require('../../utils/app/master.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      src: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      const mallPath = JSON.parse(options.path)
      // 此方法仅供参考并未验证是否可行
      const createPath = obj => {
        const params = Object.keys(obj.params)
          .map(key => `${key}=${obj.params[key]}`)
          .join('&')
        return `${obj.url}?${params}`
      }
      const finalPath = createPath(mallPath)
      this.setData({
        src: finalPath,
      })
    },
  }),
)
