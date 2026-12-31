<template>
  <div class="home segmentDetail">
    <div class="home-top dis_flex" :style="{ width: '100%' }">
      <h2>分群详情</h2>
    </div>
    <div class="page-main" v-if="detailInfo">
      <highValue :detailInfo="detailInfo" />
      <updateTrend :detailInfo="detailInfo" />
      <updateDetail :detailInfo="detailInfo" />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getCdpSegmentDetail, postCdpSegmentMirrorList } from '@/api/cdpapi'
import highValue from './highValue.vue'
import updateTrend from './updateTrend.vue'
import updateDetail from './updateDetail.vue'

export default {
  name: 'detail',
  data() {
    return {
      id: '',
      detailInfo: '',
    }
  },
  components: { highValue, updateTrend, updateDetail },
  computed: {
    ...mapState({}),
  },
  async created() {
    await this.init()
  },
  methods: {
    async init() {
      this.id = this.$route.params.bookmarkId
      let response = await getCdpSegmentDetail(this.id)
      this.detailInfo = response.data
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.home {
  height: 100%;
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  overflow: auto;
  .page-main {
    background: #fff;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
  }
}
</style>
