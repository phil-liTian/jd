<template>
  <view>
    <view id="plate" class="weui-flex car-plate">
      <template v-for="(item, index) in plateArr">
        <view v-if="index != 7" @click.stop="handleClickPlate" class="weui-flex__item" :class="{ active: itemIndex == index }" :data-index="index" :key="index">
          {{ item }}
        </view>

        <view
          v-else
          @click.stop="handleClickPlate"
          class="weui-flex__item"
          :class="{
            active: itemIndex == index,
            hasBG: itemIndex == index || plateArr[7] != '',
            hasBG_item: !isShowLC,
            'weui-flex__item--sm': isShowLC,
          }"
          :data-index="index"
          :key="index"
        >
          <template v-if="isShowLC">
            <!-- <text class="font12 transItem" :class="{ tsNow: itemIndex == index }">+</text> -->
            <view class="new-energy-box" :class="{ animated: itemIndex == index }"><text class="new-energy-text">新能源</text></view>
          </template>
          <text v-else>{{ item }}</text>
        </view>
      </template>
    </view>

    <view v-if="isShowKBP" id="keyboard" class="keyboard" :class="{ 'keyboard-delay': hasDelay }" :animation="animationData" disable-scroll="true" @touchmove.stop.prevent="preventTouchMove">
      <view class="keyboard-toolbar">
        <view @click.stop="handleReset" class="keyboard-toolbar-item df-ic"> 重置 </view>
        <view @touchstart.stop="hidePanelTouchStart" @touchmove.stop.prevent="hidePanelTouchMove" @touchend.stop="hidePanelTouchEnd" class="keyboard-toolbar-item-split df-ic">
          <view class="keyboard-toolbar-item-split-item"></view>
        </view>
        <view @click.stop="handleFinish" class="keyboard-toolbar-item df-ic"> 完成 </view>
      </view>
      <view class="keyboard-wrapper">
        <view class="keyboard-keyset" v-if="keyBoardTypeP === 0">
          <view v-for="(item, index) in keyset.province" :key="index">
            <view v-if="item.type == 'delete'" @touchstart.stop.prevent="deleteItem" class="keyboard-text df-ic keyboard-text-switch">
              <image
                class="keyboard-delete-img"
                mode="aspectFill"
                src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAEgAAAA2CAYAAABkxd/2AAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAAyhpVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuNS1jMDIxIDc5LjE1NTc3MiwgMjAxNC8wMS8xMy0xOTo0NDowMCAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIDIwMTQgKE1hY2ludG9zaCkiIHhtcE1NOkluc3RhbmNlSUQ9InhtcC5paWQ6MUMxRUE1RkFFQUI2MTFFNkJDNjNFMUM1ODlEQkU2RUYiIHhtcE1NOkRvY3VtZW50SUQ9InhtcC5kaWQ6MUMxRUE1RkJFQUI2MTFFNkJDNjNFMUM1ODlEQkU2RUYiPiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDoyNUE5Mzk5NUVBQjExMUU2QkM2M0UxQzU4OURCRTZFRiIgc3RSZWY6ZG9jdW1lbnRJRD0ieG1wLmRpZDoyNUE5Mzk5NkVBQjExMUU2QkM2M0UxQzU4OURCRTZFRiIvPiA8L3JkZjpEZXNjcmlwdGlvbj4gPC9yZGY6UkRGPiA8L3g6eG1wbWV0YT4gPD94cGFja2V0IGVuZD0iciI/PsqxDmkAAAM+SURBVHja7JsxaBRBFIYniYloEyOYoASxSCuIiNFKcsQqRmOdQsTqiGmCxTU2FgmIvYUGRLAVEVES4WxU1EowWCkKiqKCYKHhoqLv4awcy7zZ2Z15szPL/vBDuLvc7H638/bN2zdC8GscfAn8BPwN/Kdkd8Br4GXwDHhAlKRJ8LMAgGT5A3gO3OcLzBbwlQjApP0UvIcbziD4cYRwEn8C7+0+oR7HcFbBB4n3N+SUeyf/LkO94GF5jEPEZz7LuPnW5cBbwQ+IXwUHPCsBhqJN4Cnwc810cxaTNoPbxECrml8qBCGEReLY51wMgLfI28QAd8q8hebUInF3G7Clf5OA05bTLhb1EdNtxuYLbxBwHkYGJ9GU4lyWi3xRj/xHKrgNijiFgftr6nzWisC5TMB5ETGcRCuKZUkuXdTA2SHi13XFuVlFevQr8C5RDV0rCqhFwHkNHhXVUSFACwSc9+AxUS3lBtTULOpcw8EAf9gyl5n2CegUAedLesXrCA6mCD/ADcu8rOUD0Cz4t+LDWBHcxwQnGSMvJFXS2uIEdFwDZ5xh3p9TjGUKicro8f93cwCalrUa1YBHmAIjlXxmQdLBaXBcQQ355ekPrFsMyAWJA44W0CECzoaccj5kCokLDgloG/ij4g2MQyc85yFZkDjhkIAuEHBmS0rWdJBWGOGQgF4qXjxdckarqxpwwSEB/Uy9cC+QtD8Lkms4SkC9Aa+L8ADn5YJYJQwNbR8HoppiZwIApCvreruCQgzSJnC8xiDdbf5kQHAQxq0y7mKhJIomSWDRZQnrUqPjYamRJ0PmhGS1WJ0IAA43JONyxy+P5Y6iyweEdNXnat60YLbfMaDzDPWg7+CdVSm5clQUm9xXUKKmBtIYAyQXNekmdwxKy9djHxdPNY5y38UoUQ8O34j6weF/6R49j9aA/qluXrCo0SCkocgBWbe/6BK02Buo+oWDBiqTcgQ2ksfYgndMOGrB64ZUN3FmSNcGfFfE0wa8JBjagBPpGsnvg7cHfuUsCcZG8kS6rQi4LJkPLHj3y5iTuRXB52YWfLyUbGbplHjFjIAPCM+bWbohPRIV2g7FoXpDnaHqLZmGinpT718BBgAlGhTLV24q5wAAAABJRU5ErkJggg=="
              ></image>
            </view>
            <view v-else-if="item.type == 'switch1'" @touchstart.stop.prevent="switchKB" class="keyboard-text df-ic keyboard-text-switch" data-kbtype="1">ABC</view>
            <template v-else>
              <view class="keyboard-text-hover">
                <view @touchstart.stop.prevent="handleTouchKeyStart" @touchend.stop="handleTouchKeyEnd" class="keyboard-text df-ic" :data-disabled="false" :data-text="item.label">{{ item.label }}</view>
                <view class="keyboard-text-hover-wrap" v-if="item.label == hoverShow">
                  <image
                    class="keyboard-text-hover-img"
                    src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAALIAAAFICAYAAAD09KSjAAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAAyhpVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuNS1jMDIxIDc5LjE1NTc3MiwgMjAxNC8wMS8xMy0xOTo0NDowMCAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIDIwMTQgKE1hY2ludG9zaCkiIHhtcE1NOkluc3RhbmNlSUQ9InhtcC5paWQ6NTVGRTFDRUNFNTM0MTFFNkFENUI4MTBCODU5NTlGQkUiIHhtcE1NOkRvY3VtZW50SUQ9InhtcC5kaWQ6NTVGRTFDRURFNTM0MTFFNkFENUI4MTBCODU5NTlGQkUiPiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDpGNDIzNjlENUU1MkYxMUU2QUQ1QjgxMEI4NTk1OUZCRSIgc3RSZWY6ZG9jdW1lbnRJRD0ieG1wLmRpZDpGNDIzNjlENkU1MkYxMUU2QUQ1QjgxMEI4NTk1OUZCRSIvPiA8L3JkZjpEZXNjcmlwdGlvbj4gPC9yZGY6UkRGPiA8L3g6eG1wbWV0YT4gPD94cGFja2V0IGVuZD0iciI/PmlesvAAAA4FSURBVHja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"
                  ></image>
                  <view class="keyboard-text-hover-text">{{ item.label }}</view>
                </view>
              </view>
            </template>
          </view>
        </view>

        <view class="keyboard-keyset" v-if="keyBoardTypeP === 1">
          <template v-for="(item, index) in keyset.area">
            <view v-if="item.type == 'delete'" @touchstart.stop.prevent="deleteItem" class="keyboard-text df-ic keyboard-text-switch" :key="index">
              <image
                class="keyboard-delete-img"
                mode="aspectFill"
                src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAEgAAAA2CAYAAABkxd/2AAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAAyhpVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuNS1jMDIxIDc5LjE1NTc3MiwgMjAxNC8wMS8xMy0xOTo0NDowMCAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIDIwMTQgKE1hY2ludG9zaCkiIHhtcE1NOkluc3RhbmNlSUQ9InhtcC5paWQ6MUMxRUE1RkFFQUI2MTFFNkJDNjNFMUM1ODlEQkU2RUYiIHhtcE1NOkRvY3VtZW50SUQ9InhtcC5kaWQ6MUMxRUE1RkJFQUI2MTFFNkJDNjNFMUM1ODlEQkU2RUYiPiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDoyNUE5Mzk5NUVBQjExMUU2QkM2M0UxQzU4OURCRTZFRiIgc3RSZWY6ZG9jdW1lbnRJRD0ieG1wLmRpZDoyNUE5Mzk5NkVBQjExMUU2QkM2M0UxQzU4OURCRTZFRiIvPiA8L3JkZjpEZXNjcmlwdGlvbj4gPC9yZGY6UkRGPiA8L3g6eG1wbWV0YT4gPD94cGFja2V0IGVuZD0iciI/PsqxDmkAAAM+SURBVHja7JsxaBRBFIYniYloEyOYoASxSCuIiNFKcsQqRmOdQsTqiGmCxTU2FgmIvYUGRLAVEVES4WxU1EowWCkKiqKCYKHhoqLv4awcy7zZ2Z15szPL/vBDuLvc7H638/bN2zdC8GscfAn8BPwN/Kdkd8Br4GXwDHhAlKRJ8LMAgGT5A3gO3OcLzBbwlQjApP0UvIcbziD4cYRwEn8C7+0+oR7HcFbBB4n3N+SUeyf/LkO94GF5jEPEZz7LuPnW5cBbwQ+IXwUHPCsBhqJN4Cnwc810cxaTNoPbxECrml8qBCGEReLY51wMgLfI28QAd8q8hebUInF3G7Clf5OA05bTLhb1EdNtxuYLbxBwHkYGJ9GU4lyWi3xRj/xHKrgNijiFgftr6nzWisC5TMB5ETGcRCuKZUkuXdTA2SHi13XFuVlFevQr8C5RDV0rCqhFwHkNHhXVUSFACwSc9+AxUS3lBtTULOpcw8EAf9gyl5n2CegUAedLesXrCA6mCD/ADcu8rOUD0Cz4t+LDWBHcxwQnGSMvJFXS2uIEdFwDZ5xh3p9TjGUKicro8f93cwCalrUa1YBHmAIjlXxmQdLBaXBcQQ355ekPrFsMyAWJA44W0CECzoaccj5kCokLDgloG/ij4g2MQyc85yFZkDjhkIAuEHBmS0rWdJBWGOGQgF4qXjxdckarqxpwwSEB/Uy9cC+QtD8Lkms4SkC9Aa+L8ADn5YJYJQwNbR8HoppiZwIApCvreruCQgzSJnC8xiDdbf5kQHAQxq0y7mKhJIomSWDRZQnrUqPjYamRJ0PmhGS1WJ0IAA43JONyxy+P5Y6iyweEdNXnat60YLbfMaDzDPWg7+CdVSm5clQUm9xXUKKmBtIYAyQXNekmdwxKy9djHxdPNY5y38UoUQ8O34j6weF/6R49j9aA/qluXrCo0SCkocgBWbe/6BK02Buo+oWDBiqTcgQ2ksfYgndMOGrB64ZUN3FmSNcGfFfE0wa8JBjagBPpGsnvg7cHfuUsCcZG8kS6rQi4LJkPLHj3y5iTuRXB52YWfLyUbGbplHjFjIAPCM+bWbohPRIV2g7FoXpDnaHqLZmGinpT718BBgAlGhTLV24q5wAAAABJRU5ErkJggg=="
              ></image>
            </view>
            <view v-else-if="item.type == 'switch2'" @touchstart.stop.prevent="switchKB" class="keyboard-text df-ic keyboard-text-switch" data-kbtype="0" :key="index">地区</view>
            <view class="keyboard-text-hover" :key="index" v-else>
              <view
                @touchstart.stop.prevent="handleTouchKeyStart"
                @touchend.stop="handleTouchKeyEnd"
                class="keyboard-text df-ic"
                :class="{
                  mgl42: item.label == 'A',
                  'keyboard-text--disabled': item.disabled,
                }"
                :data-disabled="item.disabled"
                :data-text="item.label"
                >{{ item.label }}</view
              >
              <view class="keyboard-text-hover-wrap" v-if="item.label == hoverShow">
                <image
                  class="keyboard-text-hover-img"
                  src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAALIAAAFICAYAAAD09KSjAAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAAyhpVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuNS1jMDIxIDc5LjE1NTc3MiwgMjAxNC8wMS8xMy0xOTo0NDowMCAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIDIwMTQgKE1hY2ludG9zaCkiIHhtcE1NOkluc3RhbmNlSUQ9InhtcC5paWQ6NTVGRTFDRUNFNTM0MTFFNkFENUI4MTBCODU5NTlGQkUiIHhtcE1NOkRvY3VtZW50SUQ9InhtcC5kaWQ6NTVGRTFDRURFNTM0MTFFNkFENUI4MTBCODU5NTlGQkUiPiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDpGNDIzNjlENUU1MkYxMUU2QUQ1QjgxMEI4NTk1OUZCRSIgc3RSZWY6ZG9jdW1lbnRJRD0ieG1wLmRpZDpGNDIzNjlENkU1MkYxMUU2QUQ1QjgxMEI4NTk1OUZCRSIvPiA8L3JkZjpEZXNjcmlwdGlvbj4gPC9yZGY6UkRGPiA8L3g6eG1wbWV0YT4gPD94cGFja2V0IGVuZD0iciI/PmlesvAAAA4FSURBVHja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"
                ></image>
                <view class="keyboard-text-hover-text">{{ item.label }}</view>
              </view>
            </view>
          </template>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import Vue from 'vue'
  import keyset from './utils/keyset'

  export default Vue.extend({
    props: {
      scrollTop: {
        type: [String, Number],
        default: 0,
      },
      plate: {
        type: String,
        default: '',
      },
      // 禁止车牌输入
      disabled: {
        type: Boolean,
        default: false,
      },
      // 自动弹出键盘
      popUp: {
        type: Boolean,
        default: false,
      },
    },
    data() {
      return {
        plateArr: ['', '', '', '', '', '', '', ''],
        startY: 0,
        itemIndex: -1,
        kbMoveHeight: 0,
        keyBoardTypeP: 0,
        isShowLC: true,
        isShowKBP: false,
        hasDelay: true,
        isFirstHanle: true,
        hoverShow: '',
        keyset: keyset,
        animationData: {},
        isFirstShow: false,
        disabledKeys: [{ label: 'O', exclude: ['粤', '京', '云'] }, { label: 'I' }],
      }
    },
    watch: {
      plate: {
        deep: true,
        immediate: true,
        handler(newVal) {
          if (this.$common.isNullOrEmpty(newVal)) {
            newVal = ''
          }
          this.setPlateVal(newVal)
        },
      },
    },
    methods: {
      triggerLoadEvent() {
        this.$emit('load')
      },
      async triggerShowEvent() {
        const bottom = await this.getBottom()
        if (this.isFirstShow && bottom === 0) return
        if (!this.isFirstShow) {
          this.isFirstShow = true
        }
        this.$emit('show', {
          bottom,
          scrollTop: this.scrollTop + bottom,
        })
      },
      triggerHideEvent() {
        this.isFirstShow = false
        this.$emit('hide', {
          bottom: 0,
        })
      },
      triggerInputEvent() {
        const plateNo = this.plateArr.join('')
        const disabled = this.plateArr.slice(0, this.plateArr.length - 1).some((item) => item === '')

        this.$emit('input', {
          plateNo,
          disabled,
        })
      },
      async showKeyBoard() {
        const res = await this.$common.queryElementInfoSync('#keyboard', this)
        if (res != null) {
          this.kbMoveHeight = res.height
          this.startAnimation(0)
          this.triggerShowEvent()
        }
      },
      hideKeyBoard() {
        this.startAnimation('100%')
        this.triggerHideEvent()
      },
      clearPlate() {
        this.plateArr = ['', '', '', '', '', '', '', '']
      },
      getBottom() {
        return new Promise(async (resolve) => {
          const res1 = await this.$common.queryElementInfoSync('#keyboard', this)
          const res2 = await this.$common.queryElementInfoSync('#plate', this)
          let bottom = 0
          if (res1 != null && res2 != null) {
            const distance = this.windowScrollHeight - (res2.top + res2.height)
            if (distance <= res1.height) {
              bottom = res1.height - distance + res2.height
            }
          }
          resolve(bottom)
        })
      },
      setDisabledKey() {
        if (this.plateArr.length) {
          this.disabledKeys.forEach((item) => {
            const index = this.keyset.area.findIndex((item2) => item2.label === item.label)
            if (index !== -1) {
              const isDisabled = item.exclude ? !item.exclude.includes(this.plateArr[0]) : true
              if (this.keyset.area[index].disabled !== isDisabled) {
                const keyset = JSON.parse(JSON.stringify(this.keyset))
                keyset.area[index].disabled = isDisabled
                this.keyset = keyset
              }
            }
          })
        }
      },
      setPlateVal(plate) {
        const arr = plate.split('')
        if (arr.length > 8) arr.length = 8
        const arrLength = arr.length

        for (let i = arrLength; i < 8; i++) {
          arr[i] = ''
        }

        this.plateArr = arr
        this.isShowLC = arrLength !== 8

        this.setDisabledKey()

        //自动弹起键盘
        if (this.popUp) {
          if (arrLength > 0 && arrLength < 7) {
            this.triggerLoadEvent()
            this.itemIndex = arrLength
            this.keyBoardTypeP = arrLength > 0 ? 1 : 0
            this.isShowKBP = true
            this.$nextTick(() => {
              this.showKeyBoard()
            })
          } else {
            this.handleFinish()
          }
        }

        this.triggerInputEvent()
      },
      startAnimation(translateY, easeFunc = 'ease') {
        const animation = uni.createAnimation({
          duration: this.hasDelay ? 250 : 0,
          timingFunction: easeFunc,
        })

        animation.translateY(translateY).step()
        this.animationData = animation.export()
      },
      handleClickPlate(e) {
        if (this.disabled) return

        const { index } = e.currentTarget.dataset
        let itemIndex = +index

        // 修正点击框高亮
        if (!(itemIndex === 0 || itemIndex === 1)) {
          const arrStr = this.plateArr.join('')
          if (arrStr.length <= 1) {
            itemIndex = arrStr.length
          }
        }

        this.itemIndex = itemIndex
        this.keyBoardTypeP = itemIndex > 0 ? 1 : 0
        if (!this.isFirstShow) {
          this.triggerLoadEvent()
          this.isShowKBP = true
          this.$nextTick(() => {
            this.showKeyBoard()
          })
        }
      },
      switchKB(e) {
        const { kbtype } = e.target.dataset
        this.keyBoardTypeP = kbtype - 0
      },
      hidePanelTouchStart(e) {
        this.hasDelay = false
        if (e.touches.length !== 1) return
        this.startY = e.touches[0].clientY
      },
      hidePanelTouchMove(e) {
        if (e.touches.length !== 1) return
        const clientY = e.touches[0].clientY
        let last = clientY - this.startY
        if (last < 10) {
          last = 0
          return
        }
        if (last > this.kbMoveHeight) {
          last = this.kbMoveHeight
        }
        this.startAnimation(last)
      },
      hidePanelTouchEnd(e) {
        if (e.changedTouches.length !== 1) return
        const endY = e.changedTouches[0].clientY
        const last = endY - this.startY > this.kbMoveHeight / 2 ? this.kbMoveHeight : 0
        if (last === this.kbMoveHeight) {
          this.itemIndex = -1
          this.triggerHideEvent()
        }
        this.hasDelay = true
        setTimeout(() => {
          this.startAnimation(last, 'linear')
        }, 80)
      },
      handleFinish() {
        this.itemIndex = -1
        this.hideKeyBoard()
      },
      handleReset() {
        const arr = this.plate.split('')
        const arrLength = arr.length
        const isShowLC = arrLength !== 8
        const itemIndex = arrLength >= 7 ? -1 : arrLength
        const isShowKBP = arrLength < 7

        for (let i = arrLength; i < 8; i++) {
          arr[i] = ''
        }

        this.isShowKBP = isShowKBP
        this.itemIndex = itemIndex
        this.plateArr = arr
        this.keyBoardTypeP = itemIndex > 0 ? 1 : 0
        this.isShowLC = isShowLC
        this.triggerInputEvent()

        if (isShowKBP) {
          if (arrLength === 1 && this.plateArr[0] !== '') {
            this.setDisabledKey()
          }
          this.triggerShowEvent()
        } else {
          this.triggerHideEvent()
        }
      },
      deleteItem() {
        const itemIndex = this.itemIndex
        const arr = [...this.plateArr]

        arr[itemIndex] = ''
        this.plateArr = arr
        this.itemIndex = itemIndex === 0 ? 0 : itemIndex - 1
        this.keyBoardTypeP = this.itemIndex > 0 ? 1 : 0
        this.isShowLC = arr[7] === ''
        this.hoverShow = ''
        this.triggerInputEvent()
      },
      getPlate() {
        return this.plateArr.join('')
      },
      handleTouchKeyStart(e) {
        const { disabled, text } = e.currentTarget.dataset
        if (disabled) return
        this.hoverShow = text

        this.$nextTick(() => {
          const arr = this.plateArr.slice(0)
          let itemIndex = this.itemIndex
          if (!(itemIndex > -1 && itemIndex < 8)) {
            this.triggerInputEvent()
            return
          }
          arr[itemIndex] = text
          const isShowKBP = itemIndex < 6
          const isShowLC = arr[7] === ''
          itemIndex = itemIndex >= 6 ? -1 : itemIndex + 1
          this.plateArr = arr
          this.itemIndex = itemIndex

          if (this.itemIndex === 1) {
            this.setDisabledKey()
          }

          const keyBoardTypeP = itemIndex > 0 ? 1 : 0
          if (this.keyBoardTypeP !== keyBoardTypeP) {
            this.keyBoardTypeP = keyBoardTypeP
            this.hoverShow = ''
          }
          this.isShowLC = isShowLC
          this.triggerInputEvent()
          if (!isShowKBP) {
            this.hoverShow = ''
            this.handleFinish()
          }
        })
      },
      handleTouchKeyEnd() {
        this.hoverShow = ''
      },
    },
  })
