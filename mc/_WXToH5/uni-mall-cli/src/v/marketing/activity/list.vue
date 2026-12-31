<template>
  <view class="page" :style="'position:' + (hiddenMask ? 'static' : 'fixed') + ';width:100%'">
    <mc-head title="活动列表"></mc-head>
    <view class="activityindex all-scroll" :style="'padding-top:' + navigationBarHeight + 'px;'">
      <view scroll-y :style="'height:' + windowHeight + 'px;'">
        <!--活动筛选-->
        <view class="hd_nav three-hd">
          <view class="nav-sear nav-sec">
            <view v-for="(item, index) in navBarData" :key="index" :class="'section font14 ' + (item.selected ? 'cur' : '')" :data-tapname="item.eventName" :data-type="item.type" @tap="selectedNavMenu">
              <view class="section-layout">
                <view :class="item.iconName + ' seciton-icon'"></view>
                <text class="section-txt">{{ item.title }}</text>
              </view>
            </view>
          </view>
        </view>

        <!-- 遮罩 -->
        <view class="searbox_mask" @tap="resetBoxStatus" @touchmove.stop.prevent="preventTouchMove" :hidden="hiddenMask" disable-scroll="true"></view>

        <!-- 全部分类 -->
        <view class="sear_showbox show-box" :hidden="hiddenCateBox" id="showbox_0">
          <view class="tw-box-con">
            <view class="iscla-one">
              <scroll-view scroll-y style="height: 100%; background-color: #fff" :scroll-top="scrollTop" @touchmove.stop.prevent="preventTouchMove">
                <!-- 一级分类 -->
                <view class="menu-list">
                  <view v-for="(item, index) in firstCateData" :key="index" :class="'menu-item ' + (item.selected ? 'cur' : '')" @tap="selectedFirstCateMenu" :data-key="item.ID" :data-name="item.Name">
                    {{ item.Name }}
                  </view>
                </view>
              </scroll-view>
            </view>
            <view class="iscla-tw">
              <scroll-view scroll-y style="height: 100%; background-color: #fff" :scroll-top="scrollTop" @touchmove.stop.prevent="preventTouchMove">
                <!-- 二级分类 -->
                <view class="submenu">
                  <view v-for="(item, index) in secondCateData" :key="index" :class="'submenu-item ' + (item.selected ? 'cur' : '')" @tap="selectedSecondCateMenu" :data-key="item.ID" :data-parent="item.ParentID" :data-name="item.Name">
                    {{ item.Name }}
                  </view>
                </view>
              </scroll-view>
            </view>
          </view>
        </view>

        <!-- 筛选 -->
        <view class="sear_showbox show-box" :hidden="hiddenFilterBox" id="showbox_0">
          <view class="tw-box-con">
            <view class="iscla-one">
              <scroll-view scroll-y style="height: 100%" :scroll-top="scrollTop" @touchmove.stop.prevent="preventTouchMove">
                <!-- 一级分类 -->
                <view class="menu-list" style="background-color: #fff">
                  <view v-for="(item, index) in firstFilterData" :key="index" :class="'menu-item ' + (item.selected ? 'cur' : '')" @tap="selectedFirstFilterMenu" :data-key="item.ID" :data-name="item.Name">
                    {{ item.Name }}
                  </view>
                </view>
              </scroll-view>
            </view>
            <view class="iscla-tw">
              <scroll-view scroll-y style="height: 100%; background-color: #fff; max-height: 540rpx" :scroll-top="scrollTop" @touchmove.stop.prevent="preventTouchMove">
                <!-- 二级分类 -->
                <view class="submenu">
                  <view
                    v-for="(item, index) in secondFilterData"
                    :key="index"
                    :class="'submenu-item ' + (item.selected ? 'cur' : '')"
                    @tap="selectedSecondFilterMenu"
                    :data-key="item.ID"
                    :data-time="item.TimeType"
                    :data-sign="item.UpdateIsNeedSign"
                    :data-name="item.Name"
                  >
                    {{ item.Name }}
                  </view>
                </view>
              </scroll-view>
            </view>
          </view>
        </view>

        <!-- 排序 -->
        <scroll-view scroll-y :scroll-top="scrollTop" class="sear_showbox show-box" :hidden="hiddenSortBox" v-if="!hiddenSortBox" id="showbox_1" @touchmove.stop.prevent="preventTouchMove">
          <view class="searsub-list" id="thelistSort">
            <template v-if="sortData.length > 0">
              <view v-for="(item, index) in sortData" :key="index" @tap="selectedSortMenu" :data-name="item.Name" :data-sort="item.UpdateOrderField" :class="'sort-item ' + (item.selected ? 'cur' : '')">{{ item.Name }}</view>
            </template>
          </view>
        </scroll-view>

        <!--头图-->
        <image v-if="bannerUrl" class="activity-banner" :src="bannerUrl"></image>

        <!--选择日历-->
        <view class="viewcal">
          <view class="inner" :style="'background-image: url(' + calendarBgImg + ')'">
            <view class="ltouchbtn" @tap="openCalendar"></view>
            <view class="rtouchbtn" :data-url="myActivity" @tap="gotoPage"></view>
          </view>
        </view>
        <!--活动分类-->
        <!-- <view wx:if="{{activData.length>0}}" class="index_grids">
            <template wx:for="{{activData}}" wx:key="{{index}}">
                <view class="item" data-idx="{{index}}">
                    <image class="logopic" src="{{item.TypeIconUrl}}"></image>
                    <text class="font12 ellipsis">{{item.Name}}</text>
                </view>
            </template>
        </view>  -->
        <template data-type="template" data-is="activListItemCCode" data-attr="data:activityListJson">
          <!-- 活动列表 -->
          <!-- 图文左右activeList_type1 文字在图片上activeList_type2 没有文字activeList_type3 大图列表图文分开activeList_type4 双列图文分开activeList_type5 大图列表图文分开居中activeList_type6-->
          <!-- 即将开始flag1 进行中flag2 已经结束flag3 -->
          <template v-if="activityListJson.PromotionDisplayStyle == 1 && activityListJson.PromotionModelList.length > 0">
            <view class="activityList activeList_type1">
              <view v-for="(item, index) in activityListJson.PromotionModelList" :key="index" class="actlist-item">
                <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                  <view :class="'actlist-item-pic ' + item.flag">
                    <image class="img" :src="item.Photo"></image>
                  </view>
                  <view class="actlist-item-caption">
                    <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                    <view class="actlist-item-infor" v-if="item.SubTitle">{{ item.SubTitle }}</view>
                    <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-if="activityListJson.PromotionDisplayStyle == 2 && activityListJson.PromotionModelList.length > 0">
            <view class="activityList activeList_type2">
              <view v-for="(item, index) in activityListJson.PromotionModelList" :key="index" class="actlist-item">
                <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                  <view :class="'actlist-item-pic ' + item.flag">
                    <image class="img" :src="item.Photo"></image>
                  </view>
                  <view class="actlist-item-caption">
                    <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                    <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-if="activityListJson.PromotionDisplayStyle == 3 && activityListJson.PromotionModelList.length > 0">
            <view class="activityList activeList_type3">
              <view v-for="(item, index) in activityListJson.PromotionModelList" :key="index" class="actlist-item">
                <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                  <view :class="'actlist-item-pic ' + item.flag">
                    <image class="img" :src="item.Photo"></image>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-if="activityListJson.PromotionDisplayStyle == 4 && activityListJson.PromotionModelList.length > 0">
            <view class="activityList activeList_type4">
              <view v-for="(item, index) in activityListJson.PromotionModelList" :key="index" class="actlist-item">
                <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                  <view :class="'actlist-item-pic ' + item.flag">
                    <image class="img" :src="item.Photo"></image>
                  </view>
                  <view class="actlist-item-caption">
                    <view class="actlist-item-tit" style="width: 90%" v-if="item.Name">{{ item.Name }}</view>
                    <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                    <view class="exhibit_box">
                      <view class="ebtn">{{ item.CategoryName ? item.CategoryName : '' }}</view>
                      <view class="fr" v-if="(item.Status == 1 || item.Status == 2) && (!item.IsHideSignCount || item.RemainingCount <= 0)">
                        <template v-if="item.IsNeedSignUp">
                          <view class="imgs" v-if="item.Avatars.length > 0">
                            <image v-for="(item, index2) in item.Avatars" :key="index2" :src="item"></image>
                          </view>
                          <view class="lastnum"
                            >{{ item.RemainingCount > 0 ? '余' : '' }} <text class="fc_default">{{ item.RemainingCount > 0 ? item.RemainingCount : item.ExpireCount > 0 ? '报名已截止' : '已报满' }}</text
                            >{{ item.RemainingCount > 0 ? '人' : '' }}
                          </view>
                        </template>
                        <template v-else>
                          <text class="fc_default">名额不限</text>
                        </template>
                      </view>
                    </view>
                    <view class="attenbtn" v-if="item.Status == 1 || item.Status == 2">立即参与</view>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-if="activityListJson.PromotionDisplayStyle == 5 && activityListJson.PromotionModelList.length > 0">
            <view class="activityList activeList_type5">
              <view v-for="(item, index) in activityListJson.PromotionModelList" :key="index" class="actlist-item">
                <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                  <view :class="'actlist-item-pic ' + item.flag">
                    <image class="img" :src="item.Photo"></image>
                  </view>
                  <view class="actlist-item-caption">
                    <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                    <view class="actlist-item-infor" v-if="item.SubTitle">{{ item.SubTitle }}</view>
                    <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-if="activityListJson.PromotionDisplayStyle == 6 && activityListJson.PromotionModelList.length > 0">
            <view class="activityList activeList_type6">
              <view v-for="(item, index) in activityListJson.PromotionModelList" :key="index" class="actlist-item">
                <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                  <view :class="'actlist-item-pic ' + item.flag">
                    <image class="img" :src="item.Photo"></image>
                  </view>
                  <view class="actlist-item-caption">
                    <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                    <view class="actlist-item-infor">{{ item.SubTitle }}</view>
                  </view>
                </view>
              </view>
            </view>
          </template>
        </template>
        <!-- 往期数据列表 -->
        <template v-if="activOldListJson.PromotionModelList.length > 0">
          <!-- 往期回顾分割线 -->
          <view class="pastreview font16">往期回顾 </view>
          <template data-type="template" data-is="activListItemCCode" data-attr="data:activOldListJson">
            <!-- 活动列表 -->
            <!-- 图文左右activeList_type1 文字在图片上activeList_type2 没有文字activeList_type3 大图列表图文分开activeList_type4 双列图文分开activeList_type5 大图列表图文分开居中activeList_type6-->
            <!-- 即将开始flag1 进行中flag2 已经结束flag3 -->
            <template v-if="activOldListJson.PromotionDisplayStyle == 1 && activOldListJson.PromotionModelList.length > 0">
              <view class="activityList activeList_type1">
                <view v-for="(item, index) in activOldListJson.PromotionModelList" :key="index" class="actlist-item">
                  <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                    <view :class="'actlist-item-pic ' + item.flag">
                      <image class="img" :src="item.Photo"></image>
                    </view>
                    <view class="actlist-item-caption">
                      <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                      <view class="actlist-item-infor" v-if="item.SubTitle">{{ item.SubTitle }}</view>
                      <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                    </view>
                  </view>
                </view>
              </view>
            </template>
            <template v-if="activOldListJson.PromotionDisplayStyle == 2 && activOldListJson.PromotionModelList.length > 0">
              <view class="activityList activeList_type2">
                <view v-for="(item, index) in activOldListJson.PromotionModelList" :key="index" class="actlist-item">
                  <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                    <view :class="'actlist-item-pic ' + item.flag">
                      <image class="img" :src="item.Photo"></image>
                    </view>
                    <view class="actlist-item-caption">
                      <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                      <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                    </view>
                  </view>
                </view>
              </view>
            </template>
            <template v-if="activOldListJson.PromotionDisplayStyle == 3 && activOldListJson.PromotionModelList.length > 0">
              <view class="activityList activeList_type3">
                <view v-for="(item, index) in activOldListJson.PromotionModelList" :key="index" class="actlist-item">
                  <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                    <view :class="'actlist-item-pic ' + item.flag">
                      <image class="img" :src="item.Photo"></image>
                    </view>
                  </view>
                </view>
              </view>
            </template>
            <template v-if="activOldListJson.PromotionDisplayStyle == 4 && activOldListJson.PromotionModelList.length > 0">
              <view class="activityList activeList_type4">
                <view v-for="(item, index) in activOldListJson.PromotionModelList" :key="index" class="actlist-item">
                  <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                    <view :class="'actlist-item-pic ' + item.flag">
                      <image class="img" :src="item.Photo"></image>
                    </view>
                    <view class="actlist-item-caption">
                      <view class="actlist-item-tit" style="width: 90%" v-if="item.Name">{{ item.Name }}</view>
                      <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                      <view class="exhibit_box">
                        <view class="ebtn">{{ item.CategoryName ? item.CategoryName : '' }}</view>
                        <view class="fr" v-if="item.IsNeedSignUp && (item.Status == 1 || item.Status == 2)">
                          <view class="imgs" v-if="item.Avatars.length > 0">
                            <image v-for="(item, index2) in item.Avatars" :key="index2" :src="item"></image>
                          </view>
                          <view class="lastnum"
                            >{{ item.RemainingCount > 0 ? '余' : '' }} <text class="fc_default">{{ item.RemainingCount > 0 ? item.RemainingCount : '已报满' }}</text
                            >{{ item.RemainingCount > 0 ? '人' : '' }}
                          </view>
                        </view>
                      </view>
                      <view class="attenbtn" v-if="item.Status == 1 || item.Status == 2">立即参与</view>
                    </view>
                  </view>
                </view>
              </view>
            </template>
            <template v-if="activOldListJson.PromotionDisplayStyle == 5 && activOldListJson.PromotionModelList.length > 0">
              <view class="activityList activeList_type5">
                <view v-for="(item, index) in activOldListJson.PromotionModelList" :key="index" class="actlist-item">
                  <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                    <view :class="'actlist-item-pic ' + item.flag">
                      <image class="img" :src="item.Photo"></image>
                    </view>
                    <view class="actlist-item-caption">
                      <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                      <view class="actlist-item-infor" v-if="item.SubTitle">{{ item.SubTitle }}</view>
                      <view class="actlist-item-time" v-if="item.captiontime">{{ item.captiontime }}</view>
                    </view>
                  </view>
                </view>
              </view>
            </template>
            <template v-if="activOldListJson.PromotionDisplayStyle == 6 && activOldListJson.PromotionModelList.length > 0">
              <view class="activityList activeList_type6">
                <view v-for="(item, index) in activOldListJson.PromotionModelList" :key="index" class="actlist-item">
                  <view class="actlist-item-box" :data-url="item.href" @tap="gotoPage">
                    <view :class="'actlist-item-pic ' + item.flag">
                      <image class="img" :src="item.Photo"></image>
                    </view>
                    <view class="actlist-item-caption">
                      <view class="actlist-item-tit" v-if="item.Name">{{ item.Name }}</view>
                      <view class="actlist-item-infor">{{ item.SubTitle }}</view>
                    </view>
                  </view>
                </view>
              </view>
            </template>
          </template>
        </template>
        <!-- 加载中，加载完毕，暂无数据 -->
        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
        <view v-if="hasNoDataText" class="datanone" style="height: calc(100% - 88rpx); background: #f4f4f4">
          <view class="inner" style="top: 30%">
            <image src="https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/no-data.png"></image>
            <view class="state font16">空空如也哦...</view>
          </view>
        </view>
      </view>
    </view>
    <mc-calendar id="canlender" ref="canlender" @select="getSelectData" @cancel="resetBoxStatus" :initActiveDays="true"></mc-calendar>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        bannerUrl: '',
        // 顶部图片URL
        loading: false,
        //加载状态
        activityListJson: {
          PromotionDisplayStyle: 1,
          //列表风格
          PromotionModelList: [], //列表数据
        },
        //活动列表
        activOldListJson: {
          PromotionDisplayStyle: 1,
          //列表风格
          PromotionModelList: [], //列表数据
        },
        //往期回顾列列表
        activData: [],
        //分类按钮数据
        filterData: [],
        //活动筛选数据
        navBarData: [],
        //活动大分类数据
        hiddenCateBox: true,
        //是否隐藏活动分类弹窗框
        hiddenFilterBox: true,
        //是否隐藏筛选弹窗框
        hiddenSortBox: true,
        //是否隐藏排序弹窗框
        hiddenMask: true,
        //是否隐藏遮罩层
        pageIndex: 0,
        //正常页数
        pageSize: 10,
        //数量
        loadText: '',
        //加载提醒文案
        hasLoadingText: true,
        //显示加载提示文案
        hasNoDataText: false,
        //显示无数据文案
        isOver: false,
        //是否结束加载数据（正常）
        isOldOver: false,
        //是否结束加载数据（往期回顾）
        isLookBackShow: true,
        //是否需要展示往期优惠列表（true：展示）
        sortData: [],
        // 默认排序数据
        firstCateData: [],
        // 活动左侧数据
        secondCateData: [],
        // 活动右侧数据
        firstFilterData: [],
        // 筛选左侧数据
        secondFilterData: [],
        // 筛选右侧数据
        isopenDatePick: false,
        localData: {
          //一级分类ID
          oneID: -1,
          //二级分类ID
          twoID: -1,
          //活动时间：0：全部时间 1：今天 2：明天 3：后台 4：本周六 5：本周日
          timeType: 0,
          //是否需要报名 null：不限制 true:需要 false：不需要
          isNeedSign: null,
          //排序 1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;
          orderField: 1,
        },
        timeType: 0,
        myActivity: '',
        //我的活动
        calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png', //活动日历背景图
        scrollTop: '',
        startDate: '',
        endDate: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.shareData.title = '活动'
      this.localData.oneID = this.options.cateID || -1
      this.localData.twoID = this.options.subCateID || -1
      this.navBarData = [
        {
          type: 'allactive',
          title: '全部活动',
          defaultTitle: '全部活动',
          iconName: 'uiconfont uicon-Group',
          eventName: 'getActivData',
          selected: false,
        },
        {
          type: 'filter',
          title: '筛选',
          defaultTitle: '筛选',
          iconName: 'uiconfont uicon-filter',
          eventName: 'getFilterData',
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
      this.myActivity = `v/marketing/activity/record/index` // 获取分类数据

      this.getInitData() // 获取分类数据

      this.getActivList(true) //获取页面高度用于scroll分页加载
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
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      /**
       * 获取分类数据
       */
      async getInitData() {
        const oneID = this.localData.oneID
        const that = this
        const res = await this.$axios({ url: `api/hui/Promotion/GetCategoryListAll?type=1&mallID=${this.$store.getters.mid}`, data: {} })
        if (res.m === 1) {
          const result = res.d
          let isLookBackShow = false
          const firstResult = []
          const secondResult = []

          for (var i in result) {
            result[i].selected = false
            isLookBackShow = result[i].IsLookBackShow

            if (oneID != -1) {
              if (result[i].ID == oneID) {
                result[i].selected = true
                that.navBarData[0].title = result[i].Name
                that.navBarData[0].selected = true
              }
            } else {
              if (result[i].ID == -2) {
                result[i].selected = true
              }
            }

            if (result[i].ParentID == -1) {
              firstResult.push(result[i])
            }
          }

          if (oneID != -1) {
            const json = {
              ID: -1,
              Name: '全部',
              ParentID: oneID,
              TypeIcon: '',
              Rank: 0,
              IsLookBackShow: true,
              selected: true,
            }
            result.splice(1, 0, json)

            for (const i in result) {
              if (result[i].ParentID == oneID) {
                var data = result[i]
                secondResult.push(data)
              }
            }
          }
          that.isLookBackShow = isLookBackShow
          that.activData = result
          that.firstCateData = firstResult
          that.secondCateData = secondResult
          that.scrollTop = 0
          that.initFilterData()
          that.initSortData()
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      /**
       * 获取活动列表数据
       */
      async getActivList(isFirst) {
        const that = this
        const isOldOver = this.isOldOver
        const isLookBackShow = this.isLookBackShow
        const isOver = this.isOver

        if (isOldOver) {
          return
        } //往期活动加载完

        if (isLookBackShow && isOver && !isOldOver) {
          // 需加载往期 + 有效期活动数据加载完 + 往期未加载完
          this.pageIndex++
          this.loading = true
          this.hasNoDataText = false
          this.hasLoadingText = true
          this.loadText = '正在加载中...'
          this.getActivOldList(isFirst)
        }

        if (isOver) {
          return
        } ////有效期数据加载完

        this.pageIndex++
        this.loading = true
        this.hasNoDataText = false
        this.hasLoadingText = true
        this.loadText = '正在加载中...'
        const postData = {}
        postData.MallID = this.$store.getters.mid
        postData.Type = 1
        postData.shopID = null
        postData.CategoryID = this.localData.oneID
        postData.SubCategoryID = this.localData.twoID == 0 ? null : this.localData.twoID
        postData.pageIndex = this.pageIndex
        postData.pageSize = this.pageSize
        postData.orderField = this.localData.orderField
        postData.timeType = this.localData.timeType
        postData.isNeedSign = this.localData.isNeedSign
        postData.dataType = 0

        if (this.localData.timeType == 6) {
          postData.StartDate = this.startDate
          postData.EndDate = this.endDate
        }

        //let calendarBgImg = this.calendarBgImg
        const res = await this.$axios({ url: `api/hui/Promotion/GetList`, data: postData })
        if (res.m === 1) {
          const result = res.d
          const promotionDisplayStyle = result.PromotionDisplayStyle
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          const activityListJson = that.activityListJson

          if (!that.$common.isNullOrEmpty(result.CalendarBgImg)) {
            that.calendarBgImg = that.$common.formatImgUrl(result.CalendarBgImg, 686, 110)
          }

          if (isFirst) {
            activityListJson.PromotionModelList = []
          }

          activityListJson.PromotionDisplayStyle = result.PromotionDisplayStyle

          if (proList.length == 0 && activityListJson.PromotionModelList.length == 0) {
            if (!isLookBackShow) {
              that.hasNoDataText = true
              that.hasLoadingText = false
              return
            }
          }

          if (proList && proList.length > 0) {
            for (var i in proList) {
              const version = proList[i].Version

              if (version == 2) {
                proList[i].href = `v/marketing/activity/detail?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.$store.getters.domain}a/hui/${that.$store.getters.mid}/activity/detail?id=${proList[i].ID}`
              }

              if (promotionDisplayStyle == 1) {
                proList[i].Photo = that.$common.formatImgUrl(proList[i].Photo, 176, 176, 1, 100, '_raw')
              } else if (promotionDisplayStyle == 2 || promotionDisplayStyle == 3 || promotionDisplayStyle == 4 || promotionDisplayStyle == 6) {
                proList[i].Photo = that.$common.formatImgUrl(proList[i].Photo, 750, 340, 1, 100, '_raw')
              } else if (promotionDisplayStyle == 5) {
                proList[i].Photo = that.$common.formatImgUrl(proList[i].Photo, 370, 230, 1, 100, '_raw')
              }

              proList[i].captiontime = that.$common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + that.$common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              const status = proList[i].Status

              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
              }

              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (that.$common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
                  } else {
                    if (proList[i].Avatars[n].indexOf('http') == -1) {
                      proList[i].Avatars[n] = that.$common.formatImgUrl(proList[i].Avatars[n], 32, 32, 1, 80)
                    }
                  }
                }
              }

              activityListJson.PromotionModelList.push(proList[i])
            }
          }

          if (proList.length < that.pageSize) {
            that.isOver = true

            if (!isLookBackShow) {
              that.hasNoDataText = false
              that.hasLoadingText = true
              that.loadText = '以上为全部'
            }
          }
          that.loading = false
          that.activityListJson = activityListJson
          // 需加载往期 + 有效期活动数据 + 往期未加载完
          if (isLookBackShow && that.isOver && !that.isOldOver) {
            that.pageIndex = 1
            that.getActivOldList(isFirst)
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      /**
       * 获取往期回顾列表数据
       */
      async getActivOldList(isFirst) {
        const that = this
        this.loading = true
        const postData = {}
        postData.MallID = this.$store.getters.mid
        postData.Type = 1
        postData.shopID = null
        postData.CategoryID = this.localData.oneID
        postData.SubCategoryID = this.localData.twoID == 0 ? null : this.localData.twoID
        postData.pageIndex = this.pageIndex
        postData.pageSize = this.pageSize
        postData.orderField = this.localData.orderField
        postData.timeType = this.localData.timeType
        postData.isNeedSign = this.localData.isNeedSign
        postData.dataType = 1

        if (this.localData.timeType == 6) {
          postData.StartDate = this.startDate
          postData.EndDate = this.endDate
        }
        const res = await this.$axios({ url: `api/hui/Promotion/GetList`, data: postData })
        if (res.m === 1) {
          const result = res.d
          const proList = res.d.PromotionModelList ? res.d.PromotionModelList : []

          if (isFirst) {
            that.activOldListJson.PromotionModelList = []
          }

          that.activOldListJson.PromotionDisplayStyle = result.PromotionDisplayStyle

          if (proList.length == 0 && that.activOldListJson.PromotionModelList.length == 0) {
            that.loadText = '暂无数据'
            that.hasNoDataText = true
            that.hasLoadingText = false

            if (that.activityListJson.PromotionModelList.length > 0) {
              that.loadText = '以上为全部'
              that.hasNoDataText = false
              that.hasLoadingText = true
            }
            that.loading = false
            return
          }

          if (proList && proList.length > 0) {
            for (var i in proList) {
              const version = proList[i].Version

              if (version == 2) {
                proList[i].href = `v/marketing/activity/detail?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.$store.getters.domain}a/hui/${that.$store.getters.mid}/activity/detail?id=${proList[i].ID}`
              }

              proList[i].Photo = that.$common.formatImgUrl(proList[i].Photo, 750, 340, 1, 100, '_raw')
              proList[i].captiontime = that.$common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + that.$common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              const status = proList[i].Status

              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
              }

              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (that.$common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
                  } else {
                    if (proList[i].Avatars[n].indexOf('http') == -1) {
                      proList[i].Avatars[n] = that.$common.formatImgUrl(proList[i].Avatars[n], 32, 32, 1, 80)
                    }
                  }
                }
              }
              that.activOldListJson.PromotionModelList.push(proList[i])
            }
          }

          if (proList.length < that.pageSize) {
            that.isOldOver = true
            that.hasNoDataText = false
            that.hasLoadingText = true
            that.loadText = '以上为全部'
          }
          that.loading = false
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      /**
       * 切换顶部选项卡
       */
      selectedNavMenu: function (e) {
        const type = e.currentTarget.dataset.type
        this.navBarData.forEach(function (item, index) {
          if (item.type == type) {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        const { tapname } = e.currentTarget.dataset
        this[tapname]()
      },

      /**
       * 获取分类数据
       */
      getActivData: function () {
        this.hiddenCateBox = false
        this.hiddenFilterBox = true
        this.hiddenSortBox = true
        this.hiddenMask = false
        this.scrollTop = 0
        this.$forceUpdate()
      },
      // 切换优惠列表
      selectedFirstCateMenu: function (e) {
        const id = e.currentTarget.dataset.key
        //let activData = this.activData
        //let localData = this.localData
        this.localData.oneID = id

        if (id == -2) {
          for (var i in this.activData) {
            if (this.activData[i].ID == id) {
              this.activData[i].selected = true
            } else {
              this.activData[i].selected = false
            }
          }

          this.secondCateData = []
          this.activOldListJson.PromotionModelList = []
          this.navBarData[0].title = '全部活动'
          this.localData.twoID = -1
          this.pageIndex = 0
          this.hiddenCateBox = true
          this.hiddenSortBox = true
          this.hiddenMask = true
          this.scrollTop = 0
          this.isOver = false
          this.isOldOver = false
          this.getActivList(true)
        } else {
          for (const i in this.firstCateData) {
            if (this.firstCateData[i].ID == id) {
              this.firstCateData[i].selected = true
            } else {
              this.firstCateData[i].selected = false
            }
          }

          this.secondCateData = []
          const json = {
            ID: -1,
            Name: '全部',
            ParentID: id,
            TypeIcon: '',
            Rank: 0,
            IsLookBackShow: true,
          }
          let isHaveJson = false

          for (const i in this.activData) {
            if (this.activData[i].ID == json.ID && this.activData[i].ParentID == json.ParentID) {
              isHaveJson = true
            }
          }

          if (!isHaveJson) {
            this.activData.splice(1, 0, json)
          }

          for (const i in this.activData) {
            if (this.activData[i].ParentID == id) {
              const data = this.activData[i]
              this.secondCateData.push(data)
            }
          }
        }
      },
      // 选择优惠
      selectedSecondCateMenu: function (e) {
        const id = e.currentTarget.dataset.key
        const parentID = e.currentTarget.dataset.parent
        const name = e.currentTarget.dataset.name
        this.localData.twoID = id

        for (const i in this.activData) {
          if (this.activData[i].ParentID != -1) {
            if (this.activData[i].ID == id) {
              if (id == -1) {
                if (this.activData[i].ParentID == parentID) {
                  this.activData[i].selected = true
                } else {
                  this.activData[i].selected = false
                }
              } else {
                this.activData[i].selected = true
              }
            } else {
              this.activData[i].selected = false
            }
          }
        }

        this.activOldListJson.PromotionModelList = []

        if (id == -1) {
          for (var i in this.firstCateData) {
            if (this.firstCateData[i].selected) {
              this.navBarData[0].title = this.firstCateData[i].Name
            }
          }
        } else {
          this.navBarData[0].title = name
        }
        this.pageIndex = 0
        this.hiddenCateBox = true
        this.hiddenFilterBox = true
        this.hiddenSortBox = true
        this.hiddenMask = true
        this.scrollTop = 0
        this.isOver = false
        this.isOldOver = false
        this.getActivList(true)
      },
      initFilterData: function () {
        const filterData = [
          {
            ID: -2,
            Name: '活动时间',
            ParentID: -1,
            TimeType: -1,
            UpdateIsNeedSign: null,
            selected: true,
          },
          {
            ID: -3,
            Name: '报名',
            ParentID: -1,
            TimeType: -1,
            UpdateIsNeedSign: null,
            selected: false,
          },
          {
            ID: 100,
            Name: '全部报名时间',
            ParentID: -2,
            TimeType: 0,
            UpdateIsNeedSign: null,
            selected: false,
          },
          {
            ID: 101,
            Name: '今天',
            ParentID: -2,
            Rank: 23,
            TimeType: 1,
            UpdateIsNeedSign: null,
            selected: false,
          },
          {
            ID: 102,
            Name: '明天',
            ParentID: -2,
            TimeType: 2,
            UpdateIsNeedSign: null,
            selected: false,
          },
          {
            ID: 103,
            Name: '后天',
            ParentID: -2,
            TimeType: 3,
            UpdateIsNeedSign: null,
            selected: false,
          },
          {
            ID: 104,
            Name: '本周六',
            ParentID: -2,
            TimeType: 4,
            UpdateIsNeedSign: null,
            selected: false,
          },
          {
            ID: 105,
            Name: '本周日',
            ParentID: -2,
            TimeType: 5,
            UpdateIsNeedSign: null,
            selected: false,
          },
          {
            ID: 200,
            Name: '全部',
            ParentID: -3,
            TimeType: 0,
            UpdateIsNeedSign: 'all',
            selected: false,
          },
          {
            ID: 201,
            Name: '需要',
            ParentID: -3,
            TimeType: 0,
            UpdateIsNeedSign: true,
            selected: false,
          },
          {
            ID: 202,
            Name: '不需要',
            ParentID: -3,
            TimeType: 0,
            UpdateIsNeedSign: false,
            selected: false,
          },
        ]
        const firstResult = []
        const secondResult = []

        for (var i in filterData) {
          if (filterData[i].ParentID == -1) {
            firstResult.push(filterData[i])
          }

          if (filterData[i].ParentID == -2) {
            secondResult.push(filterData[i])
          }
        }
        this.filterData = filterData
        this.firstFilterData = firstResult
        this.secondFilterData = secondResult
      },
      selectedFirstFilterMenu: function (e) {
        const id = e.currentTarget.dataset.key

        for (const i in this.firstFilterData) {
          if (this.firstFilterData[i].ID == id) {
            this.firstFilterData[i].selected = true
          } else {
            this.firstFilterData[i].selected = false
          }
        }

        const secondFilterData = []

        for (const i in this.filterData) {
          if (this.filterData[i].ParentID == id) {
            secondFilterData.push(this.filterData[i])
          }
        }
        this.secondFilterData = secondFilterData
      },
      selectedSecondFilterMenu: function (e) {
        const id = e.currentTarget.dataset.key
        let name = e.currentTarget.dataset.name
        const timeType = e.currentTarget.dataset.time
        const isNeedSign = e.currentTarget.dataset.sign

        for (const i in this.filterData) {
          if (this.filterData[i].ParentID != -1) {
            if (this.filterData[i].ID == id) {
              this.filterData[i].selected = true
            } else {
              this.filterData[i].selected = false
            }
          }
        }

        if (id == 100 || id == 200) {
          name = '筛选'
        }

        this.navBarData[1].title = name
        this.localData.timeType = timeType
        this.localData.isNeedSign = isNeedSign
        this.activOldListJson.PromotionModelList = []
        this.pageIndex = 0
        this.hiddenCateBox = true
        this.hiddenFilterBox = true
        this.hiddenSortBox = true
        this.hiddenMask = true
        this.isOver = false
        this.isOldOver = false

        //this.selectComponent('#canlender')._removeAllSelect()
        this.$refs.canlender._removeAllSelect()
        this.getActivList(true)
      },

      /**
       * 获取筛选数据
       */
      getFilterData: function () {
        this.hiddenCateBox = true
        this.hiddenFilterBox = false
        this.hiddenSortBox = true
        this.hiddenMask = false
        this.scrollTop = 0
        this.$forceUpdate()
      },
      initSortData: function () {
        const result = [
          {
            Name: '默认排序',
            UpdateOrderField: 1,
            selected: true,
          },
          {
            Name: '开始时间升序',
            UpdateOrderField: 2,
            selected: false,
          },
          {
            Name: '开始时间降序',
            UpdateOrderField: 3,
            selected: false,
          },
          {
            Name: '结束时间升序',
            UpdateOrderField: 4,
            selected: false,
          },
          {
            Name: '结束时间降序',
            UpdateOrderField: 5,
            selected: false,
          },
        ]
        this.sortData = result
      },

      handleClickNav(e) {
        const { tapname } = e.currentTarget.dataset
        this[tapname]()
      },

      /**
       * 获取排序数据
       */
      getSortData: function () {
        this.hiddenCateBox = true
        this.hiddenFilterBox = true
        this.hiddenSortBox = false
        this.hiddenMask = false
        this.scrollTop = 0
        this.$forceUpdate()
      },

      /**
       * 选择排序-子项
       */
      selectedSortMenu: function (e) {
        const name = e.currentTarget.dataset.name
        const sort = e.currentTarget.dataset.sort
        //let sortData = this.sortData
        //let navBarData = this.navBarData

        for (var i in this.sortData) {
          if (this.sortData[i].UpdateOrderField == sort) {
            this.sortData[i].selected = true
          } else {
            this.sortData[i].selected = false
          }
        }

        this.navBarData[2].title = name
        //let localData = this.localData
        this.localData.orderField = sort
        //let activOldListJson = this.activOldListJson
        this.activOldListJson.PromotionModelList = []
        this.pageIndex = 0
        this.hiddenCateBox = true
        this.hiddenFilterBox = true
        this.hiddenSortBox = true
        this.hiddenMask = true
        this.isOver = false
        this.isOldOver = false
        this.getActivList(true)
      },
      // 点击遮罩
      resetBoxStatus: function () {
        this.hiddenCateBox = true
        this.hiddenFilterBox = true
        this.hiddenSortBox = true
        this.hiddenMask = true
      },

      openCalendar() {
        if (!this.$common.isLogin()) {
          this.$common.goAuthPage({ url: this.pageUrl })
          return
        }
        this.hiddenFilterBox = true
        this.hiddenMask = true
        const subCategoryID = this.localData.twoID == 0 ? null : this.localData.twoID
        this.$refs.canlender.showCalendar(this.localData.oneID, subCategoryID)
      },

      /**
       * 页面上拉触底事件的处理函数
       */
      onReachBottom: function () {
        if (!this.loading) {
          this.getActivList(false)
        }
      },

      onPullDownRefresh: function () {
        uni.stopPullDownRefresh()
        if (!this.loading) {
          this.activityListJson.PromotionModelList = []
          this.activOldListJson.PromotionModelList = []
          this.pageIndex = 0
          this.isOver = false
          this.isOldOver = false
          this.getInitData()
          this.getActivList(true)
        }
      },

      getSelectData(e) {
        const date = e.detail.date ? this.$common.dateFormat(e.detail.date, 'yyyy-MM-dd') : ''
        this.startDate = e.detail.date ? date + ' 00:00:00' : ''
        this.endDate = e.detail.date ? date + ' 23:59:59' : ''
        this.localData.timeType = e.detail.date ? 6 : 0
        this.pageIndex = 0
        this.scrollTop = 0
        this.isOver = false
        this.isOldOver = false
        this.getActivList(true)
      },

      onShareTimeline: function () {
        return {
          title: '活动',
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
    background-color: $white;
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
  .three-hd {
    position: relative;
    z-index: 1000;
    .uiconfont {
      margin-right: 12rpx;
      font-size: $h4-font-size;
      vertical-align: middle;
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
        width: 33.3%;
        float: left;
        text-align: center;
        .section-layout {
          display: inline-flex;
          align-items: baseline;
        }
        .seciton-icon {
          line-height: 32rpx;
          color: #ddd;
        }
        .section-txt {
          display: inline-block;
          max-width: 160rpx;
          line-height: 32rpx;
          vertical-align: middle;
          @extend %ellipsis;
        }
      }
    }
  }
  .three-hd .nav-sear .cur,
  .nav-sear .cur .seciton-icon:before {
    color: $theme-color;
  }
  .three-hd .nav-sear .section.curr {
    color: $theme-color;
  }
  .searbox_mask {
    position: fixed;
    top: 0;
    bottom: 0;
    width: 100%;
    background: rgba(0, 0, 0, 0.8);
    z-index: 22;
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
    background-color: #fff;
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
  /* 活动列表 */
  .activityindex {
    padding-bottom: 1rpx;

    .activity-banner {
      width: 100%;
      height: 375rpx;
    }
    .index_grids {
      width: 100%;
      padding: 30rpx 0;
      overflow: hidden;
      .item {
        width: 150rpx;
        float: left;
        .logopic {
          width: 80rpx;
          height: 80rpx;
          border-radius: 40rpx;
          display: block;
          margin: 0 auto;
        }
        %ellipsis {
          display: block;
          width: 100%;
          text-align: center;
          margin-top: 10rpx;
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
      /* 图文左右activeList_type1 */
      &.activeList_type1 {
        .actlist-item {
          width: 100%;
          border-bottom: 1rpx solid #eee;
          margin: 30rpx 0;
          padding-bottom: 30rpx;
          .actlist-item-box {
            width: 100%;
            overflow: hidden;
            display: flex;
            align-items: center;
            .actlist-item-pic {
              width: 200rpx;
              float: left;
              position: relative;
              .img {
                width: 100%;
                height: 200rpx;
                border-radius: 16rpx;
              }
            }
            .actlist-item-caption {
              width: calc(100% - 200rpx);
              float: left;
              padding-left: 20rpx;
              .actlist-item-tit {
                font-size: $h3-font-size;
                margin-bottom: 32rpx;
              }
              .actlist-item-infor {
                font-size: $h5-font-size;
                margin-bottom: 32rpx;
                text {
                  margin-right: 48rpx;
                }
              }
              .actlist-item-time {
                font-size: $h5-font-size;
                color: $gray-300;
              }
            }
          }
        }
      }
      /* 文字在图片上activeList_type2 */
      &.activeList_type2 {
        .actlist-item {
          width: 100%;
          .actlist-item-box {
            width: 100%;
            position: relative;
            .actlist-item-pic {
              width: 100%;
              .img {
                width: 100%;
                height: 310rpx;
                border-radius: 16rpx;
              }
            }
            .actlist-item-caption {
              width: 100%;
              position: absolute;
              bottom: 0;
              left: 0;
              text-align: center;
              padding: 16rpx 0;
              border-radius: 0 0 16rpx 16rpx;
              background: linear-gradient(to top, #000000a6, #00000000);
              .actlist-item-tit {
                font-size: $h4-font-size;
                padding: 8rpx 0;
                color: $white;
              }
              .actlist-item-infor {
                font-size: $h5-font-size;
                padding: 8rpx 0;
                color: $white;
              }
              .actlist-item-time {
                font-size: $h5-font-size;
                color: $white;
              }
            }
          }
        }
      }
      /* 没有文字activeList_type3 */
      &.activeList_type3 {
        .actlist-item {
          width: 100%;
          .actlist-item-box {
            width: 100%;
            position: relative;
            .actlist-item-pic {
              width: 100%;
              .img {
                width: 100%;
                height: 310rpx;
                border-radius: 16rpx;
              }
            }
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
            }
            .actlist-item-caption {
              position: relative;
              .actlist-item-tit {
                font-size: $h3-font-size;
                padding: 24rpx 0 16rpx;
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
      /* 双列图文分开activeList_type5  */
      &.activeList_type5 {
        overflow: hidden;
        .actlist-item {
          width: 49%;
          float: left;
          margin: 16rpx 0;
          margin-right: 2%;
          &:nth-of-type(even) {
            margin-right: 0;
          }
          .actlist-item-box {
            width: 100%;
            .actlist-item-pic {
              width: 100%;
              position: relative;
              .img {
                width: 100%;
                height: 210rpx;
                border-radius: 16rpx;
              }
            }
            .actlist-item-caption {
              .actlist-item-tit {
                font-size: $h4-font-size;
                padding: 16rpx 0;
                overflow: hidden;
                text-overflow: ellipsis;
                white-space: nowrap;
              }
              .actlist-item-time {
                font-size: $h5-font-size;
                color: $gray-300;
              }
            }
          }
        }
      }
      /* 大图列表图文分开居中activeList_type6 */
      &.activeList_type6 {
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
            }
            .actlist-item-caption {
              text-align: center;
              .actlist-item-tit {
                font-size: $h3-font-size;
                padding: 16rpx 0;
              }
              .actlist-item-infor {
                font-size: $h5-font-size;
                color: $theme-color;
                margin-bottom: 5rpx;
              }
              .actlist-item-time {
                font-size: $h5-font-size;
                color: $gray-300;
              }
            }
          }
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
  }
  .pastreview:before,
  .pastreview:after {
    content: '';
    height: 1rpx;
    background-color: $bg-gray-color;
    position: absolute;
    top: 50%;
    width: 26%;
  }
  .pastreview:before {
    left: 48rpx;
  }
  .pastreview:after {
    right: 48rpx;
  }
</style>
