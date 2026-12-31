<template>
  <view>
    <block v-if="showType == 1 || showType == 2">
      <!-- 头部分类 -->
      <scroll-view v-if="showType == 1" scroll-left="0" :scroll-x="true" :class="showtab ? 'dis_block' : 'dis_none'">
        <!-- <view class="nav-top" style="height: {{data.top}}"></view> -->
        <view class="w-ul">
          <view :class="'w-li ' + (parentCategoryID == item.ID ? 'active' : '')" @click="cateClick(item.ID)" v-for="(item, index) in cateArr" :key="index">
            {{ item.Name }}
          </view>
        </view>
      </scroll-view>
      <scroll-view v-if="showType == 2" scroll-left="0" :scroll-x="true" :class="showtab ? 'dis_block' : 'dis_none'">
        <!-- <view class="nav-top" style="height: {{data.top}}"></view> -->
        <view class="w-ul">
          <view :class="'w-li ' + (currentId == item.CustomerCategoryID ? 'active' : '')" @click="_click(item.CustomerCategoryID)" v-for="(item, index) in topArr" :key="index">
            {{ item.Name }}
          </view>
        </view>
      </scroll-view>
      <view :class="'waterfall ' + (linecolumn == 2 || linecolumn == 0 ? '' : 'wstyleClass2')">
        <view class="left">
          <!-- 微信list -->
          <view :class="'list ' + (item.StoreCount == 0 ? 'disabled' : '')" @click="gotoPage" :data-url="item.url" v-for="(item, index) in leftArr" :key="index">
            <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <image mode="widthFix" :src="item.Photo"></image>
              <view class="soldout">已售罄</view>
              <view v-if="!!item.goodsLable" class="goodslable">
                <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
              </view>
            </view>

            <view class="bottom">
              <view class="title">{{ item.Name }}</view>
              <view class="center-text">
                <text class="cleft">
                  <text class="ct2" v-if="item.Bonus > 0">
                    {{ item.Bonus }}
                    <text class="f24">{{ jifen }}</text>
                  </text>
                  <text class="ct1" v-if="item.Price > 0 && item.Bonus > 0">
                    <text class="f24">+</text>
                    {{ item.Price }}
                    <text class="f24">元</text>
                  </text>
                  <text class="ct2" v-if="item.Price >= 0 && item.Bonus <= 0">
                    {{ item.Price }}
                    <text class="f24">元</text>
                  </text>
                </text>
                <view class="oldprice" v-if="item.MarketPrice > 0 && item.MarketPrice > item.Price">{{ item.MarketPrice }}元</view>
              </view>
              <view class="freetags" v-if="item.PromotionTypeList != null">
                <text class="tag" v-for="promotionItem in item.PromotionTypeList" :key="promotionItem.promotionkey">
                  {{ promotionItem.PromotionName }}
                </text>
              </view>
            </view>
          </view>
        </view>
        <view class="right">
          <!-- 微信list -->
          <view :class="'list ' + (item.StoreCount == 0 ? 'disabled' : '')" @click="gotoPage" :data-url="item.url" v-for="(item, index) in rightArr" :key="index">
            <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <image mode="widthFix" :src="item.Photo"></image>
              <view class="soldout">已售罄</view>
              <view v-if="!!item.goodsLable" class="goodslable">
                <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
              </view>
            </view>
            <view class="bottom">
              <view class="title">{{ item.Name }}</view>
              <view class="center-text">
                <text class="cleft">
                  <text class="ct2" v-if="item.Bonus > 0">
                    {{ item.Bonus }}
                    <text class="f24">{{ jifen }}</text>
                  </text>
                  <text class="ct1" v-if="item.Price > 0 && item.Bonus > 0">
                    <text class="f24">+</text>
                    {{ item.Price }}
                    <text class="f24">元</text>
                  </text>
                  <text class="ct2" v-if="item.Price >= 0 && item.Bonus <= 0">
                    {{ item.Price }}
                    <text class="f24">元</text>
                  </text>
                </text>
                <view class="oldprice" v-if="item.MarketPrice > 0 && item.MarketPrice > item.Price">{{ item.MarketPrice }}元</view>
              </view>
              <view class="freetags" v-if="item.PromotionTypeList != null">
                <text class="tag" v-for="promotionItem in item.PromotionTypeList" :key="promotionItem.promotionkey">
                  {{ promotionItem.PromotionName }}
                </text>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="is-all" v-if="isAll && tableData && tableData.length > 0">以上为全部</view>
    </block>

    <block v-else-if="showType == 3 || showType == 4">
      <view class="s-p-h" v-if="categroyTitle">
        <view class="s-p-t">{{ categroyTitle }}</view>
        <view class="s-p-m" @click="gotoPage" :data-url="moreUrl" v-if="isMore">
          更多
          <view class="right">
            <view class="img2">
              <view class="arrow-r"></view>
            </view>
          </view>
        </view>
      </view>

      <view :class="'waterfall ' + (linecolumn == 2 || linecolumn == 0 ? '' : 'wstyleClass2')">
        <view class="left">
          <!-- 微信list -->
          <view :class="'list ' + (item.StoreCount == 0 && !item.SysfunctionResUrl ? 'disabled' : '')" @click="gotoPage" :data-url="item.SysfunctionResUrl ? item.SysfunctionResUrl : item.url" v-for="(item, index) in leftArr" :key="index">
            <template v-if="index < 2">
              <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
                <image mode="widthFix" :src="item.Photo"></image>
                <view class="soldout" v-if="!item.SysfunctionResUrl">已售罄</view>
                <view v-if="!!item.goodsLable" class="goodslable">
                  <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
                </view>
              </view>
              <view class="bottom">
                <view class="title">{{ item.Title }}</view>
                <view class="center-text" v-if="!item.SysfunctionResUrl">
                  <text class="cleft">
                    <text class="ct2" v-if="item.Point > 0">
                      {{ item.Point }}
                      <text class="f24">{{ jifen }}</text>
                    </text>
                    <text class="ct1" v-if="item.Price > 0 && item.Point > 0">
                      <text class="f24">+</text>
                      {{ item.Price }}
                      <text class="f24">元</text>
                    </text>
                    <text class="ct2" v-if="item.Price >= 0 && item.Point <= 0">
                      {{ item.Price }}
                      <text class="f24">元</text>
                    </text>
                  </text>
                  <view class="oldprice" v-if="item.MarketPrice > 0 && item.MarketPrice > item.Price">{{ item.MarketPrice }}元</view>
                </view>
                <view class="freetags" v-if="item.PromotionTypeList != null && !item.SysfunctionResUrl">
                  <text class="tag" v-for="promotionItem in item.PromotionTypeList" :key="promotionItem.promotionkey">
                    {{ promotionItem.PromotionName }}
                  </text>
                </view>
              </view>
            </template>
          </view>
        </view>
        <view class="right">
          <!-- 微信list -->
          <view :class="'list ' + (item.StoreCount == 0 && !item.SysfunctionResUrl ? 'disabled' : '')" @click="gotoPage" :data-url="item.SysfunctionResUrl ? item.SysfunctionResUrl : item.url" v-for="(item, index) in rightArr" :key="index">
            <template v-if="index < 2">
              <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
                <image mode="widthFix" :src="item.Photo"></image>
                <view class="soldout" v-if="!item.SysfunctionResUrl">已售罄</view>
                <view v-if="!!item.goodsLable" class="goodslable">
                  <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
                </view>
              </view>
              <view class="bottom">
                <view class="title">{{ item.Title }}</view>
                <view class="center-text" v-if="!item.SysfunctionResUrl">
                  <text class="cleft">
                    <text class="ct2" v-if="item.Point > 0">
                      {{ item.Point }}
                      <text class="f24">{{ jifen }}</text>
                    </text>
                    <text class="ct1" v-if="item.Price > 0 && item.Point > 0">
                      <text class="f24">+</text>
                      {{ item.Price }}
                      <text class="f24">元</text>
                    </text>
                    <text class="ct2" v-if="item.Price >= 0 && item.Point <= 0">
                      {{ item.Price }}
                      <text class="f24">元</text>
                    </text>
                  </text>
                  <view class="oldprice" v-if="item.MarketPrice > 0 && item.MarketPrice > item.Price">{{ item.MarketPrice }}元</view>
                </view>
                <view class="freetags" v-if="item.PromotionTypeList != null && !item.SysfunctionResUrl">
                  <text class="tag" v-for="promotionItem in item.PromotionTypeList" :key="promotionItem.promotionkey">
                    {{ promotionItem.PromotionName }}
                  </text>
                </view>
              </view>
            </template>
          </view>
        </view>
      </view>
      <view class="is-all" v-if="isAll && tableData && tableData.length > 0">以上为全部</view>
    </block>
    <block v-if="showType == 5 || showType == 6">
      <!-- 头部分类 -->
      <scroll-view v-if="showType == 5" scroll-left="0" :scroll-x="true" :class="showtab ? 'dis_block' : 'dis_none'">
        <view class="w-ul">
          <view :class="'w-li ' + (currentId == item.CategoryId ? 'active' : '')" @click="handleTuan(item.CategoryId)" v-for="(item, index) in topArr" :key="index">
            {{ item.CategoryName }}
          </view>
        </view>
      </scroll-view>
      <view :class="'waterfall ' + (linecolumn == 2 || linecolumn == 0 ? '' : 'wstyleClass2')">
        <view class="left">
          <!-- 微信list -->
          <view :class="'list shadow-box ' + (item.disabled ? 'disabled' : '')" @click="gotoPage" :data-url="item.url" v-for="(item, index) in leftArr" :key="index">
            <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <image mode="widthFix" :src="item.Photo"></image>
              <view class="soldout" v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">已售罄</view>
              <view class="soldout" v-if="dateNow > item.end">已结束</view>
              <block v-if="item.Type != 1">
                <view v-if="dateNow < item.start">
                  <view v-if="item.day == 0">
                    <view class="tag3">
                      <view class="tit">距离开始时间</view>
                      <view class="time">
                        <text class="bar">{{ item.time.hour }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.minute }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.second }}</text>
                      </view>
                    </view>
                  </view>
                  <view v-else>
                    <view class="tag3">
                      <view class="tit">开抢剩余时间</view>
                      <view class="time">
                        <text class="fc_default font14">{{ item.day }}</text>
                        天
                      </view>
                    </view>
                  </view>
                </view>
                <view v-else-if="dateNow < item.end">
                  <view v-if="item.endday == 0">
                    <view class="tag3 end">
                      <view class="tit">距离结束时间</view>
                      <view class="time">
                        <text class="bar">{{ item.time.hour }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.minute }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.second }}</text>
                      </view>
                    </view>
                  </view>
                  <view v-else>
                    <view class="tag3 end">
                      <view class="tit">距离结束时间</view>
                      <view class="time">
                        <text class="bar">{{ item.endday }}</text>
                        天
                      </view>
                    </view>
                  </view>
                </view>
              </block>
            </view>

            <view class="bottom ped-bot">
              <view class="title">{{ item.Name }}</view>
              <view class="center-text">
                <text class="cleft" :style="'color: ' + showListItemStyle.color">
                  <text class="ct2" v-if="item.showPriceOnly">￥{{ item.Price }}</text>
                  <text class="ct2" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                </text>
                <view class="oldprice" v-if="item.MarketPrice > 0">{{ item.MarketPrice }}</view>
              </view>
            </view>
          </view>
        </view>
        <view class="right">
          <!-- 微信list -->
          <view :class="'list shadow-box ' + (item.disabled ? 'disabled' : '')" @click="gotoPage" :data-url="item.url" v-for="(item, index) in rightArr" :key="index">
            <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <image mode="widthFix" :src="item.Photo"></image>
              <view class="soldout" v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">已售罄</view>
              <view class="soldout" v-if="dateNow > item.end">已结束</view>
              <block v-if="item.Type != 1">
                <view v-if="dateNow < item.start">
                  <view v-if="item.day == 0">
                    <view class="tag3">
                      <view class="tit">距离开始时间</view>
                      <view class="time">
                        <text class="bar">{{ item.time.hour }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.minute }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.second }}</text>
                      </view>
                    </view>
                  </view>
                  <view v-else>
                    <view class="tag3">
                      <view class="tit">开抢剩余时间</view>
                      <view class="time">
                        <text class="fc_default font14">{{ item.day }}</text>
                        天
                      </view>
                    </view>
                  </view>
                </view>
                <view v-else-if="dateNow < item.end">
                  <view v-if="item.endday == 0">
                    <view class="tag3 end">
                      <view class="tit">距离结束时间</view>
                      <view class="time">
                        <text class="bar">{{ item.time.hour }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.minute }}</text>
                        <text>:</text>
                        <text class="bar">{{ item.time.second }}</text>
                      </view>
                    </view>
                  </view>
                  <view v-else>
                    <view class="tag3 end">
                      <view class="tit">距离结束时间</view>
                      <view class="time">
                        <text class="bar">{{ item.endday }}</text>
                        天
                      </view>
                    </view>
                  </view>
                </view>
              </block>
            </view>

            <view class="bottom ped-bot">
              <view class="title">{{ item.Name }}</view>
              <view class="center-text">
                <text class="cleft" :style="'color: ' + showListItemStyle.color">
                  <text class="ct2" v-if="item.showPriceOnly">￥{{ item.Price }}</text>
                  <text class="ct2" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                </text>
                <view class="oldprice" v-if="item.MarketPrice > 0">{{ item.MarketPrice }}</view>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="is-all" v-if="isAll && tableData && tableData.length > 0">以上为全部</view>
    </block>

    <!-- loading -->
    <view class="loading" v-if="loading">
      <view></view>
      <view></view>
      <view></view>
      <view></view>
      <view></view>
    </view>
    <!-- image容器 -->
    <view style="display: none">
      <image :src="item.Photo" :data-index="index" @load="imgLoad" v-for="(item, index) in tableData" :key="index"></image>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        leftArr: [],
        rightArr: [],
        hidden: false,
        tableData: [],
        loading: false,
        pageIndex: 0,
        isAll: false,
        topArr: [],
        //分类列表
        currentId: 0,
        //当前分类id
        cateArr: [],
        //一级分类列表
        parentCategoryID: 0,
        //当前店铺ID
        isChange: false,
        isMore: false,
        categroyTitle: '',
        moreUrl: '',
        dateNow: null,
        timeDiff: null,
        intervalStarted: false,
        setTimeInterval: null,
        IsShowCountDown: false,
        ProductDisplayStyle: '',
        tuanListType: '',
        jifen: '',
        showListItemStyle: {
          color: '',
        },
        showType: '',
        sid: 0,
        linecolumn: 0,
        ShoppingChoiseClassify: '',
        showtab: true,
        mallId: this.$store.getters.mid,
        showSoldout: false,
      }
    },
    props: {
      datas: {
        type: Object,
        default: () => ({}),
      },
    },
    watch: {
      isReachBottom: {
        handler(val) {
          const route = getCurrentPages()
          const fullPath = route[route.length - 1].$page.fullPath
          let key = 'home'
          if (fullPath.search('custom') !== -1) {
            key = 'custom'
          } else if (fullPath.search('shopping') !== -1) {
            key = 'shopping'
          } else if (fullPath.search('payvip') !== -1) {
            key = 'payvip'
          } else if (fullPath.search('user') !== -1) {
            key = 'user'
          }
          if (val[key]) {
            if (this.loading || this.showType == 3) return
            this.getMoreList()
          }
        },
        immediate: true,
        deep: true,
      },
    },
    computed: {
      ...mapGetters(['isReachBottom']),
    },

    mounted() {
      this.jifen = this.$store.getters.ext.jifen
      this.showType = this.datas.ProductShowType
      this.linecolumn = this.datas.ProductDisplayStyle
      this.ShoppingChoiseClassify = this.datas.ShoppingChoiseClassify

      if (this.showType == 1) {
        this.getList()
        this.getCategoryList()
      } else if (this.showType == 2) {
        this.getList()
        this.getId()
      } else if (this.showType == 3) {
        this.getCategoryDetailList()
      } else if (this.showType == 5) {
        this.getTuanList(null, [])
      } else if (this.showType == 6) {
        this.getTuanList(this.ShoppingChoiseClassify, [])
      }
    },

    methods: {
      setData(obj) {
        const arr = Object.keys(obj)
        if (!arr.length) return
        arr.forEach((f) => {
          this[f] = obj[f]
        })
      },
      cateClick(id) {
        if (id == this.parentCategoryID || this.loading) {
          return
        }
        this.parentCategoryID = id
        this.pageIndex = 0
        this.isAll = false
        this.isChange = true
        this.tableData = []
        this.getList()
      },
      _click(id) {
        if (id == this.currentId || this.loading) {
          return
        }
        this.currentId = id
        this.pageIndex = 0
        this.isAll = false
        this.isChange = true
        this.tableData = []
        this.getList()
      },
      handleTuan(id) {
        if (id == this.currentId || this.loading) {
          return
        }
        this.currentId = id
        this.pageIndex = 0
        this.isAll = false
        this.isChange = true
        this.tableData = []
        this.leftArr = []
        this.rightArr = []
        this.getTuanList(id, [])
      },
      async getTuanList(id, list) {
        if (this.isAll || this.loading) {
          return
        }

        const pageIndex = this.pageIndex + 1
        this.loading = true
        const that = this

        const _CategoryId = list && list.length ? list[0].CategoryID : 0

        const postData = {
          MallId: this.mallId,
          CategoryId: id || _CategoryId,
          PageIndex: pageIndex - 1,
          Count: 10,
          DataSource: 10,
          QueryCategory: true,
          QueryListType: true,
        }

        const res = await this.$axios({
          url: `api/tuan/Tuan/List`,
          data: postData,
        })
        that.pageIndex = pageIndex
        that.loading = false

        if (res && res.m === 1 && res.d) {
          if (res.d && res.d.Categories && res.d.Categories.length && !that.isChange) {
            const arr = []
            arr.push({
              CategoryName: '全部',
              CategoryId: 0,
            })
            res.d.Categories.forEach((f) => {
              arr.push({
                CategoryName: f.Name,
                CategoryId: f.Id,
              })
            })
            that.setData({
              topArr: arr,
              currentId: id || arr[0].CategoryId,
            })
          }

          const result = res.d
          const showSoldout = result.ShowSoldout
          let tuanListType
          const dateNow = +new Date(result.ServerTime * 1000)
          const timeDiff = Date.now() - dateNow
          that.setData({
            timeDiff: timeDiff,
            dateNow: dateNow,
          })

          if (result.TuanListType != null) {
            tuanListType = result.TuanListType
          }

          const data = res.d.Tuans

          if (!data || data.length == 0) {
            if (!that.isChange) {
              that.setData({
                isAll: true,
                loading: false,
              })
            } else {
              that.setData({
                isAll: true,
                loading: false,
                tableData: [],
                leftArr: [],
                rightArr: [],
                isChange: false,
                ProductDisplayStyle: that.ProductDisplayStyle,
              })
            }

            return
          } else {
            const list = []
            const goodsIds = []

            for (let i = 0; i < result.Tuans.length; i++) {
              goodsIds.push(result.Tuans[i].Id)
              const start = +new Date(result.Tuans[i].BeginTime * 1000) //团购开始时间

              const end = +new Date(result.Tuans[i].EndTime * 1000) //团购结束时间

              const _image = result.Tuans[i].SmallImage || result.Tuans[i].BigImage
              result.Tuans[i].Photo = that.$common.formatImgUrl(_image, 330, 330, 1, 100, '_raw')
              result.Tuans[i].url = that.$store.getters.domain + 'a/tuan/' + that.mallId + '/tuan/detail?tid=' + result.Tuans[i].Id //跳转链接

              result.Tuans[i].start = start
              result.Tuans[i].end = end
              result.Tuans[i].showPriceOnly = true

              if (result.Tuans[i].IsAllowScoreDeduct) {
                const json = {}
                json.Text = '支持' + that.jifen + '抵扣'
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
                    result.Tuans[i].payment += '+' + result.Tuans[i].payScore + that.jifen
                  }
                } else {
                  if (result.Tuans[i].payScore > 0) {
                    result.Tuans[i].payment = result.Tuans[i].payScore + that.jifen
                  }
                }
              }

              result.Tuans[i].disabled = (showSoldout && result.Tuans[i].Stock == 0 && dateNow <= result.Tuans[i].end) || dateNow > result.Tuans[i].end
              list.push(result.Tuans[i])
            }

            if (that.isChange) {
              that.tableData = []
            }

            that.setData({
              showSoldout: showSoldout,
              tuanListType: tuanListType,
              tableData: that.tableData.concat(list),
              loading: false,
              isChange: false,
            })
            that.handleInterval()
          }
        }
      },
      async getList() {
        if (this.isAll || this.loading) {
          return
        }
        const that = this
        const pageIndex = this.pageIndex + 1

        let data = `?_mid=${that.mallId}&categoryId=${this.currentId}&pi=${pageIndex}&ps=10&_sid=${this.sid}&categoryType=${this.showType == 1 ? '2' : '1'}&parentCategoryID=${this.parentCategoryID}`

        if (!(!that.$common.isNullOrEmpty(this.sid) && this.sid > 0)) {
          data += '&miniIndex=true'
        }
        this.loading = true
        const res = await this.$axios({
          url: 'api/shopping/Product/GetList' + data,
        })
        if (res && res.m === 1 && res.d) {
          that.pageIndex = pageIndex
          const data = res.d.ProducList

          if (!data || data.length == 0) {
            if (!that.isChange) {
              that.isAll = true
              that.loading = false
            } else {
              that.isAll = true
              that.loading = false
              that.tableData = []
              that.leftArr = []
              that.rightArr = []
              that.isChange = false
            }

            return
          }

          if (data) {
            const goodsIds = []
            data.map((item) => {
              if (!that.$common.isNullOrEmpty(item.PhotoDefault)) {
                item.Photo = that.$common.formatImgUrl(item.PhotoDefault.replace(/\/\/i1.mallcoo.cn/g, ''), 330, 330, 3, 100, '_raw')
              } else {
                item.Photo = ''
              }

              item.ProductId = item.ID
              goodsIds.push(item.ID)
              item.url = `v/shopping/detail/detail?id=${item.ID}`
            })

            if (that.isChange) {
              that.tableData = []
            }
            res.d.ProducList[0].showGoodsLable = that.linecolumn == 2

            that.$common
              .handleOrignalData(
                {
                  goodsMark: 'imageLabal',
                  goodsIds: goodsIds,
                  dataType: '',
                },
                res.d.ProducList
              )
              .then((res) => {
                that.tableData = that.tableData.concat(res)
                that.loading = false
                that.isChange = false
              })
              .catch((res) => {
                that.tableData = that.tableData.concat(data)
                that.loading = false
                that.isChange = false
              })
          }
        }
      },

      //图片加载
      imgLoad(e) {
        var allLoad = true
        this.tableData[e.currentTarget.dataset.index].width = e.detail.width
        this.tableData[e.currentTarget.dataset.index].height = e.detail.height //判断是否全部加载完毕

        this.tableData.map((item) => {
          if (!item.height) {
            allLoad = false
          }
        }) //校验是否加载完毕

        if (allLoad) {
          this.setLongImgArr()
        }
      },

      //设置数组的位置
      setLongImgArr() {
        var that = this
        var sourceArr = this.tableData
        var leftArr = []
        var rightArr = [] //处理数据

        sourceArr.map((item, index) => {
          var leftHeight = that.getHeight(leftArr) //获取左边的高度

          var rightHeight = that.getHeight(rightArr) //获取右边的高度

          if (leftHeight > rightHeight) {
            rightArr.push(item)
          } else {
            leftArr.push(item)
          }
        })
        this.leftArr = leftArr
        this.rightArr = rightArr
      },

      getHeight(arr) {
        if (arr.length == 0) return 0 //计算各个位置的高度

        var total = 0
        arr.map((item, index) => {
          var imgHeight = (item.height / item.width) * 331 // var height = Math.ceil(item.Name.length / 11) * 28
          // total += imgHeight + height

          total += imgHeight
        })
        return total
      },
      //跳转链接
      gotoPage(e) {
        if (e.currentTarget.dataset.url) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        }
      },

      //获取分类列表
      async getId() {
        const that = this
        const res = await this.$axios({
          url: 'api/shopping/Chosen/GetCategoryList?_mid=' + that.mallId,
        })
        if (res && res.d) {
          const arr = res.d
          arr.unshift({
            CustomerCategoryID: 0,
            IsSupportJumpOtherUrl: false,
            Name: '全部',
          })
          that.topArr = arr
          that.currentId = 0
        }
      },

      //获取一级分类
      async getCategoryList() {
        const that = this
        const res = await this.$axios({
          url: `api/shopping/Category/GetParentCategoryList?_mid=${that.mallId}`,
        })
        if (res && res.d) {
          const arr = res.d
          arr.unshift({
            ID: 0,
            IsSupportJumpOtherUrl: false,
            Name: '全部',
          })
          that.cateArr = arr
          that.currentId = 0
        }
      },

      async getCategoryDetailList() {
        const that = this

        this.loading = true
        const res = await this.$axios({
          url: `api/shopping/Chosen/GetChosenProducts?_mid=${that.mallId}`,
          data: {
            MallId: that.mallId,
            CId: this.ShoppingChoiseClassify,
            PageSize: 5,
          },
        })
        if (res && res.d) {
          that.categroyTitle = res.d.CategoryName
          const data = res.d.ProductList

          if (!data || data.length == 0) {
            if (!that.isChange) {
              that.isAll = true
              that.loading = false
            } else {
              that.isAll = true
              that.loading = false
              that.tableData = []
              that.leftArr = []
              that.rightArr = []
              that.isChange = false
            }

            return
          }

          if (data) {
            data.map((item) => {
              item.Photo = that.$common.formatImgUrl(item.PhotoDefault.replace(/\/\/i1.mallcoo.cn/g, ''), 330, 330, 3, 100, '_raw')

              item.url = `v/shopping/detail/detail?id=${item.ItemID}`
            })

            if (that.isChange) {
              that.tableData = []
            }

            that.tableData = that.tableData.concat(data)
            that.loading = false
            that.isChange = false

            if (data.length > 4) {
              that.isMore = true
              that.moreUrl = `v/shopping/chosenlist?cid=${that.ShoppingChoiseClassify}`
            }
          }
        }
      },
      //处理定时器
      handleInterval() {
        if (this.tableData == null || this.tableData.length == 0) {
          return
        }
        if (this.intervalStarted) {
          return
        }
        this.setData({
          intervalStarted: true,
        })
        //todo 开启定时器
        this.timeInterval()
      },

      wen(leftTime) {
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

      countDown() {
        let dateNow = this.dateNow
        const that = this
        dateNow += 1000
        this.setData({
          leftArr: that.countDownList(that.leftArr, dateNow),
          rightArr: that.countDownList(that.rightArr, dateNow),
          dateNow: dateNow,
        })
      },
      countDownList(arr, dateNow) {
        const list = arr
        if (list?.length == 0) return
        const goodsIds = []
        for (var i in list) {
          goodsIds.push(list[i].Id)
          var tuan = list[i]
          if (dateNow < tuan.start) {
            //团购未开始
            var leftTime = parseInt((tuan.start - dateNow) / 1000)
            var day = parseInt(leftTime / 3600 / 24)
            if (day == 0) {
              //团购开始倒计时
              tuan.time = this.wen(leftTime)
            }
            tuan.day = day
          } else if (dateNow < tuan.end) {
            //团购进行中
            var endTime = parseInt((tuan.end - dateNow) / 1000)
            var endday = parseInt(endTime / 3600 / 24)
            if (endday == 0) {
              //团购开始倒计时
              tuan.time = this.wen(endTime)
            }
            tuan.endday = endday
          }
          list[i] = tuan
        }
        return list
      },

      timeInterval: function () {
        const that = this

        const setTimeInterval = setInterval(function () {
          that.countDown()
        }, 1000)
        that.setData({
          setTimeInterval: setTimeInterval,
        })
      },
      getMoreList() {
        if (this.showType == 1 || this.showType == 2) {
          this.getList()
        } else if (this.showType == 5) {
          this.getTuanList(null, [])
        } else if (this.showType == 6) {
          this.getTuanList(this.ShoppingChoiseClassify, [])
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-shop-waterfall.scss';
</style>
