<template>
  <div class="li_type li_type7">
    <send-btn :url="`${ui.domain}a/map/${ui.mallId}/shop/p0#p=p1&mode=shop&fid=${ui.mcObj.shop.floorId}&searchType=3&searchVal=${ui.mcObj.shop.merchantId}`" />
    <div class="top">
      <div class="left_logo">
        <img :src="formatImgUrl(ui.mcObj.shop.logo)" />
      </div>
      <div class="center">
        <div class="shop_name">{{ ui.mcObj.shop.merchantName }}</div>
        <div class="shop_adress">{{ ui.mcObj.shop.buildingNo }} {{ ui.mcObj.shop.floor }} {{ ui.mcObj.shop.doorNo }}</div>
      </div>
      <div class="right">
        <!-- 到这去
        <img src="https://i1.mallcoo.cn/sp_mall/7ck5h6dd-52aa-468f-b81e-4f1731279d46.png" /> -->
      </div>
    </div>
    <div class="li_text">
      <!-- 使用导入的chat-text组件 -->
      <chat-text :ui="ui" :message="message"></chat-text>
    </div>
    <div class="nav_btn" :class="{ btnactive: isActive }" @mousedown="activateButton" @mouseup="deactivateButton" @mouseleave="deactivateButton">
      <div class="iconfont icona-023_tubiao_daohang"></div>
      去导航
    </div>
  </div>
</template>

<script>
import sendBtn from "./send-btn.vue"
export default {
  name: "ChatNavigation",
  props: {
    ui: {
      type: Object,
      required: true,
    },
    message: {
      type: Object,
      required: true,
    },
  },
  data() {
    return {
      isActive: false,
    }
  },
  methods: {
    gotoPage() {
      // 构建URL，模拟微信小程序的data-url属性
      const url = `${this.ui.domain}a/map/${this.ui.mallId}/shop/p0#p=p1&mode=shop&fid=${this.ui.mcObj.shop.floorId}&searchType=3&searchVal=${this.ui.mcObj.shop.merchantId}`
      // 在Vue中可以使用路由导航或窗口打开URL
      // 这里使用window.location.href模拟导航行为
      // 实际使用时可能需要根据项目路由配置调整
      window.location.href = url
    },
    activateButton() {
      this.isActive = true
    },
    deactivateButton() {
      this.isActive = false
    },
  },
  components: {
    // 需要导入chat-text组件
    "chat-text": () => import("./chat-text.vue"),
    sendBtn,
  },
}
</script>

<style lang="scss" scoped>
.li_type {
  position: relative;
  background-color: #fff;
  border-radius: 8px;
  padding: 16px;
  margin-bottom: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.li_type7 {
  display: flex;
  flex-direction: column;
}

.top {
  display: flex;
  align-items: center;
  margin-bottom: 12px;
}

.left_logo {
  width: 60px;
  height: 60px;
  margin-right: 12px;
  border-radius: 4px;
  overflow: hidden;
}

.left_logo img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.center {
  flex: 1;
}

.shop_name {
  font-size: 16px;
  font-weight: bold;
  color: #333;
  margin-bottom: 4px;
}

.shop_adress {
  font-size: 12px;
  color: #999;
}

.right {
  margin-left: 12px;
}

.li_text {
  margin-bottom: 12px;
}

.nav_btn {
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #1989fa;
  color: white;
  padding: 8px 0;
  border-radius: 4px;
  font-size: 14px;
  cursor: pointer;
}

.nav_btn .iconfont {
  margin-right: 4px;
}

.btnactive {
  opacity: 0.8;
}
.li_type7 {
  background: var(--chat-block-bg2);
  padding: 16px;
  border-radius: 16px;
  width: 351px;
  // width: 100%;

  .nav_btn {
    width: 100%;
    height: 40px;
    background: #ffffff;
    box-shadow: 0 1px 4px 0 rgba(181, 114, 4, 0.08);
    border-radius: 20px;
    font-family: PingFangSC-Medium;
    font-size: 15px;
    color: var(--main-color);
    font-weight: 500;
    display: flex;
    align-items: center;
    justify-content: center;
    margin-top: 12px;

    .iconfont {
      margin-right: 7px;
    }
  }
}
</style>
