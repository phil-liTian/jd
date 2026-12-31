<template>
  <div class="dan">
    <div class="header">
      <div class="header-rule" @click="showRule">规则</div>
    </div>
    <div class="prize-list">
      <div class="title" v-if="!downTime"></div>
      <div class="title-time" v-if="downTime && detailsData.IsEffective">
        <div class="time-title-img">
          <img
            src="https://i1.mallcoo.cn/sp_mall/69ne04aa-50d0-4a2c-8911-4b13bdbb8c1b.png"
            alt=""
          />
        </div>
        <div class="time-num">
          <span>{{ timeObj.h }}</span>
          <span>:</span>
          <span>{{ timeObj.m }}</span>
          <span>:</span>
          <span>{{ timeObj.s }}</span>
        </div>
      </div>
      <div class="prize-all">
        <div class="list-ul big-list-ul" v-if="bigArr.length > 0">
          <div class="list-li" v-for="item in prizeList" :key="item.ID">
            <!-- 超级大奖 -->
            <div class="grand-prize" v-if="item.PrizeCategory == 2">
              <div class="img"><img :src="item.Photo" alt="prize" /></div>
              <div class="b-text">{{ item.Name }}</div>
              <div
                class="tag1"
                @click="reminder(item.ID)"
                v-point="'appstorezjdhdxqclickyytx'"
                v-if="!item.IsPreJoin && detailsData.IsEffective && isLogin"
              >
                预约提醒
              </div>
              <div class="tag1" v-if="item.IsPreJoin">已预约</div>
              <div class="tag2">
                <div class="tag2-img">
                  <img
                    src="https://i1.mallcoo.cn/sp_mall/69mdt69c-e403-4489-8f41-223a67c70e3d.png"
                    alt=""
                  />
                </div>
                <span>{{ item.time }}</span>
              </div>
              <div class="tag3">
                <img
                  src="https://i1.mallcoo.cn/sp_mall/66m3t01c-5818-49be-8eff-b6e94ef4ef62.png"
                  alt=""
                />
              </div>
            </div>
          </div>
        </div>
        <div class="list-ul" :class="[bigArr.length > 0 ? '' : 'pl20']">
          <div class="list-li" v-for="item in prizeList" :key="item.ID">
            <div class="ordinary-prize" v-if="item.PrizeCategory == 1">
              <div class="img"><img :src="item.Photo" alt="prize" /></div>
              <div class="o-text">{{ item.Name }}</div>
              <!-- <div class="tag3"><img src="https://i1.mallcoo.cn/sp_mall/66m3t01c-5818-49be-8eff-b6e94ef4ef62.png" alt=""></div> -->
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="info" v-if="winUserList.length > 0">
      <div class="info-img">
        <img
          src="https://i1.mallcoo.cn/sp_mall/6bmdr2db-43de-4633-8db2-370c4412ca52.png"
          alt=""
        />
      </div>
      <div class="swiper-container">
        <div
          class="swiper-wrapper"
          :style="{ animationDuration: winUserList.length * 3.5 + 's' }"
        >
          <div
            v-for="item in winUserList"
            class="swiper-slide"
            :key="item.WinRecordId"
          >
            恭喜{{ parseStringToStar(item.UserName) }}开出 {{ item.PrizeName }}
          </div>
          <div class="swiper-slide" v-if="winUserList.length > 1">
            恭喜{{ parseStringToStar(winUserList[0].UserName) }}开出
            {{ winUserList[0].PrizeName }}
          </div>
        </div>
        <!-- <div v-for="item in winUserList" :key="item.WinRecordId">恭喜{{item.UserName}}开出 {{item.PrizeName}} </div> -->
      </div>
    </div>

    <!-- 用户相关 -->
    <div
      class="user-info"
      :style="{
        visibility: detailsData.IsEffective && isLogin ? '' : 'hidden',
      }"
    >
      <div class="left">
        <img
          src="https://i1.mallcoo.cn/sp_mall/60m0s734-0781-4783-acf2-321d17d2d46b.png"
          alt=""
        />
        <span class="u-f1">{{ userInfo.Bonus }}</span>
        <span class="u-f2">{{ jifen }}</span>
        <div class="user-avater"><img :src="userInfo.Avatar" alt="" /></div>
      </div>
      <div class="right">
        <img
          src="https://i1.mallcoo.cn/sp_mall/6amfs05e-0bb6-4b54-8032-ca3ccc5e71bc.png"
          alt=""
        />
        <span class="u-f1">{{ userAsset.GoldEgg }}</span>
        <span class="u-f2">个</span>
      </div>
    </div>

    <!-- 金蛋部分 -->
    <div class="jin-dan-warp">
      <div class="jin-dan">
        <div :class="['suidan-bg']">
          <img
            :class="[status ? '' : 'suidan-active']"
            src="https://i1.mallcoo.cn/sp_mall/69n75256-ba96-472a-af50-c23de3e7216b.png"
            alt=""
          />
        </div>
        <img
          @click="play"
          v-if="!status2"
          :class="['jin-dan-img', danAn ? '' : 'animation-dan']"
          src="https://i1.mallcoo.cn/sp_mall/62n455cd-c8e2-4cee-87df-2e9ab4701b56.png"
          alt=""
        />
        <img
          v-if="status2"
          class="jin-dan-img"
          src="https://i1.mallcoo.cn/sp_mall/67n45e40-9f40-40aa-80c6-ba7b59ca6367.png"
          alt=""
        />
        <div class="jin-chui">
          <img
            :class="[danAn ? 'animation-chui' : 'animation-reday-chui']"
            src="https://i1.mallcoo.cn/sp_mall/67mfsb74-a102-4de5-a8b8-725143dc1b72.png"
            alt=""
          />
        </div>
      </div>

      <div class="jindan-info-text">
        砸蛋次数有效时间：当天24点前，次日将清空重置
      </div>
      <div class="btn-warp">
        <div class="btn" @click="exchangeDan(false)">
          <div class="btn-text1">{{ jifen }}换金蛋</div>
          <div class="btn-text2">
            1个金蛋/{{ detailsData.Bonus }}{{ jifen }}
          </div>
        </div>
      </div>
      <!-- <div class="wd-btn-warp" v-if="$route.query.mallId == 10008" @click="exchangeDan(false)">
        <div class="wd-btn-img"><img src="https://i1.mallcoo.cn/sp_mall/68obof37-b201-4d9d-8ed6-f2de564b3a5f.png" alt=""></div>
        <div class="wd-btn-text">1个金蛋/{{detailsData.Bonus}}{{jifen}}</div>
      </div> -->
      <div class="right-text" v-if="$route.query.mallId != 10009">
        <img
          src="https://i1.mallcoo.cn/sp_mall/6bmez7d9-20fe-4673-a22c-9582f070a4dc.png"
          alt=""
        />
      </div>
      <div class="right-text" v-else>
        <img
          src="https://i1.mallcoo.cn/sp_mall/6fo0o4ac-df07-4a1b-8309-f7391fc33a3f.png"
          alt=""
        />
      </div>
      <div class="left-text">
        <div class="left-text-img1">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fofp933-3d14-4c2b-bf45-7dd6f6c7e54b.png"
            alt=""
          />
        </div>
        <div class="left-text-img2">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fo2pcd1-912e-4a6c-92df-3a0e86d8e462.png"
            alt=""
          />
        </div>
        <div class="left-text-child">{{ detailsData.Explain }}</div>
      </div>
    </div>

    <!-- 大奖部分 -->
    <div class="big-prize">
      <div class="big-prize-bg">
        <div class="title">
          <!-- <img src="https://i1.mallcoo.cn/sp_mall/61m2s012-da2a-412b-aa34-55a774059a81.png" alt=""> -->
        </div>
        <div class="yun">
          <div class="left-yun">
            <img
              src="https://i1.mallcoo.cn/sp_mall/68mds829-c730-4706-b617-1da87ec352cb.png"
              alt=""
            />
          </div>
          <div class="right-yun">
            <img
              src="https://i1.mallcoo.cn/sp_mall/63mcs6f8-75de-47be-bc4d-7530ba8e1cb5.png"
              alt=""
            />
          </div>
        </div>
        <div class="fireworks1">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fn64088-262f-4796-b828-2cc62091d365.png"
            alt=""
          />
        </div>
        <div class="fireworks2">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fn64088-262f-4796-b828-2cc62091d365.png"
            alt=""
          />
        </div>
      </div>
      <div class="big-prize-main">
        <div class="top">
          <div class="left">
            <img
              class="left-img"
              src="https://i1.mallcoo.cn/sp_mall/68mcs19a-925f-4d9a-86ef-7693fcaca819.png"
              alt=""
            />
            <span class="top-f1">已累积：</span>
            <span class="top-f2">{{ userAsset.SpecilPiece }}</span>
          </div>
          <div class="right" @click="showDanRule">如何获得金蛋碎片？</div>
        </div>
        <div class="big-prize-warp" v-if="bigArr.length > 0">
          <div class="bottom" v-for="item in bigArr" :key="item.ID">
            <div class="left">
              <img :src="item.Photo" alt="" />
            </div>
            <div class="right">
              <div class="right-title">{{ item.Name }}</div>
              <div class="prize-price">
                <img
                  src="https://i1.mallcoo.cn/sp_mall/68mcs19a-925f-4d9a-86ef-7693fcaca819.png"
                  alt=""
                /><span class="f-price">{{ item.AssetValue }}</span>
              </div>
              <div class="process">
                <div
                  :style="{ width: item.process + '%' }"
                  class="process-child"
                ></div>
              </div>
              <div class="text">
                还差<span class="text-f1"
                  >{{
                    parseInt(item.AssetValue) -
                      parseInt(userAsset.SpecilPiece) >
                    0
                      ? parseInt(item.AssetValue) -
                        parseInt(userAsset.SpecilPiece)
                      : 0
                  }}个</span
                >碎片
              </div>
            </div>
            <div class="bottom-btn">
              <div class="bottom-btn-f1">仅剩{{ item.PrizeCount }}件</div>
              <button
                v-if="item.PrizeCount > 0"
                @click="exchangeGift(item, 1)"
                :class="['dui-btn']"
              >
                兑换
              </button>
              <button
                v-if="item.PrizeCount <= 0"
                :class="['dui-btn', 'unable']"
              >
                已兑完
              </button>
            </div>
          </div>
        </div>
        <div v-else>
          <div class="bottom">
            <div class="left none-left">
              <img
                src="https://i1.mallcoo.cn/sp_mall/6cnb5475-e8cc-4d9f-b935-ca3089e81742.png"
                alt=""
              />
              <div>更新中</div>
            </div>
            <div class="right">
              <div class="none-right-title">本期大奖活动已结束</div>
              <div class="none-right-sub-title">
                <img
                  src="https://i1.mallcoo.cn/sp_mall/62ne5611-7f54-4679-b4f8-2e58123f9fcd.png"
                  alt=""
                /><span class="f-price">下期大奖更新中，敬请期待。</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 普通奖品部分 -->
    <div class="big-prize pu-prize">
      <div class="big-prize-bg">
        <div class="title w587">
          <!-- <img src="https://i1.mallcoo.cn/sp_mall/61m1s909-415f-4217-8652-493640b1a1c3.png" alt=""> -->
        </div>
        <div class="yun">
          <div class="left-yun">
            <img
              src="https://i1.mallcoo.cn/sp_mall/68mds829-c730-4706-b617-1da87ec352cb.png"
              alt=""
            />
          </div>
          <div class="right-yun">
            <img
              src="https://i1.mallcoo.cn/sp_mall/63mcs6f8-75de-47be-bc4d-7530ba8e1cb5.png"
              alt=""
            />
          </div>
        </div>
        <div class="fireworks3">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fn64088-262f-4796-b828-2cc62091d365.png"
            alt=""
          />
        </div>
        <div class="fireworks4">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fn64088-262f-4796-b828-2cc62091d365.png"
            alt=""
          />
        </div>
      </div>
      <div class="big-prize-main small-prize-main">
        <div class="pu-title">
          <!-- <img src="https://i1.mallcoo.cn/sp_mall/66mcsf4e-67bb-4271-a91a-83737c4bae6c.png" alt=""> -->
        </div>
        <div class="top">
          <div class="left">
            <img
              class="left-img"
              src="https://i1.mallcoo.cn/sp_mall/63m9s29a-f9f8-4aac-852b-9173182f0e3f.png"
              alt=""
            />
            <span class="top-f1">已累积：</span>
            <span class="top-f2">{{ userAsset.NormalPiece }}</span>
          </div>
          <div class="right" @click="showDanRule">如何获得金蛋碎片？</div>
        </div>
        <div class="bottom pu-list">
          <div class="pu-li" v-for="item in NormalArr" :key="item.ID">
            <div class="li-img">
              <img class="li-main-img" :src="item.Photo" alt="" />
              <div class="price-display">
                <img
                  src="https://i1.mallcoo.cn/sp_mall/63m9s29a-f9f8-4aac-852b-9173182f0e3f.png"
                  alt=""
                />
                <span>{{ item.AssetValue }}</span>
              </div>
            </div>
            <div class="img-f1" v-point="111">{{ item.Name }}</div>
            <button
              v-if="item.PrizeCount > 0"
              :class="['li-btn']"
              @click="exchangeGift(item, 2)"
            >
              兑换
            </button>
            <button v-if="item.PrizeCount <= 0" :class="['li-btn', 'unable']">
              已兑完
            </button>
          </div>
        </div>
      </div>
    </div>
    <!-- 我的中奖 -->
    <div class="fixed-right" @click="gotoDui">我的兑奖</div>
    <!-- 南京江宁万达定制 -->
    <div class="wd-bottom" v-if="$route.query.mallId == 10009">
      <div class="wd-bottom-left">
        <img
          src="https://i1.mallcoo.cn/sp_mall/61o4o1e1-c1a6-43a7-9ccb-f3e4ee4e5513.png"
          alt=""
        />
      </div>
      <div class="wd-bottom-right">
        <img
          src="https://i1.mallcoo.cn/sp_mall/6co4oc4d-0c59-4ab9-94f1-c349fcf87be2.png"
          alt=""
        />
      </div>
    </div>

    <mc-pop
      msg="继续砸蛋"
      title="恭喜你获得以下奖励"
      :visible.sync="popStatus2"
      @_click="_click"
      @close="_click"
    >
      <div>
        <div class="sui-p">
          <img
            v-if="winObj.PrizeType == 6"
            src="https://i1.mallcoo.cn/sp_mall/63m9s29a-f9f8-4aac-852b-9173182f0e3f.png"
            alt=""
          />
          <img
            v-if="winObj.PrizeType == 5"
            src="https://i1.mallcoo.cn/sp_mall/68mcs19a-925f-4d9a-86ef-7693fcaca819.png"
            alt=""
          />
        </div>
        <div class="sui-num">碎片 x{{ winObj.PieceCount }}</div>
      </div>
    </mc-pop>
    <mc-pop
      msg="继续砸蛋"
      title="很遗憾与奖励擦肩而过"
      :visible.sync="popStatus1"
      @_click="_click"
      @close="_click"
    >
      <div>
        <div class="sui-num mt40">别灰心～</div>
      </div>
    </mc-pop>

    <mc-rule
      msg="知道了"
      title="活动规则"
      :visible.sync="ruleStatus"
      @_click="showRule"
    >
      <div class="rule-main" v-html="detailsData.Content"></div>
    </mc-rule>
    <mc-rule
      msg="知道了"
      title="如何获取金蛋碎片"
      :visible.sync="getDanStatus"
      @_click="showDanRule"
    >
      <div>
        <p class="p-title">碎片获取攻略</p>
        <p>
          1.每日砸蛋可获得金蛋碎片，分为金色碎片和银色碎片两种，每日集碎片，可以兑换相应价值好礼。
        </p>
        <p>
          2.银色碎片：可全时段通过砸蛋获得，奖品池中奖品丰厚多样，满足兑换条件后可用银色碎片兑换奖池好礼。
        </p>
        <p>
          3.金色碎片：每日限定期间是特殊大奖专属金蛋限时专场！砸开金蛋有机会获得大奖专属金色碎片，集齐碎片抢先兑换当期福利大奖，奖品有限，先兑先得！
        </p>
      </div>
    </mc-rule>
    <!-- <mc-toast></mc-toast> -->
    <mc-confirm
      v-if="isInfo"
      :subTitle="`是否消耗 ${detailsData.Bonus} ${jifen}兑换金蛋？`"
      @success="exchangeDan(true)"
      @cancel="cancelExchange"
    >
      <div class="content-checkbox" @click="changeChecked">
        <div
          class="checked"
          v-point="'appstorezjdhdxqclickbzts'"
          v-if="isChecked"
        >
          <img
            src="https://i1.mallcoo.cn/sp_mall/6am0bcf0-3721-41c8-8796-9b079b7f2c25.png"
            alt=""
          />
        </div>
        <div class="checked-none" v-else></div>
        <div>不再提示</div>
      </div>
    </mc-confirm>
    <wecompop :lotteryType="3" :details="detailsData" ref="wecom" />
    <!-- <button @click="iframeInfo">点击</button> -->
  </div>
