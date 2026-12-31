<template>
  <view>
    <view class="categorypage pagebottom190" :style="wrapStyle">
      <!-- 搜索 -->
      <view class="search">
        <view class="serch-input" :class="showSearchPage ? 'show' : ''">
          <input class="_input" type="text" :value="txtInput" :focus="isfocus" confirm-type="search" @focus="bindfocus" @blur="bindblur" @input="bindinput" @confirm="bindconfirm" maxlength="50" placeholder="搜索商场" />
          <view class="search-icon">
            <text class="Sicon-glass iconimg _text"></text>
          </view>
          <view class="clearSearch" v-if="txtInput" @click.prevent.stop="clearSearch">
            <text class="iconfont iconshanchu1 _text"></text>
          </view>
        </view>
        <text class="cancel" v-if="showSearchPage" @tap="cancel">{{ cancleName }}</text>
      </view>
      <!-- 搜索弹框 -->
      <view class="searchpage" :class="isIphoneX ? 'isIphoneXPage' : ''" v-if="showSearchPage">
        <!-- 输入框有内容模糊列表 -->
        <block v-if="txtInput">
          <block v-if="searchData.length > 0">
            <scroll-view class="_scroll-view" scroll-y="true" @scroll="eventhandle">
              <view class="vague">
                <view class="vague-list">
                  <view class="vague-item %ellipsis" data-type="0" :data-index="searchidx" v-for="(item, searchidx) in searchData" @tap="changeMall" :key="searchidx" :data-id="item.MallId" :data-name="item.MallName">
                    {{ item.MallName }}
                  </view>
                </view>
              </view>
            </scroll-view>
          </block>
          <!-- 无数据 -->
          <block v-else>
            <!-- <view class="nohistory f_color999">当前无搜索记录</view> -->
            <view class="noshops">
              <view class="noshop-box">
                <image class="_image" src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
                <text class="_text">暂无商场</text>
              </view>
            </view>
          </block>
        </block>
        <!-- 输入框空 -->
        <block v-else>
          <!-- 有历史数据 -->
          <block v-if="searchHistoryData.length > 0">
            <view class="history">
              <view class="history-top">
                历史搜索
                <text class="iconfont iconshanchu clear _text" @tap="clearHistory"></text>
              </view>
              <view class="history-list">
                <view class="history-item %ellipsis" @tap="changeMall" :data-id="item.MallId" :data-name="item.MallName" v-for="(item, historyidx) in searchHistoryData" :key="historyidx">
                  {{ item.MallName }}
                </view>
              </view>
            </view>
          </block>
          <!-- 无数据 -->
          <block v-else>
            <view class="nohistory f_color999">当前无历史搜索记录</view>
          </block>
        </block>
        <!-- 暂无商品 !seachend-->
        <view class="noshops" v-if="searchList.length < 1 && txtInput != '' && nosearchdata">
          <view class="noshop-box">
            <image class="_image" src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
            <text class="_text">暂无商场</text>
          </view>
        </view>
      </view>
      <view class="leftMenu" v-if="!showSearchPage">
        <scroll-view class="_scroll-view" scroll-y="true">
          <view class="menuList">
            <block v-for="(navItem, idx) in mallInfoList" :key="idx">
              <view class="menu-item" :class="currentTab == idx ? 'active' : ''" :data-current="idx" @tap="checkmenu">
                <text>{{ navItem.City }}</text>
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
      <view class="rightMenu" v-if="!showSearchPage">
        <scroll-view class="_scroll-view" scroll-y="true">
          <view class="menuList">
            <!-- #ifdef MP-ALIPAY -->
            <view class="menu-location" v-if="mallInfoList[currentTab].City == '附近'">
              <image src="https://i1.mallcoo.cn/sp_mall/77w6ff68-73c2-4dd4-83c0-956cf5901d1e.png"></image>
              <text>授权定位，跳转最近项目</text>
              <view class="menu-btn" @tap="locationAuthClick">授权定位</view>
            </view>
            <!-- #endif -->
            <block v-for="(item, idx) in malllist" :key="idx" v-if="mallInfoList[currentTab].City != '附近'">
              <view class="menu-item" :class="selectMallId == item.MallId ? 'active' : ''" :data-current="idx" :data-id="item.MallId" :data-name="item.MallName" @tap="changeMall">
                <text>{{ item.MallName }}</text>
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        isIphoneX: false,
        showPlaceholder: true, //是否显示placeholder
        txtInput: '', //搜索框內容
        isfocus: false, //是否聚焦
        showSearchPage: false, //显示搜索页面
        searchHistoryData: [], //搜索历史
        searchData: [], //搜索结果
        searchEnd: true, //搜索结果是否有商品
        historyKey: 'mallhistorySeach' + this.$store.getters.mid,
        categoryData: [], //分类数据左侧
        mallInfoList: [],
        malllist: [],
        currentTab: 0, //当前选中
        selectMallId: '', //当前选中商场
        searchList: [], //搜索列表
        categoryDataList: [], //分类内容数据
        tabbarList: [],
        recommendData: {}, //推荐位
        cancleName: '取消',
        nosearchdata: false, //搜索时候无数据展示
        latitude: '',
        longitude: '',
        locationAuth: false,
      }
    },
    created() {
      const that = this
      //#ifdef MP-ALIPAY
      uni.getSetting({
        success(res) {
          console.log(res.authSetting)
          const { location = false } = res.authSetting
          that.locationAuth = location
          if (location) {
            that.getLocation()
          } else {
            that.getCategory()
          }
        },
      })
      //#endif
      //#ifndef MP-ALIPAY
      this.getLocation()
      //#endif
    },
    methods: {
      getLocation() {
        const that = this
        if (getApp().globalData.hasInitHomeLocation) {
          that.getCategory()
          return
        }
        getApp().globalData.hasInitHomeLocation = true
        this.$common.getLocation({
          succFunc: function (res) {
            if (res) {
              that.latitude = res.latitude
              that.longitude = res.longitude
            }
          },
          compFunc: function (res) {
            that.getCategory()
          },
        })
      },
      locationAuthClick() {
        const that = this
        this.$common.getLocation({
          succFunc: async function (res) {
            if (res) {
              that.latitude = res.latitude
              that.longitude = res.longitude
              that.locationAuth = true
              that.getCategory()
              if (that.mallInfoList.length) {
                let mallId = that.mallInfoList[0].Mall[0].MallId
                that.$common.setCookie('selectMallId', mallId)
                that.$store.commit('base/setMid', mallId)
                /* #ifdef MP-ALIPAY */
                await that.$store.dispatch('user/aliCardLogin', { LoginType: 1 })
                /* #endif */
                that.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replaceAll' })
              }
            }
          },
          fail(err) {
            /* #ifdef MP-ALIPAY */
            that.locationAuth = false
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '定位授权失败，请手动开启定位',
            })
            /* #endif */
          },
        })
      },
      SortAscending(a, b) {
        return a.distance - b.distance
      },
      getDistance(lat1, lng1, lat2, lng2) {
        var radLat1 = (lat1 * Math.PI) / 180.0
        var radLat2 = (lat2 * Math.PI) / 180.0
        var a = radLat1 - radLat2
        var b = (lng1 * Math.PI) / 180.0 - (lng2 * Math.PI) / 180.0
        var s = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) + Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)))
        s = s * 6378.137 // EARTH_RADIUS;
        s = Math.round(s * 10000) / 10000
        return s
      },
      getSortList(arrT) {
        const arr = arrT || []
        const that = this
        const latitude = that.latitude || ''
        const longitude = that.longitude || ''
        if (latitude == '') {
          return arr
        }
        arr.map((item) => {
          item.distance = that.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
        })
        arr.sort(that.SortAscending)
        return arr
      },
      getSortListNow(arrT) {
        const arr = arrT || []
        const that = this
        const latitude = that.latitude || ''
        const longitude = that.longitude || ''
        if (latitude == '') {
          return arr
        }
        const selectMallId = this.$common.getCookie('selectMallId') || ''
        const resultArr = []
        let curItem = null
        arr.map((item) => {
          let canAdd = true
          item.Mall = item.Mall || []
          item.Mall.forEach((itemT, index) => {
            itemT.distance = that.getDistance(latitude, longitude, itemT.Location.Latitude, itemT.Location.Longitude)
            if (index == 0) {
              item.distance = itemT.distance
            }
            if (itemT.MallId == selectMallId) {
              curItem = item
              canAdd = false
            }
          })
          item.Mall.sort(that.SortAscending)
          if (canAdd) {
            resultArr.push(item)
          }
        })
        resultArr.sort(that.SortAscending)
        if (curItem != null) {
          resultArr.unshift(curItem)
        }
        return resultArr
      },

      // 获取分类数据
      getCategory: function () {
        const self = this
        var mallInfoList = this.$store.getters.mallInfoList || []
        let malllist = []
        if (mallInfoList.length > 0) {
          mallInfoList = this.getSortListNow(mallInfoList)
        }
        console.log(mallInfoList)
        if (!this.locationAuth && mallInfoList[0]?.City != '附近') {
          mallInfoList.unshift({ City: '附近' })
        }
        if (this.locationAuth && mallInfoList[0]?.City == '附近') {
          mallInfoList.shift()
        }
        let currentTab = 0
        mallInfoList.forEach((element, index) => {
          element.Mall?.forEach((ele) => {
            if (ele.MallId == getApp().globalData.mallId) {
              currentTab = index
            }
          })
        })
        if (mallInfoList.length > 0) {
          malllist = this.getSortList(mallInfoList[currentTab]?.Mall)
        }
        self.mallInfoList = mallInfoList
        self.malllist = malllist
        self.currentTab = currentTab
        self.selectMallId = self.$common.getCookie('selectMallId') || ''
      },
      // 获取分类数据右侧
      getcategoryData: function (parentid, parentName) {
        var mallInfoList = this.$store.getters.mallInfoList
        this.mallInfoList = mallInfoList
      },
      //切换左侧分类
      checkmenu: function (event) {
        var cur = event.currentTarget.dataset.current
        var malllist = this.mallInfoList[cur].Mall
        this.currentTab = cur
        this.malllist = malllist
      },
      // 获取搜索历史数据
      getHistory: function () {},
      //输入框聚焦
      bindfocus: function () {
        this.searchHistoryList()
        this.hiddenHispanel = false
        this.showSearchPage = true
        this.searchEnd = true
        this.showPlaceholder = false
      },
      // 输入框失去焦点
      bindblur: function () {
        this.searchEnd = false
      },
      // 键盘输入触发
      bindinput: function (event) {
        var txtInput = event.detail.value
        let ishow = true
        var cancleName = '取消'
        if (txtInput) {
          ishow = false
          cancleName = '取消'
        }
        this.showPlaceholder = ishow
        this.txtInput = txtInput
        this.cancleName = cancleName
        this.searchList = []
        this.suggestJS()
      },

      // 点击完成触发
      bindconfirm: function () {
        var searchEnd = false
        this.searchEnd = searchEnd
        this.searchList = []

        this.reachBtn()
      },
      //取消
      cancel: function () {
        if (this.showPlaceholder) {
          this.txtInput = ''
          this.isfocus = false
          this.showPlaceholder = true
          this.showSearchPage = false
        } else {
          this.searchList = []
          this.reachBtn()
        }
      },
      //清空搜索内容
      clearSearch: function () {
        this.txtInput = ''
        this.isfocus = true
        this.showPlaceholder = true
        this.cancleName = '取消'
        this.hiddenHispanel = false
        this.showSearchPage = true
        this.searchEnd = true
        // this.bindfocus()
      },
      //清空历史搜索
      clearHistory: function () {
        var that = this
        uni.removeStorage({
          key: that.historyKey,
          success: function (res) {
            that.searchHistoryList()
          },
        })
      },
      /**
       * 显示主体内容
       */
      showShopWrap: function () {
        this.txtInput = ''
        this.showPlaceholder = true
        this.showSearchPage = false
      },
      /**
       *确认按钮
       */
      reachBtn: function () {
        const self = this
        var listOld = []
        var listNew = []
        var str = self.txtInput

        self.txtInput = ''
        self.isfocus = false
        self.showPlaceholder = true
        self.showSearchPage = false
        try {
          const value = wx.getStorageSync(this.data.historyKey)
          if (value) {
            listOld = JSON.parse('[' + value + ']')
          }
          const id = ''
          const name = str
          var url = self.$store.getters.domain + 'a/shopping/' + self.$store.getters.mid + '/searchresult/list?txtInput=' + str
          var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`
          listNew.push(JSON.parse(itemStr))
          if (listOld.length) {
            for (var i in listOld) {
              if (listOld[i].Name == name) {
                return
              }
              listNew.push(listOld[i])
              if (i >= 9) {
                return false
              }
            }
          }
        } catch (e) {
          // console.log(e)
        }
      },
      /**
       * 查询搜索结果
       */
      suggestJS() {
        const that = this
        const str = that.txtInput || ''
        let v = ''
        if (typeof str != undefined && !that.$common.isNullOrEmpty(str)) {
          v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
        }
        if (v != '') {
          const arrRes = []
          const reg = new RegExp(v, 'i')
          that.mallInfoList.forEach((item) => {
            const Mall = item.Mall || []
            Mall.forEach((itemD) => {
              if (itemD.MallName.match(reg)) {
                arrRes.push(itemD)
              }
            })
          })
          that.searchData = arrRes
        } else {
          this.searchHistoryList()
          return
        }
      },

      /**
       * 将搜索结果保存到本地
       */
      async setLocalShopSearch(e) {
        var listOld = []
        var listNew = []
        var self = this
        const mallId = e.currentTarget.dataset.id
        this.$store.commit('base/setMid', mallId)
        /* #ifdef MP-ALIPAY */
        await this.$store.dispatch('user/aliCardLogin', { LoginType: 1 })
        /* #endif */
        this.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replaceAll' })

        self.showSearchPage = false
        self.showPlaceholder = true
        self.txtInput = ''
        try {
          const value = uni.getStorageSync(self.historyKey)
          if (value) {
            listOld = JSON.parse('[' + value + ']')
          }

          const data = e.currentTarget.dataset.item
          const id = data.ID
          const name = data.Name
          const url = self.$store.getters.domain + 'a/shopping/' + self.$store.getters.mid + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID

          var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`

          listNew.push(JSON.parse(itemStr))
          if (listOld.length) {
            for (var i in listOld) {
              if (listOld[i].ID == id) {
                return
              }
              listNew.push(listOld[i])
              if (i >= 9) {
                return false
              }
            }
          }
        } catch (e) {
          // console.log(e)
        }
      },
      /**
       * 查询搜索记录
       */
      searchHistoryList: function () {
        var that = this
        try {
          const value = uni.getStorageSync(that.historyKey)
          if (value) {
            that.searchHistoryData = JSON.parse(value)
          } else {
            that.searchHistoryData = []
          }
        } catch (e) {
          // console.log(e)
        }
      },
      //切换商场
      async changeMall(e) {
        // getApp().globalData.setMallStatus = 1
        const mallId = e.currentTarget.dataset.id
        const index = e.currentTarget.dataset.index
        const type = e.currentTarget.dataset.type || -1
        if (type == 0) {
          try {
            const value = uni.getStorageSync(this.historyKey)
            let tempArr = []
            if (value) {
              tempArr = JSON.parse(value)
              const hasArr = tempArr.filter((x) => x.MallId == this.searchData[index].MallId)
              if (hasArr.length == 0) {
                tempArr.unshift(this.searchData[index])
              }
            } else {
              tempArr.push(this.searchData[index])
            }
            uni.setStorageSync(this.historyKey, JSON.stringify(tempArr))
          } catch (err) {
            // console.log(err)
          }
        }
        this.$common.setCookie('selectMallId', mallId)
        this.$store.commit('base/setMid', mallId)
        /* #ifdef MP-ALIPAY */
        await this.$store.dispatch('user/aliCardLogin', { LoginType: 1 })
        /* #endif */
        this.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replaceAll' })
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
