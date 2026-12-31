<template>
  <div>
    <div class="guide-main">
      <div class="guide-inner">
        <div class="guide-section" @click="toggleRight">
          <div class="title" :class="{ active: showRight }">一、正确示范<span class="arrow-r"></span></div>
          <img v-if="showRight" src="https://i1.mallcoo.cn/sp_mall/7and99bd-cb7d-45a0-80d3-9e4b868f8647.png" alt="" style="width: 100%" />
        </div>
        <div class="guide-section" @click="toggleError">
          <div class="title" :class="{ active: showError }">二、错误示范<span class="arrow-r"></span></div>
          <img v-if="showError" src="https://i1.mallcoo.cn/sp_mall/7fo96dce-fc68-416d-aef2-1334c9778186.png" alt="" style="width: 100%" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {
      showRight: false,
      showError: false,
    }
  },
  created() {
    const { showRight, showError } = this.$route.query
    if (showRight) {
      this.showRight = true
    }
    if (showError) {
      this.showError = true
    }
  },
  methods: {
    toggleRight() {
      this.showRight = !this.showRight
    },
    toggleError() {
      this.showError = !this.showError
    },
  },
}
</script>

<style lang="scss" scoped>
body {
  background-color: #edeff7;
}

.guide-main {
  padding: 10px 16px 20px;
  .guide-inner {
    border-radius: 12px;
    overflow: hidden;
    background: #fffbfb;
    position: relative;
    &::before {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      width: 343px;
      height: 50px;
      background-image: url(https://i1.mallcoo.cn/sp_mall/70n99d0f-7fa4-4e30-a131-f957ba132017.png);
      background-repeat: no-repeat;
      background-size: cover;
      z-index: -1;
    }
    .guide-section {
      .title {
        display: flex;
        align-items: center;
        padding: 13px 18px 10px;
        font-size: 16px;
        color: #333;
        font-weight: 600;
        .arrow-r {
          display: inline-block;
          vertical-align: top;
          margin-left: 7px;
          margin-bottom: 6px;
          @include arrow('bottom', #000, 8px, 8px);
        }
        &.active {
          .arrow-r {
            transform: rotate(-45deg);
            margin-bottom: -2px;
          }
        }
      }
    }
  }
}
</style>