</template>

<script>
// @ is an alias to /src
import mcPop from '@/components/mc-pop/index.vue'
import mcRule from '@/components/mc-rule/index.vue'
// import mcToast from '@/components/mc-alert/toast.vue'
import mcConfirm from '@/components/mc-alert/confirm.vue'
// import Swiper from 'swiper'
import jsCookie from 'js-cookie'
const wx = require('weixin-js-sdk')
import wecompop from '../components/wecompop.vue'
export default {
  name: 'Home',
  data() {
    return {
      status: true,
      status2: false,
      userInfo: {},
      popStatus1: false,
      popStatus2: false,
      ruleStatus: false,
      detailsData: {}, // 活动详情
      getDanStatus: false, //获取蛋的弹窗
      prizeList: [], //奖品列表
      userAsset: {
        SpecilPiece: 0,
      }, //用户资产
      danAn: false,
      winObj: {}, //获取碎片的对象
      dTime: '',
      giftData: {}, //大奖对象
      downTime: false,
      timeObj: {},
      winUserList: [], //获奖人的列表
      routeObj: {},
      isChecked: false,
      isInfo: false,
      shareData: {}, //分享对象
      isLogin: false,
    }
  },
  computed: {
    NormalArr() {
      let arr = this.prizeList.filter((item) => {
        return item.PrizeCategory == 1
      })
      return arr
    },
    bigArr() {
      let arr = this.prizeList.filter((item) => {
        return item.PrizeCategory == 2
      })
      return arr
    },
  },
  watch: {},
  components: {
    mcPop,
    mcRule,
    // mcToast,
    mcConfirm,
    wecompop,
  },
  created() {
    this.getRoute()
    this.getWinUser()
    this.init()
  },
  mounted() {},
  destroyed() {
    clearInterval(this.timer)
  },
  methods: {
    //初始化加载配置
    async init() {
      await this.getDetails()
      this.getPrize()
      if (this.routeObj.isLogin == 1 || jsCookie.get('_token')) {
        this.isLogin = true
        this.getUserInfo()
        if (this.detailsData.IsEffective) {
          this.getUserAsset()
        }
      }
    },
    //预约提醒
    reminder(id) {
      let loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 3,
        LotteryID: this.routeObj.id,
        PrizeID: id,
      }
      this.$http({
        url: '/api/fun/Lottery/V1/User/PreJoin',
        data,
      }).then((res) => {
        if (res.m == 1) {
          this.$alert('预约成功，请注意微信公众号提醒')
          this.getPrize()
        } else {
          this.$alert(res.e)
        }
        loading.hideLoading()
      })
    },
    cancelExchange() {
      localStorage.removeItem('time')
      this.isChecked = false
      this.isInfo = !this.isInfo
    },
    changeChecked() {
      this.isChecked = !this.isChecked
      if (this.isChecked) {
        localStorage.setItem('time', new Date())
        this.$mcv.trackEvent({
          name: 'appstorezjdhdxqclickbzts',
          $self: this,
          str_rid: this.$route.query.id,
        })
      } else {
        localStorage.removeItem('time')
      }
    },
    gotoDui() {
      // wx.miniProgram.navigateTo({
      //   url: '/views/lipstickmachine/winninglist/index?LotteryType=3'
      // })
      this.gotoMinApp('/lipstickmachine/winninglist/index?LotteryType=3', 2)
    },
    getRoute() {
      this.routeObj = this.$route.query
    },
    showRule() {
      this.ruleStatus = !this.ruleStatus
    },
    showDanRule() {
      this.getDanStatus = !this.getDanStatus
    },
    //砸金蛋
    play() {
      // this.danAn = true
      if (!this.detailsData.IsEffective) {
        this.$toast(this.detailsData.Tips)
        return
      }
      this.$refs['wecom'].checkJoinLimit().then((res) => {
        if (this.playLoading) return
        this.playLoading = true
        if (this.userAsset.GoldEgg < 1) {
          this.$alert('没有足够的金蛋')
          this.playLoading = false
          return
        }
        this.danAn = true
        let data = {
          MallID: this.routeObj.mallId,
          SmashID: this.routeObj.id,
        }
        let sendPlay = this.$http({
          url: '/api/fun/Lottery/V1/Smash/Play',
          data,
        })
        setTimeout(() => {
          this.status = !this.status
          this.danAn = false
          this.status2 = true
          setTimeout(() => {
            // this.status2 = true
            this.$mcv.trackEvent({
              name: 'appstorezjdhdxqclickkszd',
              $self: this,
            })
            sendPlay.then((res) => {
              if (res.m == 1) {
                let data = res.d
                if (data.IsWin) {
                  if (data.PrizeType == 5) {
                    this.popStatus2 = true
                    this.winObj = data
                  } else if (data.PrizeType == 6) {
                    this.popStatus2 = true
                    this.winObj = data
                  } else {
                    this.popStatus1 = true
                  }
                } else {
                  this.popStatus1 = true
                }
              } else {
                this.$alert(res.e)
                this._click()
              }
              this.playLoading = false
              this.getUserAsset()
            })
          }, 1000)
        }, 2000)
      })
    },
    //获取中奖用户
    getWinUser() {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 3,
        PageIndex: 1,
        LotteryID: this.routeObj.id,
        PageSize: 10,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Record/GetWinUser',
        data,
      }).then((res) => {
        if (res.m == 1) {
          this.winUserList = res.d.DataList
        }
      })
    },
    //积分换金蛋
    exchangeDan(status) {
      if (!this.detailsData.IsEffective) {
        this.$toast(this.detailsData.Tips)
        return
      }
      if (this.exchangeLoading) return
      this.$refs['wecom'].checkJoinLimit().then((res) => {
        //首先判断是否需要显示扣积分提示
        if (!status) {
          var timeTag = localStorage.getItem('time')
          if (timeTag) {
            var lastDate = new Date(localStorage.getItem('time')).getTime()
            var nowDate = new Date().getTime()
            if (nowDate - lastDate > 86400000) {
              this.$mcv.trackEvent({
                name: 'appstorezjdhdxqclickjfhjd',
                $self: this,
              })
              this.isInfo = !this.isInfo
              return
            }
          } else {
            this.$mcv.trackEvent({
              name: 'appstorezjdhdxqclickjfhjd',
              $self: this,
            })
            this.isInfo = !this.isInfo
            return
          }
        }
        this.isInfo = false
        this.isChecked = false
        this.exchangeLoading = true
        this.$mcv.trackEvent({ name: 'appstorezjdhdxqclickqrdh', $self: this })
        let data = {
          MallID: this.routeObj.mallId,
          SmashID: this.routeObj.id,
          Count: 1,
        }

        this.$http({
          url: '/api/fun/Lottery/V1/Smash/ExchangeGoldEgg',
          data,
        }).then((res) => {
          if (res.m == 1) {
            this.userAsset.GoldEgg = res.d
          } else {
            this.$alert(res.e)
          }
          this.exchangeLoading = false
          this.getUserInfo()
        })
      })
    },
    //积分换礼品
    exchangeGift(item) {
      // 判断是否有奖品可以兑换
      let data = {
        MallID: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        PrizeID: item.ID,
        LotteryType: 3,
      }
      this.$confirm({
        title: '是否兑换奖品？',
        textContent: '',
        successText: '兑换奖品',
        cancelText: '再想想',
      })
        .then(() => {
          this.$http({
            url: '/api/fun/Lottery/V1/User/Exchange',
            data,
          }).then((res) => {
            if (res.m == 1) {
              this.getUserAsset()
              this.$confirm({
                title: '兑换成功',
                textContent:
                  item.PrizeType == 3 || item.PrizeType == 4
                    ? '可至“我的兑奖”页面查看兑奖信息'
                    : '可至“我的兑奖”页面查看/填写兑奖信息',
                successText:
                  item.PrizeType == 3 || item.PrizeType == 4
                    ? '立即查看'
                    : '立即填写',
                cancelText:
                  item.PrizeType == 3 || item.PrizeType == 4
                    ? '稍后查看'
                    : '稍后填写',
              })
                .then(() => {
                  this.gotoDui()
                })
                .catch((res) => {
                  console.log(res)
                })
            } else {
              this.$alert(res.e)
            }
          })
        })
        .catch((res) => {
          console.log(res)
        })
    },
    _click() {
      // this.$alert('今日兑换次数已用尽休息一下，明天再来吧～')
      this.popStatus1 = false
      this.popStatus2 = false
      this.$mcv.trackEvent({
        name: 'appstorezjdhdxqclickjxzd',
        $self: this,
        str_rid: this.$route.query.id,
      })
      setTimeout(() => {
        this.status = true
        this.status2 = false
      }, 1000)
    },
    //查询用户资产
    getUserAsset() {
      let data = {
        MallId: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 3,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/User/GetUserAsset',
        data,
      }).then((res) => {
        this.userAsset = res.d
      })
    },
    //获取奖品列表
    getPrize() {
      let data = {
        MallId: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 3,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Prize/GetPrizeMulti',
        data,
      })
        .then((res) => {
          this.prizeList = this.handlePrizeData(res.d)
        })
        .catch()
    },
    //处理奖品数据
    handlePrizeData(data) {
      data.map((item) => {
        item.Photo = this.img(item.Photo)
        if (item.PrizeCategory == 2) {
          this.giftData = item
          item.time =
            item.StartTime.substr(11, 5) + ' - ' + item.EndTime.substr(11, 5)
          item.process =
            (parseInt(this.userAsset.SpecilPiece) / parseInt(item.AssetValue) >
            1
              ? 1
              : parseInt(this.userAsset.SpecilPiece) /
                parseInt(item.AssetValue)) * 100
          item.num =
            parseInt(item.AssetValue) - parseInt(this.userAsset.SpecilPiece) < 0
              ? 0
              : parseInt(item.AssetValue) - parseInt(this.userAsset.SpecilPiece)

          //计算是否在倒计时时段
          this.dTime =
            new Date().getTime() -
            new Date(this.giftData.CurrentTime.replace(/-/g, '/')).getTime()
          clearInterval(this.timer)
          this.timer = setInterval(() => {
            this.computedTime()
          }, 1000)
        }
      })
      return data
    },
    //计算倒计时
    computedTime() {
      let startTime = new Date(
          this.giftData.StartTime.replace(/-/g, '/')
        ).getTime(),
        endTime = new Date(this.giftData.EndTime.replace(/-/g, '/')).getTime(),
        cNowTime = new Date().getTime() - this.dTime
      if (cNowTime < startTime) {
        this.downTime = false
      } else if (cNowTime > startTime && cNowTime <= endTime) {
        this.downTime = true
        var leftTime = parseInt((endTime - cNowTime) / 1000)
        var s = leftTime % 60 < 10 ? '0' + (leftTime % 60) : leftTime % 60
        var m =
          parseInt((leftTime / 60) % 60) < 10
            ? '0' + parseInt((leftTime / 60) % 60)
            : parseInt((leftTime / 60) % 60)
        var h =
          parseInt((leftTime / 3600) % 24) < 10
            ? '0' + parseInt((leftTime / 3600) % 24)
            : parseInt((leftTime / 3600) % 24)
        this.timeObj = {
          s,
          m,
          h,
        }
      } else {
        clearInterval(this.timer)
        this.downTime = false
      }
    },
    //获取活动详情
    getDetails() {
      return new Promise((resolve, reject) => {
        let c = this.$loading()
        let data = {
          MallId: this.routeObj.mallId,
          SmashID: this.routeObj.id,
        }

        this.$http({
          url: '/api/fun/Lottery/V1/Smash/GetDetail',
          data,
        }).then((res) => {
          if (res.d) {
            this.detailsData = res.d
            document.title = res.d.Name
            this.shareData = res.d
            this.share()
          }
          c.hideLoading()
          resolve()
        })
      })
    },

    //获取用户的积分
    getUserInfo() {
      let data = {
        MallId: this.routeObj.mallId,
      }
      this.$http({
        url: '/api/user/user/GetUserAndMallCard',
        data,
      }).then((res) => {
        this.userInfo = res.d
        if (this.userInfo.Avatar.indexOf('http') < 0) {
          this.userInfo.Avatar = this.img(this.userInfo.Avatar)
        }
        this.userInfo.Bonus = this.toThousands(this.userInfo.Bonus)
      })
    },
  },
}
</script>

