<template>
  <view class="page">
    <mc-head :title="pageTitle"></mc-head>
    <view class="couponindex all-scroll wrap_coupon_bg" :style="wrapStyle">
      <view scroll-y :style="'height:' + windowHeight + 'px;'">
        <!-- 头图 -->
        <view class="coupon-banner">
          <image v-if="bannerUrl" class="coupon-banner" :src="bannerUrl"></image>
          <mc-ani-rain :hasRain="false"></mc-ani-rain>
          <view class="coupon-records" @tap="gotoPage" :data-url="couponRecordsURL" v-if="type == 2">领取记录</view>
        </view>
        <!-- 选择日历 -->
        <view class="viewcal" v-if="type == 1">
          <view class="inner" :style="'background-image: url(' + calendarBgImg + ')'">
            <view class="ltouchbtn" @tap="openCalendar"></view>
            <view class="rtouchbtn" :data-url="myActivity" @tap="gotoPage"></view>
          </view>
        </view>
        <!-- 分类 -->
        <view v-if="cateData.FirstCategoryList.length > 0" :class="'index_grids ' + cateData.cateType + ' ' + cateData.className">
          <template v-for="(item, index) in cateData.FirstCategoryList">
            <template v-if="item.moreEvent">
              <view class="item" :key="index" :hidden="index + 1 >= cateData.maxLength" :data-idx="index" @tap="displayAllCateMenu">
                <image v-if="cateData.IsHasIcon" :class="'logopic' + (cateData.IsHasIcon ? ' ' + item.animtetype : '')" :src="item.TypeIconUrl"></image>
                <view class="font14 ellipsis">{{ item.Name }}</view>
              </view>
            </template>
            <template v-else>
              <view class="item" :key="index" :hidden="index + 1 >= cateData.maxLength" :data-url="item.hrefUrl" data-tap="gotoPage" @tap="tapProxy" data-eventarg="HuiClickHuiGroup" :data-iconname="item.Name">
                <image v-if="cateData.IsHasIcon" :class="'logopic' + (cateData.IsHasIcon ? ' ' + item.animtetype : '')" :src="item.TypeIconUrl"></image>
                <view class="font14 ellipsis">{{ item.Name }}</view>
              </view>
            </template>
          </template>
        </view>
        <!-- 推荐位 -->
        <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 24rpx 32rpx;background: #fff;'" :imgUrl="recommendData.Photo"></mc-featured>
        <!-- 当前数据列表 -->
        <template v-if="currentData.length > 0">
          <!-- 当前数据列表分类 -->
          <template v-if="listStyleType == 1">
            <view class="shoplist" :aclass="listStyleType">
              <view v-for="(item, index) in currentData" :key="index" class="s_item_wrap" :data-url="item.hrefUrl" data-tap="gotoPage" @tap="tapProxy" :data-eventarg="type == 1 ? 'ActivityClickActivity' : 'HuiClickHui'" :data-iconname="item.Name">
                <view class="s_item dis_flex">
                  <view class="pic">
                    <image class="img" :src="item.imgUrl"></image>
                    <text :class="item.tagClassName">{{ item.tagName }}</text>
                  </view>
                  <view class="caption box_flex">
                    <view class="tit">
                      <text class="shopname font16">{{ item.Name }}</text>
                    </view>
                    <view class="tags" v-if="item.ActLabels && item.ActLabels.length">
                      <view class="item" v-for="(label, idx) in item.ActLabels" :key="idx">{{ label }}</view>
                    </view>
                    <view class="infor">
                      <text class="txt">{{ item.SubTitle }}</text>
                    </view>
                    <view class="state">
                      <view class="state-time">{{ item.Time }}</view>
                      <view v-if="type == 2 && (item.Status == 1 || item.Status == 2)" class="attenbtn">立即领取</view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-else-if="listStyleType == 4 && type == 1">
            <view v-for="(item, index) in currentData" :key="index" class="activityList activeList_type4" :data-url="item.hrefUrl" data-tap="gotoPage" @tap="tapProxy" :data-eventarg="type == 1 ? 'ActivityClickActivity' : 'HuiClickHui'" :data-iconname="item.Name">
              <view class="actlist-item">
                <view class="actlist-item-box">
                  <view :class="'actlist-item-pic ' + item.tagClassName">
                    <image class="img" :src="item.imgUrl"></image>
                    <view :class="'tags ' + (listStyleType == 2 ? 'top' : '')" v-if="item.ActLabels && item.ActLabels.length">
                      <view class="item" v-for="(label, idx) in item.ActLabels" :key="idx">{{ label }}</view>
                    </view>
                  </view>
                  <view class="actlist-item-caption">
                    <view :class="'actlist-item-tit ellipsis ' + (item.Status == 1 || item.Status == 2 ? 'hasrightBtn' : '')" v-if="item.Name">{{ item.Name }}</view>
                    <view class="actlist-item-time" v-if="item.Time">{{ item.Time }}</view>
                    <view class="exhibit_box">
                      <view class="ebtn">{{ item.CategoryName ? item.CategoryName : '' }}</view>
                      <view class="fr" v-if="(item.Status == 1 || item.Status == 2) && (!item.IsHideSignCount || item.RemainingCount <= 0)">
                        <template v-if="item.IsNeedSignUp">
                          <view class="imgs" v-if="item.Avatars.length > 0">
                            <image v-for="(item, index2) in item.Avatars" :key="index2" :data-idx="index2" :src="item"></image>
                          </view>
                          <view class="lastnum">
                            {{ item.RemainingCount > 0 ? '余' : '' }}
                            <text class="fc_default">{{ item.RemainingCount > 0 ? item.RemainingCount : item.ExpireCount > 0 ? '报名已截止' : '已报满' }}</text>
                            {{ item.RemainingCount > 0 ? '人' : '' }}
                          </view>
                        </template>
                        <template v-else>
                          <text class="fc_default">名额不限</text>
                        </template>
                      </view>
                    </view>
                    <view class="attenbtn" v-if="type == 1 && (item.Status == 1 || item.Status == 2)">立即参与</view>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-else>
            <view :class="'imgtext_list ' + listClassName + ' mart10 ' + listStyleType">
              <view v-for="(item, index) in currentData" :key="index" class="item" :data-url="item.hrefUrl" data-tap="gotoPage" @tap="tapProxy" :data-eventarg="type == 1 ? 'ActivityClickActivity' : 'HuiClickHui'" :data-iconname="item.Name">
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
                  <view v-if="listStyleType != 6 && listStyleType != 2" class="f_color999 font14">
                    {{ item.Time }}
                  </view>
                  <view v-if="listStyleType == 2" class="f_colorfff font14">{{ item.Time }}</view>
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
              <view v-for="(item, index) in lastData" :key="index" class="s_item_wrap" :data-url="item.hrefUrl" data-tap="gotoPage" @tap="tapProxy" :data-eventarg="type == 1 ? 'ActivityClickActivity' : 'HuiClickHui'" :data-iconname="item.Name">
                <view class="s_item dis_flex">
                  <view class="pic">
                    <image class="img" :src="item.imgUrl"></image>
                    <text :class="item.tagClassName">{{ item.tagName }}</text>
                  </view>
                  <view class="caption box_flex">
                    <view class="tit">
                      <text class="shopname font16">{{ item.Name }}</text>
                    </view>
                    <view class="tags" v-if="item.ActLabels && item.ActLabels.length">
                      <view class="item" v-for="(label, idx) in item.ActLabels" :key="idx">{{ label }}</view>
                    </view>
                    <view class="infor">
                      <text class="txt">{{ item.SubTitle }}</text>
                    </view>
                    <view class="state">
                      <view class="state-time">{{ item.Time }}</view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-else>
            <view :class="'imgtext_list ' + listClassName">
              <view v-for="(item, index) in lastData" :key="index" class="item" :data-url="item.hrefUrl" data-tap="gotoPage" @tap="tapProxy" :data-eventarg="type == 1 ? 'ActivityClickActivity' : 'HuiClickHui'" :data-iconname="item.Name">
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
                  <view v-if="listStyleType == 6" class="infor">
                    <text class="txt">{{ item.SubTitle }}</text>
                  </view>
                  <view v-if="listStyleType != 6" class="f_color999 font14">{{ item.Time }}</view>
                </view>
              </view>
            </view>
          </template>
        </template>
        <template v-if="currentData.length <= 0 && lastData.length <= 0 && cateData.FirstCategoryList.length <= 0 && loaded">
          <view class="tit font16 nodata">暂无数据</view>
        </template>
        <!-- 加载中，加载完毕，暂无数据 -->
        <view v-if="hasLoadingText" class="loadnew white_bg">{{ loadText }}</view>
        <view v-if="hasNoDataText" class="nodata white_bg">暂无数据</view>
      </view>
    </view>
    <mc-popad current-area="" current-control="promotion" current-action="index" v-if="type == 1"></mc-popad>
    <mc-floatnavi-global :locateid="type == 1 ? 4 : 3"></mc-floatnavi-global>
    <mc-calendar id="canlender" ref="canlender" @select="getSelectData" @cancel="resetBoxStatus" :initActiveDays="true"></mc-calendar>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pageTitle: '',
        // 标题
        type: 1,
        // 页面类型：1:activity, 2:promotion
        bannerUrl: '',
        // 顶部图片URL
        cateData: {
          IsHasIcon: false,
          maxLength: 0,
          FirstCategoryList: [],
          className: '',
          cateType: '',
        },
        // 分类按钮数据
        hasCurrentData: true,
        // 正常优惠是否还可加载数据,
        hasShowLastData: true,
        // 是否展示往期活动优惠数据,
        loading: true,
        // 是否开启加载状态
        loadText: '',
        //加载提醒文案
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
        isopenDatePick: false,
        timeType: 0,
        myActivity: '',
        //我的活动
        recommendData: {
          Photo: '',
          ResUrl: '',
        },
        //推荐位
        calendarBgImg: 'https://i1.mallcoo.cn/sp_mall/79u1re3a-0f0c-44a4-9870-72fe0ce90d06.png',
        //活动日历背景图
        couponRecordsURL: '',
        hiddenFilterBox: false,
        hiddenMask: false,
        startDate: '',
        endDate: '',
        loaded: false,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.type = this.options.t || 1 //获取页面高度用于scroll分页加载
    },
    onShow: function () {
      this.myActivity = `v/marketing/activity/record/index`
      this.couponRecordsURL = `v/marketing/promotion/couponRecords`
      if (this.type == 2) {
        this.getRecommend()
      }
      this.getInitData()
      const tit = this.pageTitle
      if (!this.$common.isNullOrEmpty(tit)) {
        this.$common.setNavigationBarTitle({
          title: tit,
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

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
        if (this.loading) {
          this.getCurrentData()
        }
      },

      openCalendar() {
        if (!this.$common.isLogin()) {
          this.$common.goAuthPage({ url: this.pageUrl })
          return
        }
        this.hiddenFilterBox = true
        this.hiddenMask = true
        //this.selectComponent('#canlender').showCalendar()
        this.$refs.canlender.showCalendar()
      },

      //获取商场推荐位
      async getRecommend() {
        const self = this
        const postData = {
          MallID: this.$store.getters.mid,
          ModuleID: 7,
          moduleName: '优惠',
          subModuleName: '优惠列表',
          hasPrivateModule: true,
          RefID: '',
          SubModuleID: 71,
          photoWidth: 750,
          photoHeight: 200,
        }
        const res = await this.$axios({ url: `api/content/Recommend/GetRecommend`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const imgUrl = self.$common.formatImgUrl(res.d.Photo, 750, 200, 1, 100, '_raw')
          res.d.Photo = imgUrl

          if (self.$common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = ''
          }
          self.recommendData = res.d
        }
      },

      /**
       * 获取图片、分类数据、往期展示状态
       */
      async getInitData() {
        var that = this
        var postData = {
          MallID: this.$store.getters.mid,
          Type: that.type,
        }
        let calendarBgImg = this.calendarBgImg
        const res = await this.$axios({ url: `api/hui/Promotion/GetListIndex`, data: postData })
        if (res.m === 1) {
          that.loaded = true
          if (res != null && res.d != null) {
            const result = res.d
            const bannerUrl = that.$common.formatImgUrl(result.Photo, 750, 340)
            const len = result.FirstCategoryList.length
            const title = result.Title == null ? (that.type == 1 ? '活动列表' : '优惠列表') : result.Title

            if (!that.$common.isNullOrEmpty(result.CalendarBgImg)) {
              calendarBgImg = that.$common.formatImgUrl(result.CalendarBgImg, 686, 110)
            }

            if (result.IsHasIcon) {
              result.cateType = 'chart_ex'

              if (len < 5) {
                result.className = 'col' + len
              } else {
                result.className = 'col5'
              }
            } else {
              result.cateType = 'grid_ex'

              if (len <= 3) {
                result.className = 'col' + len
              } else if (len == 4) {
                result.className = 'col2'
              } else {
                result.className = 'col3'
              }
            }

            result.FirstCategoryList.forEach(function (item) {
              item.animtetype = 'atime' + parseInt(Math.random() * 9 + 1)
              item.TypeIconUrl = that.$common.formatImgUrl(item.TypeIcon, 80, 80, 1, 80, '_raw', 4)
              if (that.type == 1) {
                item.hrefUrl = `v/marketing/activity/list?cateID=${item.ID}&t=${that.type}&orderF=5&subCateID=-1&isNew=true`
              } else {
                item.hrefUrl = `v/marketing/promotion/list?cateID=${item.ID}&t=${that.type}&orderF=5&subCateID=-1&isNew=true`
              }
            })

            if (result.cateType == 'chart_ex') {
              //图文类chart_e
              if (len >= 6) {
                result.maxLength = 6 //最多显示5个,如果超过5个，则第5个为'更多'
                const obj = {
                  TypeIconUrl: 'https://i1.mallcoo.cn/sp_mall/75u6l509-7828-4404-bd24-3fa17f5d701c.png',
                  Name: '更多',
                  moreEvent: 'displayAllCateMenu',
                }
                result.FirstCategoryList.splice(4, 0, obj)
              }
            } else {
              //表格类 grid_ex
              if (len >= 7) {
                result.maxLength = 7 //最多显示6个,如果超过6个，则第6个为'更多'
                const obj = {
                  Name: '更多',
                  moreEvent: 'displayAllCateMenu',
                }
                result.FirstCategoryList.splice(5, 0, obj)
              }
            }
            if (this.$common.isNullOrEmpty(that.pageTitle)) {
              this.$common.setNavigationBarTitle({
                title: title,
              })
            }
            that.pageTitle = title
            // 动态设置分享数据
            this.shareData = Object.assign({}, this.shareData, {
              title: that.pageTitle,
            })
            that.bannerUrl = bannerUrl
            that.calendarBgImg = calendarBgImg
            that.cateData = result
            that.hasShowLastData = result.IsLookBackShow //是否展示往期数据
            that.getCurrentData() //获取正常活动优惠列表数据
          }
        } else {
          that.loaded = true
        }
      },

      /**
       * 展开全部分类
       */
      displayAllCateMenu: function (e) {
        var i = e.currentTarget.dataset.idx
        this.cateData.maxLength = this.cateData.FirstCategoryList.length
        this.cateData.FirstCategoryList.splice(i, 1)
      },

      /**
       * 获取当前正常活动优惠数据
       */
      async getCurrentData() {
        var that = this
        var postData = {
          MallID: this.$store.getters.mid,
          Type: that.type,
          pageIndex: that.pageIndex,
          pageSize: that.pageSize,
          dataType: 0,
          orderField: 1,
        }
        const timeType = this.timeType

        if (timeType == 6) {
          postData.timeType = timeType
          postData.StartDate = this.startDate
          postData.EndDate = this.endDate
        }

        if (!that.hasCurrentData) {
          that.getLastData()
          return false
        }
        that.loading = false
        const res = await this.$axios({ url: `api/hui/Promotion/GetProIndexList`, data: postData })
        if (res.m === 1) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            const result = res.d.PromotionModelList //数据

            const type = res.d.PromotionDisplayStyle //列表类型

            const displayClassName = that.typeToClassName(type)
            const list = that.currentData.concat(that.formatResultData(result, type))

            if (result.length < that.pageSize) {
              that.loading = false
              that.loadText = '以上为全部'
              that.hasCurrentData = false // 需要加载往期数据

              if (that.hasShowLastData) {
                that.loading = true
                that.loadText = '正在加载中'
              }
            } else {
              that.loading = true
              that.loadText = '正在加载中'
            }

            if (that.hasCurrentData) {
              that.pageIndex = ++that.pageIndex
            } else {
              that.pageIndex = 1

              if (that.hasShowLastData) {
                that.getCurrentData()
              }
            }
            that.listStyleType = type
            that.listClassName = displayClassName
            that.currentData = list
          } else {
            that.hasCurrentData = false //需要展示往期数据

            if (that.hasShowLastData) {
              that.getCurrentData()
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
        var that = this
        var postData = {
          MallID: this.$store.getters.mid,
          Type: that.type,
          pageIndex: that.pageIndex,
          pageSize: that.pageSize,
          dataType: 1,
          orderField: 5,
        }
        const timeType = this.timeType

        if (timeType == 6) {
          postData.timeType = timeType
          postData.StartDate = this.startDate
          postData.EndDate = this.endDate
        }
        that.loading = false
        const res = await this.$axios({ url: `api/hui/Promotion/GetProIndexList`, data: postData })
        if (res.m === 1) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            const result = res.d.PromotionModelList //数据

            that.listStyleType = res.d.PromotionDisplayStyle //列表类型
            that.listClassName = that.typeToClassName(that.listStyleType)
            that.lastData = that.lastData.concat(that.formatResultData(result, that.listStyleType))
            that.pageIndex = ++that.pageIndex
            that.loading = !(result.length < that.pageSize)
            that.loadText = result.length < that.pageSize ? '以上为全部' : '正在加载中'
          } else {
            that.hasNoDataText = false
            that.hasLoadingText = !!that.currentData.length
            that.loadText = that.currentData.length ? '以上为全部' : ''
          }
        }
      },

      /**
       * typeToClassName
       */
      typeToClassName: function (type) {
        var className

        switch (type) {
          case 3:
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
        const that = this
        result.forEach(function (item) {
          // 调整跳转链接
          if (that.type == 1) {
            if (item.Version == 2) {
              item.hrefUrl = `v/marketing/activity/detail?id=${item.ID}`
            } else {
              item.hrefUrl = `${that.$store.getters.domain}a/hui/${that.$store.getters.mid}/activity/detail?id=${item.ID}`
            }
          } else {
            item.hrefUrl = `v/marketing/promotion/detail?id=${item.ID}`
          }

          if (item.Avatars && item.Avatars.length > 0) {
            for (var n in item.Avatars) {
              if (that.$common.isNullOrEmpty(item.Avatars[n])) {
                item.Avatars[n] = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
              } else {
                if (item.Avatars[n].indexOf('http') == -1) {
                  item.Avatars[n] = that.$common.formatImgUrl(item.Avatars[n], 32, 32, 1, 80)
                }
              }
            }
          } //状态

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

      getSelectData(e) {
        const hasDate = !!e.detail.date
        const date = hasDate ? this.$common.dateFormat(e.detail.date, 'yyyy-MM-dd') : ''
        this.startDate = hasDate ? date + ' 00:00:00' : ''
        this.endDate = hasDate ? date + ' 23:59:59' : ''
        this.timeType = hasDate ? 6 : 0
        this.currentData = []
        this.lastData = []
        this.pageIndex = 1
        this.hasCurrentData = true
        this.getCurrentData()
      },

      //取消/清空日期筛选，恢复全部列表
      resetBoxStatus() {
        this.timeType = 0
        this.startDate = ''
        this.endDate = ''
        this.currentData = []
        this.lastData = []
        this.pageIndex = 1
        this.hasCurrentData = true
        this.getCurrentData()
      },

      /**
       * 页面相关事件处理函数--监听用户下拉动作
       */
      onPullDownRefresh: function () {
        uni.stopPullDownRefresh()
        this.currentData = []
        this.lastData = []
        this.pageIndex = 1
        this.hasCurrentData = true
        if (this.type == 2) {
          this.getRecommend()
        }
        this.getInitData()
      },

      onShareTimeline: function () {
        return {
          title: this.pageTitle,
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-color: $white;
  }
  .page {
    //position: fixed;
    background-color: $white;
  }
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
  .viewcal {
    padding: 0 30rpx;
    .inner {
      display: block;
      width: 686rpx;
      height: 110rpx;
      margin: 0 auto;
      background-repeat: no-repeat;
      background-size: 100% auto;
    }
    .ltouchbtn {
      display: inline-block;
      width: 430rpx;
      height: 110rpx;
    }
    .rtouchbtn {
      display: inline-block;
      width: 256rpx;
      height: 110rpx;
    }
  }
  .index_grids {
    background-color: $block-bg-white;
    overflow: hidden;
    .item {
      float: left;
      text-align: center;
    }
  }
  .chart_ex.col1 .item {
    width: 686rpx;
  }
  .chart_ex.col2 .item {
    width: 351rpx;
  }
  .chart_ex.col3 .item {
    width: 228.666rpx;
  }
  .chart_ex.col4 .item {
    width: 167.5rpx;
  }
  .chart_ex.col5 .item {
    width: 130.8rpx;
  }
  .grid_ex.col1 .item {
    width: 686rpx;
  }
  .grid_ex.col2 .item {
    width: 335rpx;
  }
  .grid_ex.col3 .item {
    width: 218rpx;
  }
  .grid_ex.col4 .item {
    width: 159.5rpx;
  }
  .col1 .item:nth-child(n) {
    margin-right: 0;
  }
  .col2 .item:nth-child(2n) {
    margin-right: 0;
  }
  .col3 .item:nth-child(3n) {
    margin-right: 0;
  }
  .col4 .item:nth-child(4n) {
    margin-right: 0;
  }
  .col5 .item:nth-child(5n) {
    margin-right: 0;
  }
  .chart_ex {
    padding: 32rpx 16rpx 0;
    .item {
      margin-bottom: 32rpx;
      margin-right: 16rpx;
      color: $gray-500;
      .logopic {
        width: 80rpx;
        height: 80rpx;
        margin: 0 auto 16rpx;
        border-radius: 100%;
      }
    }
  }
  .grid_ex {
    padding: 32rpx 32rpx 0;
    .item {
      margin-bottom: 32rpx;
      margin-right: 16rpx;
      background: $btn-bg;
      border-radius: 64rpx;
      padding: 24rpx 20rpx;
      color: $white;
      box-shadow: 0px 8px 10px 0px #f9edd1;
    }
  }
  /* 优惠活动列表 */
  .imgtext_list {
    padding: 1rpx $padlr_normal $padlr_normal;
    background: $white;
    .item {
      margin-top: 32rpx;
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
          margin-top: 0;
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
    background: $white;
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

  .activityList {
    padding: 0 32rpx;
    .actlist-item {
      margin: 32rpx 0;
      .actlist-item-box {
        .actlist-item-pic::after {
          display: block;
          width: 130rpx;
          height: 48rpx;
          text-align: center;
          line-height: 48rpx;
          position: absolute;
          top: 0;
          left: 0;
          color: $white;
          border-radius: 16rpx 0 16rpx 0;
        }
        .flag1::after {
          content: '即将开始';
          background-image: $lg-btn-bg;
        }
        .flag2::after {
          content: '进行中';
          background-image: $btn-bg;
        }
        .flag3::after {
          content: '已经结束';
          background: $gray-200;
        }
      }
    }
    /* 大图列表图文分开activeList_type4 */
    &.activeList_type4 {
      .actlist-item {
        width: 100%;
        .actlist-item-box {
          width: 100%;
          .actlist-item-pic {
            width: 100%;
            position: relative;
            .img {
              width: 100%;
              height: 310rpx;
              border-radius: 16rpx;
            }
            .tags {
              display: flex;
              position: absolute;
              left: 20rpx;
              bottom: 20rpx;
              .item {
                background-image: linear-gradient(139deg, #ff9397 0%, #ffc397 100%);
                border-radius: 35rpx;
                padding: 8rpx 12rpx;
                font-size: 20rpx;
                color: #fff;
                margin-right: 20rpx;
              }
            }
          }
          .actlist-item-caption {
            position: relative;
            .actlist-item-tit {
              font-size: $h3-font-size;
              padding: 24rpx 0 16rpx;
              &.hasrightBtn {
                width: 540rpx;
              }
            }
            .actlist-item-infor {
              font-size: $h5-font-size;
              color: $gray-300;
              margin-bottom: 5rpx;
            }
            .actlist-item-time {
              font-size: $h5-font-size;
              color: $gray-300;
            }
          }
        }
        .exhibit_box {
          display: flex;
          justify-content: space-between;
          margin-top: 12rpx;
          .ebtn {
            background-color: #eee;
            border-radius: 10rpx;
            font-size: 22rpx;
            color: $gray-500;
            height: 40rpx;
            line-height: 40rpx;
            padding: 0 16rpx;
            text-align: center;
          }
          .imgs {
            display: inline-block;
            image {
              display: inline-block;
              width: 32rpx;
              height: 32rpx;
              background: $gray-200;
              border-radius: 100%;
              border: 1rpx $block-bg-white solid;
              margin-left: -10rpx;
            }
          }
          .lastnum {
            display: inline-block;
            margin-left: 14rpx;
          }
        }
        .attenbtn {
          background: #faf6ee;
          color: $theme-color;
          border-radius: 32rpx;
          width: 140rpx;
          line-height: 56rpx;
          font-size: 24rpx;
          text-align: center;
          position: absolute;
          right: 0;
          top: 32rpx;
        }
      }
    }
  }
  .white_bg {
    background: $white;
  }
</style>
