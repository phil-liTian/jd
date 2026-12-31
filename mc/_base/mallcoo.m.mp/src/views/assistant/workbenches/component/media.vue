<template>
  <div class="media_main">
    <div v-if="message.messageContent.mentionedType != 2 && message.ui.content.startsWith('https://i1')">
      <el-image style="width: 100px; height: 100px" :src="message.ui.content" :preview-src-list="[message.ui.content]"> </el-image>
    </div>
    <div v-if="message.messageContent.mentionedType == 2 || message.ui.content.startsWith('https://v1')">
      <video controls class="video" :src="message.ui.content"></video>
    </div>
  </div>
</template>
<script>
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
  methods: {},
}
</script>
<style lang="scss" scoped>
.video {
  width: 200px;
}
</style>