<style lang="scss" scoped>
.p-title {
  margin-bottom: 0.4rem;
}
p {
  font-family: PingFangSC-Regular;
  font-size: 0.28rem;
  color: #444444;
  line-height: 1.5;
}
.dan {
  width: 100%;
  background: url('https://i1.mallcoo.cn/sp_mall/60m4re73-514d-4134-8e64-4b937830c216.png')
    no-repeat;
  background-size: 100% auto;
  background-color: #eb473f;
  padding-bottom: 0.64rem;
  .fixed-right {
    position: fixed;
    right: 0;
    top: 5.91rem;
    width: 0.48rem;
    background: #ffc9c6;
    box-shadow: 0 0.04rem 0.16rem 0 rgba(175, 41, 32, 0.58);
    border-radius: 0.16rem 0 0 0.16rem;
    font-family: PingFangSC-Medium;
    font-size: 0.24rem;
    color: #cd4038;
    letter-spacing: 0;
    text-align: center;
    padding: 0.1rem;
    box-sizing: border-box;
  }
  .header {
    height: 3.45rem;
  }
  .prize-list {
    width: 6.78rem;
    // overflow: auto;
    // min-height: 2.28rem;
    margin: 0.05rem auto;
    background: #fff;
    border: 0.08rem solid #f3d7b8;
    box-shadow: 0 0.08rem 0.16rem 0 rgba(198, 41, 41, 0.59);
    border-radius: 0.16rem;
    position: relative;
    // padding-left: .2rem;
    // padding: .18rem 0 .4rem .2rem;
    box-sizing: border-box;
    .list-ul {
      overflow-x: auto;
      width: 100%;
      // height: 100%;
      // padding-top: 0.2rem;
      padding: 0.2rem 0;
      padding-bottom: 0.64rem;
      display: flex;
      align-items: center;
      .list-li {
        // width: 100rem;
        // height: 100%;
      }
      &.pl20 {
        padding-left: 0.2rem;
      }
    }
    .title {
      position: absolute;
      top: -0.7rem;
      left: 50%;
      transform: translateX(-50%);
      width: 3.36rem;
      height: 0.8rem;
      background: url('https://i1.mallcoo.cn/sp_mall/6emcr7bc-3a97-4f81-bede-85d775d36f41.png')
        no-repeat center center;
      background-size: 100% 100%;
      img {
        width: 100%;
        height: 100%;
      }
    }
    .title-time {
      position: absolute;
      top: -0.7rem;
      left: 50%;
      transform: translateX(-50%);
      width: 3.36rem;
      height: 0.8rem;
      background: url('https://i1.mallcoo.cn/sp_mall/69n50acd-30c5-4b58-bfa3-7d4fcb352224.png')
        no-repeat center center;
      background-size: 100% 100%;
      .time-title-img {
        width: 2.81rem;
        position: absolute;
        left: 50%;
        top: -0.2rem;
        transform: translateX(-50%);
      }
      .time-num {
        text-align: center;
        margin-top: 0.15rem;
        font-family: DINAlternate-Bold;
        font-size: 0.48rem;
        font-weight: 600;
        color: #c93b36;
        letter-spacing: 0;
      }
      img {
        width: 100%;
        height: 100%;
      }
    }
  }
  .info {
    width: 4.51rem;
    height: 0.64rem;
    background-image: linear-gradient(
      90deg,
      #d72d24 0%,
      rgba(215, 45, 36, 0) 100%
    );
    border-radius: 1rem 0 0 1rem;
    display: flex;
    // justify-content: space-between;
    font-family: PingFangSC-Medium;
    font-size: 0.24rem;
    color: #ffffff;
    letter-spacing: 0;
    line-height: 0.64rem;
    padding: 0 0.31rem;
    box-sizing: border-box;
    margin: 0.32rem auto;
    overflow: hidden;
    .info-img {
      height: 100%;
      display: flex;
      align-items: center;
    }
    img {
      width: 0.4rem;
      height: 0.4rem;
      margin-right: 0.08rem;
    }
  }
}

