<template>
  <el-select :value="selectedmall" @change="emitChange($event)" filterable placeholder="请选择">
    <el-option
      v-for="item in options"
      :key="item.value"
      :label="'('+item.MallID+')'+item.MallName"
      :value="item.MallID+'_'+item.MallName"
    ></el-option>
  </el-select>
</template>

<script>
export default {
  name: "selectMultiMall",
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
  mounted() {
    this.InvokeApi('mall/malllist',
      {}, {
        successCallback: res => {
          this.options = res.d;
          if (this.selected.MallID !== 0) {
            this.selectedmall = this.selected.MallID + '_' + this.selected.MallName;
          }
        },
        errorCallback: res => {

        }
      })
  },
  methods: {
    emitChange(value) {
      //console.log(this.selected);
      var _temp = value.split('_');
      var _select = {};
      _select.MallID = Number(_temp[0]);
      _select.MallName = _temp[1];
      this.$emit('change', _select);
      this.selectedmall = value;
    }
  }
}
</script>
