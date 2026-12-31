<!--
 * @Author: phil
 * @Date: 2025-05-08 17:14:26
-->
<template>
  <LayComponent :menuidentify="menuidentify">
    <app-main />
  </LayComponent>
</template>
<script>
import { defineComponent, onMounted, ref, getCurrentInstance } from 'vue'
import { AppMain } from './components'
// import { LayComponent } from 'mp.menu/index'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    // LayComponent
  },
  setup() {
    const instance = getCurrentInstance()
    // window.setCurrentInstance(instance)

    console.log('instance', instance);
    

    onMounted(()=> {
    })

    return { menuidentify: '/a/marketing/' }
  },
})
</script>

<style lang="scss" scoped></style>
