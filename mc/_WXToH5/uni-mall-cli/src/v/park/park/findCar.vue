<template>
  <view class="park-page">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body" :style="wrapStyle">
      <view class="plate-input-box pdlr32" :style="fixedTopStyle">
        <view class="plate_title">
          <text class="label-text">输入车牌</text>
          <view v-if="!noBtn" :data-url="pageLinkConfig.mapPage" @click="gotoPage" class="right_arrow bindcar_nav">手动寻车</view>
        </view>
        <view class="input_wrap">
          <view class="icon_search df-ic">
            <text class="uiconfont uicon-glass"></text>
          </view>
          <input :focus="focusInput" class="c_input font16" cursor-spacing="40" placeholder-class="placeholder" :enableNative="false" confirm-type="完成" :value="searchTxt" @input="enterInput" @blur="enterBlur" maxlength="10" />
          <view v-if="searchTxt.length > 1" class="icon_del df-ic" @click.stop="handleClickDel">
            <text class="uiconfont uicon-shanchu"></text>
          </view>
          <view :class="'sureBtn ' + (searchTxt.length >= 3 ? 'btnHigh f-bold-600' : 'btnDis')" @click.stop="getCarLocation">寻车</view>
        </view>
        <view class="tip font14" v-if="!showList && tip != ''">{{ tip }}</view>
      </view>

      <!-- 搜索列表 -->
      <template v-if="showList">
        <view class="scroll_view">
          <view v-if="!searchList.length && !searchPicList.length" class="noData font14">没有找到关于“{{ curSearchTxt }}”相关车辆信息</view>

          <view class="resPList pdlr32" v-if="hasPic">
            <view v-for="(item, index) in searchPicList" :key="index" class="item df-col-dz" :data-url="item.dataHref" @click="gotoPage">
              <view class="item_top" :style="'background-image: url(' + item.CarImage + ');'">
                <view class="space">
                  <mc-richtext class="xheditorReset" :text="item.PlateNoR"></mc-richtext>
                </view>
              </view>
              <view class="item_bottom">
                <view class="space_desc">
                  <text class="tit">车位：</text>
                  <text class="val f-bold-600">{{ item.Area }} {{ item.SpaceNo }}</text>
                </view>
                <view class="nav" v-if="!noBtn"> 到这去 </view>
              </view>
            </view>
          </view>

          <view class="resList pdlr32" v-else>
            <view v-for="(item, index) in searchList" :key="index" class="itemL df-sc pdlr32" :data-url="item.dataHref" @click="gotoPage">
              <view class="font18 title">
                <mc-richtext :text="item.PlateNoR"></mc-richtext>
              </view>
              <view class="desc">
                <view class="tit font14">车位：</view>
                <view class="val">{{ item.Area }} {{ item.SpaceNo }}</view>
                <view class="space" v-if="!noBtn"></view>
              </view>
            </view>
          </view>
        </view>
      </template>

      <template v-else>
        <view v-if="hisList.length" class="history_wrap pdlr32">
          <view class="title">最近记录</view>
          <view class="history_list">
            <template v-for="(item, index) in hisList">
              <view :key="index" class="history_item df-ic" v-if="index < keyListCount" @click.stop="handleClickHistoryItem" :data-plateno="item">
                {{ item }}
              </view>
            </template>
            <view class="history_del" @click="handleDelHistory">
              <text class="uiconfont uicon-trash"></text>
            </view>
          </view>
        </view>
      </template>
    </view>

    <mc-park-tab-bar :parkId="pid" highBtnId="12"></mc-park-tab-bar>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'
  import mcParkTabBar from '../components/mc-park-tab-bar/mc-park-tab-bar'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '智能寻车',
        searchTxt: '',
        curSearchTxt: '',
        tip: '请输入您的车牌号',
        hisList: [],
        pageSize: 16,
        pageIndex: 1,
        isOver: false,
        loading: false,
        searchList: [],
        searchPicList: [],
        ck_hisS_fc: 'carKeyList',
        keyListCount: 5,
        showList: false,
        focusInput: false,
        pid: -1,
        hasPic: false,
        payurl: '',
        redicturl: '',
        noBtn: false,
      }
    },
    components: {
      mcParkTabBar,
    },
    onLoad() {
      const { pid, payurl, _nobtn } = this.$Route.query
      this.pid = pid || 0
      this.noBtn = _nobtn == 'true'
      this.payurl = payurl || ''
      this.redicturl = `${this.domain}a/map/${this.mid}/shop/p0#parkfn=findcar&payurl=` // 地图站点
    },
    onShow() {
      this.setInputData(this.searchTxt)
      this.getCarKeyList(true)
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '智能寻车',
      }
    },
    onReachBottom() {
      this.getList(false)
    },
    computed: {
      pageLinkConfig() {
        const payUrl = `${this.domain}v/park/index/index?mid=${this.mid}&pid=${this.pid}`
        return {
          mapPage: `${this.redicturl}${encodeURIComponent(payUrl)}`,
        }
      },
      fixedTopStyle() {
        return this.navigationBarHeight ? `top: ${this.navigationBarHeight}px;` : ''
      },
      ...mapGetters(['mid', 'domain']),
    },
    methods: {
      trim(str) {
        return str.replace(/(^\s*)|(\s*$)/g, '')
      },
      enterBlur() {
        this.focusInput = false
      },
      enterInput(e) {
        this.setInputData(e.detail.value)
      },
      setInputData(val) {
        val = this.trim(val)
        this.searchTxt = val.toUpperCase()
      },
      handleClickDel() {
        this.searchTxt = ''
        this.focusInput = true
        this.showList = false
        this.getCarKeyList()
      },
      getCarLocation() {
        if (this.searchTxt.length < 3 || this.loading) return
        this.addHistoryPlate()
        this.getList()
      },
      addHistoryPlate() {
        this.$common.setCookie(this.ck_hisS_fc, `${this.searchTxt},${this.$common.getCookie(this.ck_hisS_fc) || ''}`)
      },
      handleClickHistoryItem(e) {
        const { plateno } = e.currentTarget.dataset
        this.setInputData(plateno)
        this.getCarLocation()
      },
      handleDelHistory() {
        this.$common.setCookie(this.ck_hisS_fc, '')
        this.hisList = []
      },
      getCarKeyList(isDef = false) {
        const val = this.$common.getCookie(this.ck_hisS_fc) || ''

        if (this.$common.toNullTrim(val) !== '') {
          const carKeyList = val.split(',').filter((item) => item !== '')

          if (carKeyList.length) {
            this.hisList = carKeyList
          } else {
            this.hisList = []
          }
        }

        if (isDef) {
          this.parkBase()
        }
      },
      async getList(first = true) {
        if (first) {
          this.isOver = false
          this.loading = false
          this.pageIndex = 1
        }

        if (this.isOver || this.loading || this.searchTxt.length < 3) return
        this.loading = true

        const res = await this.$axios({
          url: 'api/park/Park/GetCarLocation',
          data: {
            MallID: this.mid,
            ParkID: this.pid,
            PlateNo: this.searchTxt,
            PageIndex: this.pageIndex,
            PageSize: this.pageSize,
          },
        })

        this.curSearchTxt = this.searchTxt

        if (res.m === 1) {
          const result = res.d
          this.hasPic = res.ips || (res.d && res.d.length && res.d[0].IsShowPic !== undefined ? res.d[0].IsShowPic : false)
          if (result?.length) {
            result.forEach((item) => {
              if (!this.noBtn) {
                item.dataHref =
                  this.redicturl +
                  (this.payurl === ''
                    ? ''
                    : encodeURIComponent(`${decodeURIComponent(this.payurl)}&plateNo=${item.PlateNo}`) + `&maid=${item.MapAreaID}&fid=${item.FloorID}&plateNo=${encodeURIComponent(item.PlateNo)}&spaceNo=${item.SpaceNo}`)
              } else {
                item.dataHref = ''
              }

              item.PlateNoR = item.PlateNo.replace(this.searchTxt, `<span class="fc_default">${this.searchTxt}</span>`)
            })

            if (this.hasPic) {
              this.searchList = []
              this.searchPicList = this.pageIndex === 1 ? result : this.searchPicList.concat(result)
            } else {
              this.searchPicList = []
              this.searchList = this.pageIndex === 1 ? result : this.searchList.concat(result)
            }

            if (result.length < this.pageSize) {
              this.isOver = true
            } else {
              this.isOver = false
              this.pageIndex++
            }
          } else {
            if (this.pageIndex === 1) {
              this.searchList = []
              this.searchPicList = []
            }
            this.isOver = true
          }
          this.loading = false
          this.showList = true
        } else {
          this.loading = false
        }
      },
      async parkBase() {
        const res = await this.$axios({
          url: 'api/park/Park/ParkBaseInfoWithoutDesc',
          data: {
            ParkID: this.pid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (!this.$common.isNullOrEmpty(res.d.DefaultProvince)) {
            this.searchTxt = res.d.DefaultProvince || ''
          }
        }
      },
    },
  }
</script>

<style>
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .park-body {
    padding-bottom: calc(var(--safe-bottom) + 98rpx);
  }

  .plate-input-box {
    padding-top: 64rpx;
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    padding-top: 64rpx;
    z-index: 1;
    .plate_title {
      height: 40rpx;
      display: flex;
      justify-content: space-between;
      align-items: center;
      .label-text {
        font-size: 40rpx;
        font-weight: 600;
      }
      .bindcar_nav {
        font-size: 28rpx;
        color: $level2-font-color;
        width: 130rpx;
        height: 28rpx;
      }
    }

    .input_wrap {
      display: flex;
      align-items: center;
      margin-top: 48rpx;
      border-radius: 44rpx;
      border: 1px solid #aaa;
      background-color: #fff;
      padding: 0 12rpx;
      overflow: hidden;
    }

    .c_input {
      height: 88rpx;
      color: #000;
      line-height: 88rpx;
      flex: 1;
      min-width: 0;
      font-weight: 600;
    }

    .icon_search {
      height: 88rpx;
      width: 80rpx;
      .uiconfont {
        font-size: 32rpx;
        color: #999;
      }
    }

    .icon_del {
      width: 70rpx;
      height: 88rpx;
      .uiconfont {
        font-size: 32rpx;
        color: #ddd;
      }
    }

    .sureBtn {
      width: 128rpx;
      height: 64rpx;
      line-height: 64rpx;
      border-radius: 48rpx;
      text-align: center;
    }

    .tip {
      text-align: center;
      color: #aaa;
      margin-top: 24rpx;
    }
  }

  .history_wrap {
    padding-top: 340rpx;
    .history_list {
      display: flex;
      align-items: center;
      flex-wrap: wrap;
      margin-top: 24rpx;
      .history_item {
        margin-right: 16rpx;
        margin-bottom: 16rpx;
        padding: 0 16rpx;
        height: 56rpx;
        border: 1px solid #ddd;
        border-radius: 40rpx;
        font-size: 24rpx;
        background-color: #fff;
      }
      .history_del {
        width: 48rpx;
        height: 48rpx;
        margin-left: 10rpx;
        margin-bottom: 16rpx;
        border: 1px solid #ddd;
        border-radius: 50%;
        @include flexform();
        .uiconfont {
          font-size: 24rpx;
          color: #ddd;
        }
      }
    }
  }

  .noData {
    color: $level2-font-color;
    width: 100%;
    text-align: center;
    margin-top: 285rpx;
  }

  .scroll_view {
    padding-top: 280rpx;
    padding-bottom: calc(var(--safe-bottom) + 98rpx);
    background-color: #fff;
  }

  .resPList {
    .item {
      display: inline-block;
      vertical-align: top;
      border: 0.5px solid #ddd;
      width: calc(50% - 15rpx);
      border-radius: 16rpx;
      margin-bottom: 30rpx;
      background-color: #fff;
      &:nth-child(2n + 1) {
        margin-right: 30rpx;
      }
    }
    .item_top {
      position: relative;
      width: 100%;
      height: 328rpx;
      border-radius: 16rpx 16rpx 0px 0px;
      background-repeat: no-repeat;
      background-size: cover;
      .space {
        position: absolute;
        left: 0;
        top: 0;
        width: 100%;
        height: 86rpx;
        padding: 24rpx 32rpx 0;
        opacity: 0.7;
        background-image: linear-gradient(180deg, #000000 27%, rgba(0, 0, 0, 0) 98%);
        color: #fff;
        border-radius: 16rpx 16rpx 0px 0px;
      }
      .img {
        width: 100%;
        height: 100%;
        border-radius: 16rpx 16rpx 0px 0px;
      }
    }
    .item_bottom {
      padding: 0 32rpx 30rpx;
      border-radius: 0px 0px 16rpx 16rpx;
      .space_desc {
        margin-top: 30rpx;
        .tit {
          color: $level2-font-color;
        }
        .val {
          color: #000;
        }
      }
      .nav {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 264rpx;
        height: 56rpx;
        margin-top: 16rpx;
        background-color: #f8f8f8;
        border: 2rpx solid #ddd;
        border-radius: 28rpx;
        font-size: 24rpx;
        &::before {
          content: '';
          width: 32rpx;
          height: 32rpx;
          background: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAsVJREFUWAnlVk1rE0EYzm4SYigKKwgiWsGLUNuLQSxYUGmSJinY9hBBPBuktj+gt/RQe/bmyYN/oJIE8nkVhYJQAlFLITlU6KWaVFCabBKfkSy8O9md3eympy4M+37N8zzzzuwkHs95f7xWDUilUn5FUVZCodB+rVbrW9WPmpetJjQajTBqZprN5iOrWid5oYBwOHyr1+vdZ8D9fn8O/qQTEtEcUwHJZDIoSdIymQxXWonH4wESc22aCmi1WotY9SXKAF9RVXWBxtzahgLQ6hm0ftoIHCLuxmKx20Y5J7EhAWgxW/WiCAzinkSj0QlRjd3ckIBOp/MYk08xWhgqB9RhcQhQ0YmHXM6TTqeH8Pga3pf4APWxFU/hT2kxHMK9crm8o/n8OxKJXEPsvSzLL4vF4gGfN/JHVmwEQmPozHy3261iizbYJUZzRvbYBQxILmCbXtfr9S/o4qwRsRbzaYaTdyKRuIozs4S57NOcxOqvUxz409i2jxDx1u/3b+Tz+ROaZ7YjASC+2W63t0D+DCTCLg7yq7g/lnFG1vgzJJzMq2U+QF6B+DvM51bkdD5qr8C/hy9Ft2idQyeY2C8AFDfJmYaxDZ8xL4XVVzF0daN0YN6E/AgEbzCWMHTXNPwTjLUHeCqVSlXHPHDsdoDdBXMUAMBdCNoOBoPb2Wz2D8sN7oH/ZcjvBAKB9Vwu94NfNcWxI4DVxOgkgJ9iJAGcpXFmI36IsV4qlT7wOSPfjgD2f+AinQyCVRAMkft8vmN8blOZTOY3rRfZdgSEKADIiyB/R2Oaje+c/YawYfsRHkKQ3QCSQtG8Xu8m9d3aQgEAv8MRHBcKhU9czJUrFIBTfpmioyPfqD8OWygAhLr2Q9CvcZBSDKEAEP6lxbAPOd+1KxSADug+J/g/XTNyAEIBXO2ZuFb3wFew7mLlMrZDxvvoTFSca9B/VS/q1vzxAEAAAAAASUVORK5CYII=')
            no-repeat center center;
          background-size: 32rpx 32rpx;
        }
      }
    }
  }
  .df-col-dz {
    flex-direction: column;
    align-items: center;
  }
  .itemL {
    height: 104rpx;
    border: 1rpx solid #ddd;
    border-radius: 16rpx;
    background: #fff;
    & + .itemL {
      margin-top: 16rpx;
    }
    .title {
      color: #000;
    }
    .desc {
      display: flex;
      align-items: center;
      .tit {
        color: $level2-font-color;
      }
      .val {
        color: #000;
      }
      .space {
        @include flexform();
        width: 56rpx;
        height: 56rpx;
        margin-left: 24rpx;
        border-radius: 50%;
        background: #f8f8f8;
        border: 2rpx solid #ddd;
        &::after {
          content: '';
          width: 32rpx;
          height: 32rpx;
          background: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAsVJREFUWAnlVk1rE0EYzm4SYigKKwgiWsGLUNuLQSxYUGmSJinY9hBBPBuktj+gt/RQe/bmyYN/oJIE8nkVhYJQAlFLITlU6KWaVFCabBKfkSy8O9md3eympy4M+37N8zzzzuwkHs95f7xWDUilUn5FUVZCodB+rVbrW9WPmpetJjQajTBqZprN5iOrWid5oYBwOHyr1+vdZ8D9fn8O/qQTEtEcUwHJZDIoSdIymQxXWonH4wESc22aCmi1WotY9SXKAF9RVXWBxtzahgLQ6hm0ftoIHCLuxmKx20Y5J7EhAWgxW/WiCAzinkSj0QlRjd3ckIBOp/MYk08xWhgqB9RhcQhQ0YmHXM6TTqeH8Pga3pf4APWxFU/hT2kxHMK9crm8o/n8OxKJXEPsvSzLL4vF4gGfN/JHVmwEQmPozHy3261iizbYJUZzRvbYBQxILmCbXtfr9S/o4qwRsRbzaYaTdyKRuIozs4S57NOcxOqvUxz409i2jxDx1u/3b+Tz+ROaZ7YjASC+2W63t0D+DCTCLg7yq7g/lnFG1vgzJJzMq2U+QF6B+DvM51bkdD5qr8C/hy9Ft2idQyeY2C8AFDfJmYaxDZ8xL4XVVzF0daN0YN6E/AgEbzCWMHTXNPwTjLUHeCqVSlXHPHDsdoDdBXMUAMBdCNoOBoPb2Wz2D8sN7oH/ZcjvBAKB9Vwu94NfNcWxI4DVxOgkgJ9iJAGcpXFmI36IsV4qlT7wOSPfjgD2f+AinQyCVRAMkft8vmN8blOZTOY3rRfZdgSEKADIiyB/R2Oaje+c/YawYfsRHkKQ3QCSQtG8Xu8m9d3aQgEAv8MRHBcKhU9czJUrFIBTfpmioyPfqD8OWygAhLr2Q9CvcZBSDKEAEP6lxbAPOd+1KxSADug+J/g/XTNyAEIBXO2ZuFb3wFew7mLlMrZDxvvoTFSca9B/VS/q1vzxAEAAAAAASUVORK5CYII=')
            no-repeat center center;
          background-size: 32rpx 32rpx;
        }
      }
    }
  }
</style>
