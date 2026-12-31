<template>
  <view v-if="isShow">
    <!-- 样式1：页面 -->
    <view class="qyselect-1" v-if="codeType === 1">
      <view class="qyselect-1-list">
        <view v-for="(item, index) in list" :key="index" :class="'qyselect-item ' + (item.selected ? 'qyselect-item--active' : '')" :data-index="index" @click="handleSelectItem">
          <view class="qyselect-item-name">{{ item.name }}</view>
          <view class="qyselect-radio-btn"></view>
        </view>
      </view>
      <view class="fixb_btn">
        <button :class="'btn2 ' + (isDisabled ? 'disabled' : '')" @click="handleConfirm">确认</button>
      </view>
    </view>

    <!-- 样式2：块 -->
    <view class="qyselect-2" v-if="codeType === 2">
      <view class="qyselect-2-title">请选择需要添加的{{ title }}</view>
      <scroll-view scroll-y class="qyselect-2-con">
        <view class="qyselect-2-list">
          <view v-for="(item, index) in list" :key="index" :class="'qyselect-item ' + (item.selected ? 'qyselect-item--active' : '')" :data-index="index" @click="handleSelectItem">
            <view class="qyselect-item-name">{{ item.name }}</view>
            <view class="qyselect-radio-btn"></view>
          </view>
        </view>
      </scroll-view>
      <view class="qyselect-2-footer">
        <button :class="'confirm-btn ' + (isDisabled ? 'disabled' : '')" @click="handleConfirm">确认</button>
      </view>
    </view>

    <!-- 样式3：弹窗 -->
    <template v-if="codeType === 3">
      <view class="qyselect-3-mask" @click="handleCloseSelectModel" @touchmove.stop.prevent="preventTouchMove"></view>
      <view class="qyselect-3">
        <view class="qyselect-3-title">请选择需要添加的{{ title }}</view>
        <scroll-view scroll-y class="qyselect-3-con">
          <view class="qyselect-3-list">
            <view v-for="(item, index) in list" :key="index" :class="'qyselect-item ' + (item.selected ? 'qyselect-item--active' : '')" :data-index="index" @click="handleSelectItem">
              <view class="qyselect-item-name">{{ item.name }}</view>
              <view class="qyselect-radio-btn"></view>
            </view>
          </view>
        </scroll-view>
        <view class="qyselect-3-footer">
          <button :class="'confirm-btn ' + (isDisabled ? 'disabled' : '')" @click="handleConfirm">确认</button>
        </view>
        <view class="qyselect-3-close-btn uiconfont uicon-close" @click="handleCloseSelectModel"></view>
      </view>
    </template>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        list: [],
        isShow: false,
        codeType: 0,
        title: '',
        titleOptions: [
          {
            type: 1,
            title: '联系人',
          },
          {
            type: 2,
            title: '社群',
          },
        ],
      }
    },
    computed: {
      isDisabled() {
        return this.list.every((item) => !item.selected)
      },
    },
    methods: {
      init(options) {
        options.codeList.forEach((item) => (item.selected = false))
        const typeItem = this.titleOptions.find((item) => item.type == options.qrCodeType)
        this.codeType = options.codeType
        this.list = [...options.codeList]
        this.title = typeItem ? typeItem.title : ''
        this.isShow = true
      },
      handleSelectItem(e) {
        const { index: selectIndex } = e.currentTarget.dataset
        const list = [...this.list]
        if (list[selectIndex].selected) return
        list.forEach((item, index) => {
          item.selected = index === selectIndex
        })
        this.list = list
      },
      handleConfirm() {
        if (this.isDisabled) return
        const item = this.list.find((item) => item.selected)
        if (item) {
          this.isShow = false
          this.$emit('confirm', item)
        } else {
          this.$common.showToast('选择项码地址为空，请重新选择')
        }
      },
      handleCloseSelectModel() {
        this.isShow = false
      },
    },
  }
</script>

