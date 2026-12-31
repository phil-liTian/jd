<template>
  <view>
    <!--views/shopping/product/commentadd/index.wxml-->
    <mc-head backdelta="1" homeurl="123" title="商品评价"></mc-head>
    <view class="pagebottomS2" :style="wrapStyle">
      <view class="goods-comment-list">
        <view v-for="(item, index) in goodsList" :key="index" class="goods-comment-item">
          <view class="goods-info">
            <image class="goods-pic" :src="item.Photo"></image>
            <view class="assess-info">
              <text>评价</text>
              <view class="star-block">
                <mc-star :star="item.star" :data-index="index" @getstar="getCurrentStar(index, $event)"></mc-star>
              </view>
            </view>
            <view class="star-text">{{ item.starText }}</view>
          </view>
          <view class="goods-leavemsg">
            <textarea
              v-if="item.textareaFocus"
              @blur="textareaToggleFocus"
              :focus="item.textareaFocus"
              class="mgs-textarea"
              placeholder-class="place-holder"
              placeholder="独乐乐不如众乐乐，快来分享一下吧~"
              disable-default-padding="true"
              maxlength="200"
              :value="item.content"
              :data-index="index"
              @input="uploadStatus(index,$event)"
            ></textarea>
            <view v-else :data-index="index" :class="'mgs-textarea ' + (item.content ? '' : ' place-holder')" @click.stop="textareaToggleFocus">{{ item.content ? item.content : '独乐乐不如众乐乐，快来分享一下吧~' }}</view>
            <mc-uploadImg imgCount="6" :data-index="index" @uploadevent="uploadStatus(index,$event)"></mc-uploadImg>
          </view>
        </view>
      </view>
      <view id="fixBtn" class="fixb_btn">
        <button class="btn2" @click="sendData">提交</button>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        goodsList: [],
        isSubmitting: false,
        orderId: '',
      }
    },
    components: {},
    props: {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.orderId = this.$common.isNullOrEmpty(options.orderId) ? '' : options.orderId
      this.getdata()
    },
    methods: {
      textareaToggleFocus: function (e) {
        const i = e.currentTarget.dataset.index
        this.goodsList[i].textareaFocus = !this.goodsList[i].textareaFocus
      },
      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({ url: `api/shopping/Order/GetDetail?_mid=${this.$store.getters.mid}&&orderId=${this.orderId}`, data: {} })
        if (res.m === 1 && res?.d[0]?.OrderDetailSModelList?.length) {
          uni.hideLoading()
          const list = res.d[0].OrderDetailSModelList
          const goodsListN = []
          list.forEach((items) => {
            if (!items.IsReturned) {
              const item = {}
              item.Photo = this.$common.formatImgUrl(items.ProductPhoto.replace('//i1.mallcoo.cn/', ''), 80, 80, 0, 100, 'png')
              item.starText = '非常好'
              item.star = 10
              item.content = ''
              item.photoList = []
              item.mallID = items.MallID
              item.shopID = items.ShopID
              item.orderID = items.OrderID
              item.orderDetailID = items.ID
              item.orderNo = items.OrderNo
              item.refID = items.ProductID
              item.refName = items.ProductName
              item.textareaFocus = false
              goodsListN.push(item)
            }
          })
          this.goodsList = goodsListN
        } else {
          uni.hideLoading()
          this.$common.showToast(res?.e || '请求失败')
        }
      },
      sendData: function () {
        if (this.isSubmitting) {
          return
        }
        this.isSubmitting = true
        uni.showLoading({
          mask: true,
        })
        const promiseArray = []
        this.goodsList.forEach((item) => {
          if (!this.$common.isNullOrEmpty(item.content)) {
            promiseArray.push(this.msgSecChack(item.content))
          }
        })
        Promise.all(promiseArray).then(
          () => {
            this.addComment()
          },
          () => {
            this.$common.showToast('内容存在敏感词，请检查后再试')
            this.isSubmitting = false
          }
        )
      },
      msgSecChack(content) {
        const item = new Promise((resolve, reject) => {
          if (this.pfunc(content)) {
            resolve()
          } else {
            reject()
          }
        })
        return item
      },
      async pfunc(content) {
        const postData = {
          MallID: this.$store.getters.mid,
          MsgContent: content,
        }
        const res = await this.$axios({ url: `${process.env.VUE_APP_API_LITEAPP}/SecCheck/MsgSecCheck?_mid=${this.$store.getters.mid}`, data: postData })
        if (res?.m === 1) {
          return true
        } else {
          return false
        }
      },
      async addComment() {
        const postdata = []
        const list = this.goodsList
        for (var i in list) {
          //评价内容
          const content = list[i].content //评分
          const score = list[i].star //商场Id
          const mallID = list[i].mallID //商户Id
          const shopID = list[i].shopID //内部订单Id
          const orderID = list[i].orderID //内部订单详细Id
          const orderDetailID = list[i].orderDetailID //内部订单编号
          const orderNo = list[i].orderNo //关联商品Id
          const refID = list[i].refID //关联商品名称
          const refName = list[i].refName //图片集合
          const photoList = []
          list[i].photoList?.forEach((item) => {
            photoList.push({ Url: item })
          })
          postdata[i] = {
            Score: score,
            Content: content,
            MallID: mallID,
            ShopID: shopID,
            OrderID: orderID,
            OrderDetailID: orderDetailID,
            OrderNo: orderNo,
            RefID: refID,
            RefName: refName,
            CommitType: 1,
            PhotoList: photoList,
          }
        }
        const data = {
          CommentList: postdata,
        }
        const res = await this.$axios({ url: `api/shopping/Comment/AddProductComment?_mid=${this.$store.getters.mid}`, data: data })
        if (res.m === 1) {
          this.isSubmitting = false
          uni.hideLoading()
          this.$common.showToast('评价成功')
          setTimeout(function () {
            uni.navigateBack({
              delta: 1,
            })
          }, 2000)
        } else {
          this.$common.showToast(res?.e || '请求失败')
          this.isSubmitting = false
          uni.hideLoading()
        }
      },
      //留言状态
      uploadStatus: function (index,e) {
        if (e.detail.hasOwnProperty('value')) {
          this.goodsList[index].content = e.detail.value
        }
        if (e.detail.hasOwnProperty('folderFilePaths')) {
          this.goodsList[index].photoList = e.detail.folderFilePaths
        }
      },
      getStarText: function (num) {
        let star = ''
        if (num <= 2) {
          star = '非常差'
        } else if (num <= 4) {
          star = '较差'
        } else if (num <= 6) {
          star = '一般'
        } else if (num <= 8) {
          star = '不错'
        } else if (num <= 10) {
          star = '非常好'
        }
        return star
      },
      getCurrentStar: function (index, e) {
        const star = e.detail.star
        this.goodsList[index].starText = this.getStarText(star)
        this.goodsList[index].star = star
      },
    },
  }
</script>
<style lang="scss" scoped>
  .goods-comment-list {
    .goods-comment-item {
      padding: 0 $padlr_normal;
      &:not(:first-child) {
        margin-top: 16rpx;
      }
      background: $block-bg-white;
      .goods-info {
        display: flex;
        align-items: center;
        padding: 32rpx 0;
        font-size: $h4-font-size;
      }
      .goods-pic {
        width: 88rpx;
        height: 88rpx;
        margin-right: 32rpx;
      }
      .assess-info {
        min-width: 0;
        display: flex;
        align-items: center;
        flex: 1;
      }
      .star-block {
        flex: 1;
        margin-left: 24rpx;
      }
      .star-text {
        color: $gray-300;
      }
      .goods-leavemsg {
        padding: 32rpx 0;
        .mgs-textarea {
          width: 100%;
          margin-bottom: 32rpx;
          height: 400rpx;
          font-size: $h3-font-size;
          word-break: break-all;
          overflow: auto;
        }
      }
    }
  }
</style>
