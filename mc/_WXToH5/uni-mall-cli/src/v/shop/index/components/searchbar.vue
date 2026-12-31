<template>
  <!-- 搜索 -->
  <view>
    <view class="hd_nav doub-hd" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
      <view class="navbar_sear_v2">
        <view class="nbar_c_v2" :style="mapInfoCopy.mapbarStyle">
          <view class="search_v2">
            <view class="uiconfont uicon-glass"></view>
            <view @tap="showHispanel" class="ipt_sear ipt_sear_placeholder">
              {{ key ? key : '输入商户关键字搜索' }}
            </view>
          </view>
        </view>
        <view class="nbar_tit_v2" v-if="mapInfoCopy.hasMapShow">
          <text @tap="gotoPage" :data-url="mapInfoCopy.mapUrl">地图</text>
        </view>
      </view>

      <!-- 菜单筛选 -->
      <view class="nav-sear">
        <view v-for="(item, index) in navBarData" :key="index" :class="'section font14 ' + (item.selected ? 'cur' : '')" :data-type="item.type" @tap="selectedNavMenu">
          <view :data-tapname="item.eventName" @tap="handleClickNav">
            <view :class="item.iconName + ' uiconfont'"></view>
            <text class="section-txt">{{ item.title }}</text>
          </view>
        </view>
      </view>
    </view>

    <!-- 遮罩 -->
    <view class="searbox_mask" @tap="resetBoxStatus" v-if="!hiddenMask" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>

    <!-- 楼层 -->
    <view
      :class="'sear_showbox show-box area-show ' + (searchdata.firColData.length > 0 && searchdata.secColData.length > 0 ? 'tw-box' : '')"
      :style="'top:' + NavtopHeight + 'px'"
      catchtouchmove="true"
      v-if="!searchdata.hiddenFloorBox"
      id="showbox_0"
    >
      <template v-if="searchdata.firColData.length > 0 && searchdata.onlyFloorData.length == 0">
        <!-- 有街区或楼层 -->
        <view class="tw-box-con">
          <view class="iscla-one">
            <scroll-view scroll-y :scroll-top="searchdata.scrollTop">
              <!-- 街区 -->
              <view class="menu-list">
                <view v-for="(item, index) in searchdata.firColData" :key="index" :class="'menu-item ' + (item.selected ? 'cur' : '')" @tap="selectedBlockMenu" :data-key="item.ID" :data-name="item.Name">
                  {{ item.Name }}
                  <text v-if="item.Tag" class="des">{{ item.Tag }}</text>
                </view>
              </view>
            </scroll-view>
          </view>
          <view class="iscla-tw">
            <scroll-view scroll-y style="height: 100%; background-color: #fff" :scroll-top="searchdata.scrollTop">
              <template v-if="searchdata.secColData.length > 0">
                <template v-for="(item, index) in searchdata.secColData">
                  <view :key="index" class="submenu" v-if="item.hasShow">
                    <!-- 有楼层 -->
                    <template v-if="item.data.length > 0">
                      <view
                        v-for="(itemsec, index2) in item.data"
                        :key="index2"
                        @tap="selectedFloorMenu"
                        :class="'submenu-item ' + (itemsec.selected ? 'cur' : '')"
                        :data-key="itemsec.ID"
                        :data-name="itemsec.Name"
                        :data-blockid="itemsec.blockID"
                      >
                        {{ itemsec.Name }}
                        <text v-if="itemsec.Tag" class="des">{{ itemsec.Tag }}</text>
                      </view>
                    </template>
                  </view>
                </template>
              </template>
              <template v-else>
                <view class="searnodata">
                  <image class="nodata-img" src="https://i1.mallcoo.cn/sp_mall/7cuar284-af11-4ae0-ba04-39befebeb1dc.png"></image>
                  <view class="nodata-txt">当前选择为全部楼层</view>
                </view>
              </template>
            </scroll-view>
          </view>
        </view>
      </template>

      <!-- 只有楼层数据 -->
      <template v-if="searchdata.onlyFloorData.length != 0">
        <scroll-view scroll-y :scroll-top="searchdata.scrollTop" class="searsub-list">
          <view v-for="(item, index) in searchdata.onlyFloorData" :key="index" :class="'submenu-item' + (item.selected ? ' cur' : '')" @tap="selectedOnlyFloorMenu" :data-key="item.ID" :data-name="item.Name">
            {{ item.Name }}
            <text v-if="item.Tag" class="des">{{ item.Tag }}</text>
          </view>
        </scroll-view>
      </template>
    </view>

    <!-- 业态 -->
    <scroll-view scroll-y :scroll-top="searchdata.scrollTop" class="sear_showbox show-box" :style="'top:' + NavtopHeight + 'px'" v-if="!searchdata.hiddenCateBox" @touchmove.stop.prevent="preventTouchMove">
      <view class="list">
        <template v-if="searchdata.cateData.length > 0">
          <template v-for="(item, index) in searchdata.cateData">
            <view v-if="item.Name" :key="index" @tap="selectedCateMenu" :class="'item ' + (item.selected ? 'cur' : '')" :data-key="item.Code" :data-name="item.Name">
              <view>
                <image :src="item.imgURL" class="cmsimg"></image>
              </view>
              <text class="cate-tit">{{ item.Name }}</text>
            </view>
          </template>
        </template>
        <template v-else>
          <view class="nodata">暂无数据</view>
        </template>
      </view>
    </scroll-view>

    <!-- 默认排序 -->
    <scroll-view scroll-y :scroll-top="searchdata.scrollTop" class="sear_showbox show-box" :style="'top:' + NavtopHeight + 'px'" v-if="!searchdata.hiddenSortBox" id="showbox_2" @touchmove.stop.prevent="preventTouchMove">
      <view class="searsub-list">
        <template v-if="searchdata.sortData.length > 0">
          <view v-for="(item, index) in searchdata.sortData" :key="index" @tap="selectedSortMenu" :class="'sort-item ' + (item.selected ? 'cur' : '')" :data-key="item.ShopSort">
            {{ item.Name }}
          </view>
        </template>
      </view>
    </scroll-view>
  </view>