<style lang="scss" scoped>
  .qyselect-1 {
    padding-bottom: 150rpx;
    .qyselect-1-list {
      padding: 0 32rpx;
      min-height: 100vh;
      background: #fff;
      .qyselect-item {
        display: flex;
        align-items: center;
        min-height: 138rpx;
        border-bottom: 1px solid #f4f4f4;
        padding: 20rpx 0;
        .qyselect-item-name {
          flex: 1;
          min-width: 0;
          font-size: 32rpx;
          color: #444444;
          word-break: break-all;
          line-height: 1.5;
        }
        .qyselect-radio-btn {
          width: 32rpx;
          height: 32rpx;
          border-radius: 50%;
          color: #fff;
          border: 1px solid #979797;
        }
        &--active {
          .qyselect-item-name {
            font-size: 600;
          }
          .qyselect-radio-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            background: $theme-color;
            border: 0;
            &::before {
              content: '\e604';
              font-family: 'uiconfont';
              font-size: 20rpx;
              color: #fff;
            }
          }
        }
      }
    }
  }

  .qyselect-2 {
    width: 534rpx;
    border-radius: 8rpx;
    box-shadow: 0 0 27rpx 0 rgba(#000, 0.08);
    background: #fff;
    .qyselect-2-title {
      padding: 40rpx 32rpx 24rpx;
      font-size: 30rpx;
      color: #333333;
    }
    .qyselect-2-con {
      height: 369rpx;
    }
    .qyselect-2-list {
      padding: 0 32rpx;
      .qyselect-item {
        display: flex;
        align-items: center;
        min-height: 96rpx;
        padding: 20rpx 32rpx;
        background: #f6f7f8;
        border-radius: 14rpx;
        & + .qyselect-item {
          margin-top: 16rpx;
        }
        .qyselect-item-name {
          flex: 1;
          min-width: 0;
          font-size: 28rpx;
          color: #000000;
          word-break: break-all;
          line-height: 1.5;
        }
        .qyselect-radio-btn {
          width: 32rpx;
          height: 32rpx;
          border-radius: 50%;
          color: #fff;
          border: 1px solid #979797;
        }
        &--active {
          .qyselect-item-name {
            font-size: 600;
          }
          .qyselect-radio-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            background: $theme-color;
            border: 0;
            &::before {
              content: '\e604';
              font-family: 'uiconfont';
              font-size: 20rpx;
              color: #fff;
            }
          }
        }
      }
    }
    .qyselect-2-footer {
      padding: 24rpx;
      .confirm-btn {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 268rpx;
        height: 72rpx;
        margin: 0 auto;
        border-radius: 200rpx;
        background: $btn-bg;
        font-size: 28rpx;
        color: #fff;
        &.disabled {
          background-image: linear-gradient(0, $gray-100 0%, $gray-100 100%);
          color: #fff;
        }
      }
    }
  }

  .qyselect-3 {
    position: fixed;
    top: 50%;
    left: 50%;
    z-index: 100;
    width: 534rpx;
    border-radius: 8rpx;
    background: #fff;
    transform: translate(-50%, -50%);
    .qyselect-3-title {
      padding: 48rpx 32rpx 24rpx;
      font-size: 30rpx;
      color: #333333;
    }
    .qyselect-3-con {
      height: 578rpx;
    }
    .qyselect-3-list {
      padding: 0 32rpx;
      .qyselect-item {
        display: flex;
        align-items: center;
        min-height: 96rpx;
        padding: 20rpx 32rpx;
        background: #f6f7f8;
        border-radius: 14rpx;
        & + .qyselect-item {
          margin-top: 16rpx;
        }
        .qyselect-item-name {
          flex: 1;
          min-width: 0;
          font-size: 28rpx;
          color: #000000;
          word-break: break-all;
          line-height: 1.5;
        }
        .qyselect-radio-btn {
          width: 32rpx;
          height: 32rpx;
          border-radius: 50%;
          color: #fff;
          border: 1px solid #979797;
        }
        &--active {
          .qyselect-item-name {
            font-size: 600;
          }
          .qyselect-radio-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            background: $theme-color;
            border: 0;
            &::before {
              content: '\e604';
              font-family: 'uiconfont';
              font-size: 20rpx;
              color: #fff;
            }
          }
        }
      }
    }
    .qyselect-3-footer {
      padding: 24rpx;
      .confirm-btn {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 268rpx;
        height: 72rpx;
        margin: 0 auto;
        border-radius: 200rpx;
        background: $btn-bg;
        font-size: 28rpx;
        color: #fff;
        &.disabled {
          background-image: linear-gradient(0, $gray-100 0%, $gray-100 100%);
          color: #fff;
        }
      }
    }
    .qyselect-3-close-btn {
      position: absolute;
      left: 50%;
      bottom: -138rpx;
      transform: translateX(-50%);
      font-size: 80rpx;
      color: #fff;
      width: 80rpx;
      height: 80rpx;
    }
  }

  .qyselect-3-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 99;
    background: rgba(#000, 0.4);
  }
</style>
