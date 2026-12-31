<template>
  <div>
    <h1>商场测试页2</h1>
    <el-button @click="fn">go运营</el-button>
  </div>
</template>

<script>
export default {
  data() {
    return {}
  },
  methods: {
    fn() {
      this.$router.push({ name: 'testlist' })
    },
  },
}
</script>

<style></style>
