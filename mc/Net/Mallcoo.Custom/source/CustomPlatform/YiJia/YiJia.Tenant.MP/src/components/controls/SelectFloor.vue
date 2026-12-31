<template>
  <el-select
    :value="selectedFloor"
    @change="emitChange($event)"
    filterable
    clearable
    placeholder="请选择"
  >
    <el-option
      v-for="item in options"
      :key="item.Key"
      :label="item.Value"
      :value="item.Key+'_'+item.Value"
    ></el-option>
  </el-select>
</template>

<script>
export default {
  name: 'selectFloor',
  model: {
    prop: 'selected',
    event: 'change',
  },
  props: {
    selected: {},
  },
  data() {
    return {
      options: [],
      value: '',
      selectedFloor: '',
    }
  },
  mounted() {
    this.loadFloors()
  },
  methods: {
    async loadFloors() {
      this.selectedFloor = ''
      if (this.selected.Floors && this.selected.Floors.length > 0) {
        this.options = this.selected.Floors
      }
    },
    emitChange(value) {
      let floor = value.split('_')
      if (floor.length != 2) {
        floor[1] = ''
      }
      this.$emit('change', Object.assign({}, this.selected, { FloorName: floor[1], FloorID: floor[0] }))
      this.selectedFloor = value
    },
  },
  watch: {
    selected: {
      handler: function(val, olVal) {
        console.log('inner', this.selected)
        if (val.MallID && val.MallID != olVal.MallID) {
          this.loadFloors()
        }
      },
      deep: true,
    },
  },
}
</script>
