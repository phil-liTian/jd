<template>
  <view class="discount_msg global_padlr mart8">
    <!-- 商户活动 -->
    <view v-if="aModel != ''">
      <view class="discount_msg_h3">商户活动</view>
      <view class="shop_activity">
        <view v-for="(item, index) in shopData.AModelList" :key="index" class="activity_detail activity_detail_big" :data-index="index" :hidden="index + 1 > anum">
          <view class="activity_content" :data-url="item.detailUrl" @tap="gotoPage">
            <view class="pic">
              <image class="img" :src="item.Photo"></image>
            </view>
            <view class="shop_msg">
              <view class="tit cor_f_1">{{ item.Name }}</view>
              <view class="time">
                {{ item.TimeShow }}
              </view>
              <view class="link-btn">立即参与</view>
            </view>
            <view class="ac-type-list"> </view>
          </view>
        </view>
      </view>
      <view class="activity-more cor_f_2" data-id="a" @tap="findMore" v-if="shopData.AModelList.length > anum">查看更多({{ shopData.AModelList.length }})</view>
      <view class="activity-more cor_f_2" :hidden="aRetract" data-id="a" @tap="shou" v-if="shopData.AModelList.length <= anum">收起</view>
    </view>

    <!-- 商户优惠 -->
    <view v-if="pModel != ''">
      <view class="discount_msg_h3">商户优惠</view>
      <view class="shop_activity">
        <template v-for="(item, index) in shopData.PModelList">
          <view :key="index" class="activity_detail" :data-index="index" :hidden="index + 1 > pnum">
            <view class="activity_content dis_flex" :data-url="item.detailUrl" @tap="gotoPage">
              <view class="pic" data-id>
                <image class="img" :src="item.Photo"></image>
              </view>
              <view class="shop_msg box_flex">
                <view class="tit" data-id="promo.ID">{{ item.Name }}</view>
                <view class="time">
                  {{ item.TimeShow }}
                </view>
                <view class="link-btn">立即领取</view>
              </view>
            </view>
          </view>
        </template>
      </view>
      <view class="activity-more cor_f_2" data-id="p" @tap="findMore" v-if="shopData.PModelList.length > pnum">查看更多({{ shopData.PModelList.length }})</view>
      <view class="activity-more cor_f_2" :hidden="pRetract" data-id="p" @tap="shou" v-if="shopData.PModelList.length <= pnum">收起</view>
    </view>

    <!-- 商户团购 -->
    <view v-if="gModel != ''">
      <view class="discount_msg_h3">商户团购</view>
      <view class="shop_activity">
        <view v-for="(item, index) in shopData.GModelList" :key="index" class="activity_detail" :data-index="index" :hidden="index + 1 > gnum" :data-url="item.detailUrl" @tap="gotoPage">
          <view class="activity_content dis_flex">
            <view class="pic" data-id>
              <image class="img" :src="item.Photo"></image>
            </view>
            <view class="shop_msg box_flex">
              <view class="tit" data-id>{{ item.Name }}</view>
              <view class="time">
                <text class="tuan_price fc_default">￥{{ item.Price }}</text>
                <text class="old-Tprice" :hidden="item.MarketPrice == 0">￥{{ item.MarketPrice }}</text>
              </view>
              <view class="link-btn">立即购买</view>
            </view>
          </view>
        </view>
      </view>
      <view class="activity-more cor_f_2" data-id="g" @tap="findMore" v-if="shopData.GModelList.length > gnum">查看更多({{ shopData.GModelList.length }})</view>
      <view class="activity-more cor_f_2" :hidden="gRetract" data-id="g" @tap="shou" v-if="shopData.GModelList.length <= gnum">收起</view>
    </view>

    <!-- 积分换礼 -->
    <view v-if="shopDetailData.HasGift && giftdata.length > 0">
      <view class="discount_msg_h3">积分换礼</view>
      <view class="shop_activity">
        <view v-for="(item, index) in giftdata" :key="index" :data-index="index" class="activity_detail" :hidden="index + 1 > hnum" :data-url="item.href" @tap="gotoPage">
          <view class="activity_content dis_flex">
            <view class="pic">
              <image class="img" :src="item.Photo"></image>
            </view>
            <view class="shop_msg box_flex">
              <view class="tit">{{ item.n }}</view>
              <view class="time">
                <text class="tuan_price fc_default" v-if="item.PayType == 0 || item.integralOrg > 0">{{ item.integral }}</text
                ><text v-if="item.PayType == 0 || item.integralOrg > 0">{{ jifen }}</text>
                <block v-if="item.PayType == 1"
                  ><text v-if="item.integralOrg > 0">+</text><text class="tuan_price fc_default">{{ item.payMoney }}</text
                  >元</block
                >
                <view v-if="item.marketPrice" class="textthrough">{{ item.marketPrice }}元</view>
              </view>
              <view class="link-btn">立即兑换</view>
            </view>
          </view>
        </view>
      </view>
      <view class="activity-more cor_f_2" data-id="h" @tap="findMore" v-if="giftdata.length > hnum">查看更多({{ giftdata.length }})</view>
      <view class="activity-more cor_f_2" :hidden="hRetract" data-id="h" @tap="shou" v-if="giftdata.length <= hnum">收起</view>
    </view>

    <!-- 到家电商 -->
    <!-- <view v-if="dsdata.isHaveShops">
      <view class="discount_msg_h3">到家电商</view>
      <view class="shop_shopping">
        <view v-for="(item, index) in dsdata.shopsList" :key="index" class="shopping_detail" :data-index="index" :data-url="item.pageurl" @tap="gotoPage">
          <image class="shopping_img" :src="item.img"></image>
          <view class="shopping_title">{{ item.Name }}</view>
          <view class="shopping_price">
            <text class="price">{{ item.Price }}元</text>
            <text class="market_price">{{ item.MarketPrice }}元</text>
          </view>
          <view class="tags" v-if="item.PromotionTypeList.length > 0">
            <text v-for="(item2, idx) in item.PromotionTypeList" :key="idx" class="tag" :data-index="idx">{{ item2.PromotionName }}</text>
          </view>
        </view>
      </view>
      <view class="activity-more cor_f_2" @tap="gotoShops">更多好物</view>
    </view> -->

    <!-- 商户推荐位 -->
    <view v-if="recommend != '' && recommendData.Photo">
      <view class="discount_msg_h3">{{ recommendData.Title }}</view>
      <view :data-url="recommendData.ResUrl" @tap="gotoPage">
        <view class="rec_content">
          <image class="img" :src="recommendData.Photo"></image>
          <view class="rec_shop_msg">
            <text class="rec_content_span">{{ recommendData.Desc1 }}</text>
          </view>
        </view>
      </view>
    </view>

    <!-- 商户简介 -->
    <view v-if="shopDetailData.Desc != ''">
      <view class="discount_msg_h3" v-if="shopDetailData.ShopType == 3">影院简介</view>
      <view class="discount_msg_h3" v-else>商户简介</view>
      <view class="prd_msg-con" v-if="shopDetailData.Desc">
        <view class="prd_msg" id="shopDesc" :style="showPrdMsgCon ? 'max-height: 330px;overflow: hidden;' : ''">
          <mc-richtext class="xheditorReset" :text="shopDetailData.Desc"></mc-richtext>
        </view>
        <view class="titleList">
          <view v-for="(item, index) in shopDetailData.tagList" :key="index" class="titleList-item" :data-url="item.tagUrl" @tap="gotoPage">{{ item.tagName }}</view>
        </view>
        <view v-if="showPrdMsgBtn" class="prd_msg_btn" @tap="showPrdMsg">{{ prdMsg }}<view :class="'arrowtb' + (showPrdMsgCon ? '' : ' up')"></view> </view>
      </view>
    </view>
  </view>
