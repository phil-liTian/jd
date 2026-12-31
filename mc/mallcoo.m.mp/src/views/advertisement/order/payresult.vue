<template>
  <div class="payresult" :class="{ pg_hd: payResultType == 2 }">
    <div v-if="payResultType == 1" class="paytips">您的申请预计1-2工作日内处理，请到订单管理页查看进展</div>
    <div class="inner" :class="{ inner_mart: payResultType == 2 }">
      <div class="item">
        <div class="con">
          <img :src="statusImg" alt="" class="img" />
          <div class="taC">{{ payResultType == 1 ? '申请成功' : '申请失败' }}</div>
          <div v-if="payResultType == 2" class="secword">{{ failReason }}</div>
        </div>
        <div class="ic" v-if="payResultType == 1">
          <div class="cellitem" @click="HandlegoTo('home')">
            <label>回到首页</label>
            <i class="iconfont2 icon2-jiantou"></i>
          </div>
          <div class="cellitem" @click="HandlegoTo('orderlist')">
            <label>查看申请单</label>
            <i class="iconfont2 icon2-jiantou"></i>
          </div>
        </div>
        <div class="btcon" v-if="payResultType == 2" @click="HandlegoTo('home')">
          <div class="btnfaile">返回</div>
        </div>
      </div>
    </div>

    <div class="btmcon" @click="HandleCallPhone">
      <div class="iconfont2 icon2-kefudianhua"></div>
      <label>拨打客服电话</label>
    </div>
  </div>
</template>
<script>
import common_ad from '@/utils/common_ad'
import { getAdDetails } from '@/api/advertisement'

export default {
  name: 'Management',
  components: {},
  data() {
    return {
      detailsData: {},
      statusImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png',
      payResultType: 1, //1 成功 2 失败
      failReason: '',
      ContractTel: '',
    }
  },
  created() {
    this.id = this.$route.query.id
    this.ContractTel = this.$route.query.ContractTel
    this.payResultType = this.$route.query.payResultType
    this.failReason = this.$route.query.failReason
    if (this.payResultType == 1) {
      this.statusImg = 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png'
    }

    // this.getListData()
    // this.getCategoryData()
  },
  destroyed() {
    window.removeEventListener('scroll', this.onReachBottom)
  },
  mounted() {
    window.addEventListener('scroll', this.onReachBottom, false)
  },
  methods: {
    HandleCallPhone() {
      window.location.href = 'tel://' + this.ContractTel
    },
    HandlegoTo(type) {
      if (type == 'home') {
        this.$router.push({
          path: '/m/advertisement/index',
          query: {},
        })
      } else {
        this.$router.push({
          path: '/m/advertisement/order/myOrder',
          query: {},
        })
      }
    },
  },
}
</script>
<style lang="scss" scoped>
@import '~@/assets/advertisement/css/variables';
.payresult {
  .paytips {
    background: rgba(230, 162, 60, 0.3);
    color: #e6a23c;
    font-weight: $font-weight-medium;
    padding: 8px 14px;
    font-size: 12px;
  }
  .inner {
    position: relative;
    z-index: 1;
    padding: 16px;
    &_mart {
      margin-top: -40px;
    }
    .item {
      box-shadow: 0px 0px 16px 0px rgba(0, 0, 0, 0.06);
      border-radius: 8px;
      padding: 16px 16px 0;
      background: #fff;
      .con {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        margin-top: 35px;
        padding-bottom: 50px;
        font-size: 12px;
        .secword {
          color: $color_999;
          margin-top: 10px;
        }
        .img {
          width: 60px;
          height: 60px;
          margin-bottom: 12px;
        }
      }
      .ic {
        margin-top: 100px;
      }
      .cellitem {
        display: flex;
        align-items: center;
        justify-content: space-between;
        font-size: 14px;
        padding: 17px 0;
        border-bottom: 1px solid #f4f4f4;
        label {
          color: $color_666;
          min-width: 5em;
          font-weight: normal;
        }
        > span {
          color: $color_666;
        }
        .limitnum {
          margin-left: 10px;
          color: rgba(0, 0, 0, 0.25);
        }
      }
      .btcon {
        display: flex;
        align-items: center;
        justify-content: center;
        .btnfaile {
          background: $bg_blue;
          border-radius: 20px;
          color: #fff;
          font-size: 14px;
          font-weight: 500;
          margin: 45px 0;
          width: 135px;
          height: 40px;
          display: flex;
          align-items: center;
          justify-content: center;
        }
      }
    }
  }

  .btmcon {
    position: absolute;
    bottom: 0;
    width: 100%;
    padding-bottom: 50px;
    display: flex;
    justify-content: center;
    align-items: center;
    color: $c1;
    font-size: 16px;
    .iconfont2 {
      font-size: 20px;
      margin-right: 6px;
    }
  }
}
</style>
