<template>
  <div class="main">
    <div
      class="main-banner"
      :style="{ visibility: swiperArr.length < 0 ? 'hidden' : '' }"
    >
      <swiper
        v-if="swiperArr.length != 1"
        ref="mySwiper"
        :options="swiperOptions"
      >
        <swiper-slide v-for="(item, index) in swiperArr" :key="index"
          ><img
            style="min-height: 3.2rem"
            class="sw-img"
            :src="item.Photo ? img(item.Photo) : ''"
            alt=""
        /></swiper-slide>
      </swiper>
      <div
        class="swiper-pagination pagination-bullets"
        v-if="swiperArr.length > 1"
        slot="pagination"
      ></div>
      <div v-if="swiperArr.length == 1">
        <img
          style="min-height: 3.2rem"
          class="sw-img"
          :src="swiperArr[0].Photo ? img(swiperArr[0].Photo) : ''"
          alt=""
        />
      </div>
      <div class="rule-btn" v-if="btnImg" @click="showDanRule">
        <img :src="img(btnImg, 48, 88, 0, 0, 'png')" alt="" />
      </div>
    </div>
    <div class="list-main">
      <div
        class="list-mock"
        @click="searachStatus = false"
        v-if="searachStatus"
      ></div>
      <!-- 按钮列表 -->
      <div class="list-btn-list">
        <div class="left">
          <div class="list-btn list-btn1" @click="searachStatus = true">
            {{ selectKeyText }}
            <div class="icon-img">
              <img
                src="https://i1.mallcoo.cn/sp_mall/6br4l859-9368-4d24-8814-da21b6598afd.png"
                alt=""
              />
            </div>
          </div>
          <div class="list-btn" @click="dui">
            <!-- <span :class='{"color": OrderBy != "0"}'>{{$store.state.jifenText}}</span> -->
            {{ $store.state.jifenText }}
            <div class="icon-img">
              <img
                v-if="OrderBy == 1"
                src="https://i1.mallcoo.cn/sp_mall/6ctae0b5-0143-41db-ab6a-bbdc5dcef4d9.png"
                alt=""
              />
              <img
                v-if="OrderBy != 1"
                src="https://i1.mallcoo.cn/sp_mall/67mc6497-d0ed-4fc5-8011-f2b98467c82e.png"
                alt=""
              />
              <img
                v-if="OrderBy != 2"
                src="https://i1.mallcoo.cn/sp_mall/66m26256-ea4c-4bb7-836c-5e634b6b4d4f.png"
                alt=""
              />
              <img
                v-if="OrderBy == 2"
                src="https://i1.mallcoo.cn/sp_mall/69t8e390-9892-4a50-9b4b-e4d582eb96a4.png"
                alt=""
              />
            </div>
          </div>
        </div>
        <div class="right">
          <div
            class="list-btn"
            v-if="$route.query.isLogin && $route.query.isLogin == 1"
            @click="gotoPrizeList"
          >
            <div class="icon-img-right">
              <img
                src="https://i1.mallcoo.cn/sp_mall/69rbl9b6-feaf-48b8-8009-c7d9b519a7ea.png"
              />
            </div>
            抽盒记录
          </div>
        </div>

        <!-- 筛选列表 -->
        <div class="search-key-main" v-if="searachStatus">
          <ul class="search-key-ul">
            <li @click="selectSearch(0)">综合</li>
            <li @click="selectSearch(1)">热门</li>
            <li @click="selectSearch(2)">新品</li>
          </ul>
        </div>
      </div>
      <!-- 奖品列表 -->
      <div class="list" ref="listBottom">
        <ul class="list-ul">
          <li
            v-for="(item, index) in listArr"
            :key="index"
            @click="goToDetail(item)"
            v-point="'appstoremhhdlbclickcy'"
          >
            <div class="top-img" :class="{ 'border-img': item.TagType != 0 }">
              <img :src="img(item.Photo)" alt="" />
              <div
                v-if="item.TagType == 1"
                class="icon-label-color1 icon-label-color2"
              >
                新品
              </div>
              <div v-if="item.TagType == 2" class="icon-label-color1">热门</div>
              <div class="top-time-hot" v-if="item.ActionTime">
                <div>{{ item.ActionTime }}</div>
                <div class="time-label">
                  <img
                    src="https://i1.mallcoo.cn/sp_mall/69r2v405-7903-4d14-9ebd-7d291eb1a292.png"
                    alt=""
                  />
                </div>
              </div>
            </div>
            <div class="bottom-text">
              <div class="bottom-title">{{ item.Name }}</div>
              <div class="bottom-point">
                <span class="point-text">兑换价</span>
                <span class="point-num">{{ item.Bonus }}</span>
                <span class="point-d">{{ $store.state.jifenText }}</span>
              </div>
              <div class="bottom-price" v-if="item.Price">
                <span class="price-text">市场价</span
                ><span class="price-price">￥{{ item.Price }}</span>
              </div>
            </div>
          </li>
        </ul>
        <div
          :class="{ all: listArr.length != 0 }"
          v-show="isAll && listArr.length != 0"
        >
          {{ listArr.length == 0 ? '暂无数据' : '以上为全部' }}
        </div>
        <div class="no-data" v-show="isAll && listArr.length == 0">
          <img
            src="https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/no-data.png"
            alt=""
          />
          <div>空空如也哦...</div>
        </div>
      </div>
    </div>
    <mc-rule
      msg="知道了"
      title="规则"
      :visible.sync="ruleStatus"
      @_click="showDanRule"
    >
      <div>
        <div v-html="ruleContent"></div>
      </div>
    </mc-rule>
  </div>