</script>

<style lang="scss" scoped>
  // $hotel-primary-color: #ac9751;

  .mgl42 {
    margin-left: 42rpx !important;
  }

  .animated {
    animation-duration: 1s;
    animation-fill-mode: both;
  }

  .weui-flex {
    display: flex;
    &.car-plate {
      position: relative;
      z-index: 0;
      .weui-flex__item {
        width: 70rpx;
        height: 80rpx;
        color: #292825;
        font-size: 40rpx;
        font-weight: 600;
        border-radius: 10rpx;
        margin-right: 16rpx;
        position: relative;
        background: #f1efee;
        box-sizing: border-box;
        display: flex;
        flex: 1;
        align-items: center;
        justify-content: center;
        &--sm {
          flex-direction: column;
          color: #999;
        }
        .new-energy-box {
          position: relative;
          padding-top: 10rpx;
          &::before {
            content: '';
            background: url(https://i1.mallcoo.cn/sp_mall/60u3t8a7-824e-4376-8343-ac72dbdcfb6e.png) no-repeat center center / 100% auto;
            width: 36rpx;
            height: 27rpx;
            position: absolute;
            top: 0;
            left: 50%;
            margin-left: -18rpx;
          }
        }
        .new-energy-text {
          display: inline-block;
          vertical-align: bottom;
          font-weight: normal;
          white-space: nowrap;
          font-size: 12px;
          transform: scale(0.75);
        }
        &::after {
          content: '';
          position: absolute;
          top: -1px;
          left: -1px;
          bottom: -1px;
          right: -1px;
          z-index: -1;
          // border: 1px solid #d1d1da;
          // border: 1px solid #a2927a;
          border-radius: 10rpx;
        }
        &:nth-child(3) {
          margin-left: 14rpx;
          position: relative;
          &::before {
            content: '';
            position: absolute;
            left: -20rpx;
            width: 10rpx;
            height: 10rpx;
            background: #f1efee;
            border-radius: 50%;
            top: 50%;
            transform: translateY(-50%);
          }
        }
        &:last-child {
          margin-right: 0;
          // background-color: transparent;
          &::after {
            // border: 1px dashed #d1d1da;
          }
        }
        &.active {
          border-radius: 6rpx;
          // background: #fff;
          &::after {
            top: -2px;
            left: -2px;
            bottom: -2px;
            right: -2px;
            background: #a2927a;
            transition: all 0.25s ease-in-out 0s;
            border: 0;
          }
          &:last-child {
            &::after {
              // border-color: transparent;
              // border-style: none;
            }
          }
        }
      }
    }
  }

  .hasBG {
    // background: #fff !important;
  }

  .hasBG_item::after {
    border-style: solid !important;
  }

  .transItem {
    transition: height 2s linear 1s;
  }

  .tsNow {
    height: 0 !important;
    opacity: 0 !important;
  }

  .keyboard {
    position: fixed;
    left: 0;
    bottom: 0;
    right: 0;
    padding-bottom: var(--safe-bottom);
    text-align: center;
    background: #d4d7de;
    z-index: 900;
    user-select: none;
    transform: translateY(100%);
    &.keyboard-delay {
      transition-duration: 0.25s !important;
      transition-timing-function: ease !important;
    }
    .keyboard-keyset {
      position: relative;
      font-size: 36rpx;
      display: flex;
      flex-wrap: wrap;
    }
    .keyboard-text {
      position: relative;
      width: 64rpx;
      height: 84rpx;
      color: #444;
      background-color: #fff;
      box-shadow: 0 2rpx 0 0 rgba(68, 76, 86, 0.4);
      margin: 0 0 24rpx 10rpx;
      border-radius: 10rpx;
      cursor: pointer;
      &--disabled {
        background-color: rgba(#fff, 0.4) !important;
        color: #a3a6aa !important;
      }
    }
    .keyboard-text-hover {
      position: relative;
    }
    .keyboard-delete-img {
      width: 44rpx;
      height: 32rpx;
    }
  }

  .keyboard-toolbar {
    height: 64rpx;
    background: #d4d7de;
    padding: 0 32rpx;
    display: flex;
    justify-content: space-between;
    border-bottom: 2rpx solid #c5c9d0;
    box-sizing: border-box;
    position: relative;
    .keyboard-toolbar-item {
      font-size: 28rpx;
      color: #444c56;
    }
  }

  .keyboard-toolbar-item-split {
    width: 78rpx;
    height: 64rpx;
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
  }

  .keyboard-toolbar-item-split-item {
    width: 78rpx;
    height: 8rpx;
    background-color: #c1c6cd;
    border-radius: 4rpx;
  }

  .keyboard-wrapper {
    padding-top: 20rpx;
  }

  .keyboard-text-switch {
    width: 102rpx !important;
    height: 84rpx !important;
    background-color: #b1b8c8 !important;
    font-size: 28rpx;
  }

  .keyboard-text-hover-wrap {
    position: absolute;
    top: -110rpx;
    left: -20rpx;
  }

  .keyboard-text-hover-img {
    position: relative;
    width: 120rpx;
    height: 200rpx;
    z-index: 900;
  }

  .keyboard-text-hover-text {
    position: absolute;
    top: 30rpx;
    left: 50%;
    transform: translateX(-50%);
    z-index: 901;
    font-size: 40rpx;
  }
</style>
