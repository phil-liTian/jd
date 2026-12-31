<template>
  <div class="mc_message_main">
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1007"> <activity :message="message"></activity> </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1006"> <shop :message="message"></shop> </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1004"> <parking :message="message"></parking> </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1011"> <chat-recommend :message="message"></chat-recommend> </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1008"> <public-serve :message="message"></public-serve> </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1009"> <common-problem :message="message"></common-problem> </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1005"> <chat-nav :message="message" :ui="message.ui"></chat-nav> </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1001"> <chat-transfer :message="message" :ui="message.ui"></chat-transfer> </template>
    <template v-if="message.ui.type === 'mc' && (message.ui.mcType == 1002 || message.ui.mcType == 1000)">
      <chat-service :message="message" :ui="message.ui"></chat-service>
    </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1003">
      <point :message="message" :ui="message.ui"></point>
    </template>
    <template v-if="message.ui.type === 'mc' && message.ui.mcType == 1300">
      <media :message="message"></media>
    </template>
    <template v-if="message.ui.type == 'mc' && message.ui.mcType == 1010">
      <div>[欢迎语卡片]</div>
    </template>
    <template v-if="message.ui.type == 'mc' && message.ui.mcType == 1012">
      <div>[工单卡片]</div>
    </template>
  </div>
</template>
<script>
import activity from "./activity.vue"
import shop from "./shop.vue"
import parking from "./parking.vue"
import chatRecommend from "./chat-recommend.vue"
import publicServe from "./public.vue"
import commonProblem from "./commonProblem.vue"
import chatNav from "./nav.vue"
import chatTransfer from "./chatTransfer.vue"
import chatService from "./chatService.vue"
import media from "./media.vue"
import point from "./point.vue"
// import welcome from "./welcomeMessage.vue"
export default {
  props: {
    message: {
      type: Object,
      default: () => {},
    },
  },
  data() {
    return {}
  },
  components: {
    chatRecommend,
    commonProblem,
    parking,
    shop,
    activity,
    publicServe,
    chatNav,
    chatTransfer,
    chatService,
    media,
    point,
    // welcome,
  },
}
</script>
<style lang="scss" scoped>
.mc_message_main {
  max-width: 352px;
}
</style>
