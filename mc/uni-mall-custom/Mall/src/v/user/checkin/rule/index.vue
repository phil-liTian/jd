<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view class="checkin_rule" :style="'padding-top:' + navigationBarHeight + 'px;'">
      <mc-richtext v-if="ruledata.isshow" class="xheditorReset" :text="ruledata.data"></mc-richtext>
      <block v-if="ishowdefaule">
        <!--标题-->
        <view class="bar">
          <text>连续签到天数</text>
          <text>奖励名称</text>
          <text>数量</text>
        </view>
        <!--内容-->
        <block v-for="(item, index) in ruledata.data" :key="index">
          <view class="bar">
            <text class="f_color999">{{ item.RewardTitle }}</text>
            <text>{{ item.RewardContent }}</text>
            <text>{{ item.Num }}</text>
          </view>
        </block>
      </block>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        ruledata: {
          isshow: false,
          data: '',
        },
        //签到规则
        ishowdefaule: false,
        pageTitle: '奖励规则',
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.$common.setNavigationBarTitle({
        title: '奖励规则',
      })
      this.getrulerlist()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      async getrulerlist() {
        var postData = {
          MallID: this.mid,
        }
        const res = await this.$axios({
          url: 'api/user/User/GetCheckinRuleList',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (!this.$common.isNullOrEmpty(res.d.CheckinRuleDescribe)) {
            this.ruledata = {
              isshow: true,
              data: this.$common.formatRichText(res.d.CheckinRuleDescribe),
            }
          } else {
            this.ishowdefaule = true
            if (res.d.CheckinRewardRuleList.length > 0) {
              for (var i in res.d.CheckinRewardRuleList) {
                var str = res.d.CheckinRewardRuleList[i].Num
                str = str.replace(/\s+/g, ' ')
                str = str.replace('（', '')
                str = str.replace('）', '')
                res.d.CheckinRewardRuleList[i].Num = str
              } //	var listHtml = this.getListHtml(res.d.CheckinRewardRuleList);

              this.ruledata = {
                isshow: false,
                data: res.d.CheckinRewardRuleList,
              }
            }
          }
        } else {
          this.$common.showToast(res.e)
          this.ishowdefaule = true
        }
      },
      getListHtml: function (list) {
        var html = '<li><h3 class="tit font16">连续签到奖励规则</h3></li>'
        var oneRow = ''
        var rowFormat = '<li>连续签到<em class="fc_default">{title}</em>，{day}奖励<em class="fc_default">{content}{num}</em>。</li>'

        for (var i in list) {
          oneRow = rowFormat
            .replace('{title}', list[i].RewardTitle)
            .replace('{day}', list[i].IsPerDay ? '每天' : '当天')
            .replace('{content}', list[i].RewardContent)
            .replace('{num}', list[i].Num)
          html += oneRow
        }

        return html
      },
    },
  }
</script>
<style lang="scss">
  page {
    background-color: $block-bg-white;
  }
  .checkin_rule {
    padding: 0 30rpx;
    .bar {
      display: flex;
      padding: 20rpx;
      text {
        font-size: 32rpx;
        flex: 1;
        text-align: left;
        color: $theme-color;
        padding: 0 30rpx;
        @extend %ellipsis;
        &:nth-child(3n) {
          flex: 0.5;
        }
      }
      &:nth-child(1) text {
        color: $gray-500;
      }
    }
  }
</style>
