<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryMonthCarInfoPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="车牌号">
                  <el-input placeholder="车牌号" v-model="searchData.carNum" clearable></el-input>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="绑定用户">
                  <el-input placeholder="绑定用户" v-model="searchData.bindUser" clearable></el-input>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="会员手机号">
                  <el-input placeholder="会员手机号" v-model="searchData.phone" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="公司">
                  <el-input placeholder="公司" v-model="searchData.company" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <!-- <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input placeholder="姓名" v-model="searchData.userName" clearable></el-input>
                </el-form-item>
              </el-col> -->

              <el-col :span="8">
                <el-form-item label="来源订单">
                  <el-input placeholder="来源订单" v-model="searchData.orderNum" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关联时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="relationTimeStart"
                    endKey="relationTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="生效时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="effectTimeStart"
                    endKey="effectTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="失效时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="invalidTimeStart"
                    endKey="invalidTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="月租类型">
                  <el-select :style="{ width: '100%' }" v-model="searchData.userType" value-key="id" filterable clearable="" reserve-keyword placeholder="月租类型"  style="width: 70%">
                    <el-option v-for="item in YDGUserTypes" :key="item.id" :label="item.typeName" :value="item.id">
                    </el-option>
                  </el-select>

                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="权益状态">
                  <el-select :style="{ width: '100%' }" v-model="searchData.rightsStatus" clearable placeholder="权益状态">
                    <el-option v-for="item in RightsStatus" :key="item.val" :label="item.txt" :value="item.val">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="楼栋" prop="buildId">
                  <el-select v-model="searchData.buildId" placeholder="请输入关键词" filterable clearable style="width: 100%">
                    <el-option v-for="item in building" :key="item.buildId" :label="item.buildName" :value="item.buildId">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="carNum" label="车牌号"></el-table-column>
          <el-table-column prop="bindUser" label="绑定用户"></el-table-column>
          <el-table-column prop="phone" label="会员手机号"></el-table-column>
          <el-table-column prop="tjd_carinfoId" label="车辆id"></el-table-column>
          <el-table-column prop="userTypeStr" label="月租类型"></el-table-column>
          <el-table-column prop="company" label="公司"></el-table-column>
          <el-table-column prop="relationTimeStr" width="180" label="关联时间"></el-table-column>
          <el-table-column prop="orderNum" width="180" label="来源订单"></el-table-column>
          <el-table-column prop="effectTimeStr" width="180" label="生效时间"></el-table-column>
          <el-table-column prop="invalidTimeStr" width="180" label="失效时间"></el-table-column>
          <el-table-column prop="rightsStatusStr" label="权益状态"></el-table-column>
          <el-table-column prop="buildName" label="楼栋"></el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryMonthCarInfoPage,
  getYDGUserTypes
} from "@/api/yidifangCompany";

import { mapGetters } from "vuex";
import { BuildMap } from "./buildMap"
export default {
  components: {
    customTable,
    customDateTime
  },
  mounted: function () {
    getYDGUserTypes(this.searchydguserType).then(res => {
      this.YDGUserTypes = res.d.data.data
    })
  },
  data() {
    return {
      searchData: {
        carNum: "",
        bindUser: null,
        phone: "",
        userName: "",
        company: "",
        relationTimeStart: "",
        relationTimeEnd: "",
        orderNum: "",
        effectTimeStart: "",
        effectTimeEnd: "",
        invalidTimeStart: "",
        invalidTimeEnd: "",
        buildId:null
      },
      RightsStatus: [
        {
          val: 1,
          txt: "已过期"
        },
        {
          val: 2,
          txt: "待生效"
        },
        {
          val: 3,
          txt: "生效中"
        },
      ],
      searchydguserType: { pageIndex: 1, pageSize: 10, typeName: null, status: 1 },
      YDGUserTypes: []
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    building: function () {
      return BuildMap
    }
  },
  methods: {
    Export() {
      let data = { ...this.searchData }
      let dataList = Object.entries(data)
      let _resResult = dataList.map((item) => {
        if (item[1]) {
          return item[0] + '=' + item[1]
        } else {
          return ''
        }
      })
      _resResult = _resResult.filter((item) => item)
      let parm = _resResult.join('&')
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/YiDiGangMp/downloadMonthCarInfo?${parm}`
    },
    qryMonthCarInfoPage: qryMonthCarInfoPage
  }
};
</script>
<style scoped></style>
