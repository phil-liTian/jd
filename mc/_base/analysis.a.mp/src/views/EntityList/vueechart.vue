<template>
  <div class="item">
    <div :ref="'echart'" style="width: 100%; height: 100%;"></div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
export default {
  props: ['option'],
  data() {
    return {
      allColor: {
        lan: ['#3AA0FF', '#45BB44', '#FACC15', '#FF6054', '#3DC2C2', '#FF8500', '#8543E0', '#5B8EE6', '#9ADE62', '#D141D9', '#3D3FCD', '#A080E6', '#DDDDDD'],
        cheng: ['#FF8500', '#81A650', '#F78CB2', '#505BDA', '#C36DCC', '#F1655A', '#76A7F5', '#53C4E8', '#A998CA', '#EDC160', '#8FCAD6', '#85CF37', '#DDDDDD'],
      },
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
    }),
  },
  methods: {
    drawChart() {
      this.myChart = this.$echarts.init(this.$refs['echart'])

      let mainColor = this.basicInfo.project.mainColor
      if (mainColor == 0) {
        this.option.color = this.allColor.lan
      } else if (mainColor == 1) {
        this.option.color = this.allColor.cheng
      }
      this.myChart.setOption(this.option)
    },
  },
  mounted() {
    this.drawChart()
  },
}
</script>

<style lang="scss" scoped>
.item {
  width: 100%;
  height: 100%;
}
</style>
