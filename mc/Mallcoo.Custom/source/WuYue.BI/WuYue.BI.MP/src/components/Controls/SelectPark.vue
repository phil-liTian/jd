<template>
  <div>
    <el-select :value="selectedpark" @change="emitChange($event)" filterable placeholder="请选择">
      <el-option
        v-for="item in options"
        :key="item.value"
        :label="item.ParkName"
        :value="item.ID+'_'+item.ID+'_'+item.ParkName"
      ></el-option>
    </el-select>
    <!-- <div>{{mallid}}</div>
    <div>{{selected}}</div>-->
  </div>
</template>

<script>
export default {
  name: "selectPark",
  model: {
    prop: 'selected',
    event: 'change'
  },
  props: {
    selected: { type: Object },
    mallid: { type: Number },
  },
  data() {
    return {
      options: [],
      //value: this.selected
      selectedpark: "",
    }
  },
  watch: {
    mallid: function (val) {

      this.value = "";
      if (this.mallid > 0) {
        this.InvokeApi('mall/parklist',
          { MallID: this.mallid }, {
            successCallback: response => {
              this.options = response.d
              //判读传入的已选择车场信息
              if (this.selected === null || this.selected.ParkID === undefined || this.selected.ParkID === 0) {
                this.emitChange(undefined);
              } else {
                this.emitChange(this.selected.ParkID + '_' + this.selected.ParkCode + '_' + this.selected.ParkName);
              }
            },
            errorCallback: error => {
              console.log(error)
            }
          })
      } else {
        this.options = [];
      }
    }
  },
  mounted() {
  },
  methods: {
    emitChange(value) {
      //console.log(value);
      var _select = {};
      if (value !== undefined && value.length > 0) {
        var _temp = value.split('_');
        _select.ParkID = _temp[0];
        _select.ParkCode = _temp[1];
        _select.ParkName = _temp[2];
      } else {
        _select.ParkID = 0;
        _select.ParkCode = "";
        _select.ParkName = "";
      }

      this.$emit('change', _select);
      this.selectedpark = value;
    }
  }
}
</script>
