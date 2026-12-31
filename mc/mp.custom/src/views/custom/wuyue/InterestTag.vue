<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="WYUserInterestTagList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="5">
                <el-form-item label="标题" prop="Title">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.InterestTagId"
                    clearable
                    placeholder="全部"
                  >
                    <el-option
                      v-for="item in TagList"
                      :key="item.Value"
                      :value="item.Value"
                      :label="item.Key"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="会员卡号" prop="CardNo">
                  <el-input v-model="searchData.CardNo" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="手机号" prop="Mobile">
                  <el-input v-model="searchData.Mobile" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <el-button plain size="small" @click="exportdata" type="primary">导出</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="InterestTagTitle" label="标签名称"></el-table-column>
          <el-table-column prop="Creator" label="会员名称"></el-table-column>
          <el-table-column prop="CardNo" label="会员卡号"></el-table-column>
          <el-table-column prop="CardTitle" label="会员卡等级"></el-table-column>
          <el-table-column prop="Mobile" label="会员卡手机号"></el-table-column>
          <el-table-column prop="CreateTime" width="280" label="创建时间"></el-table-column>
          <el-table-column prop="UpdateTime" width="280" label="最后修改"></el-table-column>
          <!-- <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="add(row)">编辑</el-button>
              <el-button type="text" size="small" @click="del(row)">删除</el-button>
            </template>
          </el-table-column> -->
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTable";

import {
  WYUserInterestTagList,
  WYInterestTagDropdown,
  WYUserInterestTagDownload
} from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: {
    customTable
  },
  data() {
    return {
      TagList: [],
      searchData: {
        InterestTagId: null,
        CardNo: null,
        Mobile: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    WYUserInterestTagList: WYUserInterestTagList,
    exportdata() {
      let  that=this
      WYUserInterestTagDownload(this.searchData).then(res => {
        if (res.d) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${that.$route.query.mallID}&groupID=${that.$route.query.groupID}`;
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          //this.$message.error(response.e);
        }
      });
    }
  },
  mounted() {
    WYInterestTagDropdown({}).then(res => {
      this.TagList = res.d;
    });
  }
};
</script>
<style scoped>
.addModel,
.GatherConfig {
  width: 60%;
}
</style>
