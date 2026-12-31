<template>
  <view>
    <block>
      <view class="waterfall wstyleClass1">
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
        //一级分类列表
        parentCategoryID: 0,
        //当前店铺ID
        isChange: false,
        jifen: '',
        showType: '',
        linecolumn: 0,
        mallId: this.$store.getters.mid,
      }
    },
    props: {
      sid: {
        type: Number,
        default: 0,
      },
    },

    mounted() {
      this.jifen = this.$store.getters.ext.jifen
      this.getList()
    },

    methods: {
      setData(obj) {
        const arr = Object.keys(obj)
        if (!arr.length) return
        arr.forEach((f) => {
          this[f] = obj[f]
        })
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
        if (res.m === 1 && res.d) {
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
      getMoreList() {
        this.getList()
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-waterfall.scss';
</style>
