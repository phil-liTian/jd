<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="MemberRightList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="5">
                <el-form-item label="权益名称" prop="Title">
                  <el-input v-model="searchData.Name" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="等级" prop="CardNo">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.CardId"
                    clearable
                    placeholder="全部"
                  >
                    <el-option
                      v-for="item in CardList"
                      :key="item.ID"
                      :value="item.ID"
                      :label="item.Title"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="RightTitle" label="权益名称"></el-table-column>
          <el-table-column prop="Weight" label="权重"></el-table-column>
          <el-table-column prop="Status" label="状态">
            <template slot-scope="scope1">
              <span
                ><label :class="`status status${scope1.row.Status}`">·</label>
                {{ Status[scope1.row.Status] }}</span
              >
            </template>
          </el-table-column>
          <el-table-column prop="StrCardTitles" label="适用会员卡"></el-table-column>
          <el-table-column prop="GreyDiagram" label="灰图"
            ><template slot-scope="scope1">
              <img :style="{width:'100px',height:'100px'}" :src="formatImgUrl(scope1.row.GreyDiagram,100,100)" />
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" width="280" label="创建时间"></el-table-column>
          <el-table-column prop="UpdateTime" width="280" label="最后修改"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button
                type="text"
                size="small"
                v-show="row.Status == 0"
                @click="changestatus(row, 1)"
                >启用</el-button
              >
              <el-button
                type="text"
                size="small"
                v-show="row.Status == 1"
                @click="changestatus(row, 0)"
                >禁用</el-button
              >
              <el-button type="text" :disabled="(row.Status=='1')" size="small" @click="add(row)">编辑</el-button>
              <el-button type="text" :disabled="(row.Status=='1')"  size="small" @click="del(row)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTable";

import { MemberRightList, ChangeMemberRightStatus, DelMemberRight } from "@/api/wuyeu-api";
import { AuthBasegetCardsByMallid } from "@/api/custom";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
export default {
  components: {
    customTable
  },
  data() {
    return {
      CardList: [],
      searchData: {
        CardId: null,
        Name: null
      },
      Status: {
        0: "禁用",
        1: "启用"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatImgUrl: formatImgUrl,
    MemberRightList: MemberRightList,
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该权益?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelMemberRight({ ID: row.ID }).then(res => {
            if (res.d) {
              this.$refs.customTab.getList();
            }
          });
        })
        .catch(() => {});
    },
    add(row) {
      if (row) {
        this.$router.push({ name: "memberRightEdit", query: { mallid: this.mallId, ID: row.ID } });
      } else {
        this.$router.push({ name: "memberRightAdd", query: { mallid: this.mallId } });
      }
    },
    changestatus(row, status) {
      ChangeMemberRightStatus({ ID: row.ID, Status: status }).then(res => {
        if (res.d) {
          this.$refs.customTab.getList();
        }
      });
    }
  },
  mounted() {
    AuthBasegetCardsByMallid({}).then(res => {
      this.CardList = res.d;
    });
  }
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
