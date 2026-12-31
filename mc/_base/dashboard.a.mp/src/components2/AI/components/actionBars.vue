<template>
  <div class="action-bars">
    <el-tooltip class="item" effect="dark" content="复制" placement="top-start">
      <i class="iconfont iconfuzhi" @click.stop.prevent="copy"></i>
    </el-tooltip>
    <el-tooltip class="item" effect="dark" content="重新生成" placement="top-start">
      <i class="iconfont iconshuaxin3" @click="reset"></i>
    </el-tooltip>
    <div v-if="aiContentList.length > 1" style="display: flex;align-items: center;">
      <i class="iconfont iconjiantou-copy" :class="{ unclick: aiContentIndex == 0 }" style="margin-right: 0;" @click="prev"></i>
      <span>{{ aiContentIndex + 1 }} / {{ aiContentList.length }}</span>
      <i class="iconfont iconarrow-right-copy" :class="{ unclick: aiContentIndex == aiContentList.length - 1 }" @click="next"></i>
    </div>

    <span class="split-line"></span>

    <el-tooltip class="item" effect="dark" content="点赞" placement="top-start">
      <i class="iconfont " :class="voteStatus == 'Like' ? 'iconyizan' : 'iconzan'" @click="setVote('Like')"></i>
    </el-tooltip>
    <el-tooltip class="item" effect="dark" content="点踩" placement="top-start">
      <i class="iconfont " :class="voteStatus == 'Dislike' ? 'iconyicai' : 'iconcai'" @click="setVote('Dislike')"></i>
    </el-tooltip>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { postReportVote } from '../aiapi'

export default {
  name: 'actionBars',
  props: ['aiContentList', 'aiContentIndex'],
  data() {
    return {
      voteStatus: '',
    }
  },
  created() {
    this.init()
  },
  computed: {
    ...mapState({
      projectID: state => state.projectID,
    }),
  },
  methods: {
    init() {
      this.voteStatus = this.aiContentList[this.aiContentIndex].status
    },
    async copy(e) {
      e.stopPropagation()
      try {
        await navigator.clipboard.writeText(this.aiContentList[this.aiContentIndex].content)
        this.$message.success('已复制到剪切板')
      } catch (err) {
        console.error('复制失败:', err)
        this.$message.error('复制失败')
      }
    },
    reset() {
      this.$emit('action-change', { type: 'reset' })
    },
    prev() {
      if (this.aiContentIndex > 0) {
        this.$emit('action-change', { type: 'pager', index: this.aiContentIndex - 1 })
      }
    },
    next() {
      if (this.aiContentIndex < this.aiContentList.length - 1) {
        this.$emit('action-change', { type: 'pager', index: this.aiContentIndex + 1 })
      }
    },
    setVote(item) {
      this.voteStatus = item
      const req = {
        reportID: this.aiContentList[this.aiContentIndex].reportid,
        status: item,
      }
      postReportVote(req, this.projectID, this.postReportVoteResponse)
    },
    postReportVoteResponse({ req }) {
      this.$message.success(req.status == 'Like' ? '点赞成功' : '点踩成功')
      this.$emit('action-change', { type: 'vote', index: this.aiContentIndex, status: req.status })
    },
  },
}
</script>

<style lang="scss" scoped>
.action-bars {
  margin-top: 10px;
  display: flex;
  align-items: center;
  i {
    @include sec_color($sec-light);
    margin-right: 10px;
    cursor: pointer;
    &.unclick {
      color: #c0c4cc;
    }
  }
  .split-line {
    display: inline-block;
    width: 1px;
    height: 12px;
    @include theme_border_color($theme-border-light);
    border-top: none !important;
    border-bottom: none !important;
    border-right: none !important;
    margin-right: 10px;
  }
}
</style>
