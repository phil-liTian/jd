<template>
  <el-menu-item
    class="el-item-swl"
    :key="ckey"
    :index="index"
    :data-title="item.name"
    :data-url="item.url"
    :data-target="item.target"
  >
    <a :href="linkHandle(item.url)" :target="TargetOption[item.target]">
      {{ item.name }}
    </a>
  </el-menu-item>
</template>
<script>
import { TargetOption, linkHandle } from '../../../utils/index.js'
export default {
  name: 'LayoutIndex',
  props: {
    item: {
      type: Object,
      default: () => ({}),
    },
    index: {
      type: String,
      default: '',
    },
    ckey: {
      type: String,
      default: '',
    },
  },
  data() {
    return {
      TargetOption,
    }
  },
  methods: { linkHandle },
}
</script>