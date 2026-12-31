<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view class="couponindex all-scroll wrap_coupon_bg" :style="wrapStyle">
      <view scroll-y :style="'height:' + windowHeight + 'px;'">
        <!--头部分类-->
        <view class="hd_nav doub-hd">
          <view class="nav-sear nav-sec">
            <view v-for="(item, index) in navBarData" :key="index" :class="'section font14 ' + (item.selected ? 'cur' : '')" :data-tapname="item.eventName" :data-type="item.type" @tap="selectedNavMenu">
              <view class="section-layout">
                <view :class="item.iconName + ' seciton-icon'"></view>
                <text class="section-txt1">{{ item.title }}</text>
              </view>
            </view>
          </view>
        </view>

        <!-- 遮罩 -->
        <view class="searbox_mask" @tap="resetBoxStatus" @touchmove.stop.prevent="preventTouchMove" :hidden="hiddenMask"></view>

        <!-- 全部优惠 -->
        <view class="sear_showbox show-box" :hidden="hiddenCateBox" id="showbox_0">
          <view class="tw-box-con">
            <view class="iscla-one">
              <scroll-view scroll-y style="height: 100%; height: 540rpx" :scroll-top="scrollTop" @touchmove.stop.prevent="preventTouchMove">
                <!-- 优惠 -->
                <view class="menu-list" style="background-color: #fff">
                  <view v-for="(item, index) in firstCateData" :key="index" :class="'menu-item ' + (item.selected ? 'cur' : '')" @tap="selectedFirstCateMenu" :data-key="item.ID" :data-name="item.Name">
                    {{ item.Name }}
                  </view>
                </view>
              </scroll-view>
            </view>
            <view class="iscla-tw">
              <scroll-view scroll-y style="height: 100%; background-color: #fff; height: 540rpx" :scroll-top="scrollTop" @touchmove.stop.prevent="preventTouchMove">
                <!-- 优惠列表 -->
                <view class="submenu">
                  <template v-for="(item, index) in secondCateData">
                    <view :key="index" :class="'submenu-item ' + (item.selected ? 'cur' : '')" @tap="selectedSecondCateMenu" v-if="item.hasShow" :data-key="item.ID" :data-name="item.Name">
                      {{ item.Name }}
                    </view>
                  </template>
                </view>
              </scroll-view>
            </view>
          </view>
        </view>

        <!-- 排序 -->
        <scroll-view scroll-y :scroll-top="scrollTop" class="sear_showbox show-box" :hidden="hiddenSortBox" v-if="!hiddenSortBox" id="showbox_1" @touchmove.stop.prevent="preventTouchMove">
          <view class="searsub-list" id="thelistSort">
            <template v-if="sortData.length > 0">
              <view v-for="(item, index) in sortData" :key="index" @tap="selectedSortMenu" :class="'sort-item ' + (item.selected ? 'cur' : '')" :data-name="item.Name" :data-id="item.id">{{ item.Name }}</view>
            </template>
          </view>
        </scroll-view>

        <!--头图-->
        <image v-if="bannerUrl" class="coupon-banner" :src="bannerUrl"></image>

        <!-- 当前数据列表 -->
        <template v-if="currentData.length > 0">
          <!-- 当前数据列表分类 -->
          <template v-if="listStyleType == 1">
            <view class="shoplist">
              <view v-for="(item, index) in currentData" :key="index" class="s_item_wrap" :data-url="item.hrefUrl" @tap="gotoPage">
                <view class="s_item dis_flex">
                  <view class="pic">
                    <image class="img" :src="item.imgUrl"></image>
                    <text :class="item.tagClassName">{{ item.tagName }}</text>
                  </view>
                  <view class="caption box_flex">
                    <view class="tit"
                      ><text class="shopname font16">{{ item.Name }}</text></view
                    >
                    <view class="tags" v-if="item.ActLabels && item.ActLabels.length">
                      <view class="item" v-for="(label, idx) in item.ActLabels" :key="idx">{{ label }}</view>
                    </view>
                    <view class="infor"
                      ><text class="txt">{{ item.SubTitle }}</text></view
                    >
                    <view class="state"
                      ><view class="state-time">{{ item.Time }}</view
                      ><view v-if="item.Status == 1 || item.Status == 2" class="attenbtn">立即领取</view></view
                    >
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-else>
            <view :class="'imgtext_list ' + listClassName + ' mart10'">
              <view v-for="(item, index) in currentData" :key="index" class="item" :data-url="item.hrefUrl" @tap="gotoPage">
                <image class="img" :src="item.imgUrl"></image>
                <view :class="'tags ' + (listStyleType == 2 ? 'top' : '')" v-if="item.ActLabels && item.ActLabels.length && listStyleType != 5">
                  <view class="item" v-for="(label, idx) in item.ActLabels" :key="idx">{{ label }}</view>
                </view>
                <text :class="item.tagClassName">{{ item.tagName }}</text>
                <view class="shadowbox" v-if="listStyleType != 3">
                  <view class="tit font16">{{ item.Name }}</view>
                  <view class="tags nor" v-if="item.ActLabels && item.ActLabels.length && listStyleType == 5">
                    <view class="item" v-for="(label, idx) in item.ActLabels" v-if="idx < 2" :key="idx">{{ label }}</view>
                  </view>
                  <view v-if="listStyleType == 6" class="infor"
                    ><text class="txt">{{ item.SubTitle }}</text></view
                  >
                  <view v-if="listStyleType != 6" class="font14">{{ item.Time }}</view>
                </view>
              </view>
            </view>
          </template>
        </template>

        <!-- 往期数据列表 -->
        <template v-if="lastData.length > 0">
          <!-- 往期回顾分割线 -->
          <view class="pastreview font16"> 往期回顾 </view>

          <!-- 往期数据列表分类 -->
          <template v-if="listStyleType == 1">
            <view class="shoplist">
              <view v-for="(item, index) in lastData" :key="index" class="s_item_wrap" :data-url="item.hrefUrl" @tap="gotoPage">
                <view class="s_item dis_flex">
                  <view class="pic">
                    <image class="img" :src="item.imgUrl"></image>
                    <text :class="item.tagClassName">{{ item.tagName }}</text>
                  </view>
                  <view class="caption box_flex">
                    <view class="tit"
                      ><text class="shopname font16">{{ item.Name }}</text></view
                    >
                    <view class="tags" v-if="item.ActLabels && item.ActLabels.length">
                      <view class="item" v-for="(label, idx) in item.ActLabels" :key="idx">{{ label }}</view>
                    </view>
                    <view class="infor"
                      ><text class="txt">{{ item.SubTitle }}</text></view
                    >
                    <view class="state"
                      ><view class="state-time">{{ item.Time }}</view></view
                    >
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-else>
            <view :class="'imgtext_list ' + listClassName + ' mart10'">
              <view v-for="(item, index) in lastData" :key="index" class="item" :data-url="item.hrefUrl" @tap="gotoPage">
                <image class="img" :src="item.imgUrl"></image>
                <view :class="'tags ' + (listStyleType == 2 ? 'top' : '')" v-if="item.ActLabels && item.ActLabels.length">
                  <view class="item" v-for="(label, idx) in item.ActLabels" :key="idx">{{ label }}</view>
                </view>
                <text :class="item.tagClassName">{{ item.tagName }}</text>
                <view class="shadowbox" v-if="listStyleType != 3">
                  <view class="tit font16">{{ item.Name }}</view>
                  <view v-if="listStyleType == 6" class="infor"
                    ><text class="txt">{{ item.SubTitle }}</text></view
                  >
                  <view v-if="listStyleType != 6" class="font14">{{ item.Time }}</view>
                </view>
              </view>
            </view>
          </template>
        </template>
        <!-- 加载中，加载完毕，暂无数据 -->
        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
        <view v-if="hasNoDataText" class="datanone" style="height: calc(100% - 88rpx); background: #f4f4f4">
          <view class="inner" style="top: 30%">
            <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
            <view class="state font16">空空如也哦...</view>
          </view>
        </view>
      </view>
    </view>
    <mc-floatnavi-global :locateid="3"></mc-floatnavi-global>
  </view>