</template>
<script>
  const $num = 2
  export default {
    props: ['shopDetailData', 'recommendData', 'sid', 'recommend', 'dsdata'],
    data() {
      return {
        shopData: {
          AModelList: [],
          PModelList: [],
          GModelList: [],
        }, //商户 优惠、团购、活动 数据
        giftdata: {}, //积分换礼数据
        pModel: 0, //优惠
        aModel: 0, //活动
        gModel: 0, //团购
        anum: $num, //活动默认展示数量
        pnum: $num, //优惠默认展示数量
        gnum: $num, //团购默认展示数量
        hnum: $num, //积分换礼默认展示数量
        aRetract: true,
        pRetract: true,
        gRetract: true,
        hRetract: true,
        showPrdMsgCon: false,
        showPrdMsgBtn: false,
        prdMsg: '展开阅读全文',
        jifen: this.$store.state.base.ext.jifen,
      }
    },
    watch: {
      sid: {
        immediate: true,
        handler(newVal) {
          if (newVal !== '') {
            this.promotionList()
          }
        },
      },
    },
    computed: {},
    mounted() {
      setTimeout(() => {
        this.setPrdBtnStatus()
      }, 400)
    },
    methods: {
      //查看更多
      findMore(e) {
        const id = e.currentTarget.dataset['id']

        if (id === 'a') {
          const anum = this.shopData.AModelList.length
          const aRetract = false
          this.anum = anum
          this.aRetract = aRetract
        } else if (id === 'p') {
          const pnum = this.shopData.PModelList.length
          const pRetract = false
          this.pnum = pnum
          this.pRetract = pRetract
        } else if (id === 'g') {
          const gnum = this.shopData.GModelList.length
          const gRetract = false
          this.gnum = gnum
          this.gRetract = gRetract
        } else if (id === 'h') {
          const hnum = this.giftdata.length
          const hRetract = false
          this.hnum = hnum
          this.hRetract = hRetract
        }

        this.promotionList()
      },

      //收起
      shou(e) {
        const id = e.currentTarget.dataset['id']

        if (id === 'a') {
          const anum = $num
          const aRetract = true
          this.anum = anum
          this.aRetract = aRetract
        } else if (id === 'p') {
          const pnum = $num
          const pRetract = true
          this.pnum = pnum
          this.pRetract = pRetract
        } else if (id === 'g') {
          const gnum = $num
          const gRetract = true
          this.gnum = gnum
          this.gRetract = gRetract
        } else if (id === 'h') {
          const hnum = $num
          const hRetract = true
          this.hnum = hnum
          this.hRetract = hRetract
        }

        this.promotionList()
      },

      //查看商户简介展开收起
      showPrdMsg() {
        if (this.showPrdMsgCon) {
          this.showPrdMsgCon = false
          this.prdMs = '收起'
        } else {
          this.showPrdMsgCon = true
          this.prdMsg = '展开阅读全文'
        }
      },

      //更多好物跳转
      gotoShops() {
        const url = this.$store.getters.domain + 'a/shopping/' + this.$store.getters.mid + '/product/list?cateID=&parentName=' + this.shopDetailData.Name + '&shopID=' + this.sid

        this.$common.goRoutePage({ url })
      },

      //设置查看商户简介按钮初始状态
      setPrdBtnStatus() {
        const query = uni.createSelectorQuery().in(this).select('#shopDesc')
        query.boundingClientRect().exec((res) => {
          if (res[0] == null) return
          if (res[0] && res[0].height && res[0].height > 330) {
            this.showPrdMsgCon = true
            this.showPrdMsgBtn = true
          }
        })
      },

      //商户 活动、优惠、团购 数据
      async promotionList() {
        const res = await this.$axios({
          url: `api/home/Shop/GetPG_ByShop`,
          data: {
            ID: this.sid,
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res == null || res.d == null) return
          const result = res.d

          //优惠 Start
          if (res.d.PModelList && res.d.PModelList.length > 0) {
            const pModel = 1
            this.pModel = pModel
            result.PModelList.forEach((item) => {
              item.Photo = this.$common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
              item.detailUrl = `/v/marketing/promotion/detail?id=${item.ID}`
            })
          }
          //优惠 End

          //活动 Start
          if (res.d.AModelList && res.d.AModelList.length > 0) {
            const aModel = 1
            this.aModel = aModel
            result.AModelList.forEach((item) => {
              item.Photo = this.$common.formatImgUrl(item.Photo, 710, 360, 3, 80, 'png')
              item.detailUrl = `/v/marketing/activity/detail?id=${item.ID}`
            })
          }
          //活动 End

          //团购 Start
          if (res.d.GModelList && res.d.GModelList.length > 0) {
            const gModel = 1
            this.gModel = gModel
            result.GModelList.Photo = this.$common.formatImgUrl(result.GModelList.Photo, 104, 104)
            result.GModelList.forEach((item) => {
              item.Photo = this.$common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
              item.detailUrl = `/v/marketing/tuan/detail?tid=${item.ID}`
            })
          }
          //团购 End

          this.shopData = result
        }
      },

      //积分换礼数据
      async getgift() {
        const res = await this.$axios({
          url: 'api/gift/GiftManager/GetGiftInfoList',
          data: {
            ShopId: this.sid,
            ps: 200,
            mid: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          result.forEach((item) => {
            item.Photo = this.$common.formatImgUrl(item.p, 120, 120, 1, 100, 'png')
            item.integralOrg = item.IsVipPrice ? item.DiscountBonus : item.b
            item.integral = this.$common.numSeparateFormat(item.integralOrg)
            item.payMoneys = item.IsVipPrice ? item.DiscountPayMoney : item.PayMoney
            item.payMoney = this.$common.numSeparateFormat(item.payMoneys)
            item.marketPrice = item.MarketPrice
            item.href = `/v/marketing/gift/detail?gid=${item.id}`
          })
          this.giftdata = result
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* -商户简介 */
  .global_padlr {
    padding: 0 $padlr_normal;
  }
  .prd_msg-con {
    padding-bottom: 40rpx;
  }

  .prd_msg {
    position: relative;
  }

  .prd_msg_btn {
    margin-top: 32rpx;
    text-align: center;
    background-color: $block-bg-white;
    color: $level2-font-color;
    font-size: $h4-font-size;

    .arrowtb {
      display: inline-block;
      margin-left: 6rpx;
      margin-bottom: 6rpx;

      &:before {
        content: '';
        display: block;
        width: 12rpx;
        height: 12rpx;
        border: 1px #ddd solid;
        border-width: 0 1px 1px 0;
        transform: rotate(45deg);
      }

      &.up {
        margin-bottom: 0;

        &:before {
          transform: rotate(-135deg);
        }
      }
    }
  }

  .titleList {
    .titleList-item {
      display: inline-block;
      padding: 12rpx 20rpx;
      color: $theme-color;
      background: rgba(214, 176, 114, 0.12);
      font-size: $h5-font-size;
      border-radius: 24rpx;
      margin: 20rpx 24rpx 0 0;
      word-break: break-all;
    }
  }

  /*-活动-优惠-团购*/
  .shop_activity .activity_content {
    position: relative;
    padding: 32rpx;
  }

  .activity_content {
    .pic {
      width: 104rpx;
      height: 104rpx;
      position: relative;
      margin-right: 24rpx;
      border-radius: 16rpx;
      overflow: hidden;

      .img {
        width: 100%;
        height: 100%;
      }
    }

    .shop_msg {
      position: relative;
      padding-right: 140rpx;
      min-width: 0;

      .tit,
      .desc,
      .time {
        @extend %ellipsis;
      }

      .tit {
        margin-bottom: 8rpx;
        font-size: $h3-font-size;
      }

      .desc {
        margin-bottom: 12rpx;
        font-size: $h5-font-size;
        color: $level2-font-color;
      }

      .time {
        font-size: $h5-font-size;
        color: $level2-font-color;
        .textthrough {
          text-decoration: line-through;
          color: #999;
        }
      }
    }

    .time {
      .tuan_price {
        font-size: $h2-font-size;
        padding-right: 6rpx;
      }

      .old-Tprice {
        text-decoration: line-through;
        font-size: $h5-font-size;
      }
    }

    .link-btn {
      position: absolute;
      font-size: $h5-font-size;
      top: 50%;
      right: 0;
      color: $white;
      transform: translateY(-50%);
      width: 140rpx;
      height: 56rpx;
      line-height: 56rpx;
      text-align: center;
      border-radius: 200rpx;
      background: $btn-bg;
    }
  }

  .shop_activity {
    .activity_detail {
      height: 168rpx;
      border-radius: 16rpx;
      background-color: $block-bg-white;
      box-shadow: 0 2rpx 28rpx 0rpx rgba(0, 0, 0, 0.06);

      &:not(:first-child) {
        margin-top: 24rpx;
      }
    }
  }

  .activity-more {
    margin-top: 32rpx;
    color: $level2-font-color;
    font-size: $h4-font-size;
    text-align: center;
  }

  /* -活动大图模式 */
  .shop_activity .activity_detail.activity_detail_big {
    height: auto;

    .shop_msg {
      padding: 24rpx 0 32rpx;
    }

    .pic {
      width: 622rpx;
      height: 281rpx;
    }

    .link-btn {
      bottom: 0;
      top: initial;
      transform: initial;
    }

    .ac-type-list {
      overflow: hidden;
    }

    .ac-type-item {
      float: left;
      border-radius: 16rpx 4rpx 16rpx 4rpx;
      background: #eee;
      padding: 9rpx 16rpx;
      font-size: 22rpx;
      color: $level1-font-color;
      margin-right: 16rpx;
    }
  }

  .shop_shopping {
    display: flex;
    justify-content: space-between;
    .shopping_detail {
      position: relative;
      width: 48%;
      height: auto;
      display: flex;
      flex-direction: column;
      background-color: $white;
      box-shadow: 0 2rpx 28rpx 0rpx rgba(0, 0, 0, 0.06);
      border-radius: 10px;
      .shopping_img {
        width: 330rpx;
        height: 330rpx;
        border-radius: 10px;
      }
      .shopping_title {
        font-size: 28rpx;
        height: 62rpx;
        color: $level1-font-color;
        margin: 24rpx 0 8rpx 24rpx;
        @include ellipsis(2);
      }
      .shopping_price {
        display: flex;
        justify-content: flex-start;
        align-items: flex-end;
        margin-left: 24rpx;
        margin-bottom: 8rpx;
        .price {
          font-size: 32rpx;
          color: $theme-color;
        }
        .market_price {
          font-size: 24rpx;
          color: $level2-font-color;
          margin-left: 17rpx;
          text-decoration: line-through;
        }
      }
      .tags {
        display: flex;
        justify-content: flex-start;
        margin-left: 24rpx;
        margin-bottom: 24rpx;
        .tag {
          color: #f76a49;
          border: 1rpx solid #f76a49;
          border-radius: 4rpx;
          text-align: center;
          padding: 5rpx 5rpx 5rpx 5rpx;
          display: inline-block;
          margin-right: 8rpx;
          font-size: $font-size-base;
          position: relative;
          vertical-align: middle;
          line-height: 22rpx;
          font-weight: bold;
        }
      }
    }
  }

  /*-猫酷精品推荐*/
  .rec_content {
    display: block;
    position: relative;
    overflow: hidden;
    border-radius: 16rpx;

    .rec_shop_msg {
      position: absolute;
      bottom: -1rpx;
      left: 0;
      width: 100%;
      font-size: $h4-font-size;
      color: $white;
      padding: 16rpx 24rpx;
      background: rgba(0, 0, 0, 0.7);
      z-index: 2;
    }

    .img {
      width: 100%;
      height: 360rpx;
    }

    .rec_content_span {
      line-height: 36rpx;
      word-break: break-all;
      @include ellipsis(2);
    }
  }

  .discount_msg {
    background-color: $block-bg-white;
  }

  .discount_msg_h3 {
    font-size: $h3-font-size;
    color: $black;
    padding: 40rpx 0 24rpx;
    font-weight: $font-weight-bold;
  }
</style>