</template>

<script>
import mcRule from '@/components/mc-rule/index.vue'
import scroll from '@/utils/scroll.js'
import { Swiper, SwiperSlide, directive } from 'vue-awesome-swiper'

import 'swiper/css/swiper.css'

const wx = require('weixin-js-sdk')

export default {
  data() {
    return {
      listArr: [],
      isAll: false,
      ruleStatus: false,
      PageIndex: 1,
      SearchKey: '0',
      OrderBy: '0',
      searachStatus: false,
      ruleContent: '',
      selectKeyText: '综合',
      swiperOptions: {
        spaceBetween: 30,
        pagination: {
          el: '.swiper-pagination',
          type: 'custom',
          //autoplayDisableOnInteraction : false,
          renderCustom: function(swiper, current, total) {
            var paginationHtml = ' '
            for (var i = 0; i < total; i++) {
              // 判断是不是激活焦点，是的话添加active类，不是就只添加基本样式类
              if (i === current - 1) {
                paginationHtml += '<span class="bullet-focus"></span>'
              } else {
                paginationHtml += '<span class="bullet-default"></span>'
              }
            }
            return paginationHtml
          }
        },
        observer: true,
        autoplay: true,
        loop: false
      },
      swiperArr: [],
      btnImg: ''
    }
  },
  computed: {
    swiper() {
      return this.$refs.mySwiper.$swiper
    }
  },
  components: {
    mcRule,
    Swiper,
    SwiperSlide
  },

  created() {
    this.getList()
    this.getConfig()
  },

  directives: {
    swiper: directive
  },

  mounted() {
    scroll.apply(this)
    document.title = '盲盒'
  },

  methods: {
    onSwiper(swiper) {
      console.log(swiper)
    },
    onSlideChange(swiper) {
      console.log(swiper)
    },
    goToDetail(row) {
      let obj = this.$route.query
      this.$router.push({
        path: '/blindboxdetial',
        query: {
          mallId: obj.mallId,
          id: row.ID,
          gameName: 'blindboxdetial',
          isLogin: obj.isLogin ? obj.isLogin : '2'
        }
      })
    },
    getConfig() {
      let obj = this.$route.query
      let data = {
        MallID: obj.mallId,
        LotteryType: 6
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Common/GetLotteryGlobalConfig',
        data
      }).then(res => {
        if (res && res.d) {
          this.ruleContent = res.d.Content
          this.shareData = res.d
          this.shareData.gameName = 'blindboxlist'
          document.title = res.d.Title
          this.swiperArr = res.d.Banners
          this.btnImg = res.d.RuleButtonPhoto
          this.share()
        }
      })
    },
    dui() {
      this.OrderBy == '0' || this.OrderBy == '2'
        ? (this.OrderBy = '1')
        : (this.OrderBy = '2')
      this.PageIndex = 1
      this.isAll = false
      this.getList()
    },
    selectSearch(index) {
      this.SearchKey = index
      this.PageIndex = 1
      this.isAll = false
      this.searachStatus = false
      this.OrderBy = 0

      if (this.SearchKey == 0) {
        this.selectKeyText = '综合'
      } else if (this.SearchKey == 1) {
        this.selectKeyText = '热门'
      } else {
        this.selectKeyText = '新品'
      }

      this.getList()
    },
    gotoPrizeList() {
      // wx.miniProgram.navigateTo({
      //     url: '/views/lipstickmachine/winninglist/index?LotteryType=6'
      // })
      this.gotoMinApp('/lipstickmachine/winninglist/index?LotteryType=6', 2)
    },
    showDanRule() {
      this.ruleStatus = !this.ruleStatus
    },
    getList() {
      if (this.loading || this.isAll) return
      this.loading = true
      let loading = this.$loading()
      let obj = this.$route.query
      let data = {
        MallID: obj.mallId,
        LotteryType: 6,
        SearchKey: this.SearchKey,
        PageIndex: this.PageIndex,
        PageSize: 10,
        OrderBy: this.OrderBy
      }

      this.$http({
        url: '/api/fun/Lottery/V1/XBox/GetXBoxList',
        data
      }).then(res => {
        loading.hideLoading()
        this.loading = false
        if (res.d) {
          res.d = res.d.map(item => {
            item.ActionTime &&
            new Date(item.ActionTime.replace(/\-/g, '/')).getTime() <
              new Date().getTime()
              ? (item.ActionTime = null)
              : ''
            return item
          })

          if (this.PageIndex == 1) {
            this.listArr = []
          }

          this.listArr = [...this.listArr, ...res.d]
        }

        if (res.d.length != 10) {
          this.isAll = true
        }
      })
    },
    onReachBottom() {
      this.PageIndex++
      this.getList()
    }
  }
}
</script>

