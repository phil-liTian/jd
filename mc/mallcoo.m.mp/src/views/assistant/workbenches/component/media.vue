<template>
  <div class="media_main">
    <div v-if="message.messageContent.mentionedType == 1">
      <el-image style="width: 100px; height: 100px" :src="message.ui.content" :preview-src-list="[message.ui.content]"> </el-image>
    </div>
    <div v-if="message.messageContent.mentionedType == 2"><video :src="message.ui.content"></video></div>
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
<style lang="scss" scoped></style>
