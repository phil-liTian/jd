const master = require('../../../utils/app/master.js')
const { getBlockAndFloor, getListMallCategory, getMallConfigGetByMallID, getShopList } = require('../../../extra/apis/shop/index')
const { dealWidthImage } = require('../../../extra/extraUtils/extraUtils')
const { getHomePage } = require('../../../extra/apis/common')
Page(
  master.build({
    data: {
      // 埋点信息
      _st_data: {
        _cp: 'wsk_custom/njjywy/shop/shopList',
        _signid: 0,
        _tit: '商户导览',
      },
      search: '',
      value1: 0,
      value2: 'a',
      recommendSliderLeft: 0,
      recommendSliderWidth: 0,
      dropdownShow: false,
      dropDownList: [
        {
          label: '全部楼层',
          title: '楼层',
          name: 'FloorID',
          list: [],
        },
        {
          label: '商户筛选',
          title: '商户类型',
          name: 'CategoryID',
        },
        {
          label: '默认排序',
          title: '排序',
          name: 'OrderField',
        },
      ],
      /* 潮牌 */
      recommendShopList: [],
      ShopConfigExt: {},
      /* 商户列表 */
      shopList: [],
      params: {
        BlockID: '',
        FloorID: '',
        CategoryID: 0,
        Key: '',
        OrderField: 0,
        pageIndex: 1,
        pageSize: 10,
      },
    },
    onLoad: function () {
      /* 楼层 */
      this.getBlockAndFloor()
      /* 分类 */
      this.getListMallCategory()
      /* 排序 潮牌 */
      this.getMallConfigGetByMallID()
      /* 商户列表 */
      this.getShopList()
      /* 获取底部数据 */
      // this.getBottomButtonData()
    },
    getBottomButtonData () {
      getHomePage({
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }).then(res => {
        if (res.d) {
          const data = JSON.parse(res.d)
          let ItemList = data?.Page?.BottomMenu?.ItemList

          ItemList = ItemList?.map(n => ({
            ...n,
            Photo: dealWidthImage(n.Photo),
          }))
          this.setData({
            bottomButtonData: Object.assign(data?.Page?.BottomMenu, { ItemList }),
          })
        }
      })
    },
    getShopList () {
      const { params, shopList } = this.data
      getShopList(params).then(res => {
        if (res.d) {
          const { domain, mallId } = getApp().globalData
          this.setData({
            shopList: shopList.concat(
              res.d.ShopList?.map(n => ({
                ...n,
                url: `${domain}a/home/${mallId}/shop/detail?id=${n.ID}`,
                photo: dealWidthImage(n.Logo),
              }))
            ),
          })
        }
      })
    },
    /**
     * @describe: 获取排序 推荐配置
     * @user: holmes
     * @date: 2021/11/24
     * @params:
     * @return:
     */

    getMallConfigGetByMallID () {
      getMallConfigGetByMallID().then(res => {
        if (res.d) {
          const { domain, mallId } = getApp().globalData
          let recommendShopList = res.d?.ShopConfigExt?.RecommendShopList?.map(n => ({
            ...n,
            imageSrc: dealWidthImage(n.Logo),
            url: `${domain}a/home/${mallId}/shop/detail?id=${n.ID}`,
          }))
          // recommendShopList = recommendShopList.concat(recommendShopList, recommendShopList, recommendShopList, recommendShopList)
          const recommendShopListLength = recommendShopList?.length

          // eslint-disable-next-line no-unused-vars
          let recommendShopListResult = []
          if (recommendShopListLength > 8) {
            recommendShopListResult = [
              recommendShopList.slice(0, Math.ceil(recommendShopListLength / 2)),
              recommendShopList?.slice(Math.ceil(recommendShopListLength / 2), recommendShopListLength),
            ]
          } else {
            recommendShopListResult = [recommendShopList.slice(0, 4), recommendShopList?.slice(4, recommendShopListLength)]
          }

          this.setData({
            ['dropDownList[2].list']: res.d.ShopCollateList?.map(n => ({
              ...n,
              ID: n.ShopSort,
            })),
            ShopConfigExt: res.d.ShopConfigExt,
            /* 分成两排 */
            recommendShopList: recommendShopListResult.filter(n => n.length),
          })
        }
      })
    },
    /**
     * @describe: 获取楼层
     * @user: holmes
     * @date: 2021/11/24
     * @params:
     * @return:
     */

    getBlockAndFloor () {
      getBlockAndFloor().then(res => {
        if (res.d) {
          // let blockList = res.d.BlockList //街区数据
          // let floorList = res.d.FloorList //楼层数据
          let allBFoorList = res.d.AllBFloorList // 全部楼层数据
          this.setData({
            ['dropDownList[0].list']: allBFoorList,
          })
        }
      })
    },
    /**
     * @describe: 获取商户筛选
     * @user: holmes
     * @date: 2021/11/24
     * @params:
     * @return:
     */

    getListMallCategory () {
      getListMallCategory().then(res => {
        if (res.d) {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', res.d)
          this.setData({
            ['dropDownList[1].list']: res.d.List?.map(n => ({
              ...n,
              ID: n.Code,
            })),
          })
        }
      })
    },
    searchHandler (e) {
      const { detail } = e
      this.data.params.Key = detail
      this.data.shopList = []
      this.data.params.pageIndex = 1
      this.setData({
        ['params.Key']: detail,
      })
    },
    optionTapHandler (e) {
      const { index, i, name } = e.currentTarget.dataset
      const list = this.data.dropDownList[i]?.list
      const item = list[index]
      /* 如果是取消active的话 */
      if (item.active) {
        this.data.params[name] = ''
        this.setData({
          [`dropDownList[${i}].list[${index}].active`]: !item.active,
        })
        return
      }
      this.data.params[name] = item.ID
      const activeIndex = list.findIndex(n => n.active)
      /* 如果有激活状态的话 */
      if (activeIndex === -1) {
        this.setData({
          [`dropDownList[${i}].list[${index}].active`]: !item.active,
        })
      } else {
        this.setData({
          [`dropDownList[${i}].list[${activeIndex}].active`]: false,
          [`dropDownList[${i}].list[${index}].active`]: !item.active,
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (this.data.shopList.length % this.data.params.pageIndex === 0) {
        this.data.params.pageIndex += 1
        this.getShopList()
      }
    },
    scrollHandler (e) {
      this.setData({
        recommendSliderLeft: e.detail.sliderLeft,
        recommendSliderWidth: e.detail.width,
      })
    },

    /**
     * 用户点击右上角分享
     */
    /**
     * @describe: 在弹窗打开后，阻止页面滚动
     * @user: holmes
     * @date: 2021/11/24
     * @params:
     * @return:
     */
    dropdownShow (e) {
      const show = e.detail.show
      this.data.dropdownShow = show
      this.setData({
        dropdownShow: show,
      })
    },
    /**
     * @describe: dropdown清空
     * @user: holmes
     * @date: 2021/11/24
     * @params:
     * @return:
     */

    clearDropdown () {
      // const { index } = e.currentTarget.dataset
      const list = this.data.dropDownList.map(n => {
        n.list?.forEach(n => {
          n.active = false
        })
        return n
      })
      this.data.params = {
        BlockID: '',
        FloorID: '',
        CategoryID: '',
        Key: '',
        OrderField: '',
        pageIndex: 1,
        pageSize: 10,
      }
      this.setData({
        dropDownList: list,
      })
      this.getShopList()
      // this.selectComponent(`#dropdownItem${index}`)?.toggle(false)
    },
    /**
     * @describe: dropdown 确定
     * @user: holmes
     * @date: 2021/11/24
     * @params:
     * @return:
     */

    dropdownSure (e) {
      const { index } = e.currentTarget.dataset
      this.selectComponent(`#dropdownItem${index}`)?.toggle(false)
      this.data.shopList = []
      this.clearAndSearch()
    },
    /**
     * @describe: 清空shopList然后 pageIndex 设置为1 重新请求
     * @user: holmes
     * @date: 2021/11/24
     * @params:
     * @return:
     */
    clearAndSearch () {
      this.data.params.pageIndex = 1
      this.data.shopList = []
      this.getShopList()
    },
  })
)