<style lang='scss'>
@import './index.scss';
.all {
  text-align: center;
  font-size: 0.23rem;
  color: #ccc;
  margin-top: 0.2rem;
  position: absolute;
  left: 50%;
  transform: translateX(-50%);
  bottom: 0;
}
.main {
  background-size: 100% auto;
  .main-banner {
    width: 6.86rem;
    margin: 0.32rem auto;
    position: relative;
    // height: 3.5rem;
    img {
      width: 100%;
    }
    .rule-btn {
      width: 22px;
      height: 0.88rem;
      border-radius: 0.16rem 0 0 0.16rem;
      font-family: PingFangSC-Medium;
      font-size: 11px;
      color: #ffffff;
      letter-spacing: 0.02rem;
      text-align: right;
      line-height: 0.3rem;
      display: flex;
      align-items: center;
      text-align: center;
      position: absolute;
      right: -0.32rem;
      top: 0.4rem;
      z-index: 9;
    }
  }
  .list-main {
    background: #ffffff;
    border-radius: 0.32rem 0.32rem 0 0;
    padding: 0.2rem 0.32rem;
    position: relative;
    z-index: 8;
    .list-btn-list {
      display: flex;
      justify-content: space-between;
      position: relative;
      z-index: 3;
      .left {
        display: flex;
        .list-btn1 {
          margin-right: 0.24rem;
        }
      }
      .list-btn {
        padding: 0.16rem 0.24rem;
        font-family: PingFangSC-Regular;
        font-size: 0.24rem;
        color: #444444;
        letter-spacing: 0.01rem;
        text-align: center;
        background: #f4f4f4;
        border-radius: 0.28rem;
        display: flex;
        align-items: center;
        .icon-img {
          display: flex;
          flex-direction: column;
          margin-left: 0.06rem;
          img {
            width: 0.16rem;
            height: 0.16rem;
          }
        }
      }
      .right {
        .list-btn {
          background: #ffffff;
          box-shadow: 0 0.04rem 0.24rem 0 rgba(76, 31, 179, 0.13);
          border-radius: 1rem 0.32rem 1rem 1rem;
          color: #6236ff;
          .icon-img-right {
            width: 0.21rem;
            margin-right: 0.08rem;
            img {
              width: 100%;
            }
          }
        }
      }
    }
    .list {
      min-height: calc(100vh - 5.4rem);
      padding-bottom: 0.4rem;
      position: relative;
      .list-ul {
        display: flex;
        flex-wrap: wrap;
        justify-content: space-between;
        li {
          margin-top: 0.32rem;
          .border-img {
            box-sizing: border-box;
            background-image: linear-gradient(
                to bottom,
                #ffa959 0%,
                #ff4e3f 100%
              ),
              linear-gradient(to bottom, #ffa959 0%, #ff4e3f 100%);
            padding: 0.08rem;
            background-clip: content-box, padding-box;
            border-radius: 0.14rem;
            overflow: hidden;
          }
          .top-img {
            width: 3.3rem;
            position: relative;
            border-radius: 0.14rem;
            overflow: hidden;
            height: 3.3rem;
            img {
              width: 100%;
            }
            .icon-label-color1 {
              position: absolute;
              left: 0;
              top: 0;
              width: 0.71rem;
              height: 0.36rem;
              font-family: PingFangSC-Medium;
              font-size: 0.2rem;
              color: #ffffff;
              letter-spacing: 0;
              text-align: center;
              line-height: 0.36rem;
              background-image: linear-gradient(
                135deg,
                #f5a623 0%,
                #ff722b 100%
              );
              border-radius: 0 0 0.14rem 0;
              border-radius: 0px 0px 0.14rem 0px;
            }
            .icon-label-color2 {
              position: absolute;
              left: 0;
              top: 0;
              width: 0.71rem;
              height: 0.36rem;
              font-family: PingFangSC-Medium;
              font-size: 0.2rem;
              color: #ffffff;
              letter-spacing: 0;
              text-align: center;
              line-height: 0.36rem;
              background-image: linear-gradient(
                135deg,
                #ffa859 0%,
                #8bef98 100%
              );
              border-radius: 0 0 0.14rem 0;
              border-radius: 0px 0px 0.14rem 0px;
            }
          }
          .bottom-text {
            .bottom-title {
              font-family: PingFangSC-Medium;
              font-size: 0.24rem;
              color: #333333;
              letter-spacing: 0;
              line-height: 0.32rem;
              margin-top: 0.18rem;
            }
            .bottom-point {
              margin-top: 0.08rem;
              display: flex;
              align-items: center;
              .point-text {
                font-family: PingFangSC-Regular;
                font-size: 0.2rem;
                color: #999999;
                letter-spacing: 0;
                line-height: 0.32rem;
              }
              .point-num {
                font-family: PingFangSC-Regular;
                font-size: 0.28rem;
                color: #f5a623;
                letter-spacing: 0;
                line-height: 0.28rem;
                margin-left: 0.06rem;
              }
              .point-d {
                font-family: PingFangSC-Regular;
                font-size: 0.2rem;
                color: #666666;
                letter-spacing: 0;
                line-height: 0.28rem;
                margin-left: 0.04rem;
              }
            }
            .bottom-price {
              .price-text {
                font-family: PingFangSC-Regular;
                font-size: 0.2rem;
                color: #999999;
                letter-spacing: 0;
                line-height: 0.32rem;
              }
              .price-price {
                font-family: PingFangSC-Regular;
                font-size: 0.2rem;
                color: #666666;
                letter-spacing: 0;
                line-height: 0.28rem;
                text-decoration: line-through;
                margin-left: 0.06rem;
              }
            }
          }
        }
      }
    }
  }
}
.top-time-hot {
  position: absolute;
  left: 0;
  bottom: 0;
  width: 100%;
  padding: 0.1rem 0.17rem;
  background-image: linear-gradient(135deg, #ffa959 0%, #ff4e3f 100%);
  color: #fff;
  .time-label {
    width: 1.12rem;
    height: 0.62rem;
    position: absolute;
    right: 0rem;
    bottom: 0;
    img {
      width: 100%;
    }
  }
}
.search-key-main {
  position: absolute;
  left: -0.32rem;
  top: 0.9rem;
  width: 7.5rem;
  padding: 0.1rem 0.4rem;
  background: #fff;
  z-index: 3;
  border-radius: 0 0 0.32rem 0.32rem;
  .search-key-ul {
    li {
      font-size: 0.28rem;
      color: #444444;
      letter-spacing: 0;
      line-height: 0.28rem;
      margin-bottom: 0.56rem;
    }
  }
}
.list-mock {
  width: 100%;
  height: 100vh;
  position: absolute;
  left: 0;
  top: 1.1rem;
  z-index: 2;
  background: rgba($color: #000000, $alpha: 0.5);
}
.sw-img {
  border-radius: 0.16rem;
}

.pagination-bullets {
  width: 100%;
  position: relative;
  bottom: 0px;
  display: flex;
  margin-top: 8px;
  flex-direction: row;
  justify-content: center;
  align-items: center;
  .bullet-default {
    width: 7px;
    height: 5px;
    margin-right: 4px;
    background-color: #d2d2d2;
    border-radius: 16px;
  }
  .bullet-focus {
    width: 11px;
    height: 5px;
    margin-right: 4px;
    background-color: #f5a623;
    border-radius: 16px;
  }
}
.color {
  color: #f5a623;
}
.no-data {
  position: absolute;
  left: 50%;
  top: 40%;
  transform: translate(-50%, -50%);
  width: 2rem;
  text-align: center;
  img {
  }
  font-size: 0.3rem;
  color: #ccc;
  div {
    margin-top: 0.2rem;
  }
}
</style>