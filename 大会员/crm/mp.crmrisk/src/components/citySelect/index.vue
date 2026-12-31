<template>
  <div class="flex-box-3">
    <el-select v-model="value[0]" clearable @change="changeHandle($event, 0)">
      <el-option v-for="(item, index) in provinceOptions" :key="index" :value="item.id" :label="item.name"></el-option>
    </el-select>
    <el-select v-model="value[1]" clearable style="margin: 0 10px" @change="changeHandle($event, 1)">
      <el-option v-for="(item, index) in cityOptions" :key="index" :value="item.id" :label="item.name"></el-option>
    </el-select>
    <el-select v-model="value[2]" clearable @change="changeHandle($event, 2)">
      <el-option v-for="(item, index) in districtOptions" :key="index" :value="item.id" :label="item.name"></el-option>
    </el-select>
  </div>
</template>

<script>
import { getCity } from "@/api/project"

export default {
  name: 'city-select',
  data() {
    return {
      formData: {
        provinceId: '',
        cityId: '',
        districtsId: ''
      },
      provinceOptions: [],
      cityOptions: [],
      districtOptions: []
    }
  },
  props: {
    value: {
      type: Array,
      default: ['', '', '', '', '', '']
    }
  },
  watch: {
    'value.0'(val) {
      if(val) {
        this.getCitys(val, 'cityOptions')
        let obj = this.provinceOptions.find(f => f.id == val)
        if(obj) {
          this.value[3] = obj.name
        }
      }else {
        this.cityOptions = []
        this.districtOptions = []
      }
    },
    'value.1'(val) {
      if(val) {
        this.getCitys(val, 'districtOptions')
        let obj = this.cityOptions.find(f => f.id == val)
        if(obj) {
          this.value[4] = obj.name
        }
      }else {
        this.districtOptions = []
      }
    },
    'value.2'(val) {
      if(val) {
        let obj = this.districtOptions.find(f => f.id == val)
        if(obj) {
          this.value[5] = obj.name
        }
      }
      
    }
  },
  created() {
    this.renderCity()
  },
  methods: {
    changeHandle(val, deep) {
      switch (deep) {
        case 0:
          this.value[1] = ''
          this.value[2] = ''
          break;
        case 1:
          this.value[2] = ''
          break;
        default:
          break;
      }
    },
    getCitys(id, options) {
      getCity({parentId: id}).then(res => {
        if(res && res.bizCode == 1) {
          this[options] = res.data.map(m => {
            return {
              id: m.id,
              name: m.name
            }
          })
        }
      }).catch(err => {})
    },
    renderCity() {
      this.getCitys(0, 'provinceOptions')
    }
  }
}
</script>

<style lang="scss">
  .flex-box-3 {
    display: flex;
    justify-content: space-between;
  }
</style>