<template>
  <div>
    <div v-html="text || ui.content"></div>
    <div class="text_loading" v-if="!text && !ui.content">
      <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" />
    </div>
  </div>
</template>
<script>
export default {
  props: {
    text: String,
    ui: {
      type: Object,
      default() {
        return {
          content: "",
        }
      },
    },
  },
  data() {
    return {}
  },
  methods: {},
}
</script>
<style lang="scss">
.text_loading {
  width: 20px;
  height: 20px;
}

.text_loading img {
  width: 100%;
  height: 100%;
}
</style>
