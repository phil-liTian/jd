<template>
    <el-select
      v-model="selectedValue"
      filterable
      remote
      clearable
      :remote-method="remoteSearch"
      placeholder="请输入关键词"
      :loading="loading"
      @change="handleChange"
    >
    <el-option v-for="item in options" :key="item.MallID"
                    :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                  </el-option>
    </el-select>
  </template>
  
  <script>
  import { GetMallList } from "@/api/customtools";

  export default {
    name: 'MallSelect',
    props: {
      value: [Number]
    },
    data() {
      return {
        selectedValue: this.value,
        options: [],
        loading: false,
        mallList:[]
      };
    },
    watch: {
      value(newVal) {
        this.selectedValue = newVal;
      }
    },
    mounted() {
      this.loadMallList();
    },
    methods: {
      remoteSearch(query) {
        this.loading = true
        setTimeout(() => { 
            if (query) {
                    this.options = this.mallList.filter(mall => mall.MallName.includes(query)
                    || (mall.MallID+"").includes(query)).slice(0, 10);
            } else {
                this.options = this.mallList.slice(0, 10);
            }
            this.loading = false;
        }, 300); // 模拟延迟
      },
      loadMallList(){
        GetMallList({}).then(response => {
          if (response.m == 1) {
            this.mallList = response.d;
            this.options = this.mallList.slice(0, 10);
            if(!this.selectedValue){
              this.selectedValue = this.options[0].MallID
            }
          }
        });
      },
      handleChange(value) {
         if(!value)
          {
            this.$emit('input', null);
            this.remoteSearch(null)
          }
          else{
            this.$emit('input', value);
          }
      }
    }
  };
  </script>
  
  <style scoped>
  .el-select {
    width: 100%;
  }
  </style>