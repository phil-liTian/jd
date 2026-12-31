const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
let { domain, statusBarHeight, windowHeight } = app.globalData

Page(
  master.build({
    data: {
      windowHeight: 0,
      statusBarHeight: 0,
      over: false,
      PageSize: 10,
      PageIndex: 1,
      dataList: [],
      relationConfig: {
        circle: {
          title: '圈子',
          api: 'api/custom/Community/GetSelectCircleList',
          imgKey: 'BackGroundImage',
          imgSize: 206,
        },
        topic: {
          title: '话题',
          api: 'api/custom/Community/GetSelectTopicList',
          imgKey: 'SmallImage',
          imgSize: 120,
        },
        shop: {
          title: '商户',
          api: 'api/home/shop/GetList',
          imgKey: 'Logo',
          imgSize: 128,
        },
      },
    },
    onLoad: function(options) {
      this.setData(
        {
          relationKey: options.relation,
        },
        () => {
          this.getDataList()
        },
      )
    },
    searchHandler() {
      this.data.PageIndex = 1
      this.data.over = false
      this.getDataList(true)
    },
    shopNameChange(e) {
      this.setData({
        searchKey: e.detail.value,
      })
    },
    onShow: function() {},
    onReady: function() {
      this.getStatusBarHeight()
    },
    //获取头部状态高度
    getStatusBarHeight: function() {
      this.setData({
        statusBarHeight,
        windowHeight,
      })
    },
    //获取数据
    getDataList: function(clearList) {
      let { PageIndex, PageSize, dataList, over, relationConfig, relationKey, searchKey } = this.data
      if (over) {
        return
      }
      let data = {
        MallID: getApp().globalData.mallId,
        PageSize,
        PageIndex,
        Key: searchKey,
      }

      if (relationKey === 'circle') {
        data.UID = common.getUid()
      }

      common.invokeAPI(domain + relationConfig[relationKey].api, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let contentlist = relationKey === 'shop' ? res.d.ShopList : res.d
            const imgKey = relationConfig[relationKey].imgKey
            const imgSize = relationConfig[relationKey].imgSize
            contentlist.forEach((item, index, arr) => {
              //针对话题无图片设置默认兜底图
              if (relationKey === 'topic' && !item[imgKey]) {
                arr[index].BackGroundImage = 'https://i1.mallcoo.cn/sp_mall/63t7s270-db0a-4f24-b851-503d6829b161.png'
              } else {
                arr[index].BackGroundImage = common.formatImgUrl(item[imgKey], imgSize, 0, 3, 100)
              }

              if (this.data.relationKey === 'circle') {
                arr[index].UserAvatars.forEach((subItem, subIndex, subArr) => {
                  subArr[subIndex] = common.formatImgUrl(subItem, 28, 28, 0, 100, '_raw')
                })
              }
            })
            if (clearList) {
              dataList = []
            }
            dataList.push(...contentlist)
            PageIndex++
            this.setData({
              dataList,
              PageIndex,
              over: contentlist.length < PageSize ? true : false,
            })
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //下滑加载
    scrollToLower: function() {
      this.setData(
        {
          PageIndex: this.data.PageIndex++,
        },
        () => {
          this.getDataList()
        },
      )
    },
    //关联数据
    handleRelation: function(e) {
      const name = e.currentTarget.dataset.name
      const id = e.currentTarget.dataset.id

      //圈子时判断是否已入圈
      if (this.data.relationKey === 'circle' && !e.currentTarget.dataset.isjoin) {
        this.setData({
          isShowConfirm: true,
          _circleId: id,
          _circleName: name,
        })
        return
      }

      this.backToPublish(name, id)
    },
    backToPublish: function(name, id) {
      const pages = getCurrentPages()
      const prePages = pages[pages.length - 2]
      prePages.setData({
        [`relationData.${this.data.relationKey}.name`]: name,
        [`relationData.${this.data.relationKey}.id`]: id,
      })
      wx.navigateBack({
        delta: 1,
      })
    },
    //加入并发布
    joinCircle: function() {
      let { _circleId: circleId, _circleName: circleName } = this.data,
        data = { CircleID: circleId, MallID: getApp().globalData.mallId, UID: common.getUid() }

      common.invokeAPI(domain + 'api/custom/Community/JoinCircle', data, {
        successCallback: res => {
          if (res && res.m == 1) {
            this.setData(
              {
                isShowConfirm: false,
              },
              () => {
                this.backToPublish(circleName, circleId)
              },
            )
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    cancelConfirm: function() {
      this.setData({
        isShowConfirm: false,
      })
    },
  }),
)
