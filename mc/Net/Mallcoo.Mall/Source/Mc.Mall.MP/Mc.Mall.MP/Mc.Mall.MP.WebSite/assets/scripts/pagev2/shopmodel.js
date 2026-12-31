// 商品货架左侧展示组件
let hasMounted = false
const ShopModelComp = Vue.extend({
  template: `
    <div class="shop_model_comp">
      <div class="w-head" v-if="topArr.length && showTitleType == 2 && tableData.length" scroll-left="0" :scroll-x="true" :class="showtab ? 'dis_block' : 'dis_none'">
        <div class="w-ul">
          <div :class="'w-li ' + (currentIndex == item.CategoryId + '-' + index ? 'active' : '')" :data-id="item.CategoryId" :data-type="item.CategoryType" :data-index="index" v-for="(item, index) in topArr" :key="index">
            {{ item.ShowCategoryName || item.CategoryName }}
          </div>
        </div>
      </div>
      <div class="s-p-h" v-if="showTitle && showTitleType == 1 && categroyTitle && tableData.length">
        <div class="s-p-t">{{ categroyTitle }}</div>
        <div class="s-p-m" :data-url="moreUrl" v-if="showMore">
          更多
          <div class="uiconfont uicon-arrow s-p-m-i"></div>
        </div>
      </div>

      <div v-if="ProductDataSource == 2 && tableData.length" :class="'waterfall ' + (showListType == 2 ? 'wstyleClass1' : '') + ' ' + (showListType == 1 ? 'wstyleClass2' : '') + ' ' + (showListType == 3 ? 'wstyleClass3' : '')">
        <div class="leftrow">
          <div
            v-for="(item, index) in tableData"
            :data-url="item.SysfunctionResUrl ? item.SysfunctionResUrl : item.url"
            :key="index"
            v-show="index < limitListNumber"
            :class="{ 'list auto-row': true, disabled: item.StoreCount == 0 && !item.SysfunctionResUrl, 'no-r-3': (index + 1) % 3 === 0, 'no-r-2': (index + 1) % 2 === 0 }"
          >
            <div :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <img mode="widthFix" :src="item.Photo" :style="'width: ' + imgw + ';height: ' + imgh + ';'"></img>
              <img mode="widthFix" class="mask-photo" :src="item.Photo_Decorate" v-if="item.Photo_Decorate" :style="'width: ' + imgw + ';height: ' + imgh + ';'"></img>
              <div class="soldout" v-if="!item.SysfunctionResUrl">已售罄</div>
              <div v-if="!!item.goodsLable && showListType == 2" class="goodslable">
                <img class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></img>
              </div>
            </div>

            <div class="bottom">
              <div class="title" v-if="showListItemStyle.name">{{ item.Title }}</div>
              <div class="freetags" v-if="!item.SysfunctionResUrl">
                <div class="tag-line" v-if="showListItemStyle.tips">
                  <template v-for="(promotionItem, index1) in item.PromotionTypeList" :key="promotionItem.promotionkey">
                    <template v-if="showListType == 1 ? true : index1 < 3">
                      <span class="tag">{{ promotionItem.PromotionName }}</span>
                    </template>
                  </template>
                </div>
                <div v-else></div>
                <div class="btn-item" :style="'background-image: url(' + showListItemStyle.buttonPic + ')'" v-if="showListType != 3 && showListItemStyle.button"></div>
              </div>
              <div class="center-text" v-if="!item.SysfunctionResUrl && showListItemStyle.sale">
                <span class="cleft" :style="'color: ' + showListItemStyle.color">
                  <span class="ct2" v-if="item.Point > 0">
                    {{ item.Point }}
                    <span class="f24">{{ jifen }}</span>
                  </span>
                  <span class="ct1" v-if="item.Price > 0 && item.Point > 0">
                    <span class="f24">+</span>
                    {{ item.Price }}
                    <span class="f24">元</span>
                  </span>
                  <span class="ct2" v-if="item.Price >= 0 && item.Point <= 0">
                    {{ item.Price }}
                    <span class="f24">元</span>
                  </span>
                </span>
                <div class="oldprice tag-line" v-if="showListItemStyle.line && item.MarketPrice > 0 && item.MarketPrice > item.Price">{{ item.MarketPrice }}元</div>
              </div>
              <div class="btn" v-if="!item.SysfunctionResUrl && showListType == 3 && showListItemStyle.button">
                <div class="btn-item" :style="'background-image: url(' + showListItemStyle.buttonPic + ')'"></div>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div v-else-if="ProductDataSource == 1 && tableData.length" :class="'waterfall ' + (showListType == 2 ? 'wstyleClass1' : '') + ' ' + (showListType == 1 ? 'wstyleClass2' : '') + ' ' + (showListType == 3 ? 'wstyleClass3' : '')">
        <div class="leftrow">
          <div :class="{'list shadow-box auto-row': true, 'disabled' : item.disabled, 'no-r-3': (index + 1) % 3 === 0, 'no-r-2': (index + 1) % 2 === 0}" :data-url="item.url" v-for="(item, index) in tableData" :key="index" v-show="index < limitListNumber">
            <div :class="'top-img ' + (item.showExtantLabel ? 'extanttips' : '')">
              <img mode="widthFix" :src="item.Photo" :style="'width: ' + imgw + ';height: ' + imgh + ';'"></img>
              <div class="soldout" v-if="showSoldout && item.Stock == 0 && dateNow <= item.end">已售罄</div>
              <div class="soldout" v-if="dateNow > item.end">已结束</div>
              <template v-if="dateNow > item.end && IsShowCountDown && showListType == 1">
                <div class="tag3 end">
                  <div class="tit">已结束</div>
                </div>
              </template>
              <template v-if="IsShowCountDown && item.Type != 1">
                <div v-if="dateNow < item.start">
                  <div v-if="item.day == 0">
                    <div class="tag3">
                      <div class="tit">距离开始时间</div>
                      <div class="time">
                        <span class="bar">{{ item.time.hour }}</span>
                        <span>:</span>
                        <span class="bar">{{ item.time.minute }}</span>
                        <span>:</span>
                        <span class="bar">{{ item.time.second }}</span>
                      </div>
                    </div>
                  </div>
                  <div v-else>
                    <div class="tag3">
                      <div class="tit">开抢剩余时间</div>
                      <div class="time">
                        <span class="bar">{{ item.day }}</span>
                        天
                      </div>
                    </div>
                  </div>
                </div>
                <div v-else-if="dateNow < item.end">
                  <div v-if="item.endday == 0">
                    <div class="tag3 end">
                      <div class="tit">距离结束时间</div>
                      <div class="time">
                        <span class="bar b">{{ item.time.hour }}</span>
                        <span>:</span>
                        <span class="bar b">{{ item.time.minute }}</span>
                        <span>:</span>
                        <span class="bar b">{{ item.time.second }}</span>
                      </div>
                    </div>
                  </div>
                  <div v-else>
                    <div class="tag3 end">
                      <div class="tit">距离结束时间</div>
                      <div class="time">
                        <span class="bar">{{ item.endday }}</span>
                        天
                      </div>
                    </div>
                  </div>
                </div>
              </template>
            </div>

            <div class="bottom ped-bot">
              <div class="title" v-if="showListItemStyle.name">{{ item.Name }}</div>
              <div class="center-text" v-if="showListItemStyle.sale">
                <span class="cleft" :style="'color: ' + showListItemStyle.color">
                  <span class="ct2" v-if="item.showPriceOnly">￥{{ item.Price }}</span>
                  <span class="ct2" v-if="!item.showPriceOnly">{{ item.payment }}</span>
                </span>
                <div class="oldprice" v-if="showListItemStyle.line && item.MarketPrice > 0">{{ item.MarketPrice }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>
      <img src="/assets/img/picks/shopgoods22.png"  v-else />

    </div>
  `,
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
      categroyTitle: '商品',
      moreUrl: '',
      imgw: '141px',
      imgh: '141px',
      tableLines: 0,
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
  
      limitListNumber: 12,
  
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
  
      datas: {
  
      },
      mid: '',
      domain: '', 
      imgdomain: 'https://i1.mallcoo.cn/',
      originDatas: {
        "Attributes": [{
          "Name": "margin-top",
          "Value": "1px"
        }],
        "IsShowTitle": true,
        "TitleStyle": 1,
        "IsOpenMore": true,
        "StyleChoise": 2,
        "ShowEffect": 1,
        "ShowLineCount": 3,
        "ShowGoodsCount": 12,
        "ProductDataSource": 2,
        "IsShowGoodsName": true,
        "IsShowGoodsPrice": true,
        "GoodsPriceColor": "rgba(239,17,17,1)",
        "IsShowScribingPrice": true,
        "IsShowDiscountTab": true,
        "IsShowCountDown": false,
        "IsShowButton": true,
        "ButtonImg": "sp_mall/6d/va/3e/3b-e197-42d1-a47b-daa9f845e1ae.png",
        "GoodsCategoryItems": [],
        "PageAsse": 113,
        "PageAsseID": 2373,
        "PlatForm": 0,
        "PageType": 5,
        "BgPhoto": null,
        "BgColor": null,
        "FontColor": null,
        "MarginTop": 0,
        "MarginLeft": 0,
        "MarginRight": 0,
        "top": "98px",
        "attr": {
          "margin-top": "2rpx"
        },
        "playTime": 0
      }
    }
  },
  methods: {
    $axios({url, data}) {
      const _this = this
      return new Promise((resolve, reject) => {
        $.ajax({
          type: 'post',
          dataType: 'json',
          url: _this.domain + url,
          data: data,
          success: (res) => {
            resolve(res)
          },
          error: (res) => {
            resolve(res)
          },
        })
      })
    },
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
        url: `api/shopping/mp/category/GetCategoriesName`,
        data: {
          MallId: that.mid,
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
          const item = res.d.find((e) => e.CategoryId == f.CategoryID)

          if (item) {
            arr.push({ ...item, ShowCategoryName: f.ShowCategoryName })
          }
        })

        let _moreUrl = ''
        that.setData({
          categroyTitle: arr[0].ShowCategoryName || arr[0].CategoryName,
          moreUrl: _moreUrl,
          topArr: arr,
          currentId: arr[0].CategoryId,
          currentIndex: arr[0].CategoryId + '-' + 0,
        })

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
        url: `api/shopping/mp/Product/GetProductList?_mid=${that.mid}`,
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
            item.Photo = that.formatImgUrl(item.PhotoDefault.replace(/\/\/i1.mallcoo.cn/g, ''), 330, 330, 1, 100, '_raw')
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

          that.handleOrignalData(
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
        url: `api/shopping/mp/Chosen/GetList?_mid=${this.mid}&cid=${id}`,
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
            item.Photo = that.formatImgUrl(item.Photo, 330, 330, 1, 100, '_raw')
            goodsIds.push(item.ItemID)
            item.ProductId = item.ItemID
            item.url = `/v/shopping/detail/detail?id=${item.ItemID}`

            const ProductCategory = _ProductCategoryList.find((f) => f.ID == item.CategoryID)
            item.Photo_Decorate = ProductCategory && ProductCategory.Photo_Decorate ? that.formatImgUrl(ProductCategory.Photo_Decorate, 330, 330, 1, 100, '_raw') : ''
          })

          if (that.isChange) {
            that.tableData = []
          }

          if (that.showListType == 2) {
            res.d.ProductList[0].showGoodsLable = true
          } else {
            res.d.ProductList[0].showGoodsLable = false
          }
          that.handleOrignalData(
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
      handleOrignalData(changeData, orignalData) {
          const that = this
      return new Promise(async (resolve, reject) => {
        const res = await this.$axios({
          url: `api/shopping/mp/product/GetExpandForList`,
          data: {
            mallId: that.mid,
            ProductIds: changeData.goodsIds,
          },
        })
    
        if (res.m === 1) {
          orignalData.forEach((item) => {
            if (this.isNullOrEmpty(orignalData[0]?.showGoodsLable) || orignalData[0].showGoodsLable) {
              res?.d?.ProductLabelList.forEach((itemr) => {
                if (itemr.ProductId == item.ProductId) {
                  item.goodsLable = this.formatImgUrl(itemr.LabelUrl, undefined, undefined, 0, 100, 'jpg')
                }
              })
            }
  
            if (this.isNullOrEmpty(orignalData[0]?.showExtantMark) || orignalData[0].showExtantMark) {
              res?.d?.ProductPreSaleList.forEach((itemr) => {
                if (itemr.ProductId == item.ProductId) {
                  item.showExtantLabel = true
                }
              })
            }
  
            res?.d?.ProductPriceList.forEach((itemr) => {
              if (itemr.ProductId == item.ProductId) {
                item.PromotionTypeList = itemr.PromotionTypeList
  
                if (!!itemr.ActivityPrice) {
                  item.Bonus = itemr.ActivityPrice.Points
                  item.Point = itemr.ActivityPrice.Points
                  item.Price = itemr.ActivityPrice.Price
                  item.url = `${item.url}&propertyValueIds=${itemr.ActivityPrice.PropertyValueIds}`
                }
              }
            })
          })
          resolve(orignalData)
        } else {
          reject(orignalData)
        }
      })
    },
    isNullOrEmpty(value) {
      if (value == null || String.prototype.trim.call(value) === '' || (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))) {
        return true
      } else {
        return false
      }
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
        MallId: this.mid,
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
              const item = res.d.Categories.find((e) => e.Id == f.CategoryID)

              if (item) {
                arr.push({ ...item, ShowCategoryName: f.ShowCategoryName || item.Name, CategoryId: f.CategoryID })
              }
            }
          })

          const _moreUrl = `${that.domain}a/tuan/${this.mid}/tuan/index?cid=${arr.length ? arr[0].CategoryId : 0}`
          that.setData({
            categroyTitle: arr.length ? arr[0].ShowCategoryName : '',
            moreUrl: _moreUrl,
            topArr: arr,
            currentId: id || (arr.length ? arr[0].CategoryId : 0),
            currentIndex: id ? id + '-' + 0 : arr.length ? arr[0].CategoryId + '-' + 0 : 0,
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
        }

        if (data) {
          const list = []
          const goodsIds = []

          for (let i = 0; i < result.Tuans.length; i++) {
            goodsIds.push(result.Tuans[i].Id)
            const start = +new Date(result.Tuans[i].BeginTime * 1000) //团购开始时间

            const end = +new Date(result.Tuans[i].EndTime * 1000) //团购结束时间

            const _image = result.Tuans[i].SmallImage || result.Tuans[i].BigImage
            result.Tuans[i].Photo = that.formatImgUrl(_image, 330, 330, 1, 100, '_raw')
            result.Tuans[i].url = that.domain + 'a/tuan/' + this.mid + '/tuan/detail?tid=' + result.Tuans[i].Id //跳转链接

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
    formatImgUrl(value, width, height, type, quality, folder, shape) {
      type = type || 0
      quality = quality || 80
      shape = shape || 1
      if (value === undefined || value === '' || value === null) {
        switch (shape) {
          case 1:
            return 'https://i1.mallcoo.cn/sp_mall/6fx1p73c-ec00-46a2-81b2-b3e892d47ce1.png'
          case 2:
            return 'https://i1.mallcoo.cn/sp_mall/6bx9pa0c-0533-4c1d-bacf-c4bb160ea6b6.png'
          case 3:
            return 'https://i1.mallcoo.cn/sp_mall/63xcpf14-7fae-4116-ab3f-ee37703a2f60.png'
          case 4:
            return 'https://i1.mallcoo.cn/sp_mall/68x0pf99-466f-4d2c-81ac-257c37f878a2.png'
        }
      } //转成https
    
      // 处理图片开头是undefined的情况
      if (value.startsWith('undefined')) {
        value = value.substring(9)
      }
    
      if (value.startsWith('//')) {
        value = 'https:' + value
        return value
      }
    
      //如果原来就是图片链接
      if (value.startsWith('https')) {
        return value
      }
    
      if (value.startsWith('http')) {
        return 'https' + value.substring(4)
      }
    
      let _imgUrl = ''
      const arr = value.toString().split('/')
      const folders = arr[arr.length - 1].split('.')
      let _folder = folders[folders.length - 1]
    
      if (folder === 'png') {
        _folder = 'png'
      } else if (!folder && _folder === 'png') {
        _folder = 'jpg'
      }
    
      folders.pop()
      const len = folders.join('').split('-')[0].length
      arr[arr.length - 1] = folders.join('')
    
      for (let i = arr.length - 1; i >= 0; i--) {
        if ((len === 2 && i >= arr.length - 4) || (len === 8 && i >= arr.length - 1)) {
          _imgUrl = arr[i] + _imgUrl
        } else {
          _imgUrl = arr[i] + '/' + _imgUrl
        }
      }
      _imgUrl = this.imgdomain + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
      return _imgUrl
    },
    updateComp(_datas, isNeedRequest) {
      if(_datas && _datas.ProductDataSource && _datas.ProductDataSource != this.originDatas.ProductDataSource) {
        this.setData({tableData: []})
      }
      if(_datas && _datas.GoodsCategoryItems && !_datas.GoodsCategoryItems.length) {
        this.setData({tableData: []})
      }
      console.log(_datas, 'update')
      const val = Object.assign(this.originDatas, _datas || {})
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
          buttonPic: val.ButtonImg ? this.formatImgUrl(val.ButtonImg) : '',
        },
        ID: val.ID,
        ProductDataSource: val.ProductDataSource,
        IsShowCountDown: val.IsShowCountDown,
      })

      if (val.StyleChoise == 1) {
        this.setData({
          imgw: '77px',
          imgh: '77px',
        })
      } else if (val.StyleChoise == 3) {
        this.setData({
          imgw: '90px',
          imgh: '90px',
        })
      } else if (val.StyleChoise == 2) {
        this.setData({
          imgw: '141px',
          imgh: '141px',
        })
      }

      if(val.ShowEffect == 2) {
        this.limitListNumber = Number(val.StyleChoise)*Number(val.ShowLineCount)
      }else {
        this.limitListNumber = val.ShowGoodsCount
      }
      if(!isNeedRequest) return
      console.log(val.ProductDataSource, 'flag')
      if (val.ProductDataSource == 1) {
        this.getTuanList(null, val.GoodsCategoryItems)
      } else if(val.ProductDataSource == 2) {
        this.getCates(val.GoodsCategoryItems)
      }
    },
  },
    created() {
    this.jifen = '积分'
    const url = new URL(window.location.href);
    const mid = url.searchParams.get('mallID');
    this.mid = mid
    this.domain = location.host.includes('mp-t') ? '//m-t.mallcoo.cn/' : '//m.mallcoo.cn/' // //'+location.host+'/
    this.updateComp(null, true)
  },
  mounted() {
    if ( hasMounted ) return
    setTimeout(() => {
      $(document).ready(function() {
        $('.dd-shopgoods .dd-pop').trigger('click');
      });  
    }, 500);
    hasMounted = true;
  }
})