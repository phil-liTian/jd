<template>
  <div class="headcom">headcom</div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref } from 'vue'
import { useStore } from 'vuex'

export default defineComponent({
  name: 'headcom',
  components: {},
  setup() {},
})
</script>

<style lang="scss" scoped>
.headcom {
  width: 100%;
  height: 60px;
  background: #fff;
  position: fixed;
  top: 0;
  left: 0;
  z-index: 2;
  box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
}
</style>
