<template>
  <div>
    <div class="guide-main">
      <div class="guide-inner">
        <div>1、请使用消费清单、结账单圈店，勿使用外卖单、签购单、翻拍屏幕照片、手写票据等异常票据圈店；</div>
        <div>2、请使用商场名称、商户名称、消费时间、消费金额特征清晰的票据圈店，勿使用多张票据同时拍照圈店；</div>
        <div>3、建议拍照姿势，票面平行于手机；</div>
        <div>4、若票据不清晰或要素缺失，请协调商户更换票据后另行圈店；</div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {}
  },
  created() {},
  methods: {},
}
</script>

<style lang="scss" scoped>
body {
  background-color: #edeff7;
}

.guide-main {
  padding: 10px 16px 20px;
  .guide-inner {
    padding: 10px 16px 20px;
    border-radius: 12px;
    overflow: hidden;
    background: #fffbfb;
    position: relative;
    font-size: 14px;
    color: #444;
    font-weight: 400;
    line-height: 1.6;
    word-break: break-all;
  }
}
</style>
