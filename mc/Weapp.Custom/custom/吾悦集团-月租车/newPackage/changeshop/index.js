const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
// var siteCommon = require('../../utils/config/site.js')
import { getMalls, changeYzcMall } from '../../extra/extraUtils/extraUtils'
const app = getApp(),
  { domain, statusBarHeight, windowHeight } = app.globalData
let arrTouchBarPosition = null,
  touchTimer = null

Page(
  master.build({
    data: {
      shops: [],
      intoview: 'p1',
      currentindex: 0,
      innerScrollTop: 0,
      searchHistoryShop: [], //历史访问广场
    },
    onLoad() {
      this.setData({
        statusBarHeight,
        windowHeight,
      })
      this.getShops()
    },
    onShow() {
      this.getHistoryList()
    },
    //获取当前地理经纬度
    getLocation() {
      return new Promise(function(resolove, reject) {
        //判断用户是否授权
        wx.getSetting({
          success(res) {
            //没有权限，发起授权
            if (res.authSetting['scope.userLocation']) {
              //用户已授权，
              //获取当前位置
              wx.getLocation({
                type: 'wgs84',
                success(res) {
                  let { latitude, longitude } = res

                  resolove({
                    m: 1,
                    d: {
                      latitude,
                      longitude,
                    },
                  })
                },
                fail(err) {
                  resolove({
                    m: 0,
                    d: '获取当前位置出现错误',
                  })
                },
              })
            } else {
              resolove({
                m: 0,
                d: '没有授权',
              })
            }
          },
          fail(err) {
            resolove({
              m: 0,
              d: '判断用户授权出现错误',
            })
          },
        })
      })
    },
    getPy: function(e) {
      this.setData({
        showPy: e.target.id,
      })
    },
    setPy: function(e) {
      let showPy = e.currentTarget.dataset.id,
        { shopsbycitypyNav } = this.data,
        currentindex = shopsbycitypyNav.findIndex(item => {
          return item.PinYin == showPy
        })

      this.setData({
        currentindex,
        intoview: showPy,
      })
    },
    sMove: function(e) {
      touchTimer && clearTimeout(touchTimer)
      touchTimer = setTimeout(() => {
        if (e.touches.length > 1) {
          return
        }
        let clientY = e.touches[0].clientY
        for (let item of arrTouchBarPosition) {
          // 如果已经在目标位置，则不执行
          if (clientY >= item.top && clientY <= item.bottom) {
            if (item.dataset.id == this.data.intoview) {
              break
            }
            let { shopsbycitypyNav } = this.data,
              currentindex = shopsbycitypyNav.findIndex(item2 => {
                return item2.PinYin == item.dataset.id
              })

            this.setData({
              currentindex,
              intoview: item.dataset.id,
            })
            break
          }
        }
      }, 8)
    },
    //跳到搜索商场页面
    searchShop() {
      let url = `${domain}a/custom/${getApp().globalData.mallId}/wyyzc/searchshop`
      common.goRoutePage(url)
    },
    //滚动城市
    navScroll(e) {
      let { scrollTop } = e.detail,
        { changeScrollNav, shopsbycitypyNav } = this.data,
        pinyin = ''

      if (!changeScrollNav) {
        return
      }
      changeScrollNav.forEach((item, index) => {
        if (scrollTop >= item.topNum - 4 && scrollTop <= item.bottomNum - 4) {
          pinyin = item.id
        }
      })

      let currentindex = shopsbycitypyNav.findIndex(item => {
        return item.PinYin == pinyin
      })

      this.setData({
        currentindex,
      })
    },
    //选择城市切换
    selectCity(e) {
      let { name, pinyin } = e.currentTarget.dataset,
        { shopsbycitypy, latitude, longitude, shopsbycitypyNav } = this.data

      shopsbycitypy.forEach(item => {
        //if (item.PinYin == pinyin) {
        item.list.forEach(city => {
          if (city.MallCityName == name) {
            let conlist = city.list
            conlist.forEach(item => {
              item.distance = common.getDistance(latitude, longitude, item.Latitude, item.Longitude)
              item.distance = item.distance && item.distance.toFixed(1)
            })

            this.setData({
              currentShopCityName: name,
              conlist,
              innerScrollTop: 0,
            })
            return false
          }
        })
        //}
      })

      shopsbycitypyNav.forEach((item, index) => {
        if (item.PinYin == pinyin) {
          this.setData({
            currentindex: index,
          })
        }
      })
    },
    //选择商场
    selectCityItem(e) {
      let { id, name } = e.currentTarget.dataset
      this.setHistoryShop({ id, name })
      changeYzcMall(id)
    },
    //设置历史访问广场
    setHistoryShop: function({ id, name }) {
      let oldList = [],
        newList = [],
        item = { id, name }

      const value = wx.getStorageSync('shopsListHistory')
      if (value) {
        oldList = JSON.parse(value)
      }

      let bool = oldList.some(item => {
        return item.id == id
      })
      if (!bool) {
        newList.push(item)
      }

      oldList.length && newList.push(...oldList)

      newList.splice(4)

      wx.setStorage({
        key: 'shopsListHistory',
        data: JSON.stringify(newList),
      })
    },
    //获取历史访问广场
    getHistoryList: function() {
      let value = wx.getStorageSync('shopsListHistory')
      this.setData(
        {
          searchHistoryShop: value ? JSON.parse(value) : [],
        },
        () => {
          this.getHistoryHeight()
        },
      )
    },
    //获取访问历史广场高度
    getHistoryHeight: function() {
      wx.createSelectorQuery()
        .selectAll('.search-history')
        .boundingClientRect()
        .exec(res => {
          let result = res[0],
            historyHeight = (result[0] && result[0].height) || 0,
            scrcollInnerConHeight = windowHeight - statusBarHeight - 44,
            scrcollConHeight = windowHeight - statusBarHeight - 44 - 54 - historyHeight,
            styleValue = historyHeight ? `top:${windowHeight - scrcollConHeight + 10}px` : `transform:translateY(-50%)`

          this.setData({
            scrcollInnerConHeight,
            scrcollConHeight,
            historyHeight,
            styleValue,
          })
        })
    },
    //获取城市商场
    async getShops() {
      let groupmalls = common.getCookie('wyyzcGroupMalls') || '[]'

      groupmalls = JSON.parse(groupmalls)

      if (groupmalls.length) {
        this.dataHandle(groupmalls)
        return
      }

      let shops = await getMalls()
      this.dataHandle(shops)
    },
    dataHandle: function(shopsbycitypy) {
      let currentShopCityList = null,
        currentShopCityName = '',
        currentMallId = getApp().globalData.mallId,
        conlist = []

      shopsbycitypy.forEach(item => {
        item.text = item.PinYin
      })

      let shopsbycitypyNav = [{ PinYin: 'p1', text: '#' }, ...shopsbycitypy]

      shopsbycitypy.forEach((pyitem, index, arr) => {
        pyitem.list &&
          pyitem.list.forEach((cityitem, lindex, larr) => {
            cityitem.list.forEach(mall => {
              if (mall.MallID == currentMallId) {
                let list = larr.splice(lindex, 1)
                list[0].PinYin = 'p1'
                let numberone = { PinYin: 'p1', list }
                //larr.unshift(...larr.splice(lindex, 1));
                arr.unshift(numberone)
                currentShopCityName = cityitem.MallCityName
              }
            })
          })
      })

      shopsbycitypy.forEach(item => {
        item.list &&
          item.list.forEach(obj => {
            if (obj.MallCityName == currentShopCityName) {
              conlist = obj.list
            }
          })
      })

      this.getLocation().then(res => {
        let { latitude, longitude } = res.d

        if ((res.m = 1)) {
          conlist.forEach(item => {
            item.distance = common.getDistance(latitude, longitude, item.Latitude, item.Longitude)
            item.distance = item.distance && item.distance.toFixed(1)
          })
        }

        this.setData(
          {
            latitude,
            longitude,
            currentShopCityName,
            currentMallId,
            shopsbycitypy,
            shopsbycitypyNav,
            conlist,
          },
          () => {
            wx.createSelectorQuery()
              .selectAll('.pynav-item')
              .boundingClientRect()
              .exec(function(res) {
                arrTouchBarPosition = res[0] // 需要预先定义arrTouchBarPosition
              })

            this.navScrolllHandle()
          },
        )
      })
    },
    //记录滚动区域内的每个字母项对应的位置
    navScrolllHandle: function() {
      wx.createSelectorQuery()
        .selectAll('.citynav-pinyin')
        .boundingClientRect()
        .exec(res => {
          let changeScrollNav = [...res[0]],
            { historyHeight } = this.data

          changeScrollNav.forEach(item => {
            item.topNum = item.top - 118 - historyHeight
            item.bottomNum = item.bottom - 118 - historyHeight
          })

          this.setData({
            changeScrollNav,
          })
        })
    },
    //数据分组
    groupArr: function(list, field) {
      let fieldList = [],
        newarr = []
      list.map(item => {
        fieldList.push(item[field])
      })

      fieldList = fieldList.filter((item, i, self) => {
        return self.indexOf(item) == i
      })
      for (let j = 0; j < fieldList.length; j++) {
        let arr = list.filter(item => {
          return item[field] == fieldList[j]
        })
        newarr.push({
          [field]: arr[0][field],
          PinYin: arr[0]['PinYin'],
          list: arr,
        })
      }
      return newarr
    },
  }),
)
