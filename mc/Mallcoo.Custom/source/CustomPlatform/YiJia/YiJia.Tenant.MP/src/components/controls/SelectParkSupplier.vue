<template>
  <el-select :value="selected" @change="emitChange($event)" filterable placeholder="请选择">
    <el-option
      v-for="item in options"
      :key="item.value"
      :label="'('+item.ID+')'+item.SupplierName"
      :value="item.ID+'_'+item.SupplierName"
    ></el-option>
  </el-select>
</template>

<script>
export default {
  name: "selectParkSupplier",
  model: {
    prop: 'selected',
    event: 'change'
  },
  props: {
    selected: ""
  },
  data() {
    return {
      options: [],
      value: ""
    }
  },
  mounted() {
    this.InvokeApi('park/allparksupplierlist',
      {}, {
        successCallback: response => {
          this.options = response.d.Items
        },
        errorCallback: error => {
          console.log(error)
        }
      })
  },
  methods: {
    emitChange(value) {
      //console.log(this.selected);
      this.$emit('change', value);
    }
  }
}
</script>
