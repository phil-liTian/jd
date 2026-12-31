<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getRentalApplyList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="品牌公司名称">
                  <el-input
                    placeholder="品牌公司名称"
                    v-model="searchData.companyName"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关注类型">
                  <el-select
                    v-model="searchData.followType"
                    clearable
                    placeholder="关注类型"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in followTypeConfig"
                      :key="item.id"
                      :label="item.categoryName"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="申请时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="createTimeStart"
                    endKey="createTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="申请ID"></el-table-column>
          <el-table-column prop="companyName" width="150" label="品牌公司名称"></el-table-column>
          <el-table-column prop="corporateName" width="150" label="法人姓名"></el-table-column>
          <el-table-column prop="corporateIDNum" width="150" label="法人身份证号"></el-table-column>
          <el-table-column prop="shareholderName" width="150" label="股东姓名"></el-table-column>
          <el-table-column
            prop="shareholderStructure"
            width="200"
            label="股东结构"
          ></el-table-column>
          <el-table-column
            prop="businessDistrict"
            width="200"
            label="全国核心商圈入驻情况"
          ></el-table-column>
          <el-table-column
            prop="shoppingMall"
            width="200"
            label="购物中心入驻情况"
          ></el-table-column>
          <el-table-column prop="shopNumber" width="200" label="北京区域店铺数量"></el-table-column>
          <el-table-column prop="brandInfo" width="200" label="品牌资料信息"></el-table-column>
          <el-table-column
            prop="onlineChannelInfo"
            width="200"
            label="是否有线上销售渠道"
          ></el-table-column>
          <el-table-column prop="followTypeDes" width="100" label="关注类型">
            <template slot-scope="scope">
              <span style="color: #409EFF">{{ scope.row.followTypeDes }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="contactInfo" width="100" label="联系方式"></el-table-column>
          <el-table-column prop="applyTimeStr" width="200" label="提交时间"></el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { GetRentalApplyList, GetRentalConfigList, GetRentalContentList } from "@/api/cydyc-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      searchData: {
        companyName: "",
        followType: null,
        applyTimeStart: "",
        applyTimeEnd: ""
      },
      followTypeConfig: []
    };
  },
  mounted() {
    this.getRentalConfigList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getRentalApplyList: GetRentalApplyList,
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      parm=parm+"&mallId="+this.mallId;
      window.location.href = `${this.$config.mpBase}/api/paas-custom/CYDYC/ExportRentalApplyList?${parm}`;
    },
    getRentalConfigList() {
      var self = this;
      GetRentalConfigList({}).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.followTypeConfig = response.d.data;
        } else {
          this.followTypeConfig = [];
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped></style>
