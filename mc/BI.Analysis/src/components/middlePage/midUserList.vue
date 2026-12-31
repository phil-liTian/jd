<!--
 * ims 跳转用户列表 过渡页
-->
<template>
  <div></div>
</template>
<script>
import BI_config from '@/utils/config'
import { dashboardSearch } from '@/api/bi'
export default {
  data() {
    return {}
  },
  created() {
    this.init()
  },
  methods: {
    async init() {
      const { bookmarkID, actor } = this.$route.query
      const actorObj = {
        user: '用户',
        shop: '店铺',
      }
      let query = {}
      const loading = this.$loading({
        lock: true,
        text: '',
        spinner: 'el-icon-loading',
        background: 'rgba(0, 0, 0, 0.7)',
      })
      let res = await dashboardSearch({ id: bookmarkID })
      if (res.data.rows[0][`${actor}_count`] === 0) {
        this.$message(`该分群下暂无${actorObj[actor]}`)
        loading.close()
        return
      }
      query.actor = actor
      query.uniqueID = res.data.uniqueID
      query.segmentName = ''
      let urlquery = this.$commonJs.setUrl(query)
      this.$router.replace({
        path: `${BI_config.analysisProxy}/segment/entityList/${this.$route.params.projectID}/${query.actor}`,
        hash: urlquery,
      })
      loading.close()
    },
  },
}
</script>
