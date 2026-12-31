<template>
  <div>
    <el-form>
      <el-form-item label="商场">
        <SelectMall v-model="selectMall" @change="selectMallChange"></SelectMall>
      </el-form-item>
      <div>{{selectMall}}</div>
      <div>
        <button @click="testSelectMall">设定测试数据</button>
      </div>
      <el-form-item label="车场">
        <SelectPark v-model="selectPark" :mallid="MallID"></SelectPark>
      </el-form-item>
      <el-form-item label="车场供应商">
        <SelectParkSupplier v-model="selectParkSupplier"></SelectParkSupplier>
      </el-form-item>
    </el-form>
  </div>
</template>

<script>
import SelectMall from '@/components/controls/SelectMall'
import SelectPark from '@/components/controls/SelectPark'
import SelectParkSupplier from '@/components/controls/SelectParkSupplier'
export default {
  components: { SelectMall, SelectPark, SelectParkSupplier },
  data() {
    return {
      info: "info",
      isLoadOver: false,
      MallID: 0,
      selectMall: "",
      selectPark: "",
      selectParkSupplier: "",
    }
  },
  mounted() {
    // this.InvokeAnyApi('http://m-t.mallcoo.cn/api/custom/MallExtentionConfig/GetMallExtentionConfig', {
    //   MallID: 10228,
    //   ConfigKey: "WeixinCardBagOpenAPIConfig"
    // }, {
    //     successCallback: response => {
    //       this.info = response.d.ConfigValue
    //     }, errorCallback: error => {
    //       console.log(error)
    //     }
    //   }
    // )
  },
  computed: {
    // selectMalls() {
    //   return this.$store.state.selectMalls;
    // },
    selectMallChange() {
      //console.log(this.selectMall);
      if (this.selectMall !== undefined && this.selectMall.length > 0) {
        this.MallID = Number(this.selectMall.split('_')[0]);
      } else {
        this.MallID = 0;
      }
      this.selectPark = "";
    }
  },
  methods: {
    testSelectMall() {
      this.selectMall = "10005_长泰广场";
    }
  }
}
</script>
