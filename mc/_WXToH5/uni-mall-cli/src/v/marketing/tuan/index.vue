<template>
  <view>
    <mc-head title="团购列表"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view style="position: relative">
        <view class="prokind" :style="'top:' + navigationBarHeight + 'px'">
          <scroll-view style="height: 100rpx" class="swiper-box" scroll-x="true" :current="indexNum" :scroll-left="scrollLeft" scroll-with-animation="true">
            <view v-for="(item, index) in categories" :key="index" :class="'sitem ' + (indexNum == index ? 'cur' : '')" :data-index="index" @click="checkviolation">{{ item.Name }}</view>
          </scroll-view>
          <view class="switchbtn" @click="toggletab">
            <view class="arrowtouch">
              <icon class="arrow-b" type="null"></icon>
            </view>
          </view>
        </view>
        <!--下拉菜单-->
        <view :class="'t_submenu ' + (isShow ? 'dis_none' : 'dis_block')" @click="toggletab" @touchmove.stop.prevent="preventTouchMove">
          <view class="tit"
            >选择分类
            <icon class="arrow-b fr" type="null"></icon>
          </view>
          <scroll-view scroll-y="true" class="list">
            <view v-for="(item, index) in categories" :key="index" :data-index="index" :class="'item ' + (indexNum == index ? 'cur' : '')" @click="tabChange">{{ item.Name }} </view>
          </scroll-view>
        </view>
      </view>

      <view scroll-y style="padding-top: 100rpx" class="tuansinner" show-scrollbar="false">
        <view>
          <!-- 推荐位 -->
          <mc-featured v-if="ShowType" :customStyle="'margin-bottom: 20rpx;'" :imgUrlList="resUrlModelList"></mc-featured>
          <mc-featured v-else :linkUrl="resUrl" :customStyle="'margin-bottom: 20rpx;'" :imgUrl="currentCategoryImage"></mc-featured>

          <template v-if="tuanListType == 0">
            <!--大图模式-->
            <view class="grouponlist">
              <template v-for="(item, idx) in list">
                <view class="group-bitem" @click="tapProxy" data-tap="gotoPage" data-eventarg="TuanClickTuan" :data-iconname="item.Name" :key="idx" :data-url="item.href">
                  <view class="pic">
                    <image :src="item.bigImg"></image>
                    <template v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">
                      <view class="picmask">
                        <view class="maskbox">已售罄</view>
                      </view>
                    </template>
                    <template v-if="dateNow > item.end">
                      <view class="picmask">
                        <view class="maskbox">已结束</view>
                      </view>
                    </template>
                    <template v-if="item.Type != 1">
                      <view v-if="dateNow < item.start">
                        <view v-if="item.day == 0">
                          <view class="tag3">
                            <view class="tit">距开始时间</view>
                            <view class="time">
                              <text id="h" class="bar">{{ item.time.hour }}</text
                              ><text>:</text> <text id="m" class="bar">{{ item.time.minute }}</text
                              ><text>:</text>
                              <text id="s" class="bar">{{ item.time.second }}</text>
                            </view>
                          </view>
                        </view>
                        <view v-else>
                          <view class="tag3">
                            <view class="tit">开抢剩余时间</view>
                            <view class="time">
                              <text class="fc_default font14">{{ item.day }}</text
                              >天
                            </view>
                          </view>
                        </view>
                      </view>
                      <view v-else-if="dateNow < item.end">
                        <view v-if="item.endday == 0">
                          <view class="tag3 end">
                            <view class="tit">距结束时间</view>
                            <view class="time">
                              <text class="bar">{{ item.time.hour }}</text
                              ><text>:</text> <text class="bar">{{ item.time.minute }}</text
                              ><text>:</text>
                              <text class="bar">{{ item.time.second }}</text>
                            </view>
                          </view>
                        </view>
                        <view v-else>
                          <view class="tag3 end">
                            <view class="tit">距结束时间</view>
                            <view class="time">
                              <text class="bar">{{ item.endday }}</text
                              >天
                            </view>
                          </view>
                        </view>
                      </view>
                    </template>
                    <template v-else></template>
                    <template v-if="item.Remarks != null && item.Remarks.length > 0">
                      <view class="labeltags">
                        <template v-for="(item, idx) in item.Remarks">
                          <text class="tag" :key="idx">{{ item.Text }}</text>
                        </template>
                      </view>
                    </template>
                  </view>
                  <view class="con">
                    <view class="tit">
                      <text class="ellipsis name">{{ item.Name }}</text>
                      <template v-if="item.Type == 3">
                        <view class="kind font12"> <text class="uiconfont uicon-seckill"></text>秒杀 </view>
                      </template>
                      <template v-else-if="item.Type == 2">
                        <view class="kind font12"> <text class="uiconfont uicon-funnel"></text>拼团 </view>
                      </template>
                    </view>
                    <template v-if="item.Type == 3">
                      <view class="prices">
                        <text class="cost fc_default" v-if="item.showPriceOnly">￥{{ item.Price }}</text>
                        <text class="cost fc_default" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                        <text class="oldnum" v-if="item.MarketPrice > 0">￥{{ item.MarketPrice }}</text>
                        <view v-if="dateNow < item.start" class="fr num">仅售{{ item.Stock }}件</view>
                        <view v-else-if="dateNow < item.end" class="fr num">抢购中</view>
                        <view v-else class="fr num">已结束</view>
                      </view>
                    </template>
                    <template v-else>
                      <view class="prices">
                        <text class="cost fc_default" v-if="item.showPriceOnly">￥{{ item.Type == 2 ? item.GroupPrice : item.Price }}</text>
                        <text class="cost fc_default" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                        <text class="oldnum" v-if="item.MarketPrice > 0">￥{{ item.MarketPrice }}</text>
                        <!--拼团-->
                        <template v-if="item.Type == 2">
                          <view class="fr f_color999">
                            <view class="paynums" v-if="item.Type == 2 && item.GroupMasterInfos.length > 0">
                              <image v-for="(item, index) in item.GroupMasterInfos" :key="index" :data-idx="index" :src="item"></image>
                            </view>
                            <text class="fc_default" v-if="!item.IsHidePresetBuy && item.TotalSaled > 0">{{ item.TotalSaled }}</text
                            >{{ !item.IsHidePresetBuy && item.TotalSaled > 0 ? '人已参与' : '' }}
                          </view>
                        </template>
                        <template v-else>
                          <!--团购-->
                          <view class="num fr" v-if="!item.IsHidePresetBuy && item.TotalSaled > 0">{{ item.TotalSaled }}人已团</view>
                        </template>
                      </view>
                    </template>
                    <view class="tags">
                      <template v-for="(item2, idx2) in item.ActivityInfo.activityDetails">
                        <view class="item" :key="idx2" v-if="idx2 < 5">{{ item2.ActivityTagName }}</view>
                      </template>
                    </view>
                  </view>
                </view>
              </template>
            </view>
          </template>
          <template v-else>
            <!--小图模式-->
            <view class="grouponlist">
              <template v-for="(item, idx) in list">
                <view :class="'group-sitem ' + item.typeClass" :key="idx" @click="tapProxy" data-tap="gotoPage" data-eventarg="TuanClickTuan" :data-iconname="item.Name" :data-url="item.href">
                  <view class="inner dis_flex">
                    <view class="pic">
                      <image :src="item.smallImg"></image>
                      <template v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">
                        <view class="picmask">
                          <view class="maskbox">已售罄</view>
                        </view>
                      </template>
                      <template v-else-if="dateNow > item.end">
                        <view class="picmask">
                          <view class="maskbox">已结束</view>
                        </view>
                      </template>
                    </view>

                    <view class="con box_flex">
                      <view class="tit font16">{{ item.Name }}</view>
                      <template v-if="item.Remarks != null && item.Remarks.length > 0">
                        <view class="dis_flex secbtns">
                          <template v-for="(item, idx) in item.Remarks">
                            <button class="btn" :key="idx">{{ item.Text }}</button>
                          </template>
                        </view>
                      </template>
                      <template v-if="item.Type == 3">
                        <text class="cost fc_default" v-if="item.showPriceOnly">￥{{ item.Price }}</text>
                        <text class="cost fc_default" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                        <view class="prices prices--fb">
                          <!-- <text class="oldnum" wx:if="{{item.MarketPrice > 0}}">￥{{item.MarketPrice}}</text> -->
                          <template v-for="(item2, idx2) in item.ActivityInfo.activityDetails">
                            <view class="tags" :key="idx2" v-if="idx2 < 3">{{ item2.ActivityTagName }}</view>
                          </template>
                          <template v-if="showSoldout && item.Stock == 0 && dateNow <= item.end"> </template>
                          <template v-else>
                            <view v-if="dateNow < item.start" class="num fr">仅售{{ item.Stock }}件</view>
                            <view v-else-if="dateNow < item.end" class="num fr">抢购中</view>
                          </template>
                        </view>
                      </template>
                      <template v-else>
                        <template v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">
                          <view class="prices prices--fb">
                            <text class="cost fc_default" v-if="item.showPriceOnly">￥{{ item.Type == 2 ? item.GroupPrice : item.Price }}</text>
                            <text class="cost fc_default" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                          </view>
                        </template>
                        <template v-else>
                          <text class="cost fc_default" v-if="item.showPriceOnly">￥{{ item.Type == 2 ? item.GroupPrice : item.Price }}</text>
                          <text class="cost fc_default" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                          <view class="prices prices--fb" v-if="dateNow <= item.end">
                            <template v-for="(item2, idx2) in item.ActivityInfo.activityDetails">
                              <view class="tags" :key="idx2" v-if="idx2 < 3">{{ item2.ActivityTagName }}</view>
                            </template>
                            <view class="num fr" v-if="!item.IsHidePresetBuy && item.TotalSaled > 0"> {{ item.TotalSaled }}{{ item.Type == 2 ? '人已参与' : '人已团' }}</view>
                          </view>
                          <view v-else>
                            <view class="prices prices--fb">
                              <template v-for="(item2, idx2) in item.ActivityInfo.activityDetails">
                                <view class="tags" :key="idx2" v-if="idx2 < 3">{{ item2.ActivityTagName }}</view>
                              </template>
                            </view>
                          </view>
                        </template>
                      </template>
                    </view>
                  </view>
                  <template v-if="item.Type == 3 || item.Type == 2">
                    <view class="state">
                      <template v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">
                        <view class="dis_flex">
                          <view class="box_flex">已售罄</view>
                          <view class="kind font12"> <text :class="item.Type == 2 ? 'uiconfont uicon-funnel' : 'uiconfont uicon-seckill'"></text>{{ item.Type == 2 ? '拼团' : '秒杀' }} </view>
                        </view>
                      </template>
                      <template v-else>
                        <view v-if="dateNow < item.start">
                          <view v-if="item.day == 0" class="dis_flex">
                            <view class="time box_flex">
                              <label>距离开始时间</label>
                              <text class="start"
                                ><text>{{ item.time.hour }}</text
                                >:<text>{{ item.time.minute }}</text
                                >:<text>{{ item.time.second }}</text></text
                              >
                            </view>
                            <view class="kind font12"> <text :class="item.Type == 2 ? 'uiconfont uicon-funnel' : 'uiconfont uicon-seckill'"></text>{{ item.Type == 2 ? '拼团' : '秒杀' }} </view>
                          </view>
                          <view v-else class="dis_flex">
                            <view class="box_flex">
                              <label>剩余开抢时间 </label>
                              <text class="fc_default font16">{{ item.day }}</text> 天
                            </view>
                            <view class="kind font12"> <text :class="item.Type == 2 ? 'uiconfont uicon-funnel' : 'uiconfont uicon-seckill'"></text>{{ item.Type == 2 ? '拼团' : '秒杀' }} </view>
                          </view>
                        </view>
                        <view v-else-if="dateNow < item.end">
                          <view v-if="item.endday == 0" class="dis_flex">
                            <view class="time box_flex">
                              <label>距离结束时间 </label>
                              <text class="end"
                                ><text class="bar">{{ item.time.hour }}</text
                                >:<text class="bar">{{ item.time.minute }}</text
                                >:<text class="bar">{{ item.time.second }}</text></text
                              >
                            </view>
                            <view class="kind font12">
                              <view class="paynums" v-if="item.Type == 2 && item.GroupMasterInfos.length > 0">
                                <image v-for="(item, index) in item.GroupMasterInfos" :key="index" :data-idx="index" :src="item"></image>
                              </view>
                              <text :class="item.Type == 2 ? 'uiconfont uicon-funnel' : 'uiconfont uicon-seckill'"></text>{{ item.Type == 2 ? '拼团' : '秒杀' }}
                            </view>
                          </view>
                          <view v-else class="dis_flex">
                            <view class="time box_flex">
                              <label>距离结束时间 </label>
                              <text class="fc_default font16">{{ item.endday }}</text> 天
                            </view>
                            <view class="kind font12">
                              <view class="paynums" v-if="item.Type == 2 && item.GroupMasterInfos.length > 0">
                                <image v-for="(item, index) in item.GroupMasterInfos" :key="index" :data-idx="index" :src="item"></image>
                              </view>
                              <text :class="item.Type == 2 ? 'uiconfont uicon-funnel' : 'uiconfont uicon-seckill'"></text>{{ item.Type == 2 ? '拼团' : '秒杀' }}
                            </view>
                          </view>
                        </view>
                        <view class="dis_flex" v-else>
                          <view class="box_flex">已结束</view>
                          <view class="kind font12"> <text :class="item.Type == 2 ? 'uiconfont uicon-funnel' : 'uiconfont uicon-seckill'"></text>{{ item.Type == 2 ? '拼团' : '秒杀' }} </view>
                        </view>
                      </template>
                    </view>
                  </template>
                  <template v-else>
                    <template v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">
                      <view class="state">
                        <view class="box_flex">已售罄</view>
                      </view>
                    </template>
                    <template v-if="dateNow > item.end">
                      <view class="state">
                        <view class="box_flex">已结束</view>
                      </view>
                    </template>
                  </template>
                </view>
              </template>
            </view>
          </template>
        </view>

        <view class="loadnew" id="loadmsg">
          {{ loadmsg }}
        </view>

        <view class="datanone" :style="'display:' + dataNone + ';'">
          <view class="inner">
            <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
            <view class="state font16">空空如也哦...</view>
          </view>
        </view>
      </view>

      <view :class="'mask ' + (isShow ? 'dis_none' : 'dis_block')" @click="maskTap" @touchmove.stop.prevent="preventTouchMove"></view>
      <!--固底按钮-->
      <view class="fixedgb dis_flex">
        <view class="item cur">
          <icon class="icon1" type="null"></icon>
          <text>团购首页</text>
        </view>
        <view class="item" @click="gotoOrder">
          <icon class="icon2" type="null"></icon>
          <text>我的订单</text>
        </view>
        <view class="item" @click="gotoPage" :data-url="quanUrl">
          <icon class="icon3" type="null"></icon>
          <text>我的券包</text>
        </view>
      </view>
    </view>
    <mc-popad current-area="" current-control="tuan" current-action="index"></mc-popad>
    <mc-floatad current-area="" current-control="tuan" current-action="index"></mc-floatad>
    <mc-floatnavi-global :locateid="2"></mc-floatnavi-global>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        count: 5,
        //团购查询数量
        categoryID: 0,
        //分类编号
        lasttuanID: 0,
        //最后一个团购编号
        loading: false,
        //加载状态
        tuanListType: 0,
        //0精选模式  1小图模式
        loadTuan: true,
        //是否加载团购，如果团购列表已到达尾部，不需要再加载
        showSoldout: false,
        //显示已售馨
        dateNow: 0,
        //服务器当前时间
        timeDiff: 0,
        //服务器当前时间与手机当前时间差
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        list: [],
        indexNum: 0,
        idx: 0,
        isShow: true,
        scrollLeft: 0,
        currentCategoryImage: '',
        recommendDisplay: 'none',
        resUrl: '',
        ShowType: false,
        resUrlModelList: [],
        categories: [
          {
            Id: 0,
            Name: '全部',
            Weight: 0,
          },
        ],
        loadmsg: '加载中',
        dataNone: 'none',
        tuanUrl: '',
        orderUrl: '',
        quanUrl: '',
        jifen: '',
        layoutData: {},
      }
    },

    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.categoryID = this.options.cid || 0
      this.tuanUrl = 'v/marketing/tuan/index'
      this.orderUrl = 'v/marketing/tuan/order/index'
      this.quanUrl = 'v/coupon/mycoupon/index'
      this.jifen = this.$store.getters.ext.jifen
      this.getShareData()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getList(true)
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function (options) {
      if (this.list != null && this.list.length > 0) {
        const timeDiff = this.timeDiff
        this.dateNow = Date.now() - timeDiff
        this.handleInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      this.getList(false)
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      const path = this.replaceCidWithRegex(this.shareData.path, this.categoryID)
      return Object.assign({}, this.shareData, { path })
    },
    methods: {
      // 把分享链接里的 cid 替换为当前分类ID
      replaceCidWithRegex(url, newCid) {
        if (!url) return ''
        const cidRegex = /(cid%3D)[^&]*/g
        if (cidRegex.test(url)) {
          return url.replace(cidRegex, `$1${newCid}`)
        } else {
          const connector = url.includes('?') ? '&' : '?'
          return `${url}${connector}cid=${newCid}`
        }
      },
      async getList(first) {
        //first:是否初次加载
        const self = this
        const loading = this.loading

        if (!this.loadTuan || loading) {
          return
        }

        uni.showLoading({
          mask: true,
          title: '加载中...',
        }) //查询推荐位（占位）

        this.getRecommend()
        var postData = {
          MallId: this.$store.getters.mid,
          CategoryId: this.categoryID,
          PageIndex: this.lasttuanID,
          Count: this.count,
          DataSource: this.$store.getters.tuanDataSource,
          QueryCategory: false,
          QueryListType: false,
        }

        if (first) {
          //初次加载
          postData.QueryCategory = true
          postData.QueryListType = true
        }

        uni.showLoading({
          mask: true,
          title: '加载中...',
        }) // 加载中
        this.loading = true
        const res = await this.$axios({ url: `api/tuan/Tuan/List`, data: postData })
        if (res.m === 1) {
          const result = res.d
          const showSoldout = result.ShowSoldout
          let tuanListType = ''
          let lasttuanID = self.lasttuanID
          const dateNow = +new Date(result.ServerTime * 1000)
          const timeDiff = Date.now() - dateNow //console.log(JSON.stringify(result));

          self.timeDiff = timeDiff
          self.dateNow = dateNow

          if (result.TuanListType != null) {
            tuanListType = result.TuanListType
          }

          if (self.categories.length == 1 && result.Categories != null && result.Categories.length > 0) {
            const cateforyId = self.categoryID
            var categories = self.categories
            let indexNum = 0

            for (let i = 0; i < result.Categories.length; i++) {
              categories.push(result.Categories[i])

              if (cateforyId == result.Categories[i].Id) {
                indexNum = i + 1
              }
            }

            self.categories = categories
            self.indexNum = indexNum
            self.tabChange()
          }

          if (result.Tuans == null || result.Tuans.length == 0) {
            let loadmsg
            let dataNone = 'none'

            if (first) {
              loadmsg = ''
              dataNone = 'contents'
            } else {
              loadmsg = '以上为全部'
            }
            self.loadTuan = false
            self.loadmsg = loadmsg
            self.dataNone = dataNone
          } else {
            lasttuanID += 1

            if (result.Tuans.length < self.count) {
              self.loadTuan = false
              self.loadmsg = '以上为全部'
            }

            var list = self.list

            for (let i = 0; i < result.Tuans.length; i++) {
              let bigImg
              let smallImg
              const start = +new Date(result.Tuans[i].BeginTime * 1000) //团购开始时间

              const end = +new Date(result.Tuans[i].EndTime * 1000) //团购结束时间

              const type = result.Tuans[i].Type //团购类型
              // result.Tuans[i].typeClass = ""
              // if (type != 3) {
              //   result.Tuans[i].typeClass = "group-nitem";
              // }

              if (tuanListType == 0) {
                //大图模式
                bigImg = self.$common.formatImgUrl(result.Tuans[i].BigImage, 738, 410, 1, 100, '_raw')
                result.Tuans[i].bigImg = bigImg
              } else {
                //小图模式
                if (!self.$common.isNullOrEmpty(result.Tuans[i].SmallImage)) {
                  smallImg = self.$common.formatImgUrl(result.Tuans[i].SmallImage, 360, 360, 1, 100, '_raw')
                } else {
                  smallImg = self.$common.formatImgUrl(result.Tuans[i].BigImage, 360, 360, 1, 100, '_raw')
                }

                result.Tuans[i].smallImg = smallImg
              }

              result.Tuans[i].href = `v/marketing/tuan/detail?tid=${result.Tuans[i].Id}` //跳转链接
              result.Tuans[i].start = start
              result.Tuans[i].end = end //拼团头像

              if (type == 2 && result.Tuans[i].GroupMasterInfos.length > 0) {
                for (var n in result.Tuans[i].GroupMasterInfos) {
                  if (self.$common.isNullOrEmpty(result.Tuans[i].GroupMasterInfos)) {
                    result.Tuans[i].GroupMasterInfos[n] = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
                  } else {
                    if (result.Tuans[i].GroupMasterInfos[n].indexOf('http') == -1) {
                      result.Tuans[i].GroupMasterInfos[n] = self.$common.formatImgUrl(result.Tuans[i].GroupMasterInfos[n], 40, 40, 1, 80)
                    }
                  }
                }
              }

              result.Tuans[i].showPriceOnly = true

              if (result.Tuans[i].IsAllowScoreDeduct) {
                const json = {}
                json.Text = '支持' + self.jifen + '抵扣'
                json.Order = 0
                json.Color = null
                result.Tuans[i].Remarks.push(json)
              }

              if (result.Tuans[i].IsCompatFullScore) {
                result.Tuans[i].showPriceOnly = false

                if (result.Tuans[i].Type == 2) {
                  if (!result.Tuans[i].IsAllowScoreDeduct) {
                    result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                  } else {
                    result.Tuans[i].payScore = result.Tuans[i].GroupPayScore
                    result.Tuans[i].payAmount = result.Tuans[i].GroupPayAmount

                    if (result.Tuans[i].IsAllowDynamicDeduct) {
                      result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                      result.Tuans[i].payScore = 0
                    }
                  }
                } else {
                  if (!result.Tuans[i].IsAllowDynamicDeduct && result.Tuans[i].IsAllowScoreDeduct) {
                    result.Tuans[i].payScore = result.Tuans[i].TuanPayScore
                    result.Tuans[i].payAmount = result.Tuans[i].TuanPayAmount
                  } else {
                    result.Tuans[i].showPriceOnly = true
                  }
                }

                if (result.Tuans[i].payAmount > 0) {
                  result.Tuans[i].payment = '￥' + result.Tuans[i].payAmount

                  if (result.Tuans[i].payScore > 0) {
                    result.Tuans[i].payment += '+' + result.Tuans[i].payScore + self.jifen
                  }
                } else {
                  if (result.Tuans[i].payScore > 0) {
                    result.Tuans[i].payment = result.Tuans[i].payScore + self.jifen
                  }
                }
              }
              const activityDetails = result.Tuans[i].ActivityInfo.activityDetails
              if (activityDetails.length > 0) {
                activityDetails.forEach((element) => {
                  if (element.ActivityTagName.length > 5) {
                    element.ActivityTagName = element.ActivityTagName.substring(0, 5)
                  }
                })
              }
              list.push(result.Tuans[i])
            }

            self.showSoldout = showSoldout
            self.tuanListType = tuanListType
            self.lasttuanID = lasttuanID
            self.list = list
          }

          self.handleInterval()
          self.loading = false
          uni.hideLoading()
        } else {
          uni.hideLoading()
          self.loading = false
        }
      },
      async getRecommend() {
        this.recommendDisplay = 'none'
        this.resUrl = ''
        this.currentCategoryImage = ''
        this.ShowType = false
        this.resUrlModelList = []
        const self = this
        const categoryID = this.categoryID
        if (categoryID == null || categoryID == 0) return
        var postData = {
          RefID: categoryID,
          MallID: this.$store.getters.mid,
          ModuleID: 3,
          SubModuleID: 31,
          photoHeight: 460,
          photoWidth: 750,
        }
        const res = await this.$axios({
          url: `api/content/Recommend/GetRecommend`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.Photo != null) {
            self.ShowType = res.d.ShowType
            if (res.d.ShowType && res.d.ResUrlModelList) {
              res.d.ResUrlModelList.forEach((item) => {
                item.Photo = self.$common.formatImgUrl(item.Photo, 750, 160, 4, 100, '_raw')
              })
              self.resUrlModelList = res.d.ResUrlModelList
            } else {
              self.currentCategoryImage = self.$common.formatImgUrl(res.d.Photo, 750, 160, 4, 100, '_raw')
            }
            self.recommendDisplay = 'display'
            if (res.d.ResUrl != null) {
              self.resUrl = res.d.ResUrl
            }
          }
        }
      },
      //处理定时器
      handleInterval: function () {
        if (this.list == null || this.list.length == 0) {
          return
        }

        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        this.timeInterval()
      },
      wen: function (leftTime) {
        const s = leftTime % 60
        const m = parseInt((leftTime / 60) % 60)
        const h = parseInt((leftTime / 3600) % 24)
        const ss = s < 10 ? '0' + s : s
        const mm = m < 10 ? '0' + m : m
        const hh = h < 10 ? '0' + h : h
        const time = {
          hour: hh,
          minute: mm,
          second: ss,
        }
        return time
      },
      countDown: function () {
        const list = this.list
        if (list.length == 0) return

        for (var i in list) {
          var tuan = list[i]

          if (this.dateNow < tuan.start) {
            //团购未开始
            var leftTime = parseInt((tuan.start - this.dateNow) / 1000)
            var day = parseInt(leftTime / 3600 / 24)

            if (day == 0) {
              //团购开始倒计时
              tuan.time = this.wen(leftTime)
            }

            tuan.day = day
          } else if (this.dateNow < tuan.end) {
            //团购进行中
            var endTime = parseInt((tuan.end - this.dateNow) / 1000)
            var endday = parseInt(endTime / 3600 / 24)

            if (endday == 0) {
              //团购开始倒计时
              tuan.time = this.wen(endTime)
            }

            tuan.endday = endday
          }

          list[i] = tuan
        }

        this.dateNow += 1000
        this.list = list
      },
      timeInterval: function () {
        var self = this
        var setTimeInterval = setInterval(function () {
          self.countDown()
        }, 1000)
        self.setTimeInterval = setTimeInterval
      },
      //导航栏点击事件
      tabChange: function (e) {
        var self = this
        var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.indexNum
        const categorie = this.categories[navigitionIndex].Id
        this.indexNum = navigitionIndex
        this.categoryID = categorie
        this.lasttuanID = 0
        this.loadTuan = true
        this.dataNone = 'none'
        this.loadmsg = ''
        this.list = []

        if (e != undefined) {
          this.getList(true)
        }
        this.scrollLeft = navigitionIndex >= 3 ? 300 : 0
      },
      //展开导航菜单
      toggletab: function (e) {
        this.isShow = !this.isShow
      },
      //选项卡
      checkviolation: function (e) {
        var index = e.currentTarget.dataset.index
        const categorie = this.categories[index].Id
        this.indexNum = index
        this.categoryID = categorie
        this.lasttuanID = 0
        this.loadTuan = true
        this.dataNone = 'none'
        this.loadmsg = ''
        this.list = []
        this.getList(true)
        this.scrollLeft = index >= 3 ? 300 : 0
      },
      maskTap: function () {
        this.isShow = true
      },
      onReachBottom: function () {
        this.getList(false)
      },
      //获取分享数据
      async getShareData() {
        const self = this
        var postData = {
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: `api/tuan/Tuan/TuanHomeShare`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const data = res.d
          data.Picture = data.Picture ? self.$common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw') : ''
          self.shareData = Object.assign({}, self.shareData, {
            title: data.Title || '团购',
            imageUrl: data.Picture,
          })
        }
      },
      gotoOrder: function () {
        this.$common.goRoutePage({ url: this.orderUrl, routeType: 'replace' })
      },
      onShareTimeline: function () {
        let title = this.shareData.title
        if (!title || this.$common.isNullOrEmpty(title)) {
          title = '团购'
        }
        return {
          title: title,
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*团购列表大小图模式*/
  .nbar_tit .Sicon-share:before {
    font-size: $h2-font-size;
  }
  .prokind {
    background-color: $block-bg-white;
    z-index: 11;
    position: fixed;
    left: 0;
    right: 0;
    border-bottom: 1rpx #eee solid;
    .swiper-box {
      height: 100rpx;
      white-space: nowrap;
      .sitem {
        font-size: $h4-font-size;
        line-height: 100rpx;
        text-align: center;
        position: relative;
        color: $gray-300;
        display: inline-block;
        padding: 0 40rpx;
        margin-right: 30rpx;
        white-space: nowrap;
        &:last-child {
          margin-right: 100rpx;
        }
        &.cur {
          color: $black;
        }
        &.cur::after {
          content: '';
          display: block;
          position: absolute;
          bottom: 0;
          left: 50%;
          transform: translate(-50%, 0);
          border-radius: 3px;
          width: 40rpx;
          height: 3px;
          background-color: $theme-color;
        }
      }
    }
    .switchbtn {
      position: absolute;
      right: 0;
      top: 0;
      width: 100rpx;
      height: 100rpx;
      padding: 0 20rpx;
      vertical-align: top;
      text-align: right;
      background: $white;
      z-index: 1;
      icon:before {
        font-size: 16rpx;
      }
    }
    .inner {
      padding: 0 $padlr_normal;
      width: 80%;
      white-space: nowrap;
      & > view {
        display: inline-block;
        line-height: 88rpx;
        font-size: $h4-font-size;
        text-align: center;
        color: $gray-300;
        margin-right: 100rpx;
      }
      & > view.cur {
        color: $black;
      }
      & > view.cur:after {
        content: '';
        display: block;
        margin: 0 auto;
        height: 6rpx;
        width: 40rpx;
        border-radius: 8rpx;
        background-color: $theme-color;
      }
    }
  }
  .prokind::-webkit-scrollbar {
    width: 10rpx;
    height: 4rpx;
  } /*滚动条样式*/
  .prokind::-webkit-scrollbar-thumb {
    background: rgba(221, 221, 221, 0.8);
  }
  .arrowtouch {
    position: absolute;
    right: 40rpx;
    /*  #ifdef  MP-ALIPAY  */
    top: 24px;
    /*  #endif  */
    /*  #ifndef  MP-ALIPAY  */
    top: 14px;
    /*  #endif  */
  }
  .arrow-b {
    display: inline-block;
    width: 10rpx;
    height: 10rpx;
    border: 1rpx #545454 solid;
    border-width: 0 0 1rpx 1rpx;
    transform: rotate(-45deg);
  }
  .t_submenu {
    background-color: $block-bg-white;
    font-size: $h4-font-size;
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    z-index: 100;
    .tit {
      position: relative;
      padding: 36rpx 60rpx;
      color: $black;
      .arrow-b {
        transform: rotate(135deg);
        margin-top: 5px;
        margin-right: -20rpx;
      }
    }
    .list {
      padding: 0 40rpx 30rpx 60rpx;
      width: 100%;
    }
    .item {
      display: inline-block;
      padding: 30rpx 0 40rpx;
      margin-right: 36rpx;
      color: $gray-300;
      &.cur {
        color: $black;
      }
    }
  }
  .tuansinner {
    padding-bottom: calc(98rpx + var(--safe-bottom));
  }
  .grouponlist {
    .group-sitem {
      .inner {
        padding: 32rpx 0;
      }
      .con {
        border-bottom: 0 !important;
      }
    }
  }

  .grouponlist .con .tit {
    // font-size: $h3-font-size;
    // overflow: hidden;
    // text-overflow: ellipsis;
    // display: -webkit-box;
    // -webkit-line-clamp: 2;
    // -webkit-box-orient: vertical;
    // text-align: justify;
    line-height: 44rpx;
    height: 88rpx;
    word-break: break-all;
    overflow: hidden;
    text-overflow: ellipsis;
    display: -webkit-box;
    -webkit-box-orient: vertical;
    -webkit-line-clamp: 2;

    .kind {
      display: inline-block;
      vertical-align: top;
      margin-top: 4rpx;
      margin-left: 10rpx;
      color: $theme-color;
    }
  }
  .group-bitem {
    background-color: $block-bg-white;
    padding: 36rpx $padlr_normal 0; //32rpx
    &:last-child {
      padding-bottom: 100rpx;
    }
    .pic {
      position: relative;
      width: 100%;
      height: 380rpx;
      image {
        width: 100%;
        height: 380rpx;
        border-radius: 20rpx;
      }
      .picmask {
        position: absolute;
        top: 0rpx;
        background: rgba(255, 255, 255, 0.4);
        width: 100%;
        height: 380rpx;
        border-radius: 20rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        .maskbox {
          background: $black;
          width: 144rpx;
          line-height: 64rpx;
          text-align: center;
          border-radius: 32rpx;
          color: $white;
          opacity: 0.5;
        }
      }
    }
    .con {
      padding-top: 24rpx;
      .tit {
        max-height: 88rpx;
        height: auto;
      }
      .name {
        display: inline-block;
        font-size: $h3-font-size;
        width: 85%;
      }
      .tags {
        display: flex;
        margin-top: 5rpx;
        .item {
          border: 2rpx solid $redtip-color;
          border-radius: 8rpx;
          color: $redtip-color;
          padding: 2rpx 4rpx;
          margin-right: 6rpx;
          font-size: $font-size-base;
        }
      }
    }
    .uicon-seckill {
      &:before {
        font-size: 30rpx;
        vertical-align: bottom;
      }
    }
    .labeltags {
      position: absolute;
      bottom: 16rpx;
      left: 0;
      .tag {
        background: rgba(0, 0, 0, 0.5);
        padding: 5rpx 10rpx;
        border-radius: 30rpx;
        color: $white;
        font-size: $font-size-base;
        margin-left: 16rpx;
      }
    }
    .prices {
      margin-top: 4rpx;
      .cost {
        font-size: $h1-font-size;
      }
      .oldnum {
        font-size: $h5-font-size;
        color: $gray-300;
        margin-left: 20rpx;
        text-decoration: line-through;
        margin-top: 4rpx;
      }
      .num {
        margin-top: 8rpx;
      }
    }
    .tag2 {
      position: absolute;
      top: 0;
      left: 0;
    }
  }
  .group-sitem.disabled {
    opacity: 0.6;
  }

  .group-sitem {
    padding: 0 $padlr_normal; //32rpx
    margin-bottom: 16rpx;
    background-color: $block-bg-white;
    .secbtns {
      margin-top: 5rpx;
      max-width: 56vw;
      .btn {
        font-size: 22rpx;
        border-radius: 30rpx;
        color: $white;
        white-space: nowrap;
        height: 40rpx;
        padding: 0 10rpx;
        margin: 0 16rpx 0 0;
        line-height: 40rpx;
        background: $lg-btn-bg;
        border-color: transparent;
      }
    }
    .pic image {
      width: 240rpx;
      height: 240rpx;
      border-radius: 10rpx;
    }
    .inner {
      position: relative;
      .pic {
        position: relative;
        margin-right: 32rpx;
        .picmask {
          position: absolute;
          top: 0rpx;
          background-color: #ffffff90;
          width: 240rpx;
          height: 240rpx;
          border-radius: 10rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          .maskbox {
            background-color: $black;
            padding: 15rpx 20rpx 15rpx 20rpx;
            width: fit-content;
            height: fit-content;
            text-align: center;
            border-radius: 50rpx;
            color: $white;
            opacity: 0.5;
            .txt {
              color: $white;
              text-align: center;
              font-size: 24rpx;
            }
          }
        }
      }
      .con {
        position: relative;
        height: 240rpx;
      }
    }
    .state {
      border-top: 1rpx $border-gray-color solid;
      font-size: $h5-font-size;
      // padding-top: 22rpx;
      padding: 22rpx 0 27rpx;
      .start text {
        font-size: $h3-font-size;
        color: $theme-color;
        margin: 0 8rpx;
        line-height: 24rpx;
        vertical-align: middle;
      }
      .end,
      .start {
        vertical-align: text-top;
      }
      .end .bar {
        margin: 0 8rpx;
        display: inline-block;
        width: 44rpx;
        line-height: 44rpx;
        border-radius: 10rpx;
        background-color: $theme-color;
        color: $white;
        text-align: center;
      }
      .kind {
        float: right;
        margin-top: 8rpx;
        color: $theme-color;
        line-height: 30rpx;
      }
    }
    .con {
      .prices {
        &.prices--fb {
          position: absolute;
          left: 0;
          right: 0;
          // bottom: 10rpx;
          bottom: 0;
          height: 50rpx;
        }
        &:not(.prices--fb) {
          margin-top: 30rpx;
        }
      }
      .cost {
        font-size: $h3-font-size;
        &.cost-t {
          margin-top: 10rpx;
        }
      }
      .prices {
        display: flex;
        align-items: center;
        .tags {
          border: 2rpx solid $redtip-color;
          border-radius: 8rpx;
          color: $redtip-color;
          padding: 2rpx 4rpx;
          margin-right: 6rpx;
          font-size: $font-size-base;
        }
        .oldnum {
          color: $gray-300;
          margin-left: 10rpx;
          font-size: $h5-font-size;
          text-decoration: line-through;
          margin-top: 6rpx;
        }
        .num {
          margin-left: auto;
          color: $gray-300;
          font-size: $h5-font-size;
          text-align: right;
          margin-top: 10rpx;
          .uicon-funnel {
            margin-right: 10rpx;
            &:before {
              color: $theme-color;
            }
          }
          .uicon-seckill {
            margin-right: 10rpx;
            &:before {
              color: $theme-color;
            }
          }
        }
      }
    }
  }
  .tag3 {
    position: absolute;
    top: 16rpx;
    left: 16rpx;
    font-size: $h5-font-size;
    color: $white;
    background: rgba(0, 0, 0, 0.5);
    padding: 8rpx 15rpx;
    border-radius: 10rpx;
    text-align: center;
    &::after {
      content: '';
      width: 0;
      height: 0;
      border-top: 16rpx solid rgba(0, 0, 0, 0.5);
      border-left: 16rpx solid transparent;
      display: inline-block;
      position: absolute;
      bottom: -16rpx;
      left: 16rpx;
    }
    &.end::after {
      border-top-color: $theme-color;
    }
    .time .bar {
      color: $theme-color;
      font-size: $h4-font-size;
      font-weight: bold;
      padding: 0 4rpx;
    }
    .time text {
      font-size: $h4-font-size;
      font-weight: bold;
      padding: 0 4rpx;
    }
    &.end {
      background: $theme-color;
      color: $white;
      .time .bar {
        color: $white;
      }
    }
  }
  .limitag {
    display: inline-block;
    font-size: 20rpx;
    color: $white;
    background: $theme-color;
    border-radius: 8rpx;
    line-height: 30rpx;
    height: 32rpx;
    vertical-align: middle;
    margin-top: -7rpx;
    padding: 3rpx 7rpx;
    margin-right: 20rpx;
  }
  .limitags {
    border: 2rpx solid $redtip-color;
    display: inline-block;
    border-radius: 8rpx;
    color: $redtip-color;
    padding: 2rpx 4rpx;
    margin-right: 10rpx;
    font-size: $font-size-base;
  }
  .fixedgb {
    position: fixed;
    bottom: 0;
    width: 100%;
    background: $white;
    padding: 12rpx 0 4px;
    border: 1rpx $bg-gray-color solid;
    z-index: 10;
    padding-bottom: calc(4rpx + var(--safe-bottom)) !important;
    .item {
      flex: 1px;
      text-align: center;
      color: $gray-300;
      icon {
        display: block;
        width: 42rpx;
        height: 44rpx;
        background: url(https://i1.mallcoo.cn/sp_mall/67f03700-9766-4bf3-8f1d-dbd42539b03e.png) no-repeat 0 center;
        background-size: 100% auto;
        margin: 0 auto 4rpx;
      }
      .icon2 {
        background-image: url(https://i1.mallcoo.cn/sp_mall/6af4319b-d29c-4321-9316-09b12430533b.png);
      }
      .icon3 {
        background-image: url(https://i1.mallcoo.cn/sp_mall/63f23ec6-f469-4c79-a860-223219d7ca78.png);
      }
      &.cur {
        color: $theme-color;
        .icon1 {
          background-image: url(https://i1.mallcoo.cn/sp_mall/64f63cf1-a88f-4aaa-838b-05f9ad9040e2.png);
        }
        .icon2 {
          background-image: url(https://i1.mallcoo.cn/sp_mall/60fa328a-67e7-4388-b054-d95cc260555d.png);
        }
        .icon3 {
          background-image: url(https://i1.mallcoo.cn/sp_mall/6af73774-39cb-49bd-8bce-9d4c0c9be319.png);
        }
      }
    }
  }
  .paynums {
    display: inline-block;
    margin-right: 10rpx;
    vertical-align: middle;
    image {
      width: 40rpx;
      height: 40rpx;
      border-radius: 100%;
      margin-left: -10rpx;
    }
  }

  .kind .uicon-funnel {
    margin-right: 10rpx;
    &:before {
      color: $theme-color;
    }
  }
  .kind .uicon-seckill {
    margin-right: 10rpx;
    &:before {
      color: $theme-color;
    }
  }
</style>
