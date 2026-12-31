const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
import {getUserAndMallCard, getModulesByName} from '../../../extra/apis/common'
import { getServiceOrderCount, orderCount } from '../../../extra/apis/user/index'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Page(
  master.build({
    data: {
      userInfo: {},
      firstServiceList: [],
      secordServiceList: [],
      thirdServiceList: [],
      serviceList2: [],
      currentIndex: 0,
      orderUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/hardwareLease/orderPolymers`,
    },
  
    getOrderCount () {
      Promise.all([getServiceOrderCount(), orderCount()]).then(([res1, res2]) => {
        if (res1.bizCode !== 1 || res2.bizCode !== 1) {
          return
        }
        this.setData({
          orderCount: res1.data + res2.data,
        })
      })
    },
    onLoad () {
      this.getOrderCount()
      this._getServiceList()
      this.getLinkConfig()
      this.getDataByTemplate()

      /* 获取用户信息 */
      if(common.isLogin()) {
        getUserAndMallCard().then(res => {
          if(res.d) {
            this.setData({
              userInfo: res.d,
            })
          }
        })
      }
    },
    getDataByTemplate () {
      getDataByTemplate('hjServiceOrigation', 'fourPicture', ['image']).then(res => {
        if(res.show) {
          this.setData({
            fourPicture: res.list,
          })
        }
      })
      getDataByTemplate('hjServiceOrigation', 'config', ['showTop3']).then(res => {
        if(res.show) {
          this.setData({
            showTop3: res.list[0].showTop3 === '1',
          })
        }
      })
    },
    getLinkConfig () {
      getModulesByName({
        configNo: 'linksConig',
      }).then(res => {
        if(res.bizCode !== 1) {
          return
        }
        const item = res.data?.find(n => n.name === '荟聚服务')
        if(item) {
          const item2 = item.elementList?.find(n => n.name === '我的订单')
          const orderUrl = item2.linkConfig.url
          if (orderUrl) {
            this.setData({
              orderUrl,
            })
          }
        }
      })
    },
    changeSwip (e) {
      const current = e.detail.current
      this.setData({
        currentIndex: current,
      })
    },
    loop () {},
    gotoPages (e) {
      let { type, url } = e.currentTarget.dataset
      if (!url) {
        return
      }
      if (type == 1 || type == 2) {
        url = `${url}&type=${type}`
      }
      common.goRoutePage(url)
    },
    splits (arr) {
      var container = []
      arr.forEach(function (item, index) {
        // 进行循环
        var num = Math.floor(index / 2) // 向下取整,加入一个页面想展示3条数据，就将数字为几
        if (!container[num]) {
          container[num] = [] // 如果不存在，则为null
        }

        container[num].push(item) // 将数据添加到数组里
      })
      return container
    },
    _getServiceList () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/hjAggregation`, params, {
        successCallback: res => {
          const serviceList = res.d.data
          for (const item of serviceList) {
            for (const ele of item.categoryList) {
              ele.image = common.formatImgUrl(ele.image, 80, 80, 1, 100, 'png')
              ele.isService = ele.url?.includes('#service')
            }
          }
          const firstServiceList = serviceList.slice(0, 1)
          const secordServiceList = serviceList.slice(1, 2)

          const thirdServiceList = serviceList.slice(2, 3)
          for (const item of firstServiceList) {
            const swipLen = Math.ceil(item.categoryList.length / 2)

            item.swipLen = swipLen
            if (swipLen > 1) {
              item.categoryLists = this.splits(item.categoryList)
            } else {
              item.categoryLists = item.categoryList
            }
          }

          for (const item of secordServiceList) {
            item.categoryList = item.categoryList.slice(0, 2)
          }
          const serviceList2 = serviceList.slice(3, serviceList.length)
          this.setData({
            firstServiceList,
            secordServiceList,
            thirdServiceList,
            serviceList2,
          })
        },
      })
    },
  })
)
