<template>
  <div class="bg">
    <div class="wait" v-if="isWait || isError">
      <img class="img" src="https://i1.mallcoo.cn/sp_mall/73e1n3f4-f585-4f99-8b2e-07d192b977a9.png" />
      <div class="txt">{{ isError ? errorTxt : '正在确认您的答案' }}</div>
      <div class="txt mr" v-if="isWait">请稍后</div>
      <div class="bt" v-if="isWait" :class="second > 0 ? 'dis' : ''" @click="goToSurvey">刷新{{ second ? '(' + second + 's)' : '' }}</div>
    </div>
    <div class="result" v-if="!isWait && data.isAnswered">
      <img class="img" src="https://i1.mallcoo.cn/sp_mall/7becnd29-20dc-4a54-983f-b56d1e8576fb.png" />
      <div class="tit">感谢您的参与</div>
      <div class="check" v-if="!data.isDeployPrize" @click="checkQuestion">看看我的答卷</div>
      <template v-if="data.isDeployPrize">
        <div class="box" v-if="data.award.couponPrize && data.award.isSendCouponSuccess">
          <img class="img" src="https://i1.mallcoo.cn/sp_mall/77efn0c4-8bb7-4a02-a888-4f8fb520bc73.png" />
          <div class="mid">
            <div class="txt">{{ data.award.couponName }}</div>
          </div>
          <div class="bt" @click="gotoCoupon">去使用</div>
        </div>
        <div class="box" v-if="data.award.lotteryPrize && data.award.isSendLotterySuccess">
          <img class="img lot" src="https://i1.mallcoo.cn/sp_mall/7de5n176-02c9-4d74-a258-c2c831249ab8.png" />
          <div class="mid">
            <div class="txt">{{ data.award.lotteryName }}</div>
            <div class="chance">{{ data.award.chance }}次抽奖机会</div>
          </div>
          <div class="bt" @click="gotoLottery">去抽奖</div>
        </div>
        <div class="box" v-if="data.award.integralPrize && data.award.isSendIntegralSuccess">
          <img class="img jifen" src="https://i1.mallcoo.cn/sp_mall/78e6n6b0-31d3-48f3-9458-245154d51798.png" />
          <div class="mid">
            <div class="txt">
              已赠送<span class="txt yellow">{{ data.award.bonus }}积分</span>
            </div>
          </div>
          <div class="bt" @click="gotoBonus">去看看</div>
        </div>
        <div class="check_s" @click="checkQuestion">查看我的答卷</div>
      </template>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { GetAward, GoToSurvey } from '@/api/survey'
import { useUserStore } from '@/stores/user'
import { useAppStore } from '@/stores/app'
import { goRoutePage } from '@/utils/route.js'
const userStore = useUserStore()
const appStore = useAppStore()
import { useRoute } from 'vue-router'
import { showToast } from 'vant'
import 'vant/es/toast/style'
const router = useRoute()
let isWait = ref(false)
let isError = ref(false)
let second = ref(0)
let timer: any = ref()
let errorTxt = ref('')
let data = reactive({
  award: {
    integralPrize: false, // 是否有积分奖励
    isSendIntegralSuccess: false, // 积分奖励是否发放成功
    bonus: 0, // 奖励积分
    lotteryPrize: false, // 是否有抽奖奖励
    isSendLotterySuccess: false, // 抽奖机会是否发放成功
    chance: '', // 奖励次数
    lotteryName: '', // 抽奖名称
    lotteryUrl: '', // 抽奖URl
    couponPrize: false, // 是否有券奖励
    isSendCouponSuccess: false, // 券是否发放成功
    couponName: '', // 券名称
    couponInfoID: 0, // 券ID
  },
  isAnswered: false, // 是否已答题
  isDeployPrize: false, // 是否配置奖励【未配置时跳转完成无配置isAnswered=true时使用】
  questionUrl: '', // 答题地址
})

const getAward = async () => {
  const res: any = await GetAward({
    MallID: appStore.mid,
    WenJuanID: router.query.wid,
  })
  if (res.d) {
    if (res.d.bizCode === 1) {
      data.award = res.d.data
    } else {
      showToast(res.d.msg)
    }
  }
}

