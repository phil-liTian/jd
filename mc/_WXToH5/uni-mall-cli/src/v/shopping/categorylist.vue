<template>
  <view>
    <mc-head title="分类" backdelta="1" homeurl="123"></mc-head>
    <view class="categorypage pagebottom190" :style="wrapStyle">
      <!-- 搜索 -->
      <view class="search" id="searchbox">
        <view class="serch-input" @tap="gotoPage" data-url="/v/shopping/search">
          <text class="uiconfont uicon-glass"></text>
          <text class="tips f_color999">搜索好物、旺铺</text>
        </view>
      </view>

      <view class="leftMenu">
        <scroll-view scroll-y>
          <view class="menuList">
            <block v-for="(navItem, idx) in categoryData" :key="idx">
              <view :class="'menu-item ' + (currentTab == idx ? 'active' : '')" :data-current="idx" @tap="checkmenu">
                {{ navItem.Name }}
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
      <view class="rightMenu">
        <scroll-view scroll-y>
          <!-- 推荐图片 -->
          <!-- 推荐图片 -->
          <view class="topImg" v-if="categoryData[currentTab].Picture != ''" @tap="gotoPage" :data-url="categoryData[currentTab].url">
            <image :src="categoryData[currentTab].Picture" mode="widthFix"></image>
          </view>
          <view class="menuList">
            <block v-for="(navItem, idx) in categoryDataList" :key="idx">
              <view :class="'menu-item ' + (currentTab == idx ? 'active' : '')" :data-current="idx" @tap="gotoPage" :data-url="navItem.url">
                <image :src="navItem.Picture"></image>
                <text>{{ navItem.Name }}</text>
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        //搜索结果是否有商品
        categoryData: [
          {
            Picture: '',
            url: '',
          },
        ],
        //分类数据左侧
        currentTab: 0,
        //当前选中
        searchList: [],
        //搜索列表
        categoryDataList: [],
        //分类内容数据
        recommendData: {},
      }
    },
    components: {},
    props: {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return Object.assign({}, this.shareData, {
        title: this.$store.getters.ext.jifen + '商城',
      })
    },
    onLoad: function () {
      this.getCategory()
    },
    methods: {
      onShareTimeline: function () {
        return {
          title: this.$store.getters.ext.jifen + '商城',
        }
      },
      // 获取分类数据
      async getCategory() {
        const res = await this.$axios({ url: `api/shopping/Category/GetParentCategoryList?_mid=${this.$store.getters.mid}`, data: {} })
        if (res.m === 1 && res?.d) {
          const datalist = res.d
          this.getcategoryData(datalist[0].ID, datalist[0].Name)
          datalist.forEach((item, index) => {
            if (this.$common.isNullOrEmpty(item.Picture)) {
              item.Picture = ''
            } else {
              item.Picture = this.$common.formatImgUrl(item.Picture, 524, 240, 1, 100, 'png')
            }
            item.url = ''
            if (!this.$common.isNullOrEmpty(item.SysfunctionResUrl)) {
              item.url = item.SysfunctionResUrl
            }
          })
          this.categoryData = datalist
        }
      },
      // 获取分类数据右侧
      async getcategoryData(parentid, parentName) {
        const res = await this.$axios({ url: `api/shopping/Category/GetChildrenCategoryList?_mid=${this.$store.getters.mid}&parentID=${parentid}`, data: {} })
        if (res.m === 1 && res?.d) {
          const datalist = res.d
          datalist.forEach((item, index) => {
            item.Picture = this.$common.formatImgUrl(item.Picture, 210, 210, 1, 100, 'png')
            if (item.IsSupportJumpOtherUrl) {
              item.url = item.SysfunctionResUrl
            } else {
              item.url = `/v/shopping/productlist?cateID=${item.ID}&parentID=${parentid}&parentName=${parentName}`
            }
          })
          this.categoryDataList = datalist
        }
      },
      //切换左侧分类
      checkmenu: function (event) {
        const cur = event.currentTarget.dataset.current
        const categoryDataId = this.categoryData[cur].ID
        const parentName = this.categoryData[cur].Name
        this.currentTab = cur
        this.categoryDataList = []
        this.getcategoryData(categoryDataId, parentName)
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .categorypage {
    width: 100%;
    height: 100%;
    position: fixed;
    top: 0;
    left: 0;
    padding-bottom: 112rpx;
    .search {
      padding: 20rpx 32rpx;
      background: #fff;
      text-align: center;
      font-size: 28rpx;
      color: #999;
      .serch-input {
        width: 686rpx;
        //height: 64rpx;
        padding: 18rpx 0;
        display: inline-block;
        border-radius: 64rpx;
        background: #eee;
        position: relative;
        .uiconfont {
          position: absolute;
          top: 50%;
          transform: translate(-50%, -50%);
          font-size: 24rpx;
          width: 50rpx;
          text-align: center;
          color: #999;
        }
        .tips {
          text-indent: 30rpx;
          display: inline-block;
        }
      }

      &.fixedsearch {
        position: fixed;
        background: transparent;
        z-index: 2001;
        width: 320rpx;
        left: 50%;
        margin-left: -160rpx;
        padding: 6px 0 0;
        font-size: 0;
        border-bottom: 0;
        .iconimg {
          font-size: 12px;
        }
        .serch-input {
          width: 320rpx;
          height: 31px;
          padding: 7px 0;
          font-size: 14px;
          .tips {
            text-indent: 15px;
          }
        }
      }
    }
    .leftMenu {
      width: 166rpx;
      float: left;
      height: 100%;
      background: #f8f8f8;

      scroll-view {
        height: 100%;

        .menuList {
          padding-bottom: 150rpx;

          .menu-item {
            height: 104rpx;
            text-align: center;
            line-height: 104rpx;
            color: #666;
            font-size: 28rpx;
            position: relative;

            &.active {
              background: #fff;
              color: $theme-color;

              &::before {
                display: block;
                content: '';
                width: 8rpx;
                height: 40rpx;
                background: $theme-color;
                border-radius: 4rpx;
                position: absolute;
                top: 32rpx;
                left: 0;
              }
            }
          }
        }
      }
    }

    .rightMenu {
      float: left;
      width: 584rpx;
      height: 100%;
      padding: 32rpx;

      scroll-view {
        height: 100%;

        .topImg {
          width: 524rpx;
          margin-bottom: 40rpx;
          image {
            width: 100%;
            max-height: 300rpx;
            border-radius: 16rpx;
          }
        }

        .menuList {
          overflow: hidden;
          padding-bottom: 150rpx;

          .menu-item {
            float: left;
            width: 124rpx;
            margin: 20rpx 24rpx;
            text-align: center;

            image {
              width: 104rpx;
              height: 104rpx;
              border-radius: 50%;
            }

            text {
              display: block;
              margin-top: 10rpx;
            }
          }
        }
      }
    }
  }
</style>
