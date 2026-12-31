<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="转赠记录" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <view class="list" :style="'height:' + windowHeight + 'px;'" v-if="showView">
          <view v-if="list.length > 0">
            <view v-for="(itemlist, itemlistidx) in list" :key="itemlistidx" class="item">
              <view v-for="(item, index) in itemlist" :key="index" class="m-box">
                <view class="tit">{{ item.Name }}</view>
                <view :class="'ritext ' + item.statusCalss">{{ item.sub }}</view>
              </view>
              <view class="dis_flex storebtns" v-if="itemlist[0].giftStatus == 1">
                <button class="btn cancleorderbtn" :data-id="itemlist[0].id" @tap="cancleTransfer">取消转赠</button>
              </view>
            </view>
          </view>
          <!--暂无数据-->
          <view class="nodataimg item" v-if="list.length < 1">
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"> </image>
            <view class="tit">暂无记录哦~</view>
          </view>
        </view>
      </view>
      <mc-modal ref="cancelTransfer"></mc-modal>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pageIndex: 1,
        pageSize: 10,
        list: [],
        showView: false,
        cancleGiftId: 0,
      }
    },

    props: {},
    onLoad: function (options) {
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

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    onReachBottom() {
      this.getList()
    },
    methods: {
      async getList() {
        //first:是否初次加载
        const res = await this.$axios({
          url: `api/prevaluecard/cardGift/getList`,
          data: {
            mallId: this.$store.getters.mid,
            pageIndex: self.pageIndex,
            pageSize: self.pageSize,
          },
        })
        uni.showLoading({
          title: '加载中...',
        })
        if (res.m === 1) {
          uni.hideLoading()

          if (res?.d?.data?.cardGiftDTOList) {
            let result = res.d.data.cardGiftDTOList
            this.handel(result)
            this.showView = true
            this.pageIndex += 1
            this.selectComponent('#pulldown')?.loadingStatus(2, result.length === this.pageSize)
          } else {
            if (this.pageIndex === 1) {
              this.list = []
            }

            this.showView = true
            this.selectComponent('#pulldown')?.loadingStatus(0, this.pageIndex === 1)
          }
        } else {
          uni.hideLoading()
          this.$common.showToast(res.e)
          this.showView = true
          this.selectComponent('#pulldown')?.loadingStatus(-1)
        }
      },

      handel(resultdata) {
        let arraynew = []
        resultdata.forEach((item) => {
          item.createTime = this.$common.dateFormat(item.createTime, 'yyyy-MM-dd HH:mm:ss')
          let transferStatusDes = ''
          let transferStatusClass = ''

          switch (item.giftStatus) {
            case 1:
              transferStatusDes = '转赠中'
              transferStatusClass = 'ritext_ye'
              break

            case 2:
              transferStatusDes = '转赠成功'
              transferStatusClass = 'ritext_green'
              break

            case 3:
              transferStatusDes = '转赠失败'
              transferStatusClass = 'ritext_gray'
              break

            case 99:
              transferStatusDes = '取消转赠'
              transferStatusClass = 'ritext_gray'
              break
          }

          arraynew.push([
            {
              Name: '转赠时间',
              sub: item.createTime,
              statusCalss: '',
              id: item.id,
              giftStatus: item.giftStatus,
            },
            {
              Name: '被转赠人昵称',
              sub: this.$common.isNullOrEmpty(item.recUName) ? '--' : item.recUName,
              statusCalss: '',
            },
            {
              Name: '被转赠人手机号',
              sub: this.$common.isNullOrEmpty(item.recMobile) ? '--' : item.recMobile,
              statusCalss: '',
            },
            {
              Name: '转赠卡号',
              sub: item.cardNo,
              statusCalss: '',
            },
            {
              Name: '状态',
              sub: transferStatusDes,
              statusCalss: transferStatusClass,
            },
          ])
        })
        this.list = this.list.concat(arraynew)
      },

      async confirmCanle() {
        this.pullDownComponent?.loadingStatus(1)
        const res = await this.$axios({
          url: `api/prevaluecard/cardGift/cancel`,
          data: {
            mallId: this.$store.getters.mid,
            giftId: this.cancleGiftId,
          },
        })
        uni.showLoading({
          title: '取消中...',
        })
        if (res.m === 1) {
          uni.hideLoading()

          if (res?.d?.bizCode == 1) {
            this.$common.showToast('取消成功')
          } else {
            this.$common.showToast(res?.d?.msg ? res?.d?.msg : '取消失败请重试')
          }

          this.cancleTransferStatus()
        } else {
          uni.hideLoading()
          this.$common.showToast(res?.d?.e ? res.d.e : '取消失败请重试')
          this.cancleTransferStatus()
        }
      },

      cancleTransferStatus() {
        setTimeout(() => {
          this.pageIndex = 1
          this.list = []
          this.showView = false
          this.getList()
        }, 1000)
      },

      //取消转赠
      cancleTransfer(e) {
        this.$showModal({
          name: 'cancelTransfer',
          title: '确定需要取消转赠？',
          content: '取消后可在卡包中重新发起转赠',
          success: (res) => {
            if (res.confirm) {
              this.confirmCanle()
            }
          },
        })
        this.cancleGiftId = e.currentTarget.dataset.id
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
  @import '../assets/common';

  .storedlist {
    .list {
      border-radius: 16rpx;
      margin-top: 20rpx;
      .item {
        box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
        background: $white;
        border-radius: 16rpx;
        padding: 24rpx;
        margin: 0 $padlr_normal 20rpx;
        .m-box {
          display: flex;
          justify-content: space-between;
          align-items: center;
          padding-bottom: 24rpx;
          &:last-child {
            padding-bottom: 0;
          }
          .tit {
            font-size: 24rpx;
            color: #606266;
            line-height: 28rpx;
          }
          .ritext {
            font-size: 24rpx;
            color: #303133;
            text-align: right;
            line-height: 28rpx;
            &_green {
              color: #67c23a;
            }
            &_ye {
              color: $theme-color;
            }
            &_gray {
              color: #909399;
            }
          }
        }
      }
      .nodataimg {
        padding: 220rpx 0;
      }
    }
  }
</style>