const goToSurvey = async () => {
  if (second.value > 0) {
    return
  }
  isError.value = false
  const res: any = await GoToSurvey({
    MallId: appStore.mid,
    WenJuanID: router.query.wid,
  })
  isWait.value = false
  if (res.d) {
    if (res.d.bizCode === 1) {
      data.isAnswered = res.d.data.isAnswered
      data.isDeployPrize = res.d.data.isDeployPrize
      data.questionUrl = res.d.data.questionUrl
      if (data.isAnswered && data.isDeployPrize) {
        getAward()
      }
      if (!data.isAnswered) {
        location.replace(data.questionUrl)
      }
    } else {
      errorTxt.value = res.d.msg
      isError.value = true
    }
  }
}

const checkQuestion = () => {
  location.href = data.questionUrl
}

const gotoLottery = () => {
  goRoutePage({ url: data.award.lotteryUrl })
}

const gotoCoupon = () => {
  goRoutePage({ url: `${appStore.envConfig.domain}/a/coupon/${appStore.mid}/mycoupon/details?couponID=${data.award.couponInfoID}` })
}

const gotoBonus = () => {
  goRoutePage({ url: `${appStore.envConfig.domain}/a/user/${appStore.mid}/point/List` })
}

const countDown = () => {
  second.value--
  if (second.value === 0) {
    clearInterval(timer)
    goToSurvey()
  }
}

onMounted(() => {
  // 初始进入后加载数据
  if (router.query.type === '1') {
    isWait.value = true
    second.value = 5
    timer = setInterval(countDown, 1000)
  }
  if (!isWait.value) {
    goToSurvey()
  }
})
</script>

<style lang="scss">
.bg {
  background-color: white;
  width: 100%;
  height: 100%;
}
.error {
  font-size: 18px;
  color: #444444;
  font-weight: 600;
  margin-top: 10px;
  position: fixed;
  margin-left: 50%;
  transform: translateX(-50%);
  margin-top: 50%;
}

.wait {
  margin-top: 250px;
  text-align: center;

  .img {
    width: 106px;
    height: 81px;
  }

  .txt {
    font-size: 20px;
    color: #444444;
    font-weight: 600;
    margin-top: 10px;

    &.mr {
      margin-top: 6px;
    }
  }

  .bt {
    margin-top: 20px;
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
    border-radius: 24px;
    width: 237px;
    font-size: 18px;
    color: #ffffff;
    text-align: center;
    font-weight: 500;
    padding: 10px 0;
    margin-left: 50%;
    transform: translateX(-50%);

    &.dis {
      background: #dddddd;
    }
  }
}

.result {
  margin-top: 60px;
  height: 100%;
  position: relative;
  text-align: center;

  .img {
    width: 70%;
    height: 70%;
  }

  .tit {
    font-size: 20px;
    color: #444444;
    font-weight: 600;
    margin: 24px 0 28px;
  }

  .box {
    width: 96%;
    padding: 20px 0;
    margin-left: 2%;
    background: #ffffff;
    box-shadow: 0 0 32px 0 rgba(0, 0, 0, 0.06);
    border-radius: 16px;
    display: flex;
    align-items: center;
    margin-top: 12px;
    position: relative;

    .img {
      margin-left: 10px;
      width: 40px;
      height: 32px;

      &.lot {
        width: 39px;
        height: 28px;
      }

      &.jifen {
        width: 35px;
        height: 31px;
      }
    }

    .mid {
      text-align: left;
      margin-left: 15px;

      .txt {
        font-size: 16px;
        color: #444444;
        font-weight: 400;

        &.yellow {
          color: #f5a623;
        }
      }

      .chance {
        width: fit-content;
        background: rgba(247, 106, 73, 0.12);
        border-radius: 8px;
        font-size: 12px;
        color: #f76a49;
        font-weight: 400;
        padding: 5px;
        margin-top: 6px;
      }
    }

    .bt {
      background: #faf6ee;
      border-radius: 20px;
      font-size: 12px;
      color: #f5a623;
      padding: 8px 12px;
      font-weight: 600;
      position: absolute;
      right: 10px;
    }
  }

  .check {
    width: 80%;
    margin-left: 10%;
    margin-top: 50px;
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
    border-radius: 56px;
    font-size: 20px;
    color: #ffffff;
    text-align: center;
    font-weight: 600;
    padding: 20px;
    margin-left: 50%;
    transform: translateX(-50%);
  }

  .check_s {
    position: fixed;
    bottom: 20px;
    font-size: 13px;
    color: #5970a0;
    line-height: 26px;
    font-weight: 400;
    margin-left: 50%;
    transform: translateX(-50%);
  }
}
</style>
