<template>
  <div class="leftnav">
    <div class="logo">运营平台</div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref } from 'vue'
import { useStore } from 'vuex'

export default defineComponent({
  name: 'leftnav',
  components: {},
  setup() {},
})
</script>

<style lang="scss" scoped>
.leftnav {
  width: 230px;
  height: 100%;
  position: fixed;
  left: 0;
  top: 0;
  z-index: 3;
  box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
  .logo{
    width: 100%;
    height: 60px;
    line-height: 60px;
    color: #fff;
    background: #409eff;
    font-size: 28px;
    text-align: center;

  }
}
</style>