</template>

<script>
  // views/promotion/list/index.js
  var $copyData = {
    firstCateData: [],
    secondCateData: [],
    categoryID: 0,
    subCategoryID: 0,
  }

  export default {
    data() {
      return {
        pageTitle: '优惠列表',
        // 标题
        type: 1,
        // 页面类型：1:activity, 2:promotion
        bannerUrl: '',
        // 顶部图片URL
        cateData: {},
        // 分类按钮数据
        hasCurrentData: true,
        // 正常优惠是否还可加载数据,
        hasShowLastData: true,
        // 是否展示往期活动优惠数据,
        hiddenCateBox: true,
        //是否隐藏分类弹窗框
        hiddenSortBox: true,
        //是否隐藏排序弹窗框
        hiddenMask: true,
        //是否隐藏遮罩层
        loading: true,
        // 是否开启加载状态
        loadText: '',
        //加载提醒文案
        categoryID: 0,
        subCategoryID: 0,
        orderField: 1,
        pageSize: 10,
        pageIndex: 1,
        hasLoadingText: true,
        //显示加载提示文案
        hasNoDataText: false,
        //显示无数据文案
        listStyleType: '',
        //模板类型
        listClassName: '',
        //模板样式名
        currentData: [],
        //当前正常数据
        lastData: [],
        //往期数据
        sortData: [],
        // 默认排序数据
        firstCateData: [],
        // 优惠左侧数据
        secondCateData: [], // 优惠右侧数据
        navBarData: [],
        scrollTop: '',
        hiddenFloorBox: false,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.categoryID = this.options.cateID || 0
      this.subCategoryID = this.options.subCateID || 0
      this.type = this.options.t || 1 //获取页面高度用于scroll分页加载
      // 动态设置分享数据
      this.shareData = Object.assign({}, this.shareData, {
        title: '优惠',
      })
    },
    onShow: function () {
      this.navBarData = [
        {
          type: 'cate',
          title: '全部',
          defaultTitle: '全部',
          iconName: 'uiconfont uicon-Group',
          eventName: 'getCateData',
          selected: false,
        },
        {
          type: 'sort',
          title: '默认排序',
          defaultTitle: '默认排序',
          iconName: 'uiconfont uicon-sort',
          eventName: 'getSortData',
          selected: false,
        },
      ]
      this.innitCateData()
      this.getCurrentData()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 埋点方法
     */
    // funTrackPV: function(){
    // },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      /**
       * 加载更多
       */
      onReachBottom: function () {
        console.log(1111111)
        if (this.loading) {
          this.getCurrentData()
        }
      },
      displayAllCateMenu: function (e) {
        var i = e.currentTarget.dataset.idx
        this.cateData.maxLength = this.cateData.FirstCategoryList.length
        this.cateData.FirstCategoryList.splice(i, 1)
        // var data = this.cateData
        // this.setData({
        //   cateData: data,
        // })
      },

      /**
       * 获取当前正常活动优惠数据
       */
      async getCurrentData() {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          Type: 2,
          pageIndex: that.pageIndex,
          pageSize: 10,
          dataType: 0,
          orderField: this.orderField,
          shopID: null,
          CategoryID: this.categoryID,
          SubCategoryID: this.subCategoryID,
          timeType: 0,
          isNeedSign: null,
        }

        if (!that.hasCurrentData) {
          that.getLastData()
          return false
        }
        that.loading = false
        let list = []
        let flag = false
        let loadTips = ''
        const res = await this.$axios({ url: `api/hui/Promotion/GetList?_type=3`, data: postData })
        if (res.m === 1) {
          const type = res.d.PromotionDisplayStyle //列表类型

          const displayClassName = that.typeToClassName(type)
          let pageIndex = 1

          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据

            list = that.currentData.concat(that.formatResultData(result, type))

            if (result.length < that.pageSize) {
              flag = false
              loadTips = '以上为全部'
              that.hasCurrentData = false // 需要加载往期数据

              if (that.hasShowLastData) {
                flag = true
                loadTips = '正在加载中'
              }
            } else {
              flag = true
              loadTips = '正在加载中'
            }

            if (that.hasCurrentData) {
              pageIndex = ++that.pageIndex
            } else {
              pageIndex = 1

              if (that.hasShowLastData) {
                that.getCurrentData()
              }
            }
            that.listStyleType = type
            that.listClassName = displayClassName
            that.currentData = list
            that.pageIndex = pageIndex
            that.loading = flag
            that.loadText = loadTips
          } else {
            that.hasCurrentData = false
            //需要展示往期数据
            if (that.hasShowLastData) {
              that.getLastData()
            } else {
              that.hasLoadingText = false
            }
          }
        }
      },

      /**
       * 获取往期活动优惠数据
       */
      async getLastData() {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          Type: 2,
          pageIndex: that.pageIndex,
          pageSize: 10,
          dataType: 1,
          orderField: this.orderField,
          shopID: null,
          CategoryID: this.categoryID,
          SubCategoryID: this.subCategoryID,
          timeType: 0,
          isNeedSign: null,
        }
        that.loading = false
        const res = await this.$axios({ url: `api/hui/Promotion/GetList?_type=3`, data: postData })
        if (res.m === 1) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据

            var type = res.d.PromotionDisplayStyle //列表类型

            var displayClassName = that.typeToClassName(type)
            var list = that.lastData.concat(that.formatResultData(result, type)) // list.forEach(function (item) {
            //   item.hrefUrl = that.domain + $SiteDomain + that.options.mallId + '/promotion/detail?id=' + item.ID
            // })

            var pageIndex = ++that.pageIndex
            var flag, loadTips

            if (result.length < that.pageSize) {
              flag = false
              loadTips = '以上为全部'
            } else {
              flag = true
              loadTips = '正在加载中'
            }
            that.listStyleType = type
            that.listClassName = displayClassName
            that.lastData = list
            that.pageIndex = pageIndex
            that.loading = flag
            that.loadText = loadTips
          } else {
            //已存在正常数据

            if (that.currentData.length) {
              that.hasNoDataText = false
              that.hasLoadingText = true
              that.loadText = '以上为全部'
            } else {
              that.hasNoDataText = true
              that.hasLoadingText = false
            }
          }
        }
      },

      /**
       * typeToClassName
       */
      typeToClassName: function (type) {
        var className //1:左右图文结构
        //2:文案加阴影，浮在图片底部
        //3:隐藏底部文案
        //4:正常结构，文字居左
        //5:左右两组列表项 ，文字居左
        //6:正常结构，文字居中，副标题颜色为主题色

        switch (type) {
          case 4:
            className = 'activeList_v2'
            break

          case 5:
            className = 'activeList_v3'
            break

          case 6:
            className = 'activeList_v4'
            break

          default:
            className = ''
            break
        }

        return className
      },

      /**
       * formatResultData
       */
      formatResultData: function (result, type) {
        var that = this
        result.forEach(function (item) {
          item.hrefUrl = `v/marketing/promotion/detail?id=${item.ID}` //状态

          switch (item.Status) {
            case 1:
              item.tagName = '进行中'
              item.tagClassName = 'flag2'
              break

            case 2:
              item.tagName = '即将开始'
              item.tagClassName = 'flag1'
              break

            case 3:
              item.tagName = '已结束'
              item.tagClassName = 'flag3'
              break

            default:
              break
          } //图片大小

          switch (type) {
            case 1:
              item.imgUrl = that.$common.formatImgUrl(item.Photo, 176, 175, 1, 80)
              break

            case 2:
            case 3:
            case 4:
            case 6:
              item.imgUrl = that.$common.formatImgUrl(item.Photo, 750, 340, 1, 80)
              break

            case 5:
              item.imgUrl = that.$common.formatImgUrl(item.Photo, 370, 230, 1, 80)
              break

            default:
              break
          } //活动时间

          item.Time = that.$common.dateFormat(item.StartTime, 'yyyy.MM.dd') + '-' + that.$common.dateFormat(item.EndTime, 'yyyy.MM.dd')
        })
        return result
      },

      /**
       * 切换顶部选项卡
       */
      selectedNavMenu: function (e) {
        //var data = []
        var type = e.currentTarget.dataset.type
        this.navBarData.forEach(function (item, index) {
          if (item.type == type) {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        // data = this.navBarData
        // this.setData({
        //   navBarData: data,
        // })
        $copyData.firstCateData = JSON.parse(JSON.stringify(this.firstCateData))
        $copyData.secondCateData = JSON.parse(JSON.stringify(this.secondCateData))
        $copyData.categoryID = JSON.parse(JSON.stringify(this.categoryID))
        $copyData.subCategoryID = JSON.parse(JSON.stringify(this.subCategoryID))
        const { tapname } = e.currentTarget.dataset
        this[tapname]()
      },

      /**
       * 初始化分类数据
       */
      async innitCateData(callback) {
        var that = this

        if (!this.cateData.length) {
          var postData = {}
          const res = await this.$axios({ url: `api/hui/Promotion/GetCategoryListAll?mallID=${this.$store.getters.mid}&type=${this.type}`, data: postData })
          if (res.m === 1) {
            var result = res.d
            var firstList = []
            var secondList = []
            secondList.push({
              ID: -1,
              Name: '全部',
              ParentID: 0,
              TypeIcon: '',
              Rank: 0,
              IsLookBackShow: true,
            })

            for (var j = 0; j < result.length; j++) {
              if (result[j].ParentID == -1) {
                firstList.push(result[j])
              } else {
                secondList.push(result[j])
              }
            }

            if (typeof callback == 'function') {
              that.cateData = result
              callback()
            } else {
              that.firstCateData = firstList
              that.secondCateData = secondList
              that.innitTitle()
            }
          }
        }
      },

      /**
       * 初始化分类
       */
      innitTitle: function (e) {
        //var data = []
        var that = this
        this.navBarData.forEach(function (item, index) {
          if (item.type == 'cate') {
            that.firstCateData.forEach(function (itemF, indexF) {
              if (itemF.ID == that.categoryID) {
                item.title = itemF.Name
                item.selected = true
                itemF.selected = true //显示对应的2级菜单

                that.secondCateData.forEach(function (itemE, indexE) {
                  if (itemF.ID == itemE.ParentID || itemE.ParentID == '0') {
                    itemE.hasShow = true
                  } else {
                    itemF.hasShow = false
                  }

                  if (itemE.ParentID == '0') {
                    itemE.selected = true
                  }
                })
              }
            })
          }
        })
        //data = this.navBarData
        // this.setData({
        //   navBarData: data,
        //   firstCateData: that.firstCateData,
        //   secondCateData: that.secondCateData,
        // })
      },

      /**
       *选中左侧分类
       * */
      selectedFirstCateMenu: function (e) {
        const that = this
        const key = e.currentTarget.dataset.key
        const name = e.currentTarget.dataset.name
        let data = []
        let data1 = []
        let data2 = []
        this.categoryID = key
        this.subCategoryID = -1
        this.firstCateData.forEach(function (item, index) {
          if (item.ID === key && item.Name === name) {
            item.selected = true

            if (key == -2) {
              that.secondCateData.forEach(function (itemF, indexF) {
                itemF.hasShow = false
              })
              that.navBarData.forEach(function (itemN, indexN) {
                if (itemN.type == 'cate') {
                  itemN.title = name
                  itemN.selected = true
                }
              })
              that.pageIndex = 1
              that.hasCurrentData = true // 正常优惠是否还可加载数据
              that.hasShowLastData = true // 是否展示往期活动优惠数据
              that.hiddenCateBox = true //是否隐藏分类弹窗框
              that.hiddenSortBox = true //是否隐藏排序弹窗框
              that.hiddenMask = true //是否隐藏遮罩层
              that.loading = true // 是否开启加载状态
              that.hasNoDataText = false
              that.hasLoadingText = true
              that.getCurrentData()
              data = that.firstCateData
              data1 = that.secondCateData
              data2 = that.navBarData
              that.firstCateData = data
              that.secondCateData = data1
              that.navBarData = data2
              that.currentData = []
              that.lastData = []
              return
            } //显示对应的2级菜单

            that.secondCateData.forEach(function (itemF, indexF) {
              if (key == -2 || key == itemF.ParentID || itemF.ParentID == '0') {
                itemF.hasShow = true
                itemF.selected = false
              } else {
                itemF.hasShow = false
              }
            })
          } else {
            item.selected = false
          }
        })
        // data = this.firstCateData
        // data1 = this.secondCateData
        // this.setData({
        //   firstCateData: data,
        //   secondCateData: data1,
        // })
        this.$forceUpdate()
      },

      /**
       *选中右侧分类
       * */
      selectedSecondCateMenu: function (e) {
        const that = this
        const key = e.currentTarget.dataset.key
        const name = e.currentTarget.dataset.name
        //var blockid = e.currentTarget.dataset.blockid
        this.subCategoryID = key
        //let data = []
        //let data1 = []
        //let dataNavBar = []
        this.secondCateData.forEach(function (item) {
          if (item.ID == key && item.Name == name) {
            item.selected = true
            that.navBarData.forEach(function (itemF, indexF) {
              if (itemF.type == 'cate') {
                if (item.ID == -1) {
                  that.firstCateData.forEach(function (itemE, indexE) {
                    if (itemE.selected == true) {
                      itemF.title = itemE.Name
                    }
                  })
                } else {
                  itemF.title = item.Name
                }
              }
            })
          } else {
            item.selected = false
          }
        })
        // dataNavBar = this.navBarData
        // this.setData({
        //   navBarData: dataNavBar,
        // })
        //data = this.firstCateData
        //data1 = this.secondCateData
        that.pageIndex = 1
        that.hasCurrentData = true // 正常优惠是否还可加载数据
        that.hasShowLastData = true // 是否展示往期活动优惠数据
        that.hiddenCateBox = true //是否隐藏分类弹窗框
        that.hiddenSortBox = true //是否隐藏排序弹窗框
        that.hiddenMask = true //是否隐藏遮罩层
        that.loading = true // 是否开启加载状态
        that.hasNoDataText = false
        that.hasLoadingText = true
        that.currentData = []
        that.lastData = []
        this.getCurrentData()
      },

      handleClickNav(e) {
        const { tapname } = e.currentTarget.dataset
        this[tapname]()
      },

      /**
       * 展示分类数据
       */
      getCateData: function (callback) {
        this.hiddenFloorBox = true
        this.hiddenSortBox = true
        this.hiddenCateBox = false
        this.hiddenMask = false
        this.scrollTop = 0
      },

      /**
       * 获取排序数据
       */
      getSortData: function () {
        const that = this
        let result = [
          {
            id: 1,
            Name: '默认排序',
            selected: true,
          },
          {
            id: 2,
            Name: '开始时间升序',
            selected: false,
          },
          {
            id: 3,
            Name: '开始时间降序',
            selected: false,
          },
          {
            id: 4,
            Name: '结束时间升序',
            selected: false,
          },
          {
            id: 5,
            Name: '结束时间降序',
            selected: false,
          },
        ]

        if (that.sortData.length > 0) {
          result = that.sortData
        }
        that.sortData = result
        that.hiddenCateBox = true
        that.hiddenSortBox = false
        that.hiddenMask = false
        that.scrollTop = 0
      },

      /**
       * 选择排序-子项
       */
      selectedSortMenu: function (e) {
        const name = e.currentTarget.dataset.name
        const id = e.currentTarget.dataset.id
        this.sortData.forEach(function (item) {
          if (item.id == id) {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        this.navBarData.forEach(function (itemN) {
          if (itemN.type == 'sort') {
            itemN.title = name
          }
        })
        this.hiddenSortBox = true
        this.hiddenMask = true
        this.orderField = id
        //先清空数据
        this.pageIndex = 1
        this.hasCurrentData = true // 正常优惠是否还可加载数据
        this.hasShowLastData = true // 是否展示往期活动优惠数据
        this.hiddenCateBox = true //是否隐藏分类弹窗框
        this.hiddenSortBox = true //是否隐藏排序弹窗框
        this.hiddenMask = true //是否隐藏遮罩层
        this.loading = true // 是否开启加载状态
        this.hasNoDataText = false
        this.hasLoadingText = true
        this.currentData = []
        this.lastData = []
        this.getCurrentData()
      },
      // 点击遮罩
      resetBoxStatus: function () {
        let data = []
        let data1 = []
        let data2 = ''
        let data3 = ''
        data = $copyData.firstCateData
        data1 = $copyData.secondCateData
        data2 = $copyData.categoryID
        data3 = $copyData.subCategoryID
        this.hiddenCateBox = true
        this.hiddenSortBox = true
        this.hiddenMask = true
        this.firstCateData = data
        this.secondCateData = data1
        this.categoryID = data2
        this.subCategoryID = data3
      },
      onShareTimeline: function () {
        return {
          title: '优惠',
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* 顶部分类标签 */
  .coupon-banner {
    position: relative;
    overflow: hidden;
    image {
      height: 340rpx;
      width: 100%;
    }
    .coupon-records {
      background-image: $btn-bg;
      box-shadow: 0 4rpx 16rpx 0 rgba(175, 41, 32, 0.58);
      padding: 15rpx 0;
      border-radius: 15rpx 0 0 15rpx;
      width: 48rpx;
      position: absolute;
      right: 0rpx;
      top: 100rpx;
      color: $white;
      font-size: 28rpx;
      text-align: center;
    }
  }
  /* 搜索外层公用 display:none;*/
  .sear_showbox {
    position: absolute;
    top: 88rpx;
    left: 0;
    z-index: 23;
    background-color: $block-bg-white;
    max-height: 540rpx;
    min-height: 380rpx;
    overflow-y: scroll;
    -webkit-overflow-scrolling: touch;
  }
  .show-box {
    width: 100%;
    left: 0;
  }
  .searbox_mask {
    position: fixed;
    top: 208rpx;
    bottom: 0;
    width: 100%;
    background: rgba(0, 0, 0, 0.8);
    z-index: 22;
  }
  /* 优惠活动分类 */
  .doub-hd {
    position: relative;
    z-index: 1000;
    .uicon-Group,
    .uicon-sort {
      margin-right: 12rpx;
      font-size: $h4-font-size;
      vertical-align: middle;
      color: $gray-100;
    }
    .nav-sear {
      width: 100%;
      line-height: 70rpx;
      padding: 6rpx 0;
      background-color: $block-bg-white;
      min-height: 88rpx;
      .section {
        color: #4f4f4f;
        position: relative;
        &:nth-of-type(1) {
          width: 40%;
          float: left;
          text-align: center;
        }
        &:nth-of-type(2) {
          width: 40%;
          float: right;
          text-align: center;
        }
        .section-layout {
          display: inline-flex;
          align-items: baseline;
        }
        .seciton-icon {
          line-height: 32rpx;
          .section-txt1 {
            display: inline-block;
            max-width: 160rpx !important;
            line-height: 32rpx;
            vertical-align: middle;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
        }
      }
    }
  }
  .doub-hd .nav-sear .cur,
  .nav-sear .cur .seciton-icon:before {
    color: $theme-color;
  }
  /* 优惠活动分类列表 */
  .tw-box {
    max-height: 540rpx;
    background-color: transparent !important;
  }
  .tw-box-con {
    font-size: 0;
    background-color: #eee;
  }
  .iscla-one {
    position: relative;
    max-height: 540rpx;
    min-height: 380rpx;
    overflow-y: scroll;
    display: inline-block;
    width: 30%;
    vertical-align: top;
    -webkit-overflow-scrolling: touch;
  }
  .iscla-tw {
    position: relative;
    max-height: 540rpx;
    min-height: 380rpx;
    overflow-y: scroll;
    display: inline-block;
    width: 70%;
    vertical-align: top;
    -webkit-overflow-scrolling: touch;
  }

  .iscla-one .menu-list,
  .iscla-tw .submenu {
    font-size: $h4-font-size;
    color: $black;
  }
  .iscla-one .menu-list .menu-item {
    position: relative;
    padding-left: 75rpx;
    padding-right: 30rpx;
    line-height: 88rpx;
    background-color: #eee;
    border-bottom: 1rpx #eee solid;
    @extend %ellipsis;
    &.cur {
      background-color: $block-bg-white;
      color: $theme-color;
    }
    &.cur:before {
      content: '';
      position: absolute;
      right: 6rpx;
      top: 30rpx;
      width: 12rpx;
      height: 28rpx;
      background-color: $theme-color;
      border-radius: 6rpx;
    }
  }

  .iscla-tw {
    position: absolute;
    top: 0;
    right: 0;
    height: 100%;
    .submenu {
      color: $gray-300;
      padding-left: 20rpx;
      position: absolute;
      top: 0;
      bottom: 0;
      background-color: $block-bg-white;
      width: 100%;
      height: 100%;
      .submenu-item {
        padding-left: 40rpx;
        padding-right: 40rpx;
        line-height: 88rpx;
        position: relative;
        @extend %ellipsis;
        &.cur {
          color: $theme-color;
        }
      }
    }
  }
  .searsub-list {
    .submenu-item {
      position: relative;
      line-height: 88rpx;
      border-bottom: 1rpx $border-gray-color solid;
      padding: 0 75rpx;
      font-size: $h3-font-size;
      color: $black;
      @extend %ellipsis;
    }
    .sort-item {
      position: relative;
      line-height: 88rpx;
      border-bottom: 1rpx #f0f0f0 solid;
      padding: 0 75rpx;
      font-size: $h4-font-size;
      color: $black;
      .cur,
      &.cur .des {
        color: $theme-color;
      }
    }
  }
  /* 优惠活动列表 */
  .imgtext_list {
    padding: 0 $padlr_normal;
    .item {
      margin-bottom: 32rpx;
      position: relative;
      overflow: hidden;
      .img {
        height: 340rpx;
        width: 100%;
        border-radius: 16rpx;
      }
      .tags {
        display: flex;
        position: absolute;
        left: 20rpx;
        top: 280rpx;
        &.top {
          left: auto;
          top: 20rpx;
          right: 20rpx;
        }
        &.nor {
          position: unset;
        }
        .item {
          margin-bottom: 0;
          background-image: linear-gradient(139deg, #ff9397 0%, #ffc397 100%);
          border-radius: 35rpx;
          padding: 8rpx 12rpx;
          font-size: 20rpx;
          color: #fff;
          margin: 0 20rpx 0 0;
          width: fit-content;
        }
      }
      .flag1 {
        position: absolute;
        top: 0;
        left: 0;
        padding: 10rpx 16rpx;
        border-radius: 16rpx 0 16rpx 0;
        background: $lg-btn-bg;
        color: $white;
      }
      .flag2 {
        position: absolute;
        top: 0;
        left: 0;
        padding: 10rpx 16rpx;
        border-radius: 16rpx 0 16rpx 0;
        background: $btn-bg;
        color: $white;
      }
      .flag3 {
        position: absolute;
        top: 0;
        left: 0;
        padding: 10rpx 16rpx;
        border-radius: 16rpx 0 16rpx 0;
        background: $gray-100;
        color: $white;
      }
      .shadowbox {
        position: absolute;
        bottom: 0;
        width: 100%;
        text-align: center;
        color: $white;
        padding: 16rpx 0;
        border-radius: 0 0 16rpx 16rpx;
        background: linear-gradient(to top, #000000a6, #00000000);
        .tit {
          margin-bottom: 16rpx;
          @extend %ellipsis;
        }
      }
    }
  }

  /* 往期回顾分割线 */
  .pastreview {
    height: 88rpx;
    line-height: 88rpx;
    text-align: center;
    color: $gray-300;
    position: relative;
    &:before,
    &:after {
      content: '';
      height: 1rpx;
      background-color: $bg-gray-color;
      position: absolute;
      top: 50%;
      width: 26%;
    }
    &:before {
      left: 48rpx;
    }
    &:after {
      right: 48rpx;
    }
  }
  /*活动优惠列表*/
  .pastreview + .shoplist {
    padding-top: 0;
  }
  .activeList_v2 .item,
  .activeList_v3 .item,
  .activeList_v4 .item {
    border-radius: 16rpx 16rpx 0 0;
    background: $block-bg-white;
  }

  .activeList_v2 .item .shadowbox,
  .activeList_v3 .item .shadowbox {
    text-align: left;
  }

  .activeList_v2 .item .shadowbox,
  .activeList_v3 .item .shadowbox,
  .activeList_v4 .item .shadowbox {
    position: static;
    padding: 24rpx 0;
    background: $block-bg-white;
    color: $black;
    border-radius: 0;
  }

  .activeList_v3 {
    font-size: 0;
    .item {
      display: inline-block;
      width: 49%;
      font-size: $h5-font-size;
      vertical-align: top;
      &:nth-child(even) {
        margin-left: 2%;
      }
      .img {
        height: 230rpx;
      }
    }
  }

  .activeList_v4 .item {
    .shadowbox {
      text-align: center;
      .infor {
        color: $theme-color;
      }
    }
  }
  /* 往期优惠列表 */
  .shoplist {
    padding-top: 32rpx;
    .s_item_wrap {
      position: relative;
      background-color: $block-bg-white;
      padding: 32rpx;
      &:not(:last-child):after {
        content: '';
        position: absolute;
        left: 32rpx;
        bottom: 0;
        right: 0;
        height: 1rpx;
        background-color: $bg-gray-color;
      }
    }
    .s_item {
      .pic {
        position: relative;
        margin-right: 28rpx;
        width: 200rpx;
        height: 200rpx;
        border: 1rpx $border-gray-color solid;
        border-radius: 16rpx;
        overflow: hidden;
        .img {
          width: 200rpx;
          height: 200rpx;
        }
      }
      .flag1 {
        position: absolute;
        top: 0;
        left: 0;
        padding: 10rpx 16rpx;
        border-radius: 16rpx 0 16rpx 0;
        background: $btn-bg;
        color: $white;
      }
      .flag2 {
        position: absolute;
        top: 0;
        left: 0;
        padding: 10rpx 16rpx;
        border-radius: 16rpx 0 16rpx 0;
        background: $lg-btn-bg;
        color: $white;
      }
      .flag3 {
        position: absolute;
        top: 0;
        left: 0;
        padding: 10rpx 16rpx;
        border-radius: 16rpx 0 16rpx 0;
        background: $gray-100;
        color: $white;
      }
    }
    .caption {
      position: relative;
      width: calc(100% - 228rpx);
      .shopname {
        margin-right: 20rpx;
        color: $black;
        @extend %ellipsis;
        display: inherit;
      }
      .infor {
        color: $gray-300;
        margin-bottom: 32rpx;
      }
      .tit {
        margin-bottom: 32rpx;
      }
      .tags {
        display: flex;
        margin-bottom: 20rpx;
        .item {
          background-image: linear-gradient(139deg, #ff9397 0%, #ffc397 100%);
          border-radius: 35rpx;
          padding: 8rpx 12rpx;
          font-size: 20rpx;
          color: #fff;
          margin-right: 20rpx;
        }
      }
      .state {
        color: $gray-300;
        display: flex;
        align-items: center;
        .state-time {
          flex: 1;
          min-width: 0;
          @extend %ellipsis;
        }
        .attenbtn {
          background: #faf6ee;
          color: $theme-color;
          border-radius: 32rpx;
          width: 140rpx;
          line-height: 56rpx;
          font-size: 24rpx;
          text-align: center;
          padding: 0;
        }
      }
    }
  }
</style>
