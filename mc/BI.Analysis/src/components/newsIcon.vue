<template>
  <li v-if="showicon && news && news.isShow">
    <span>
      <el-tooltip class="item" content="公告" placement="bottom">
        <div v-if="news && news.detailUrl" class="newsicon">
          <a :href="news.detailUrl" target="_blank"> <i class="el-icon-bell"/></a>
          <i v-if="news && news.isShow && news.detailUrl" class="dot"></i>
        </div>
      </el-tooltip>
    </span>
  </li>
</template>
<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
export default {
  name: 'newsicon',
  data() {
    return {
      mpnewslistUrl: BI_config.mpmanage + '/News/IndexList',
      showicon: false,
    }
  },
  created() {
    this.showicon = this.$EnvIsMallcoo
  },
  methods: {},
  computed: {
    ...mapState({
      news: state => state.news,
    }),
  },
}
</script>
<style lang="scss" scoped>
.newsicon {
  align-items: center;
  display: flex;
  font-size: 18px;
  .el-icon-bell {
    color: #525355;
  }
  .dot {
    position: absolute;
    margin-left: 13px;
    top: 20px;
    width: 4px;
    height: 4px;
    border-radius: 100%;
    background: red;
  }
}
</style>
