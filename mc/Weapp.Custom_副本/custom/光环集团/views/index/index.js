const pid = '494'

Page({
  data: {
    url: `https://www.onemap.top/map/cdgh/#/?pid=${pid}`,
    // position1:'蓝牙beacon位置'
  },
  async onLoad (option) {
    let urlData = ''
    if (option && option.q) {
      urlData = this.parseQueryString(decodeURIComponent(option.q))
    } else {
      urlData = option
      //region 猫酷自己的判断
      if (!urlData.nameCode && urlData.flag && urlData.flag == 'address') {
        urlData.flag = ''
      }
      //endregion
    }
    if (urlData) {
      let params = ''
      Object.keys(urlData).forEach((keys, index) => {
        params += `&${keys}=${urlData[keys]}`
      })
      this.setData({
        url: this.data.url + params,
      })
    }
    // 插件声明在 views/chuanghu 分包内，主包页面需异步加载
    try {
      const plugin = await requirePlugin.async('bluetoothPosition')
      plugin.init(
        {
          projectID: pid,
        },
        (res) => {
          console.log(res)
          this.position = res
          if (res.type == 'position') {
            if (this.data.url.indexOf('position') != -1) {
              let arr = this.data.url.split('&')
              arr.forEach((item, index) => {
                if (item.indexOf('position') != -1) {
                  arr[index] = `position=${JSON.stringify(res)}`
                }
              })
              this.setData({
                url: arr.join('&'),
              })
            } else {
              this.setData({
                url: `${this.data.url}&position=${JSON.stringify(res)}`,
              })
            }
          }
        }
      )
    } catch (err) {
      console.error('蓝牙定位插件加载失败', err)
    }
  },
  // updatePositon(){

  //   this.setData({
  //     position1: JSON.stringify(this.position),
  //   });
  // },

  parseQueryString (url) {
    var obj = {}
    var keyvalue = []
    var key = '',
      value = ''

    var paraString = url.substring(url.indexOf('?') + 1, url.length).split('&')
    for (var i in paraString) {
      keyvalue = String(paraString[i]).split('=')
      key = keyvalue[0]
      value = keyvalue[1]
      obj[key] = value
    }
    return obj
  },


})