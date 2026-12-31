<template>
  <li v-if="isShowCopyLinkIcon" class="shortUrl">
    <div class="urlbg"></div>
    <el-button class="item" size="small" @click="generateShortUrl">
      <!-- <i class="el-icon-link"></i> -->
      <span>复制链接</span>
    </el-button>
  </li>
</template>
<script>
import { generateShortUrl } from '@/api/common.js'
export default {
  name: 'shorturl',
  data() {
    return {
      news: null,
    }
  },
  computed: {
    isShowCopyLinkIcon() {
      let hash = this.$route.hash
      return hash && hash.length > 20
    },
  },
  created() {},
  methods: {
    async generateShortUrl() {
      let res = await generateShortUrl()
      await this.$copyText(res.data)
      this.$message.success('页面链接已复制到剪切板')
    },
  },
}
</script>
<style lang="scss" scoped>
.shortUrl {
  position: relative;
  padding: 4px 8px 4px 6px;
  cursor: pointer;
  .urlbg {
    width: 100%;
    height: 100%;
    // @include high_bg1($highcolor-cheng);
    opacity: 0.2;
    position: absolute;
    left: 0;
    top: 0;
    z-index: -1;
    border-radius: 20px;
  }
}
.item {
  display: flex;
  align-items: center;
  .el-icon-link {
    font-size: 16px;
    margin-right: 2px;
    @include high_color1($highcolor-cheng);
  }
  span {
    // @include high_color1($highcolor-cheng);
    // font-size: 14px;
    word-break: keep-all;
  }
}
</style>