</template>
<script>
  import Bus from '@/libs/utils/bus.js'
  export default {
    data() {
      return {
        key: '', // 默认搜索值
        navBarData: [
          {
            type: 'floor',
            title: '楼层',
            defaultTitle: '楼层',
            iconName: 'uicon-floors',
            eventName: 'getFloorData',
            selected: false,
          },
          {
            type: 'cate',
            title: '分类',
            defaultTitle: '分类',
            iconName: 'uicon-Group',
            eventName: 'getCateData',
            selected: false,
          },
          {
            type: 'sort',
            title: '默认排序',
            defaultTitle: '默认排序',
            iconName: 'uicon-sort',
            eventName: 'getSortData',
            selected: false,
          },
        ], //顶部NavBar数据
        hiddenMask: true, //是否隐藏遮罩层
        searchdata: {
          blockID: null, // 初始街区
          floorID: null, // 初始楼层
          categoryID: 0, // 初始业态
          orderField: 1, // 初始排序
          onlyFloorData: [], //无街区数据
          firColData: [], // 楼层左侧数据
          secColData: [], // 楼层右侧数据
          cateData: [], // 分类数据
          sortData: [], // 默认排序数据
          hiddenFloorBox: true, //是否隐藏楼层弹窗框
          hiddenCateBox: true, //是否隐藏分类弹窗框
          hiddenSortBox: true, //是否隐藏排序弹窗框
          scrollTop: 0, //滚动条置顶,
        }, //搜索数据
        mapInfoCopy: {},
        basicInfoCopy: {
          hiddenShopWrap: false, //是否隐藏内容主体
          hiddenHispanel: true, //是否隐藏搜索
          focus: false, //搜索框是否获取焦点
        },
      }
    },
    props: ['basicInfo', 'NavtopHeight'],
    created() {},
    mounted() {
      //拿列表返回的mapInfo数据
      Bus.$on('getmapinfo', (val) => {
        this.mapInfoCopy = val
      })
      //把数据传到父组件去
      this.$emit('searchange', this.searchdata)
    },
    destroyed() {
      Bus.$off('getmapinfo')
    },
    methods: {
      /**
       * 显示搜索内容
       */
      showHispanel() {
        this.basicInfoCopy = {
          hiddenShopWrap: true, //是否隐藏内容主体
          hiddenHispanel: false, //是否隐藏搜索
          focus: true, //搜索框是否获取焦点
        }
        this.$emit('getbasicInfo', this.basicInfoCopy) //把basicInfo数据传到父组件去
        Bus.$emit('getchildEvent') //获取历史记录组件里的方法
      },

      handleClickNav(e) {
        const { tapname } = e.currentTarget.dataset
        this[tapname]()
      },

      /**
       * 切换顶部选项卡
       */
      selectedNavMenu(e) {
        let data = []
        const type = e.currentTarget.dataset.type
        this.navBarData.forEach((item, index) => {
          if (item.type === type) {
            item.selected = true
          } else if (item.title === item.defaultTitle) {
            item.selected = false
          }
        })
        data = this.navBarData
        this.navBarData = data
      },

      /**
       * 有街区时，切换左侧街区事件
       */
      selectedBlockMenu(e) {
        const key = e.currentTarget.dataset.key
        const name = e.currentTarget.dataset.name
        this.searchdata.firColData.forEach((item, index) => {
          if (item.ID === key && item.Name === name) {
            item.selected = true //显示对应的2级菜单

            this.searchdata.secColData.forEach((itemF, indexF) => {
              if (index === indexF) {
                itemF.hasShow = true
              } else {
                itemF.hasShow = false
              }
            })
          } else {
            item.selected = false
          }
        })
      },

      /*** 有街区时,选择右侧楼层事件*/
      selectedFloorMenu(e) {
        const key = e.currentTarget.dataset.key
        let name = e.currentTarget.dataset.name
        const blockid = e.currentTarget.dataset.blockid
        this.searchdata.secColData.forEach((item) => {
          item.data.forEach((item2) => {
            if (item2.ID === key && item2.Name === name && item2.blockID === blockid) {
              item2.selected = true
            } else {
              item2.selected = false
            }
          })
        })

        this.navBarData.forEach((item, index) => {
          if (item.type === 'floor') {
            item.selected = true

            if (key === '') {
              var fitem = this.searchdata.firColData.filter((d) => {
                return d.selected === true
              })[0]

              if (fitem.ID !== '') {
                name = fitem.Name
              } else {
                name = item.defaultTitle
                item.selected = false
              }
            }
            item.title = name
          }
        })
        this.searchdata.floorID = key
        this.searchdata.blockID = blockid
        this.searchdata.hiddenFloorBox = true
        this.hiddenMask = true
        Bus.$emit('getresetEvent')
        this.$emit('searchange', this.searchdata)
        this.$emit('getshownav', this.hiddenMask)
      },

      /*** 无街区,有楼层时,选择楼层事件*/
      selectedOnlyFloorMenu(e) {
        const key = e.currentTarget.dataset.key
        const name = e.currentTarget.dataset.name
        this.searchdata.onlyFloorData.forEach((item) => {
          if (item.ID === key && item.Name === name) {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        this.navBarData.forEach((item, index) => {
          if (item.type === 'floor') {
            item.selected = true

            if (key === '') {
              item.selected = false
              item.title = item.defaultTitle
            }
          }
        })
        this.searchdata.floorID = key
        this.searchdata.hiddenFloorBox = true
        this.hiddenMask = true
        Bus.$emit('getresetEvent')
        this.$emit('searchange', this.searchdata)
        this.$emit('getshownav', this.hiddenMask)
      },

      /*** 选择分类-子项 */
      selectedCateMenu(e) {
        const key = e.currentTarget.dataset.key
        this.filterCatekey(key)
      },
      filterCatekey(key) {
        let data = []
        let data1 = []
        let name
        this.searchdata.cateData.forEach((item) => {
          if (item.Code === key) {
            item.selected = true
            name = item.Name
          } else {
            item.selected = false
          }
        })
        this.navBarData.forEach((item, index) => {
          if (item.type === 'cate') {
            item.selected = true

            if (key === 0) {
              item.selected = false
              name = item.defaultTitle
            }

            item.title = name
          }
        })
        data = this.searchdata.cateData
        data1 = this.navBarData
        this.searchdata.categoryID = key
        this.searchdata.cateData = data
        this.navBarData = data1
        this.searchdata.hiddenCateBox = true
        this.hiddenMask = true
        Bus.$emit('getresetEvent')
        this.$emit('searchange', this.searchdata)
        this.$emit('getshownav', this.hiddenMask)
      },

      /*** 选择排序-子项*/
      selectedSortMenu(e) {
        const key = e.currentTarget.dataset.key
        let name
        const data = []
        this.searchdata.sortData.forEach((item) => {
          if (item.ShopSort === key) {
            item.selected = true
            name = item.Name
          } else {
            item.selected = false
          }
        })
        this.navBarData.forEach((item, index) => {
          if (item.type === 'sort') {
            item.selected = true

            if (key === 1) {
              item.selected = false
              name = item.defaultTitle
            }

            item.title = name
          }
        })

        this.searchdata.orderField = key
        this.searchdata.sortData = data
        this.searchdata.hiddenSortBox = true
        this.hiddenMask = true
        Bus.$emit('getresetEvent')
        this.$emit('searchange', this.searchdata)
        this.$emit('getshownav', this.hiddenMask)
      },

      /*** 获取楼层数据*/
      async getFloorData() {
        if (!this.searchdata.firColData.length && !this.searchdata.onlyFloorData.length) {
          const res = await this.$axios({
            url: 'api/home/shop/GetBlockAndFloor',
            data: {
              MallID: this.$store.getters.mid,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            const blockList = res.d.BlockList //街区数据

            const floorList = res.d.FloorList //楼层数据

            const allBFoorList = res.d.AllBFloorList //全部楼层数据

            const blockData = []
            const floorData = []
            const hasAll = true //全部街区选项（默认）

            //全部楼层选项（默认）
            const defaultBlockData = {
              ID: '',
              Name: '全部',
              Description: '',
              FloorList: [],
              selected: this.searchdata.blockID == null,
            }

            const defaultFloorData = {
              ID: '',
              Name: '全部',
              Tag: null,
            }

            if (blockList != null && blockList.length > 0) {
              //有街区数据
              //处理全部楼层数据
              if (allBFoorList != null && allBFoorList.length > 0) {
                if (hasAll) {
                  allBFoorList.unshift(defaultFloorData)
                }

                for (const item of allBFoorList) {
                  item.blockID = ''
                }

                floorData.push({
                  data: allBFoorList,
                })
              }

              for (const item of blockList) {
                blockData.push(item)

                if (hasAll) {
                  item.FloorList.unshift({
                    ID: '',
                    Name: '全部',
                    Tag: null,
                    blockID: item.ID,
                  })
                }

                for (const item2 of item.FloorList) {
                  item2.blockID = item.ID
                }

                floorData.push({
                  data: item.FloorList,
                })
              } // 处理街区数据

              blockData.forEach((item) => {
                if (this.searchdata.blockID != null && item.ID === this.searchdata.blockID) {
                  item.selected = true
                } else {
                  item.selected = false
                }
              })
              blockData.unshift(defaultBlockData) //判断左侧算中了哪项，对应显示该项对应的2级楼层

              blockData.forEach((item, index) => {
                if (item.selected === true) {
                  floorData.forEach((itemF, indexF) => {
                    if (index === indexF) {
                      itemF.hasShow = true
                    } else {
                      itemF.hasShow = false
                    }
                  })
                }
              })
              this.searchdata.firColData = blockData
              this.searchdata.secColData = floorData
            } else if (floorList != null && floorList.length > 0) {
              //无街区数据,有楼层数据
              const arr = []

              for (const item of floorList) {
                arr.push(item)
              }

              arr.unshift(defaultFloorData)
              this.searchdata.onlyFloorData = arr
            } else {
              //无街区和楼层数据
              blockData.push(defaultBlockData)
              this.searchdata.firColData = blockData
            }
          }

          this.searchdata.hiddenFloorBox = false
          this.searchdata.hiddenSortBox = true
          this.searchdata.hiddenCateBox = true
          this.hiddenMask = false
          this.searchdata.scrollTop = 0
          this.$emit('getshownav', this.hiddenMask)
        } else {
          this.searchdata.hiddenFloorBox = false
          this.searchdata.hiddenSortBox = true
          this.searchdata.hiddenCateBox = true
          this.hiddenMask = false
          this.searchdata.scrollTop = 0
          this.$emit('getshownav', this.hiddenMask)
        }
      },

      /*** 获取分类数据*/
      async getCateData(callback) {
        if (!this.searchdata.cateData.length) {
          const res = await this.$axios({
            url: 'api/home/shop/GetListMallCategory',
            data: {
              MallID: this.$store.getters.mid,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            if (res == null || res.d == null) return
            let defCateUrl = 'https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'

            if (!this.$common.isNullOrEmpty(res.d.Icon)) {
              defCateUrl = this.$common.formatImgUrl(res.d.Icon, 64, 64, 2)
            }

            const result = res.d.List

            for (let i = 0; i < result.length; i++) {
              result[i].imgURL = this.$common.formatImgUrl(result[i].Icon, 64, 64, 2)
            }

            const defaultObj = {
              Code: 0,
              Name: '全部',
              imgURL: defCateUrl,
            }

            result.unshift(defaultObj)

            for (let j = 0; j < result.length; j++) {
              result[j].selected = false

              if (result[j].Code === this.searchdata.categoryID) {
                result[j].selected = true
              }
            }

            if (typeof callback === 'function') {
              this.searchdata.cateData = result
              callback()
            } else {
              this.searchdata.cateData = result
              this.searchdata.hiddenFloorBox = true
              this.searchdata.hiddenSortBox = true
              this.searchdata.hiddenCateBox = false
              this.hiddenMask = false
              this.searchdata.scrollTop = 0
              this.$emit('getshownav', this.hiddenMask)
            }
          }
        } else {
          this.searchdata.hiddenFloorBox = true
          this.searchdata.hiddenSortBox = true
          this.searchdata.hiddenCateBox = false
          this.hiddenMask = false
          this.searchdata.scrollTop = 0
          this.$emit('getshownav', this.hiddenMask)
        }
      },

      /***排序*/
      async getSortData() {
        if (!this.searchdata.sortData.length) {
          const res = await this.$axios({
            url: 'api/home/MallConfig/GetByMallID',
            data: {
              MallID: this.$store.getters.mid,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            if (res == null || res.d == null) return
            const result = res.d.ShopCollateList
            for (var i = 0; i < result.length; i++) {
              result[i].selected = false
              if (result[i].ShopSort === this.searchdata.orderField) {
                result[i].selected = true
              }
            }
            this.searchdata.sortData = result
            this.searchdata.hiddenFloorBox = true
            this.searchdata.hiddenCateBox = true
            this.searchdata.hiddenSortBox = false
            this.hiddenMask = false
            this.searchdata.scrollTop = 0
            this.$emit('getshownav', this.hiddenMask)
          }
        } else {
          this.searchdata.hiddenFloorBox = true
          this.searchdata.hiddenCateBox = true
          this.searchdata.hiddenSortBox = false
          this.hiddenMask = false
          this.searchdata.scrollTop = 0
          this.$emit('getshownav', this.hiddenMask)
        }
      },

      /*** 点击遮罩层时,重置显示状态 */
      resetBoxStatus() {
        this.searchdata.hiddenFloorBox = true
        this.searchdata.hiddenCateBox = true
        this.searchdata.hiddenSortBox = true
        this.hiddenMask = true
        this.$emit('getshownav', this.hiddenMask)
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*商户列表搜索头部*/
  .doub-hd {
    position: relative;
    z-index: 100;
  }

  .uicon-floors,
  .uicon-Group,
  .uicon-sort {
    margin-right: 12rpx;
    font-size: $h3-font-size;
    vertical-align: middle;
    color: #ddd;
    display: inline-block;
  }

  .ipt_sear {
    position: relative;
    width: 100%;
    padding-left: 56rpx;
    padding-right: 24rpx;
    border: none;
    background: transparent;
    font-size: $h4-font-size;
    padding-top: 0;
  }

  .ipt_sear_placeholder {
    color: $level2-font-color;
  }

  .nav-sear {
    position: relative;
    width: 100%;
    line-height: 72rpx;
    padding: 6rpx 0;
    display: flex;
    background-color: $block-bg-white;
    min-height: 104rpx;

    &::after {
      content: '';
      position: absolute;
      left: 0;
      bottom: 0;
      width: 100%;
      height: 1rpx;
      background-color: $border-gray-color;
    }

    .section {
      flex: 1;
      color: $level2-font-color;
      position: relative;
      text-align: center;
      vertical-align: middle;
      padding: 10rpx 0;

      .section-txt {
        display: inline-block;
        max-width: 160rpx;
        line-height: 32rpx;
        vertical-align: middle;
        @extend %ellipsis;
      }
    }

    .cur,
    .cur .uiconfont:before {
      color: $theme-color;
    }
  }

  .navbar_sear_v2 {
    height: 84rpx;
    background: #fff;
  }

  .icon-back_previous_v2 {
    position: absolute;
    top: 0;
    left: 0;
    width: 76rpx;
    height: 84rpx;
    text-align: center;

    &:before {
      content: '';
      display: inline-block;
      width: 0;
      height: 100%;
      vertical-align: middle;
    }

    &:after {
      content: '';
      display: inline-block;
      width: 24rpx;
      height: 24rpx;
      margin-left: 12rpx;
      border: 1px #555 solid;
      border-width: 0 1px 1px 0;
      transform: rotate(135deg);
      vertical-align: middle;
    }
  }

  .nbar_c_v2 {
    padding: 20rpx 0 0 32rpx;
    margin-right: 120rpx;
  }

  .nbar_tit_v2 {
    position: absolute;
    top: 0;
    right: 0;
    width: 130rpx;
    line-height: 64rpx;
    padding-top: 20rpx;
    text-align: center;
    color: $theme-color;
    font-size: $h4-font-size;
  }

  .search_v2 {
    position: relative;
    width: 100%;
    height: 64rpx;
    margin: 0;
    background: #eee;
    border-radius: 32rpx;
    @include flexform();

    .uicon-glass {
      position: absolute;
      top: 14rpx;
      left: 16rpx;

      &:before {
        font-size: $h4-font-size;
        color: #ccc;
      }
    }
  }

  /*搜索菜单*/
  .searbox_mask {
    position: fixed;
    bottom: 0;
    width: 100%;
    background: rgba(0, 0, 0, 0.8);
    z-index: 22;
    top: 0;
  }

  .sear_showbox {
    position: absolute;
    top: 450rpx;
    left: 0;
    z-index: 23;
    background-color: $block-bg-white;
    max-height: 540rpx;
    min-height: 120rpx;
    overflow-y: scroll;
    -webkit-overflow-scrolling: touch;
  }

  .show-box {
    width: 100%;
    left: 0;

    .list {
      overflow: hidden;

      .item {
        float: left;
        position: relative;
        width: 33.3%;
        display: block;
        text-align: center;
        padding: 16rpx 0;
        box-sizing: border-box;
        border: 1rpx $border-gray-color solid;
        border-width: 0 1rpx 1rpx 0;

        &.cur .cate-tit {
          color: $theme-color;
        }

        .cate-tit {
          display: block;
          color: $level2-font-color;
          margin: 20rpx auto 0;
          font-size: $h4-font-size;
          text-overflow: ellipsis;
          overflow: hidden;
          white-space: nowrap;
        }
      }
    }
  }

  .cmsimg {
    width: 60rpx;
    height: 60rpx;
  }

  /* 排序 */
  .searsub-list {
    .sort-item {
      position: relative;
      line-height: 88rpx;
      border-bottom: 1rpx #f0f0f0 solid;
      padding: 0 75rpx;
      font-size: $h3-font-size;
      color: $black;

      &.cur,
      &.cur .des {
        color: $theme-color;
      }
    }
  }

  /*列表分类导航(横列)*/
  .tw-box {
    max-height: 554rpx;
    background-color: transparent !important;
  }

  /*有街区和楼层*/
  .tw-box-con {
    font-size: 0;
    background-color: #eee;
  }

  .iscla-one,
  .iscla-tw {
    position: relative;
    max-height: 360rpx;
    min-height: 352rpx;
    overflow-y: scroll;
    display: inline-block;
    width: 50%;
    vertical-align: top;
    -webkit-overflow-scrolling: touch;
  }

  .iscla-one .menu-list,
  .iscla-tw .submenu {
    font-size: $h3-font-size;
    color: $level1-font-color;
  }

  .iscla-one .menu-list .menu-item {
    position: relative;
    padding-left: 75rpx;
    padding-right: 15rpx;
    line-height: 88rpx;
    background-color: #eee;
    border-bottom: 1rpx #eee solid;
    @extend %ellipsis;
  }

  .iscla-one .menu-list .menu-item.cur {
    background-color: $block-bg-white;
    color: $theme-color;
  }

  .iscla-tw {
    position: absolute;
    top: 0;
    right: 0;
    height: 100%;
    background: #fff;

    .submenu {
      position: absolute;
      top: 0;
      bottom: 0;
      background-color: $block-bg-white;
      width: 100%;
      height: 100%;
      color: $level2-font-color;
      padding-left: 20rpx;

      .submenu-item {
        padding-left: 40rpx;
        padding-right: 40rpx;
        line-height: 88rpx;
        border-bottom: 1rpx $border-gray-color solid;
        position: relative;
        @extend %ellipsis;

        &.cur:before {
          content: '\e604';
          font-family: 'uiconfont';
          color: $theme-color;
          position: absolute;
          right: 22rpx;
          top: 50%;
          transform: translateY(-50%);
          font-size: $h4-font-size;
        }
      }
    }
  }

  .iscla-tw .submenu .submenu-item .des,
  .searsub-list .submenu-item .des {
    font-size: $h5-font-size;
    padding-left: 10rpx;
    color: $level2-font-color;
  }

  .searsub-list .submenu-item {
    position: relative;
    line-height: 88rpx;
    border-bottom: 1rpx $border-gray-color solid;
    padding: 0 75rpx;
    font-size: $h3-font-size;
    color: $black;
    @extend %ellipsis;
  }

  .iscla-tw .submenu .submenu-item.cur,
  .iscla-tw .submenu .submenu-item.cur .des,
  .searsub-list .submenu-item.cur,
  .searsub-list .submenu-item.cur .des {
    color: $theme-color;
  }

  .searsub-list {
    max-height: 554rpx;
  }

  .searnodata {
    font-size: $h5-font-size;
    color: #ccc;
    text-align: center;
    position: absolute;
    top: 50%;
    width: 300rpx;
    left: 50%;
    transform: translate(-50%, -50%);

    .nodata-img {
      width: 100rpx;
      height: 88rpx;
      margin-bottom: 10rpx;
    }

    .nodata-txt {
      color: #ccc;
      font-size: $h5-font-size;
    }
  }
</style>
