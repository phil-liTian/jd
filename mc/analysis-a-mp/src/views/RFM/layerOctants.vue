<template>
  <div class="layered-octants" v-if="showTaleData && showTaleData.length">
    <el-table :data="showTaleData" border style="width: 667px;">
      <el-table-column label="分层名称" :resizable="false" width="215">
        <template slot-scope="scope">
          <el-input v-model="scope.row.name" size="small" style="width: 190px;margin: 5px 0;" />
        </template>
      </el-table-column>
      <el-table-column prop="R" label="R" align="center" :resizable="false" width="150" />
      <el-table-column prop="F" label="F" align="center" :resizable="false" width="150" />
      <el-table-column prop="M" label="M" align="center" :resizable="false" width="150" />
    </el-table>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['propRule'],
  data() {
    return {
      rfmList: [],
      showTaleData: [],
      rfmObj: {
        '0': '低',
        '1': '高',
      },
    }
  },

  methods: {
    init() {
      this.showTaleData = this.propRule.octants.map(x => {
        const arr = x.position.split('')
        return {
          ...x,
          R: this.rfmObj[arr[0]],
          F: this.rfmObj[arr[1]],
          M: this.rfmObj[arr[2]],
        }
      })
    },
    exportOctants() {
      const param = this.showTaleData.map(x => {
        return {
          name: x.name,
          position: x.position,
        }
      })
      return param
    },
  },
  async created() {
    this.init()
  },
}
</script>

<style lang="scss" scoped>
.layered-octants {
}
</style>
