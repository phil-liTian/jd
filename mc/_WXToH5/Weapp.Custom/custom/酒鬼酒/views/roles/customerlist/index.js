// views/ddddd/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      oStatus: [
        { name: '下单用户', value: 0, type: 'chooseTabs' },
        { name: '新增用户', value: 0, type: 'chooseTabs' },
      ],
      tabsIndex: 0,
      selectedDate: 2,
      list: [],
      lastUid: 0,
      pageIndex: 1,
      pageSize: 10,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 64,
    },
    tabchange(e) {
      // curIndex: 1
      // curType: "chooseTabs"
      this.setData({
        tabsIndex: e.detail.curIndex,
      })
      this.handleRefresh()
    },
    handlepicker(e) {
      this.setData({
        selectedDate: e.detail,
      })
      this.handleRefresh()
    },
    handleRefresh() {
      this.setData({
        pageIndex: 1,
        list: [],
        lastUid: 0,
      })
      this.getData()
    },
    handleLoadMore() {
      this.getData()
    },
    getData() {
      let url = `${getApp().globalData.domain}api/distribution/customer/list`
      switch (this.data.tabsIndex) {
        case 1:
          url = `${getApp().globalData.domain}api/distribution/customer/listForAdd`
          break
        // case '3':
        //   url = `/api/distribution/agent/sub/stock/list`
        //   break
        default:
          break
      }
      this.pullDownComponent?.loadingStatus(1)
      common.invokeAPI(
        url,
        { pageIndex: this.data.pageIndex, pageSize: this.data.pageSize, projectId: getApp().globalData.mallId, timeType: this.data.selectedDate, pagingUserID: this.data.lastUid },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data?.length) {
              const result = res.d.data
              const listn = this.data.list
              result.forEach((item) => {
                item.avatar = common.formatImgUrl(item.avatar, '104', '104')
                item.nickName = this.data.tabsIndex === 1 ? item.nickName : item.nikeName
                item.createTime = common.isNullOrEmpty(item.createTime) ? '' : common.dateFormat(item.createTime, 'yyyy-MM-dd HH:mm:ss')
                // item.mobile = common.mobileDimmed(item.mobile, 'false')
                listn.push(item)
              })
              if (this.data.tabsIndex === 1) {
                this.data.lastUid = result[result.length - 1].userId
              }
              this.setData({
                list: listn,
                pageIndex: (this.data.pageIndex += 1),
              })
              this.pullDownComponent?.loadingStatus(2, result.length === 10)

            } else {
              if (this.data.pageIndex === 1) {
                this.setData({
                  list: [],
                })
              }
              this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
            }
          },
          errorCallback: err => {
            common.showToast(err?.e || '请求失败')
            this.pullDownComponent?.loadingStatus(-1)

          },
        }
      )
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        tabsIndex: options?.type ? parseInt(options.type) : 0,
      })
      this.handleRefresh()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {

    },



  }))