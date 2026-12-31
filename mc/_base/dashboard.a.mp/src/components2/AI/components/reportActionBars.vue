<template>
  <div class="action-bars">
    <el-button type="text" @click="setInput('润色')">润色</el-button>
    <el-button type="text" @click="setInput('扩写')">扩写</el-button>
    <el-button type="text" @click="setInput('缩写')">缩写</el-button>

    <span class="split-line"></span>

    <el-tooltip class="item" effect="dark" content="点赞" placement="top-start">
      <i class="iconfont " :class="voteStatus == 'Like' ? 'iconyizan' : 'iconzan'" @click="setVote('Like')"></i>
    </el-tooltip>
    <el-tooltip class="item" effect="dark" content="点踩" placement="top-start">
      <i class="iconfont " :class="voteStatus == 'Dislike' ? 'iconyicai' : 'iconcai'" @click="setVote('Dislike')"></i>
    </el-tooltip>
    <el-tooltip class="item" effect="dark" content="复制" placement="top-start">
      <i class="iconfont iconfuzhi" @click.stop.prevent="copy"></i>
    </el-tooltip>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { postReportVote } from '../aiapi'

export default {
  name: 'reportactionBars',
  props: ['propItem'],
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
      this.voteStatus = this.propItem.status
    },
    setVote(item) {
      this.voteStatus = item
      const req = {
        reportID: this.propItem.reportid,
        status: item,
      }
      postReportVote(req, this.projectID, this.postReportVoteResponse)
    },
    setInput(val) {
      this.$emit('action-change', { type: 'input', value: val })
    },
    postReportVoteResponse({ req }) {
      this.$message.success(req.status == 'Like' ? '点赞成功' : '点踩成功')
      this.$emit('action-change', { type: 'vote', status: req.status })
    },
    async copy(e) {
      e.stopPropagation()
      try {
        await navigator.clipboard.writeText(this.propItem.content)
        this.$message.success('已复制到剪切板')
      } catch (err) {
        console.error('复制失败:', err)
        this.$message.error('复制失败')
      }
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
    color: #606266;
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
    background: #f0f0f0;
    margin-left: 10px;
    margin-right: 10px;
  }
}
</style>
