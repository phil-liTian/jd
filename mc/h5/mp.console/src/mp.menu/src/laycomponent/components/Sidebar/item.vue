<template>
  <div>
    <el-menu-item
      class="ec-item-bswl"
      :key="ckey"
      :index="index"
      :route="item"
      :data-title="item.name"
      :data-url="item.url"
      :data-target="item.target"
      v-on="$listeners"
    >
      {{ item.name }}
    </el-menu-item>
  </div>
</template>
<script>
export default {
  name: 'LayoutItem',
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
}
</script>