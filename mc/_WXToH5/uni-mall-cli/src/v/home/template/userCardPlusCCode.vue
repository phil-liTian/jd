<template name="userCardPlusCCode">
  <!-- 付费会员卡 -->
  <view v-if="MemberPlusInfo">
    <block v-if="MemberPlusInfo.MemberPlusStatus == 1">
      <view class="mart10">
        <view class="payvipbtn">
          <view class="vipfree" :data-url="MemberPlusInfo.DescUrl" @tap="gotoPage">
            {{ MemberPlusInfo.Desc }}
            <view class="arrow-r fr"></view>
          </view>
        </view>
      </view>
    </block>
    <block v-else>
      <view class="mart10">
        <view class="payvip dis_flex">
          <view v-if="MemberPlusInfo.isHaveIcon">
            <image class="img" :src="MemberPlusInfo.Icon"></image>
          </view>
          <view class="con box_flex">
            <block v-if="MemberPlusInfo.MemberPlusStatus == 4">
              <view class="tit">您的{{ MemberPlusInfo.Title }}已被冻结</view>
            </block>
            <block v-else-if="MemberPlusInfo.MemberPlusStatus == 3 || MemberPlusInfo.CurrentDate > MemberPlusInfo.ExpiryTime">
              <view class="tit">您的{{ MemberPlusInfo.Title }}已过期</view>
            </block>
            <block v-else-if="MemberPlusInfo.MemberPlusStatus == 6">
              <view class="tit">您的{{ MemberPlusInfo.Title }}已失效</view>
            </block>
            <block v-else>
              <view class="tit">尊敬的{{ MemberPlusInfo.Title }}</view>
            </block>

            <block v-if="MemberPlusInfo.MemberPlusStatus != 4 && MemberPlusInfo.MemberPlusStatus != 6">
              <block v-if="MemberPlusInfo.MemberPlusStatus == 3 || MemberPlusInfo.CurrentDate > MemberPlusInfo.ExpiryTime">
                <view class="time font10"
                  >过期时间：{{ MemberPlusInfo.ExpiryTime }}
                  <text class="f-blue" :data-url="MemberPlusInfo.rightConfirmUrl" @tap="gotoPage">去激活</text>
                </view>
              </block>
              <block v-else>
                <view class="time font10"
                  >到期时间：{{ MemberPlusInfo.ExpiryTime }}
                  <block v-if="MemberPlusInfo.RebuyDayBeforeExpired > 0">
                    <text class="f-blue" :data-url="MemberPlusInfo.rightConfirmUrl" @tap="gotoPage">去续费</text>
                  </block>
                </view>
              </block>
            </block>
          </view>
          <block v-if="MemberPlusInfo.MemberPlusStatus == 4">
            <view class="p-btn hollowbtn fullbtn" :data-url="MemberPlusInfo.rightUrl" @tap="gotoPage">立即查看</view>
          </block>
          <block v-else>
            <view class="p-btn hollowbtn" :data-url="MemberPlusInfo.rightUrl" @tap="gotoPage">查看权益</view>
          </block>
        </view>
      </view>
    </block>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import { mapGetters } from 'vuex'
  export default {
    mixins: [mixinTemplate],
    computed: {
      ...mapGetters(['MemberPlusInfo']),
    },
    created() {
      this.getMemberPlus()
    },
    methods: {
      async getMemberPlus() {
        if (!this.token) {
          return
        }
        const postData = {
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/MemberPlus/Get`,
          data: postData,
        })
        if (res && res.m === 1) {
          const data = res.d

          if (data != null) {
            const currentDate = this.$common.dateFormat(new Date(), 'yyyy-MM-dd')
            const icon = data.Icon
            let isHaveIcon = true
            const url = data.DescUrl
            const rightUrl = 'v/home/payvip/index'
            const rightConfirmUrl = 'v/user/payvip/order'

            if (this.$common.isNullOrEmpty(icon)) {
              isHaveIcon = false
            }

            data.DescUrl = url
            data.CurrentDate = currentDate
            data.rightUrl = rightUrl
            data.rightConfirmUrl = rightConfirmUrl
            data.isHaveIcon = isHaveIcon
            this.$store.dispatch('userCard/setMemberPlusInfo', data)
            const SeniorMember = this.$store.getters.SeniorMember
            if (SeniorMember && SeniorMember.Content && SeniorMember.Content[1] && SeniorMember.Content[1].LinkType !== 2) {
              SeniorMember.linkUrl = rightUrl
            }
            this.$store.dispatch('userCard/setSeniorMember', SeniorMember)
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
    },
  }
</script>

<style lang="scss">
  @import '@/v/home/assets/css/user.scss';
</style>
