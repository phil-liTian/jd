<template>
  <!-- 产品分类导航 -->
  <view>
    <view class="border-box"/>
    <view class="menu-category-box" v-if="list.length">
      <swiper class="menu-swiper-box" @change="onSwiper" circular>
        <swiper-item class="menu-swiper-item" v-for="(itemList, index0) in newList" :key="index0">
          <view class="menu-tab-box ">
            <view class="tab-list"
                  :style="{ width: 100 / oneRowNum + '%' }"
                  v-for="(item, index) in itemList"
                  :key="index"
                  @tap.stop="toDetail(item,index,index0)">
              <image v-if="item.channelImgUrl" class="tab-img" :src="item.channelImgUrl"></image>
              <image v-else class="tab-img"
                    src="https://jtminio.chudaoyi.com/hbjt-prod/1xr8by2gbozo7d5x2vqi.png"></image>
              <text class="tab-text">{{ item.channelName }}</text>
            </view>
          </view>
        </swiper-item>
      </swiper>
      <view class="menu-category-dots" v-if="newList.length > 1">
        <text :class="categoryCurrent === index ? 'category-dot-active' : 'category-dot'"
              v-for="(dot, index) in newList.length" :key="index"></text>
      </view>
    </view>
  </view>
</template>

<script>
/**
 * shGridSwiper-滑动宫格列表
 * @property {Array} list - 列表数据
 * @property {Number|String} oneRowNum - 单行数量
 */
export default {
  components: {},
  data() {
    return {
      categoryCurrent: 0 //分类轮播下标
    };
  },
  props: {
    type: '',
    list: {
      type: Array,
      default: () => {
        return [];
      }
    },
    oneRowNum: {
      type: [Number, String],
      default: 4
    }
  },
  computed: {
    newList() {
      if (this.list.length) {
        let data = this.splitData(this.list, this.oneRowNum * 2);
        return data;
      }
    }
  },
  methods: {
    // 轮播
    onSwiper(e) {
      this.categoryCurrent = e.detail.current;
    },
    splitData(oArr = [], length = 1) {
      let arr = [];
      let minArr = [];
      oArr.forEach(c => {
        if (minArr.length === length) {
          minArr = [];
        }
        if (minArr.length === 0) {
          arr.push(minArr);
        }
        minArr.push(c);
      });

      return arr;
    },

    toDetail(item, index, index0) {
      this.$emit('channelDetail', item, (this.oneRowNum * 2) * index0 + index);
    }
  }
};
</script>

<style lang="scss">
// 产品分类
.border-box {
  position: relative;
  top: 12rpx;
  margin-left: 20rpx;
  width: 708rpx;
  height: 25rpx;
  background: linear-gradient(90.29deg, rgb(0, 181, 214) -0.1%, rgb(255, 250, 250) 99.5%);
  border-radius: 20rpx 20rpx 0rpx 0rpx;
}
.menu-category-box {
  position: relative;
  top: -2rpx;
  margin-left: 20rpx;
  width: 710rpx;
  height: 380rpx;
  border-radius: 20rpx;
  background: #fff;

 
  .menu-swiper-box {
    position: relative;
    height: 380rpx;

    .menu-swiper-item {
      height: 100%;
      width: 100%;
    }

    .menu-tab-box {
      .tab-list {
        color: #333333;
        margin-top: 45rpx;
        display: inline-block;

        .tab-img {
          margin: auto;
          width: 85rpx;
          height: 85rpx;
          margin-bottom: 10rpx;
          display: block;
          border-radius: 50%;
        }

        .tab-text {
          font-size: 26rpx;
          display: block;
          text-align: center;
        }
      }
    }
  }

  .menu-category-dots {
    display: flex;
    position: absolute;
    left: 50%;
    transform: translateX(-50%);
    bottom: 30rpx;

    .category-dot {
      width: 10rpx;
      height: 10rpx;
      background: #3388ff;
      border-radius: 50%;
      margin-right: 10rpx;
    }

    .category-dot-active {
      width: 50rpx;
      height: 10rpx;
      background: #3388ff;
      border-radius: 5rpx;
      margin-right: 10rpx;
    }
  }
}
</style>
