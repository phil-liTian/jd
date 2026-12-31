<template>
  <el-select
    :value="selectedmall"
    @change="emitChange($event)"
    filterable
    clearable
    placeholder="请选择"
  >
    <el-option
      v-for="item in options"
      :key="item.value"
      :label="'('+item.MallID+')'+item.MallName"
      :value="item.MallID+'_'+item.MallName"
    ></el-option>
  </el-select>
</template>

<script>
import { mallList } from '@/api/mall'
export default {
  name: "selectMall",
  model: {
    prop: 'selected',
    event: 'change'
  },
  props: {
    selected: {}
  },
  data() {
    return {
      options: [],
      value: "",
      selectedmall: "",
    }
  },
  async mounted() {
    //console.log(111,this.selected)
    let res = await mallList({})
    this.options = res.d;
    if (this.selected.MallID && this.selected.MallID !== 0 && this.selected.MallID != null) {
      this.selectedmall = this.selected.MallID + '_' + this.selected.MallName;
    }
  },
  methods: {
    emitChange(value) {
      var _temp = value.split('_');
      var _select = { MallID: 0, MallName: "" };
      if (_temp.length > 0) {
        _select.MallID = Number(_temp[0]);
        _select.MallName = _temp[1];
      }
      this.$emit('change', _select);
      this.selectedmall = value;
    }
  }
}
</script>