.user-info {
  margin: 0 auto;
  width: 6.12rem;
  display: flex;
  align-items: center;
  margin-top: 0.32rem;
  .left {
    margin-right: 0.24rem;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 0.16rem;
    background: rgba($color: #b12b24, $alpha: 0.6);
    // min-width: 2.35rem;
    height: 0.64rem;
    position: relative;
    padding: 0 0.16rem;
    padding-left: 0.3rem;
    box-sizing: border-box;
    img {
      width: 0.4rem;
      height: 0.4rem;
    }
    .user-avater {
      width: 0.56rem;
      height: 0.56rem;
      border-radius: 50%;
      overflow: hidden;
      position: absolute;
      border: 0.02rem solid #f3d7b8;
      left: -0.33rem;
      top: 50%;
      transform: translateY(-50%);
      img {
        width: 100%;
        height: 100%;
      }
    }
  }
  .right {
    width: 1.2rem;
    height: 0.64rem;
    border-radius: 0.16rem;
    background: rgba($color: #b12b24, $alpha: 0.6);
    // text-align: center;
    display: flex;
    justify-content: center;
    align-items: center;
    img {
      width: 0.29rem;
      height: 0.4rem;
    }
  }
  .u-f1 {
    font-family: DINAlternate-Bold;
    font-size: 0.32rem;
    color: #fff1e4;
    letter-spacing: 0;
    line-height: 0.36rem;
    margin-right: 1px;
    margin-left: 0.08rem;
    // line-height: .64rem;
  }
  .u-f2 {
    font-family: PingFangSC-Semibold;
    font-size: 0.22rem;
    color: #fff1e4;
    letter-spacing: 0;
  }
}

.jin-dan {
  margin-top: 0.64rem;
  margin-left: auto;
  margin-right: auto;
  display: flex;
  justify-content: center;
  position: relative;
  width: 2.48rem;
  height: 3.46rem;
  .jin-dan-img {
    width: 2.48rem;
    height: 3.46rem;
  }
  .jin-chui {
    position: absolute;
    right: -0.6rem;
    width: 1.13rem;
    height: 1.22rem;
    top: 50%;
    transform: translateY(-96%);
    img {
      width: 100%;
      height: 100%;
    }
  }
}
.jin-dan-warp {
  .btn-warp {
    width: 3.8rem;
    height: 1.2rem;
    background-image: linear-gradient(
      180deg,
      #ffa080 0%,
      #ed704d 49%,
      #ffaa8c 100%
    );
    border-radius: 0.6rem;
    margin: 0.4rem auto;
    .btn {
      width: 3.2rem;
      height: 1.2rem;
      font-family: PingFangSC-Semibold;
      letter-spacing: 0;
      text-align: center;
      // line-height: .88rem;
      background-image: linear-gradient(
        180deg,
        #fff4f1 0%,
        #f6cb9e 49%,
        #fdead5 100%
      );
      border-radius: 0.6rem;
      margin: 0 auto;
      display: flex;
      flex-direction: column;
      justify-content: space-evenly;
      align-items: center;
      .btn-text1 {
        font-size: 0.34rem;
        color: #c93b36;
        letter-spacing: 0;
        font-weight: 600;
        line-height: 0.34rem;
      }
      .btn-text2 {
        font-size: 0.24rem;
        color: #8c1f1b;
        letter-spacing: 0;
        text-align: center;
        line-height: 0.24rem;
        // margin-top: .12rem;
      }
    }
  }
  .jin-dan-po {
    width: 5.14rem;
    height: 5.16rem;
    margin: 0rem auto;
    margin-left: 0.8rem;
    img {
      width: 100%;
      height: 100%;
    }
  }
}

.big-prize {
  .big-prize-bg {
    position: relative;
    img {
      width: 100%;
      height: 100%;
    }
    .title {
      width: 2.36rem;
      height: 0.64rem;
      margin: 0 auto;
      background: url('https://i1.mallcoo.cn/sp_mall/61m2s012-da2a-412b-aa34-55a774059a81.png')
        no-repeat center;
      background-size: 100%;
    }
    .left-yun {
      width: 1.57rem;
      height: 1.59rem;
    }
    .right-yun {
      width: 1.89rem;
      height: 1.6rem;
      margin-left: auto;
      margin-right: 0;
    }
    .yun {
      display: flex;
      justify-content: space-between;
    }
  }
  .big-prize-main {
    width: 6.7rem;
    min-height: 3.36rem;
    background: #fdf1db;
    border: 0.08rem solid #f3d7b8;
    box-shadow: 0 0.08rem 0.16rem 0 rgba(198, 41, 41, 0.59);
    border-radius: 0.16rem;
    margin: -0.7rem auto 0 auto;
    position: relative;
    z-index: 2;
    padding: 0.48rem 0.24rem;
    .top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      .left {
        min-width: 1.76rem;
        height: 0.48rem;
        background: #f0dfc0;
        border-radius: 0.08rem;
        text-align: center;
        line-height: 0.48rem;
        position: relative;
        padding: 0 0.2rem;
        padding-left: 0.3rem;
        .left-img {
          position: absolute;
          left: 0;
          bottom: 0.16rem;
          width: 0.31rem;
          height: 0.4rem;
        }
        .top-f1 {
          font-family: PingFangSC-Semibold;
          font-size: 0.2rem;
          color: #a56927;
          letter-spacing: 0;
          padding-left: 0.09rem;
        }
        .top-f2 {
          font-family: DINAlternate-Bold;
          font-size: 0.28rem;
          color: #a56927;
          letter-spacing: 1px;
        }
      }
      .right {
        height: 0.4rem;
        border: 1px solid #a56927;
        border-radius: 0.2rem;
        padding: 0 0.2rem;
        font-size: 0.2rem;
        color: #a56927;
        display: flex;
        align-items: center;
        justify-content: center;
      }
    }
    .bottom {
      margin-top: 0.32rem;
      display: flex;
      align-items: center;
      position: relative;
      .bottom-btn {
        position: absolute;
        right: 0;
        bottom: 0.02rem;
      }
      .bottom-btn-f1 {
        font-family: PingFangSC-Regular;
        font-size: 0.22rem;
        color: #999999;
        letter-spacing: 0;
        text-align: center;
        line-height: 0.22rem;
        margin-bottom: 0.12rem;
      }
      .dui-btn {
        background: #cd4038;
        border-radius: 0.36rem;
        width: 1.6rem;
        height: 0.72rem;
        border: none;
        font-family: PingFangSC-Regular;
        font-size: 0.28rem;
        color: #fbe9d4;
        letter-spacing: 0;
        text-align: center;
      }
      .left {
        width: 1.6rem;
        height: 1.6rem;
        // background: #F0E1C5;
        background: #fff;
        border: 0.06rem solid #e2c386;
        border-radius: 0.24rem;
        display: flex;
        justify-content: center;
        align-items: center;
        margin-right: 0.16rem;
        flex: 0 0 auto;
        // border: .06rem solid #ee6723;
        overflow: hidden;
        img {
          width: 100%;
          height: 100%;
        }
      }
      .none-left {
        background: #ece4d6 !important;
        border-color: #ccc8bf !important;
        flex-direction: column;
        color: #676766;
        img {
          width: 1rem;
          height: 1rem;
        }
      }
      .right {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        .right-title {
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          font-family: PingFangSC-Regular;
          font-size: 0.32rem;
          color: #8c1f1b;
          letter-spacing: 0;
          line-height: 0.32rem;
          margin-bottom: 0.12rem;
          margin-top: 0.04rem;
        }
        .prize-price {
          display: flex;
          align-items: center;
          margin-bottom: 0.2rem;
          img {
            width: 0.25rem;
            height: 0.32rem;
            margin-right: 0.08rem;
          }
          .f-price {
            font-family: DINAlternate-Bold;
            font-size: 0.36rem;
            color: #cc443d;
            letter-spacing: 0.0112rem;
            line-height: 0.36rem;
            font-weight: 600;
          }
        }
        .none-right-title {
          font-family: YouSheBiaoTiHei;
          font-size: 0.4rem;
          color: #cc443d;
          letter-spacing: 0;
          line-height: 0.4rem;
          font-weight: 600;
          font-style: italic;
        }
        .none-right-sub-title {
          font-family: YouSheBiaoTiHei;
          font-size: 0.3rem;
          color: #968a89;
          letter-spacing: 0;
          line-height: 0.32rem;
          margin-top: 0.1rem;
          font-weight: 600;
          font-style: italic;
          img {
            width: 0.32rem;
            height: 0.32rem;
          }
        }
        .process {
          width: 2.4rem;
          height: 0.16rem;
          background: rgba($color: #896361, $alpha: 0.21);
          border-radius: 0.12rem;
          overflow: hidden;
          position: relative;
          margin-bottom: 0.12rem;
          .process-child {
            background-image: linear-gradient(90deg, #cc443d 2%, #cc443d 100%);
            border-radius: 0.12rem;
            height: 100%;
            width: 30%;
          }
        }
        .text {
          font-family: PingFangSC-Regular;
          font-size: 0.24rem;
          color: #a56927;
          letter-spacing: 0;
          line-height: 0.24rem;
          .text-f1 {
            font-weight: 500;
            color: #002d00;
          }
        }
      }
    }
    &.small-prize-main {
      padding-left: 0;
      padding-right: 0;
      .top {
        padding: 0 0.24rem;
      }
      .bottom {
        justify-content: flex-start;
        padding-left: 0.15rem;
        .pu-li {
          margin-left: 0.1rem;
          position: relative;
          z-index: 100;
        }
      }
    }
  }
}
.w587 {
  width: 5.87rem !important;
  height: 1.28rem !important;
  background: url('https://i1.mallcoo.cn/sp_mall/61m1s909-415f-4217-8652-493640b1a1c3.png')
    no-repeat center !important;
  background-size: 100% !important;
}
.pu-prize {
  margin-top: 0.97rem;
  .pu-title {
    width: 5.14rem;
    height: 0.64rem;
    position: absolute;
    top: -0.44rem;
    left: 50%;
    transform: translateX(-50%);
    background: url('https://i1.mallcoo.cn/sp_mall/66mcsf4e-67bb-4271-a91a-83737c4bae6c.png')
      no-repeat center;
    background-size: 100%;
    img {
      width: 100%;
      height: 100%;
    }
  }
  .li-img {
    width: 1.44rem;
    height: 1.76rem;
    background: #fff;
    border-radius: 0.16rem;
    display: flex;
    justify-content: center;
    align-items: center;
    position: relative;
    overflow: hidden;
    padding-bottom: 0.32rem;
    .li-main-img {
      width: 100%;
      height: 1.44rem;
    }
    .price-display {
      background-image: linear-gradient(132deg, #ffe3bf 0%, #eabc81 100%);
      width: 100%;
      height: 0.32rem;
      position: absolute;
      bottom: 0;
      left: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 0.24rem;
      color: #8c1f1b;
      letter-spacing: 0;
      text-align: center;
      img {
        width: 0.16rem;
        height: 0.2rem;
        margin-right: 0.05rem;
      }
    }
  }
}
.img-f1 {
  font-family: PingFangSC-Regular;
  font-size: 0.2rem;
  color: #8c1f1b;
  letter-spacing: 0;
  text-align: center;
  line-height: 0.2rem;
  margin-top: 0.16rem;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  width: 1.44rem;
}
.li-btn {
  border: none;
  width: 0.88rem;
  height: 0.4rem;
  background: #cd4038;
  border-radius: 0.2rem;
  margin-top: 0.16rem;
  margin-left: auto;
  margin-right: auto;
  opacity: 0.9;
  font-family: PingFangSC-Semibold;
  font-size: 0.2rem;
  color: #fdf1db;
  letter-spacing: 0;
  display: block;
}
.pu-list {
  justify-content: center;
  // display: block!important;
  display: flex;
}
.pu-list .pu-li {
  margin-bottom: 0.48rem;
  width: 1.44rem;
}
.pu-list {
  flex-wrap: wrap;
  justify-content: space-between;
  // column-count: 4;
  // column-gap: .15rem;
}
.grand-prize {
  width: 1.6rem;
  height: 1.84rem;
  background: #c93b36;
  border-radius: 0.24rem;
  border: 0.08rem solid #c93b36;
  display: flex;
  justify-content: center;
  align-items: center;
  flex-direction: column;
  position: relative;
  margin-left: 0.2rem;
  margin-right: 0.32rem;

  .img {
    width: 1.44rem;
    height: 1.44rem;
    border-radius: 0.24rem;
    overflow: hidden;
    img {
      width: 100%;
      height: 100%;
    }
  }
  .b-text {
    font-family: PingFangSC-Regular;
    font-size: 0.18rem;
    color: #fdf1db;
    letter-spacing: 0;
    text-align: center;
    line-height: 0.18rem;
    width: 1.28rem;
    text-align: center;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    margin-top: 0.03rem;
  }
  .tag1 {
    background: #cd4038;
    border-radius: 0.2rem;
    width: 1.08rem;
    height: 0.4rem;
    line-height: 0.4rem;
    opacity: 0.9;
    font-family: PingFangSC-Semibold;
    font-size: 0.2rem;
    color: #fdf1db;
    letter-spacing: 0;
    text-align: center;
    position: absolute;
    bottom: -0.6rem;
    left: 50%;
    transform: translateX(-50%);
  }
  .tag2 {
    background-image: linear-gradient(90deg, #f83540 0%, #d32689 100%);
    border-radius: 0 0.04rem 0.04rem 0;
    min-width: 1.18rem;
    height: 0.26rem;
    opacity: 0.96;
    font-family: PingFangSC-Semibold;
    font-size: 0.16rem;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    position: absolute;
    left: -0.05rem;
    top: -0.08rem;
    line-height: 0.26rem;
    padding: 0 0.1rem;
    padding-left: 0.25rem;
    .tag2-img {
      width: 0.26rem;
      height: 0.26rem;
      background-image: linear-gradient(90deg, #f83540 0%, #d32689 100%);
      border-radius: 50%;
      position: absolute;
      left: -0.09rem;
      top: 46%;
      transform: translateY(-50%);
      display: flex;
      justify-content: center;
      align-items: center;
      img {
        width: 0.24rem;
        height: 0.24rem;
      }
    }
  }
  .tag3 {
    width: 0.76rem;
    height: 0.76rem;
    position: absolute;
    right: -0.45rem;
    top: 0rem;
    transform: rotate(-10deg);
    img {
      width: 100%;
      height: 100%;
    }
  }
}
.ordinary-prize {
  justify-content: center;
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 0.96rem;
  margin-right: 0.3rem;
  margin-top: 0.2rem;
  .img {
    width: 0.96rem;
    height: 0.96rem;
    border-radius: 0.14rem;
    overflow: hidden;
    img {
      width: 100%;
      height: 100%;
    }
  }
  .o-text {
    font-family: PingFangSC-Regular;
    font-size: 0.2rem;
    color: #8c1f1b;
    letter-spacing: 0;
    line-height: 0.2rem;
    margin-top: 0.2rem;
    width: 100%;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    text-align: center;
  }
}
//弹窗相关样式
.sui-p {
  width: 0.68rem;
  margin: 0.48rem auto 0.24rem auto;
  img {
    width: 100%;
  }
}
.sui-num {
  font-family: PingFangSC-Regular;
  font-size: 0.28rem;
  color: #444444;
  text-align: center;
  line-height: 0.28rem;
  margin-bottom: 0.8rem;
}
.header {
  position: relative;
}
.header-rule {
  position: absolute;
  right: 0;
  bottom: 10px;
  width: 0.48rem;
  height: 0.84rem;
  opacity: 0.9;
  font-family: PingFangSC-Medium;
  font-size: 0.24rem;
  color: #f8dfca;
  letter-spacing: 0;
  text-align: center;
  line-height: 0.26rem;
  background: #c93b36;
  box-shadow: 0 0.04rem 0.16rem 0 rgba(150, 30, 30, 0.48);
  border-radius: 0.16rem 0 0 0.16rem;
  padding: 0.16rem 0.1rem;
}
.unable {
  opacity: 0.3;
}
.animation-dan {
  animation: dan 1.5s infinite;
  transform-origin: bottom;
  transform: rotate(0deg);
}
.animation-chui {
  animation: chui 2s;
  transform-origin: right bottom;
  transform: rotate(0deg);
}
.animation-reday-chui {
  animation: readychui 1.5s infinite;
  transform-origin: right bottom;
  transform: rotate(0deg);
}
.jin-dan-warp {
  position: relative;
}
.right-text {
  position: absolute;
  right: 0.25rem;
  top: -0.8rem;
  width: 2.32rem;
  height: 1.17rem;
  img {
    width: 100%;
  }
}
.left-text {
  max-width: 2.04rem;
  font-family: PingFangSC-Semibold;
  font-size: 0.22rem;
  color: #fadbbf;
  letter-spacing: 0;
  line-height: 0.32rem;
  padding: 0.14rem 0.24rem;
  opacity: 0.8;
  background: #cb2920;
  border-radius: 0.4rem;
  position: absolute;
  left: 0.25rem;
  top: 1.9rem;
  .left-text-child {
    max-height: 0.92rem;
    width: 100%;
    text-overflow: -o-ellipsis-lastline;
    overflow: hidden;
    text-overflow: ellipsis;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    line-clamp: 2;
    -webkit-box-orient: vertical;
  }
  &::after {
    content: '';
    display: block;
    content: '';
    position: absolute;
    top: -0.28rem;
    right: 0.4rem;
    border-width: 0 0 0.34rem 0.34rem;
    border-style: solid;
    border-color: transparent transparent #cb2920;
  }
}
.jindan-info-text {
  font-family: PingFangSC-Regular;
  font-size: 0.24rem;
  color: #fadbbf;
  letter-spacing: 0;
  text-align: center;
  line-height: 0.24rem;
  margin-top: 0.38rem;
}
.an-get-prize {
  animation: anGetPrize 3s ease-in infinite;
  height: auto;
}
.fireworks1 {
  width: 1.12rem;
  position: absolute;
  left: 1.3rem;
  top: 0;
  img {
    width: 100%;
  }
}
.fireworks2 {
  width: 1rem;
  position: absolute;
  right: 1.6rem;
  top: 0.7rem;
  img {
    width: 100%;
  }
}
.fireworks3 {
  width: 1.12rem;
  position: absolute;
  right: 0.8rem;
  top: -0.5rem;
  img {
    width: 100%;
  }
}
.fireworks4 {
  width: 1rem;
  position: absolute;
  left: 1.4rem;
  top: 1.2rem;
  img {
    width: 100%;
  }
}
.none-left {
  background: #ece4d6;
  border-color: #ccc8bf;
}
.suidan-active {
  transform: scale(1, 1) !important;
  opacity: 1 !important;
  transition: all 0.5s;
}
.suidan-bg {
  width: 5.14rem;
  height: 5.16rem;
  position: absolute;
  left: 50%;
  top: 34%;
  transform-origin: center center;
  transform: translate(-50%, -50%);
  // transition: transform .3s;
  img {
    width: 100%;
    height: 100%;
    transform: scale(0, 0);
    opacity: 0;
  }
}
.content-checkbox {
  display: flex;
  justify-content: center;
  align-items: center;
  font-family: PingFangSC-Regular;
  font-size: 0.28rem;
  color: #999999;
  letter-spacing: 0;
  line-height: 0.28rem;
  margin: 0.64rem auto 0 auto;
  .checked {
    width: 0.28rem;
    height: 0.28rem;
    margin-right: 0.08rem;
    img {
      width: 100%;
      height: 100%;
    }
  }
  .checked-none {
    width: 0.28rem;
    height: 0.28rem;
    background: #ffffff;
    border: 0.02rem solid #cccccc;
    border-radius: 50%;
    margin-right: 0.08rem;
  }
}
.rule-main {
  max-height: 5rem;
  overflow: auto;
}
.prize-all {
  display: flex;
  min-height: 2.64rem;
  .big-list-ul {
    width: 3.56rem !important;
    margin-left: 0.16rem;
  }
}
.swiper-wrapper {
  animation: anGetPrize 20s linear infinite normal;
  .swiper-slide {
    width: 3.6rem;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
}
.left-text-img1,
.left-text-img2 {
  display: none;
}

@keyframes dan {
  0% {
    transform: rotate(0deg);
  }
  10% {
    transform: rotate(4deg);
  }
  20% {
    transform: rotate(-4deg);
  }
  30% {
    transform: rotate(3deg);
  }
  40% {
    transform: rotate(-3deg);
  }
  50% {
    transform: rotate(2deg);
  }
  60% {
    transform: rotate(-2deg);
  }
  70% {
    transform: rotate(1deg);
  }
  80% {
    transform: rotate(-1deg);
  }
  90% {
    transform: rotate(0deg);
  }
  100% {
    transform: rotate(0deg);
  }
}

@keyframes chui {
  0% {
    transform: rotate(40deg);
  }
  25% {
    transform: rotate(-10deg);
  }
  50% {
    transform: rotate(60deg);
  }
  58% {
    transform: rotate(-20deg);
  }
  100% {
    transform: rotate(0deg);
  }
}

@keyframes readychui {
  0% {
    transform: rotate(10deg);
  }
  50% {
    transform: rotate(-10deg);
  }
  100% {
    transform: rotate(10deg);
  }
}

@keyframes anGetPrize {
  0% {
    transform: translateY(0);
  }

  100% {
    transform: translateY(calc(0.64rem - 100%));
  }
}
</style>
