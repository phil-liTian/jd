<template>
  <view>
    <block>
      <scroll-view class="w-head" v-if="showTitle && showTitleType == 2" scroll-left="0" :scroll-x="true" :class="showtab ? 'dis_block' : 'dis_none'">
        <view class="w-ul">
          <view :class="'w-li ' + (currentIndex == item.CategoryId + '-' + index ? 'active' : '')" @click="_click" :data-id="item.CategoryId" :data-type="item.CategoryType" :data-index="index" v-for="(item, index) in topArr" :key="index">
            {{ item.ShowCategoryName || item.CategoryName }}
          </view>
        </view>
      </scroll-view>
      <view class="s-p-h" v-if="showTitle && showTitleType == 1 && categroyTitle">
        <view class="s-p-t">{{ categroyTitle }}</view>
        <view class="s-p-m" @click="gotoPage" :data-url="moreUrl" v-if="showMore">
          更多
          <view class="uiconfont uicon-arrow s-p-m-i"></view>
        </view>
      </view>

      <view v-if="ProductDataSource == 2 && tableData.length" :class="'waterfall ' + (showListType == 2 ? 'wstyleClass1' : '') + ' ' + (showListType == 1 ? 'wstyleClass2' : '') + ' ' + (showListType == 3 ? 'wstyleClass3' : '')">
        <view class="leftrow" v-if="showListStyle == 1">
          <view
            @click="gotoPage"
            :data-url="item.SysfunctionResUrl ? item.SysfunctionResUrl : item.url"
            v-for="(item, index) in tableData"
            :key="index"
            :class="{ 'list auto-row': true, disabled: item.StoreCount == 0 && !item.SysfunctionResUrl, 'no-r-3': (index + 1) % 3 === 0, 'no-r-2': (index + 1) % 2 === 0 }"
          >
            <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <image mode="widthFix" :src="item.Photo" :style="'width: ' + imgw + ';height: ' + imgh + ';'"></image>
              <image mode="widthFix" class="mask-photo" :src="item.Photo_Decorate" v-if="item.Photo_Decorate" :style="'width: ' + imgw + ';height: ' + imgh + ';'"></image>
              <view class="soldout" v-if="!item.SysfunctionResUrl">已售罄</view>
              <view v-if="!!item.goodsLable && showListType == 2" class="goodslable">
                <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
              </view>
            </view>

            <view class="bottom">
              <view class="title" v-if="showListItemStyle.name">{{ item.Title }}</view>
              <view class="freetags" v-if="!item.SysfunctionResUrl">
                <view class="tag-line" v-if="showListItemStyle.tips">
                  <block v-for="(promotionItem, index1) in item.PromotionTypeList" :key="promotionItem.promotionkey">
                    <template v-if="showListType == 1 ? true : index1 < 3">
                      <text class="tag">{{ promotionItem.PromotionName }}</text>
                    </template>
                  </block>
                </view>
                <view v-else></view>
                <view class="btn-item" :style="'background-image: url(' + showListItemStyle.buttonPic + ')'" v-if="showListType != 3 && showListItemStyle.button"></view>
              </view>
              <view class="center-text" v-if="!item.SysfunctionResUrl && showListItemStyle.sale">
                <text class="cleft" :style="'color: ' + showListItemStyle.color">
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
                <view class="oldprice tag-line" v-if="showListItemStyle.line && item.MarketPrice > 0 && item.MarketPrice > item.Price">{{ item.MarketPrice }}元</view>
              </view>
              <view class="btn" v-if="!item.SysfunctionResUrl && showListType == 3 && showListItemStyle.button">
                <view class="btn-item" :style="'background-image: url(' + showListItemStyle.buttonPic + ')'"></view>
              </view>
            </view>
          </view>
        </view>
        <swiper v-if="showListStyle == 2" :style="'height: ' + modelHeight + 'px;width: 100%'">
          <block v-for="(lineitem, lineindex) in tableLines" :key="lineitem">
            <swiper-item>
              <view class="leftrow" :id="'leftrow-' + ID + '-' + lineindex">
                <view class="auto-row" v-for="(item, index) in tableData" :key="index" :class="{ 'no-r-3': (index + 1) % 3 === 0, 'no-r-2': (index + 1) % 2 === 0 }">
                  <template v-if="index >= lineindex * showListLine * showListType && index < lineindex * showListLine * showListType + showListLine * showListType">
                    <view :class="'list ' + (item.StoreCount == 0 && !item.SysfunctionResUrl ? 'disabled' : '')" @click="gotoPage" :data-url="item.SysfunctionResUrl ? item.SysfunctionResUrl : item.url">
                      <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
                        <image mode="widthFix" :src="item.Photo" @load="imgLoad" :style="'width: ' + imgw + ';height: ' + imgh + ';'"></image>
                        <view class="soldout" v-if="!item.SysfunctionResUrl">已售罄</view>
                        <view v-if="!!item.goodsLable && showListType == 2" class="goodslable">
                          <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
                        </view>
                      </view>

                      <view class="bottom">
                        <view class="title" v-if="showListItemStyle.name">{{ item.Title }}</view>
                        <view class="freetags" v-if="!item.SysfunctionResUrl">
                          <view class="tag-line" v-if="showListItemStyle.tips">
                            <block v-for="(promotionItem, index1) in item.PromotionTypeList" :key="promotionItem.promotionkey">
                              <template v-if="showListType == 1 ? true : index1 < 3">
                                <text class="tag">{{ promotionItem.PromotionName }}</text>
                              </template>
                            </block>
                          </view>
                          <view v-else></view>
                          <view class="btn-item" :style="'background-image: url(' + showListItemStyle.buttonPic + ')'" v-if="showListType != 3 && showListItemStyle.button"></view>
                        </view>
                        <view class="center-text tag-line" v-if="!item.SysfunctionResUrl && showListItemStyle.sale">
                          <text class="cleft" :style="'color: ' + showListItemStyle.color">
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
                          <view class="oldprice" v-if="showListItemStyle.line && item.MarketPrice > 0 && item.MarketPrice > item.Price"> {{ item.MarketPrice }}元 </view>
                        </view>
                        <view class="btn" v-if="!item.SysfunctionResUrl && showListType == 3 && showListItemStyle.button">
                          <view class="btn-item" :style="'background-image: url(' + showListItemStyle.buttonPic + ')'"></view>
                        </view>
                      </view>
                    </view>
                  </template>
                </view>
              </view>
            </swiper-item>
          </block>
        </swiper>
      </view>
      <view v-if="ProductDataSource == 1 && tableData.length" :class="'waterfall ' + (showListType == 2 ? 'wstyleClass1' : '') + ' ' + (showListType == 1 ? 'wstyleClass2' : '') + ' ' + (showListType == 3 ? 'wstyleClass3' : '')">
        <view class="leftrow" v-if="showListStyle == 1">
          <view :class="'list shadow-box ' + (item.disabled ? 'disabled' : '')" @click="gotoPage" :data-url="item.url" v-for="(item, index) in tableData" :key="index">
            <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <image mode="widthFix" :src="item.Photo" :style="'width: ' + imgw + ';height: ' + imgh + ';'"></image>
              <view class="soldout" v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">已售罄</view>
              <view class="soldout" v-if="dateNow > item.end">已结束</view>
              <block v-if="dateNow > item.end && IsShowCountDown && showListType == 1">
                <view class="tag3 end">
                  <view class="tit">已结束</view>
                </view>
              </block>
              <block v-if="IsShowCountDown && item.Type != 1">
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
                        <text class="bar">{{ item.day }}</text>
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
                        <text class="bar b">{{ item.time.hour }}</text>
                        <text>:</text>
                        <text class="bar b">{{ item.time.minute }}</text>
                        <text>:</text>
                        <text class="bar b">{{ item.time.second }}</text>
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
              <view class="title" v-if="showListItemStyle.name">{{ item.Name }}</view>
              <view class="center-text" v-if="showListItemStyle.sale">
                <text class="cleft" :style="'color: ' + showListItemStyle.color">
                  <text class="ct2" v-if="item.showPriceOnly">￥{{ item.Price }}</text>
                  <text class="ct2" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                </text>
                <view class="oldprice" v-if="showListItemStyle.line && item.MarketPrice > 0">{{ item.MarketPrice }}</view>
              </view>
            </view>
          </view>
        </view>
        <swiper v-if="showListStyle == 2" :style="'height: ' + modelHeight + 'px;width: 100%'" :current="currentSwiper">
          <block v-for="(lineitem, lineindex) in tableLines" :key="lineitem">
            <swiper-item>
              <view class="leftrow" :id="'leftrow-' + ID + '-' + lineindex">
                <view class="auto-row" v-for="(item, index) in tableData" :key="index" :class="{ 'no-r-3': (index + 1) % 3 === 0, 'no-r-2': (index + 1) % 2 === 0 }">
                  <template v-if="index >= lineindex * showListLine * showListType && index < lineindex * showListLine * showListType + showListLine * showListType">
                    <view :class="'list shadow-box ' + (item.disabled ? 'disabled' : '')" @click="gotoPage" :data-url="item.url">
                      <view :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
                        <image mode="widthFix" :src="item.Photo" :style="'width: ' + imgw + ';height: ' + imgh + ';'" @load="imgLoad"></image>
                        <view class="soldout" v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">已售罄</view>
                        <view class="soldout" v-if="dateNow > item.end">已结束</view>
                        <block v-if="dateNow > item.end && IsShowCountDown && showListType == 1">
                          <view class="tag3 end">
                            <view class="tit">已结束</view>
                          </view>
                        </block>
                        <block v-if="IsShowCountDown && item.Type != 1">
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
                                  <text class="bar">{{ item.day }}</text>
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
                                  <text class="bar b">{{ item.time.hour }}</text>
                                  <text>:</text>
                                  <text class="bar b">{{ item.time.minute }}</text>
                                  <text>:</text>
                                  <text class="bar b">{{ item.time.second }}</text>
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
                        <view class="title" v-if="showListItemStyle.name">{{ item.Name }}</view>
                        <view class="center-text" v-if="showListItemStyle.sale">
                          <text class="cleft" :style="'color: ' + showListItemStyle.color">
                            <text class="ct2" v-if="item.showPriceOnly">￥{{ item.Price }}</text>
                            <text class="ct2" v-if="!item.showPriceOnly">{{ item.payment }}</text>
                          </text>
                          <view class="oldprice" v-if="showListItemStyle.line && item.MarketPrice > 0">{{ item.MarketPrice }}</view>
                        </view>
                      </view>
                    </view>
                  </template>
                </view>
              </view>
            </swiper-item>
          </block>
        </swiper>
      </view>
    </block>

    <!-- loading -->
    <view class="loading" v-if="loading">
      <view></view>
      <view></view>
      <view></view>
      <view></view>
      <view></view>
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

        //当前分类id
        currentIndex: 0,

        //当前分类高亮
        cateArr: [],

        //一级分类列表
        parentCategoryID: 0,

        //一级分类ID
        sid: 0,

        //当前店铺ID
        isChange: false,

        showtab: true,
        linecolumn: '',
        showType: '',
        ShoppingChoiseClassify: '',
        isMore: false,
        categroyTitle: '',
        moreUrl: '',
        imgw: '330rpx',
        imgh: '330rpx',
        tableLines: 0,
        tableLineh: 556,
        showTitle: 0,

        //显示标题
        showTitleType: 0,

        //标题样式：0、无；1、一个标题；2、多个标题切换
        showMore: true,

        //显示更多
        showListType: 1,

        // 1 一列 2 两列 3 三列
        showListStyle: 1,

        // 1 平铺 2 滑动
        showListLine: 1,

        // 显示行数
        showListNumber: 12,

        // 展示列表个数
        showListItemStyle: {
          name: true,
          sale: true,
          color: '#f5a623',
          line: true,
          tips: true,
          button: true,
          buttonPic: '',
        },

        ID: null,
        modelHeight: 100,
        ProductDataSource: 2,
        dateNow: null,
        timeDiff: null,
        intervalStarted: false,
        setTimeInterval: null,
        IsShowCountDown: false,
        currentSwiper: 0,
        ProductDisplayStyle: '',
        showSoldout: '',
        tuanListType: '',
        jifen: '',

        promotionItem: {
          promotionkey: '',
          PromotionName: '',
        },

        lineitem: '',
        lineindex: '',
      }
    },
    props: {
      datas: {
        type: Object,
        default: () => ({}),
      },
    },
    methods: {
      _click(e) {
        const that = this
        const id = e.currentTarget.dataset.id
        const index = e.currentTarget.dataset.index
        const type = e.currentTarget.dataset.type

        if (id + '-' + index == this.currentIndex || this.loading) {
          return
        }

        this.setData({
          currentId: id,
          currentIndex: id + '-' + index,
          pageIndex: 0,
          isAll: false,
          isChange: true,
          tableData: [],
          currentSwiper: 0,
        })

        if (this.ProductDataSource === 1) {
          this.getTuanList(id, [])
        } else {
          if (type == 1) {
            that.getProductList(id)
          } else {
            if (type == 2) {
              that.GetList(id)
            }
          }
        }
      },

      //跳转链接
      gotoPage(e) {
        if (e.currentTarget.dataset.url) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        }
      },

      async getCates(list) {
        if (!list || !list.length) {
          return
        }

        list.sort(function (a, b) {
          return a.Rank - b.Rank
        })
        const that = this
        const res = await this.$axios({
          url: `api/shopping/category/GetCategoriesName`,
          data: {
            MallId: that.$store.getters.mid,
            CategoryIds: list.map((m) => {
              return {
                CategoryId: m.CategoryID,
                CategoryType: m.CategoryType,
              }
            }),
          },
        })
        if (res && res.d && res.d.length) {
          const arr = []
          list.forEach((f) => {
            const item = res.d.find((e) => e.CategoryId === f.CategoryID)

            if (item) {
              arr.push({ ...item, ShowCategoryName: f.ShowCategoryName })
            }
          })

          if (that.showTitle && that.showTitleType == 1) {
            let _moreUrl = ''

            if (arr[0].CategoryType == 1) {
              _moreUrl = `/v/shopping/productlist?cateID=${arr[0].CategoryId}`
            } else {
              if (arr[0].CategoryType == 2) {
                _moreUrl = `/v/shopping/chosenlist?cid=${arr[0].CategoryId}`
              }
            }

            that.setData({
              categroyTitle: arr[0].ShowCategoryName || arr[0].CategoryName,
              moreUrl: _moreUrl,
            })
          }

          if (that.showTitle && that.showTitleType == 2) {
            that.setData({
              topArr: arr,
              currentId: arr[0].CategoryId,
              currentIndex: arr[0].CategoryId + '-' + 0,
            })
          }

          if (arr[0].CategoryType == 1) {
            that.getProductList(arr[0].CategoryId)
          } else {
            if (arr[0].CategoryType == 2) {
              that.GetList(arr[0].CategoryId)
            }
          }
        }
      },

      // 精选分类
      async getProductList(id) {
        const that = this
        this.setData({
          loading: true,
        })
        const res = await this.$axios({
          url: `api/shopping/Product/GetProductList?_mid=${that.$store.getters.mid}`,
          data: {
            categoryId: id,
            ps: that.showListNumber,
            pi: 1,
          },
        })
        if (res.d) {
          let data = res.d.ProducList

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
          }

          if (data) {
            data = data.filter((f, i) => i < 12)
            const goodsIds = []
            data.map((item) => {
              item.Photo = that.$common.formatImgUrl(item.PhotoDefault.replace(/\/\/i1.mallcoo.cn/g, ''), 330, 330, 1, 100, '_raw')
              item.url = `/v/shopping/detail/detail?id=${item.ID}`
              item.Title = item.Name
              item.Point = item.Bonus
              goodsIds.push(item.ID)
              item.ProductId = item.ID
            })

            if (that.isChange) {
              that.tableData = []
            }

            if (that.showListType == 2) {
              res.d.ProducList[0].showGoodsLable = true
            } else {
              res.d.ProducList[0].showGoodsLable = false
            }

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
                that.setData({
                  tableData: res,
                  loading: false,
                  isChange: false,
                  tableLines: that.showListStyle == 2 ? Math.ceil(data.length / (that.showListLine * that.showListType)) : 0,
                })
              })
              .catch((res) => {
                that.setData({
                  tableData: data,
                  loading: false,
                  isChange: false,
                  tableLines: that.showListStyle == 2 ? Math.ceil(data.length / (that.showListLine * that.showListType)) : 0,
                })
              })
          }
        }
      },

      // 聚合分类
      async GetList(id) {
        const that = this
        this.setData({
          loading: true,
        })
        const res = await this.$axios({
          url: `api/shopping/Chosen/GetList?_mid=${this.$store.getters.mid}&cid=${id}`,
          data: {},
        })
        if (res.d) {
          let data = res.d.ProductList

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
          }

          if (data) {
            const _ProductCategoryList = res.d.ProductCategoryList
            const goodsIds = []
            data = data.filter((f, i) => i < that.showListNumber)
            data.map((item) => {
              item.Photo = that.$common.formatImgUrl(item.Photo, 330, 330, 1, 100, '_raw')
              goodsIds.push(item.ItemID)
              item.ProductId = item.ItemID
              item.url = `/v/shopping/detail/detail?id=${item.ItemID}`

              const ProductCategory = _ProductCategoryList.find((f) => f.ID === item.CategoryID)
              item.Photo_Decorate = ProductCategory && ProductCategory.Photo_Decorate ? that.$common.formatImgUrl(ProductCategory.Photo_Decorate, 330, 330, 1, 100, '_raw') : ''
            })

            if (that.isChange) {
              that.tableData = []
            }

            if (that.showListType == 2) {
              res.d.ProductList[0].showGoodsLable = true
            } else {
              res.d.ProductList[0].showGoodsLable = false
            }

            that.$common
              .handleOrignalData(
                {
                  goodsMark: 'imageLabal',
                  goodsIds: goodsIds,
                  dataType: '',
                },
                res.d.ProductList
              )
              .then((res) => {
                that.setData({
                  tableData: data,
                  loading: false,
                  isChange: false,
                  tableLines: that.showListStyle == 2 ? Math.ceil(data.length / (that.showListLine * that.showListType)) : 0,
                })
              })
              .catch((res) => {
                that.setData({
                  tableData: data,
                  loading: false,
                  isChange: false,
                  tableLines: that.showListStyle == 2 ? Math.ceil(data.length / (that.showListLine * that.showListType)) : 0,
                })
              })
          }
        }
      },

      //图片加载
      imgLoad(e) {
        var that = this //校验是否加载完毕
        uni
          .createSelectorQuery()
          .in(that)
          .select(`#leftrow-${that.ID}-0`)
          .boundingClientRect((rect) => {
            if (rect != null) {
              that.setData({
                modelHeight: rect.height,
              })
            }
          })
          .exec()
      },

      async getTuanList(id, list) {
        this.setData({
          loading: true,
        })
        const that = this

        if (list) {
          list.sort(function (a, b) {
            return a.Rank - b.Rank
          })
        }

        const _CategoryId = list && list.length ? list[0].CategoryID : 0

        const postData = {
          MallId: this.$store.getters.mid,
          CategoryId: id || _CategoryId,
          PageIndex: 0,
          Count: that.showListNumber,
          DataSource: 10,
          QueryCategory: true,
          QueryListType: true,
        }

        const res = await this.$axios({
          url: 'api/tuan/Tuan/List',
          data: postData,
        })

        that.setData({
          loading: false,
        })

        if (res && res.m === 1) {
          if (list && list.length) {
            const arr = []
            list.forEach((f) => {
              if (f.CategoryID === 0) {
                arr.push(f)
              } else {
                const item = res.d.Categories.find((e) => e.Id === f.CategoryID)

                if (item) {
                  arr.push({ ...item, ShowCategoryName: f.ShowCategoryName || item.Name, CategoryId: f.CategoryID })
                }
              }
            })

            if (that.showTitle && that.showTitleType == 1) {
              const _moreUrl = `${that.$store.getters.domain}a/tuan/${this.$store.getters.mid}/tuan/index?cid=${arr.length ? arr[0].CategoryId : 0}`
              that.setData({
                categroyTitle: arr.length ? arr[0].ShowCategoryName : '',
                moreUrl: _moreUrl,
              })
            }

            if (that.showTitle && that.showTitleType == 2) {
              that.setData({
                topArr: arr,
                currentId: id || (arr.length ? arr[0].CategoryId : 0),
                currentIndex: id ? id + '-' + 0 : arr.length ? arr[0].CategoryId + '-' + 0 : 0,
              })
            }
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
          }

          if (data) {
            const list = []
            const goodsIds = []

            for (let i = 0; i < result.Tuans.length; i++) {
              goodsIds.push(result.Tuans[i].Id)
              const start = +new Date(result.Tuans[i].BeginTime * 1000) //团购开始时间

              const end = +new Date(result.Tuans[i].EndTime * 1000) //团购结束时间

              const _image = result.Tuans[i].SmallImage || result.Tuans[i].BigImage
              result.Tuans[i].Photo = that.$common.formatImgUrl(_image, 330, 330, 1, 100, '_raw')
              result.Tuans[i].url = that.$store.getters.domain + 'a/tuan/' + this.$store.getters.mid + '/tuan/detail?tid=' + result.Tuans[i].Id //跳转链接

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

            if (that.showListStyle == 2) {
              that.setData({
                showSoldout: showSoldout,
                tuanListType: tuanListType,
                tableData: list,
                loading: false,
                isChange: false,
                tableLines: Math.ceil(data.length / (that.showListLine * that.showListType)),
              })
              that.handleInterval()
            } else {
              that.setData({
                showSoldout: showSoldout,
                tuanListType: tuanListType,
                tableData: list,
                loading: false,
                isChange: false,
              })
              that.handleInterval()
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
        }) //todo 开启定时器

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
        const list = this.tableData
        let dateNow = this.dateNow

        if (list.length === 0) {
          return
        }

        const goodsIds = []

        for (const i in list) {
          goodsIds.push(list[i].Id)
          const tuan = list[i]

          if (dateNow < tuan.start) {
            //团购未开始
            const leftTime = parseInt((tuan.start - dateNow) / 1000)
            const day = parseInt(leftTime / 3600 / 24)

            if (day == 0) {
              //团购开始倒计时
              tuan.time = this.wen(leftTime)
            }

            tuan.day = day
          } else {
            if (dateNow < tuan.end) {
              //团购进行中
              const endTime = parseInt((tuan.end - dateNow) / 1000)
              const endday = parseInt(endTime / 3600 / 24)

              if (endday == 0) {
                //团购开始倒计时
                tuan.time = this.wen(endTime)
              }

              tuan.endday = endday
            }
          }

          list[i] = tuan
        }

        dateNow += 1000
        this.setData({
          tableData: list,
          dateNow: dateNow,
        })
      },
      timeInterval() {
        const that = this
        const setTimeInterval = setInterval(function () {
          that.countDown()
        }, 1000)
        that.setTimeInterval = setTimeInterval
      },
      setData(obj) {
        const arr = Object.keys(obj)
        if (!arr.length) return
        arr.forEach((f) => {
          this[f] = obj[f]
        })
      },
      initData() {
        const val = this.datas
        if (!val) return
        this.setData({
          showTitle: val.IsShowTitle,
          showTitleType: val.TitleStyle,
          showMore: val.IsOpenMore,
          showListType: val.StyleChoise,
          showListStyle: val.ShowEffect,
          showListLine: val.ShowLineCount,
          showListNumber: val.ShowGoodsCount,
          showListItemStyle: {
            name: val.IsShowGoodsName,
            sale: val.IsShowGoodsPrice,
            color: val.GoodsPriceColor,
            line: val.IsShowScribingPrice,
            tips: val.IsShowDiscountTab,
            button: val.IsShowButton,
            buttonPic: val.ButtonImg ? this.$common.formatImgUrl(val.ButtonImg) : '',
          },
          ID: val.ID,
          ProductDataSource: val.ProductDataSource,
          IsShowCountDown: val.IsShowCountDown,
        })

        if (val.ProductDataSource === 1) {
          this.getTuanList(null, val.GoodsCategoryItems)
        } else {
          this.getCates(val.GoodsCategoryItems)
        }

        if (val.StyleChoise == 1) {
          this.setData({
            imgw: '180rpx',
            imgh: '180rpx',
            tableLineh: 260,
          })
        } else {
          if (val.StyleChoise == 3) {
            this.setData({
              imgw: '212rpx',
              imgh: '212rpx',
              tableLineh: 440,
            })
          }
        }
      },
    },
    created() {
      this.jifen = this.$store.getters.ext.jifen
      this.initData()
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-shopping-model.scss';
</style>
