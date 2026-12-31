<template>
  <div>
    <el-form
      :model="ruleForm"
      ref="ruleForm"
      :rules="rules"
      label-width="100px"
      class="demo-ruleForm"
    >
      <el-form-item label="商场" prop="MallName">
        <SelectMall v-model="mallInfo"></SelectMall>
      </el-form-item>
      <el-form-item label="车场" prop="ParkName">
        <SelectPark v-model="parkInfo" :mallid="ruleForm.MallID"></SelectPark>
      </el-form-item>
      <el-form-item label="中心坐标" prop="LocationStr">
        <el-row>
          <el-col :span="10">
            <el-input v-model="ruleForm.LocationStr"></el-input>
          </el-col>
          <el-col :span="10">
            <a target="_blank" :href="'http://api.map.baidu.com/lbsapi/getpoint/index.html'">坐标拾取</a>
            <!-- <el-button type="text">坐标拾取</el-button> -->
          </el-col>
        </el-row>
      </el-form-item>
      <el-form-item label="车场供应商" prop="Supplier">
        <el-select v-model="ruleForm.Supplier" @change="parkSupplierChange($event)">
          <el-option
            v-for="item in parkSupplier"
            :key="item.ID"
            :label="item.Name"
            :value="item.ID"
          ></el-option>
        </el-select>
      </el-form-item>
      <!-- <el-form-item label="车场供应商" prop="selectParkSupplier">
        <SelectParkSupplier v-model="ruleForm.selectParkSupplier"></SelectParkSupplier>
      </el-form-item>-->
      <el-form-item label="是否收费" prop="IsFree">
        <el-radio-group v-model="ruleForm.IsFree">
          <el-radio label="false">是</el-radio>
          <el-radio label="true">否</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="总车位数" prop="TotalCount">
        <el-input v-model.number="ruleForm.TotalCount"></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="submitForm('ruleForm')">保存</el-button>
        <!-- <el-button @click="resetForm('ruleForm')">重置</el-button> -->
      </el-form-item>
    </el-form>
  </div>
</template>

<script>

import SelectMall from '@/components/controls/SelectMall'
import SelectPark from '@/components/controls/SelectPark'
// import SelectParkSupplier from '@/components/controls/SelectParkSupplier'
import { invoke } from 'q';

export default {
  components: { SelectMall, SelectPark },
  data() {
    return {
      isSubmit: false,
      parkSupplier: [{ ID: 1, Name: '科拓' }],
      parkInfo: {
        ParkID: 0,
        ParkCode: "",
        ParkName: "",
      },
      mallInfo: {
        MallID: 0,
        MallName: "",
      },
      location: {
        Longitude: 0,
        Latitude: 0,
      },
      ruleForm: {
        ID: 0,
        MallID: 0,
        MallName: "",
        ParkID: 0,
        ParkCode: "",
        ParkName: "",
        LocationStr: "",
        Supplier: 0,
        selectMall: "",
        // selectParkSupplier: "",
        IsFree: "",
        TotalCount: 0,
      },
      rules: {
        selectMall: [
          { required: true, message: "请选择商场", trigger: "change" }
        ],
        ParkName: [
          { required: true, message: "请选择车场", trigger: "change" }
        ],
        LocationStr: [
          { required: true, message: "请输入车场中心坐标", trigger: "blur" }
        ],
        Supplier: [
          { required: true, message: "请选择车场供应商", trigger: "change" }
        ],
        // selectParkSupplier: [
        //   { required: true, message: "请选择车场供应商", trigger: "change" }
        // ],
        IsFree: [
          { required: true, message: "请选择是否收费", trigger: "change" }
        ],
        TotalCount: [
          { type: 'number', required: true, message: "请填写总车位数", trigger: "blur" },
          { type: 'number', min: 1, max: 1000000, message: '总车位数为1-1000000', trigger: "blur" },
        ]
      }
    };
  },
  watch: {
    mallInfo: function () {
      if (this.ruleForm.MallID !== 0) {
        this.parkInfo = {
          ParkID: 0,
          ParkCode: "",
          ParkName: "",
        };
      }
      this.ruleForm.MallID = this.mallInfo.MallID;
      this.ruleForm.MallName = this.mallInfo.MallName;
    },
    parkInfo: function () {
      this.ruleForm.ParkID = this.parkInfo.ParkID;
      this.ruleForm.ParkCode = this.parkInfo.ParkCode;
      this.ruleForm.ParkName = this.parkInfo.ParkName;
    },
    // LocationStr:function(){
    //   console.log(this.LocationStr);
    // }
  },
  computed: {
  },
  mounted() {
    if (this.$route.params.id !== undefined) {
      this.ruleForm.ID = Number(this.$route.params.id);
      this.load();
    }
  },
  methods: {
    load() {
      this.InvokeApi('park/parkinfo',
        { ID: this.ruleForm.ID }, {
          successCallback: res => {
            this.ruleForm.ID = res.d.ID;
            this.ruleForm.MallID = res.d.MallID;
            this.ruleForm.MallName = res.d.MallName;
            this.ruleForm.ParkID = res.d.ParkID;
            this.ruleForm.ParkCode = res.d.ParkCode + "";
            this.ruleForm.ParkName = res.d.ParkName;
            this.ruleForm.Supplier = res.d.Supplier;
            this.ruleForm.SupplierName = res.d.SupplierName;
            this.ruleForm.IsFree = res.d.IsFree + '';
            this.ruleForm.TotalCount = res.d.TotalCount;
            this.ruleForm.selectMall = res.d.MallID + '_' + res.d.MallName;
            this.mallInfo.MallID = res.d.MallID;
            this.mallInfo.MallName = res.d.MallName;
            this.parkInfo.ParkID = res.d.ParkID;
            this.parkInfo.ParkCode = res.d.ParkCode + "";
            this.parkInfo.ParkName = res.d.ParkName;
            this.ruleForm.LocationStr = res.d.Location.Longitude + ',' + res.d.Location.Latitude
            //console.log(this.ruleForm.selectPark);
          }
        });

    }
    ,
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          if (!this.isSubmit) {
            this.isSubmit = true;
            var _location = this.ruleForm.LocationStr.split(',');
            this.location.Longitude = _location[0];
            this.location.Latitude = _location[1];
            this.InvokeApi('park/addpark',
              {
                ID: this.ruleForm.ID,
                MallID: this.ruleForm.MallID,
                MallName: this.ruleForm.MallName,
                ParkID: this.ruleForm.ParkID,
                ParkCode: this.ruleForm.ParkCode,
                ParkName: this.ruleForm.ParkName,
                //Location: JSON.stringify(this.location),
                Longitude: this.location.Longitude,
                Latitude: this.location.Latitude,
                Supplier: this.ruleForm.Supplier,
                IsFree: this.ruleForm.IsFree,
                TotalCount: this.ruleForm.TotalCount
              }, {
                successCallback: res => {
                  this.$message({
                    message: '保存成功',
                    type: 'success',
                    duration: 2000,
                    onClose: message => {
                      this.$router.push("/setting/parklist")
                    }
                  });
                },
                errorCallback: res => {
                  this.$message({
                    message: '保存失败',
                    type: 'error',
                    duration: 2000,
                    onClose: message => {
                      this.isSubmit = false;
                    }
                  });
                }
              });
          }
        } else {
          //console.log("error submit!!");
          return false;
        }
      });
    },
    resetForm(formName) {
      this.$refs[formName].resetFields();
    },
    parkSupplierChange(value){
      console.log(value);
    }
  }
};
</script>
