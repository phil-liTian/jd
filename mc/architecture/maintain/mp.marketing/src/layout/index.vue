<template>
  <LayComponent :menuidentify="menuidentify">
    <app-main />
  </LayComponent>
</template>
<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    LayComponent,
  },
  setup() {
    return { menuidentify: '/a/marketing/' }
  },
})
</script>

<style lang="scss" scoped></style>
