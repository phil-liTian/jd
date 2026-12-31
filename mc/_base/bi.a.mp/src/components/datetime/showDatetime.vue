<template>
  <div class="datatimebox">
    <template #reference>
      <el-button class="el-pop-btn" link>
        {{ showdata }}
      </el-button>
    </template>
  </div>
</template>
<script>
import datejs from './datetimejs.js'

export default {
  props: ['proptimeidx', 'propDate'],
  data() {
    return {
      showdata: '',
      currenttime: '',
    }
  },
  created() {
    this.init()
  },
  methods: {
    init() {
      const _this = this
      if (this.proptimeidx >= 0) {
        const copy = JSON.parse(JSON.stringify(this.propDate))
        this.currenttime = copy[this.proptimeidx]
        this.showdata = datejs.getshowdata(this, this.currenttime, 'nofrom')
      }
    },
  },
}
</script>
