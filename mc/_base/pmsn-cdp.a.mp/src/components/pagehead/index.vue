<template>
  <div class="mg-tit-bar">
    <h1>{{ name }}</h1>
    <span
      v-if="link"
      class="text-btn"
      @click="link == -1 ? $router.go(link) : $router.push(link)"
    >
      <i class="el-icon-back" />
      <span>{{ linkName }}</span>
    </span>
  </div>
</template>

<script>
export default {
  name: "PageHead",
  props: {
    name: {
      default: "页面标题",
      type: String,
    },
    link: {
      type: [String, Number],
    },
    linkName: {
      type: String,
      default: "返回上一级",
    },
  },
};
</script>

<style lang="scss" scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0px 20px;
  border-bottom: 1px solid #e4e7ed;
  background-color: #fff;
  h1 {
    margin: 0px;
    font-size: 18px;
    color: #303133;
  }
  .text-btn {
    font-size: 16px;
    color: #409eff;
    cursor: pointer;
    i {
      font-size: 18px;
      margin-right: 3px;
    }
  }
}
</style>
