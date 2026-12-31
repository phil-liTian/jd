<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="GetDrawLotsOwnRecord">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="抽签商品名称：" prop="itemTitle">
                  <el-input v-model="searchData.itemTitle" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="手机号：" prop="mobile">
                  <el-input v-model="searchData.mobile" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="是否白名单：">
                  <el-select
                    v-model="searchData.hasWhiteList"
                    clearable
                    placeholder="是否白名单"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in whiteListConfig"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="申请时间：">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="applyTimeStart"
                    endKey="applyTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="开奖时间：">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="drawTimeStart"
                    endKey="drawTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <el-button plain size="small" @click="exportData()" type="primary">导出</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="recordNo" label="编号" width="100"></el-table-column>
          <el-table-column prop="userID" label="用户ID"></el-table-column>
          <el-table-column prop="userName" label="用户"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="cardTitle" label="会员等级"></el-table-column>
          <el-table-column prop="itemTitle" label="商品名称"></el-table-column>
          <el-table-column prop="specName" label="规格"></el-table-column>
          <el-table-column prop="payBonus" label="积分"></el-table-column>
          <el-table-column prop="hasWhiteList" label="白名单">
            <template slot-scope="{ row }">
              <span>{{ row.hasWhiteList ? "是" : "否" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="applyUser" label="申请人"></el-table-column>
          <el-table-column prop="signNo" label="签号"></el-table-column>
          <el-table-column prop="wonTime" label="中签时间" width="180"></el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { GetDrawLotsOwnRecord } from "@/api/wy-api";
import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        itemTitle: null,
        mobile: null,
        hasWhiteList: null,
        applyTimeStart: null,
        applyTimeEnd: null,
        drawTimeStart: null,
        drawTimeEnd: null
      },
      whiteListConfig: [
        {
          key: 0,
          value: "非白名单"
        },
        {
          key: 1,
          value: "白名单用户"
        }
      ],
      confirmLoading: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    GetDrawLotsOwnRecord: GetDrawLotsOwnRecord,
    exportData() {
      let data = { ...this.searchData };
      data.hasWon = true;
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/YuBei/ExportDrawLotsRecordList?${parm}`;
    }
  },
  mounted() {}
};
</script>
<style scoped>
.addModel,
.GatherConfig {
  width: 60%;
}
.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}
.status1 {
  color: green;
}
.status0 {
  color: red;
}
</style>
