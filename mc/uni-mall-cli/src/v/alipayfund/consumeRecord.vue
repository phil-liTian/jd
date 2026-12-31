<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="消费记录" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <view class="search_tab">
          <mc-search :placeholder="`请输入${fundname}账号或店铺名称检索`" @searchResult="handleSearch"></mc-search>
        </view>
        <view class="list" :style="'height:' + windowHeight + 'px;'" v-if="showView">
          <block v-if="list.length > 0">
            <view v-for="(itemlist, itemlistidx) in list" :key="itemlistidx" class="item">
              <view class="m-box">
                <view class="m_tit">{{ itemlist.walletFeeChangeDate }}</view>
                <view :class="'ritext ' + itemlist.statusCalss">{{ itemlist.consumeAmountDes }}</view>
              </view>
              <view class="b-box">
                <view class="b_tit" v-if="!!itemlist.shopName"
                  >{{ itemlist.shopName }}
                  <view class="b-btn">{{ itemlist.mallName }}</view>
                </view>
                <view class="b_num">{{ fundname }}账号：{{ itemlist.accountNo }}</view>
                <!-- <view class="b_num">核销商户：{{ itemlist.shopName }}</view> -->
              </view>
            </view>
          </block>

          <!--暂无数据-->
          <view class="nodataimg item" v-if="list.length < 1">
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"> </image>
            <view class="tit">暂无记录哦~</view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import mcSearch from '../../components/mc-search/mc-search.vue'

  export default {
    components: { mcSearch },
    data() {
      return {
        pageIndex: 1,
        pageSize: 10,
        list: [],
        showView: false,
        fundname: '',
        searchText: '',
      }
    },

    props: {},
    onLoad: function (options) {
      this.fundname = this.$common.getCookie(`${this.$store.getters.mid}_fundname`) || '专用金'
      this.getList()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},
    onReachBottom() {
      this.getList()
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    methods: {
      handleSearch(e) {
        this.searchText = e
        this.pageIndex = 1
        this.list = []
        this.getList()
      },
      async getList() {
        //first:是否初次加载
        const res = await this.$axios({
          url: `api/alipaypvc/fundConsumeRecord/getList`,
          data: {
            mallId: this.$store.getters.mid,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            accountNo: this.searchText,
          },
        })
        uni.showLoading({
          title: '加载中...',
        })
        if (res?.d?.bizCode === 1) {
          uni.hideLoading()

          if (res?.d?.data) {
            const result = res.d.data
            this.handel(result)
            this.pageIndex += 1
            this.showView = true
          } else {
            if (this.pageIndex === 1) {
              this.list = []
            }

            this.showView = true
          }
        } else {
          uni.hideLoading()
          this.$common.showToast(res?.e)
          this.showView = true
        }
      },

      handel(resultdata) {
        resultdata.forEach((item) => {
          item.walletFeeChangeDate = this.$common.dateFormat(item.walletFeeChangeDate, 'yyyy-MM-dd HH:mm:ss')
          item.statusCalss = item.operateType === 1 ? 'ritext_red' : 'ritext_green' //2 表示退款 1 消费记录

          item.consumeAmountDes = item.operateType === 2 ? `+￥${item.walletFee} 用户退款` : `-￥${item.walletFee}`
        })
        this.list = this.list.concat(resultdata)
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import './assets/common';

  .storedlist {
    .search_tab {
      margin: 24rpx 32rpx;
    }

    .list {
      border-radius: 16rpx;
      margin-top: 20rpx;

      .item {
        box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
        background: $white;
        border-radius: 16rpx;
        margin: 0 $padlr_normal 20rpx;
        padding: 24rpx;

        .m-box {
          display: flex;
          justify-content: space-between;
          align-items: center;
          padding: 28rpx 0;
          border-bottom: 1rpx solid $border-gray-color;

          .m_tit {
            font-size: 28rpx;
            color: #606266;
            font-weight: $font-weight-bold;
          }

          .ritext {
            font-size: 28rpx;
            color: #303133;
            font-weight: 500;

            &_green {
              color: #67c23a;
            }

            &_red {
              color: #f56c6c;
            }
          }
        }

        .b-box {
          padding-top: 12rpx;

          .b_tit {
            font-size: 32rpx;
            color: #444;
            font-weight: 500;
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            .b-btn {
              margin-left: 10rpx;
              background: rgba(192, 196, 204, 0.1);
              border: 1rpx solid #c0c4cc;
              border-radius: 6rpx;
              padding: 2rpx 8rpx;
              font-size: 20rpx;
              color: #909399;
              width: fit-content;
              line-height: 24rpx;
            }
          }

          .b_num {
            font-size: 28rpx;
            color: #909399;
            margin-top: 20rpx;
          }
        }
      }

      .nodataimg {
        padding: 220rpx 0;
      }
    }
  }
</style>
