<template>
  <div class="tools_main">
    <div class="tools_ui">
      <div class="tools_li" v-for="(item, index) in pluginList" :key="index">
        <div class="tools_li_left"><img :src="formatImgUrl(item.logo)" alt="" /> {{ item.pageName }}</div>
        <Icon name="arrow" />
      </div>
    </div>
  </div>
</template>

<script>
import { Icon } from "vant"
import { getKfPluginList } from "@/api/assistant"
export default {
  components: { Icon },
  data() {
    return {
      pluginList: [],
    }
  },
  computed: {},
  watch: {},
  methods: {
    async getKfPluginList() {
      let data = {
        mallId: this.$route.query.mallId,
      }
      let { d, e, m } = await getKfPluginList(data)
      if (d && m == 1 && d.bizCode == 1) {
        this.pluginList = d.data
      }
    },
  },
  created() {
    this.getKfPluginList()
  },
  mounted() {},
  beforeCreate() {},
  beforeMount() {},
  beforeUpdate() {},
  updated() {},
  beforeDestroy() {},
  destroyed() {},
  activated() {},
}
</script>
<style lang="scss" scoped>
.tools_main {
  padding: 12px 16px;
  .tools_ui {
    .tools_li {
      background: #ffffff;
      box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
      border-radius: 8px;
      padding: 20px 16px;
      display: flex;
      font-family: PingFangSC-Regular;
      margin-bottom: 10px;
      font-size: 16px;
      color: #333333;
      font-weight: 400;
      align-items: center;
      justify-content: space-between;
      .tools_li_left {
        display: flex;
        align-items: center;
        img {
          width: 20px;
          height: 20px;
          margin-right: 10px;
        }
      }
    }
  }
}
</style>
