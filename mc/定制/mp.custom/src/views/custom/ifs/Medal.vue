<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="MedalList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="7">
                <el-form-item label="勋章名称">
                  <el-input placeholder="勋章名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="分类">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.TypeId"
                    clearable
                    placeholder="全部"
                  >
                    <el-option
                      v-for="item in types"
                      :key="item.Value"
                      :value="item.Value"
                      :label="item.Key"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="关联勋章">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.StandardMedalId"
                    clearable
                    placeholder="全部"
                  >
                    <el-option
                      v-for="item in StandardMedal"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="7">
                <el-form-item label="状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.Status"
                    clearable
                    placeholder="全部"
                  >
                    <el-option
                      v-for="item in typeStatus"
                      :key="item.v"
                      :value="item.v"
                      :label="item.k"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="edit()" type="primary">新增勋章</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="Name" label="勋章名称"></el-table-column>
          <el-table-column prop="TypeName" label="分类"> </el-table-column>
          <el-table-column prop="StandardMedalId" label="关联勋章">
            <template slot-scope="{ row }">
              <span>
                {{ StandardMedalName(row.StandardMedalId) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="txtStatus" label="状态">
            <template slot-scope="{ row }">
              <span
                ><label :class="`status status${row.Status}`">·</label>
                {{ status[row.Status] }}</span
              >
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" width="250" label="创建时间">
            <template slot-scope="{ row }">
              <span>{{ row.CreateTime }}&nbsp;{{ row.Creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" width="250" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button
                type="text"
                v-show="row.Status == 0"
                size="small"
                @click="ChangeStatus(row)"
                >启用</el-button
              >
              <el-button
                type="text"
                v-show="row.Status == 1"
                size="small"
                @click="ChangeStatus(row)"
                >禁用</el-button
              >
              <el-button type="text" size="small" @click="edit(row)"
                >编辑</el-button
              >
              <el-button type="text" size="small" v-show="row.Status == 0" @click="del(row)"
                >删除</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTime";
import { MedalList, MedalChangeStatus, DropDown, DelMedal } from "@/api/ifs-api";
import { getMedalList } from "@/api/medal-api";

import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customUpload,
    customDateTime
  },
  data() {
    return {
      types: [],
      StandardMedal: [],
      typeStatus: [
        { k: "禁用", v: 0 },
        { k: "启用", v: 1 }
      ],
      status: {
        0: "禁用",
        1: "启用"
      },
      rules: {
        limit: [{ required: true, trigger: "blur" }],
        Name: [{ required: true, message: "分类名称", trigger: "blur" }],
        Logo: [{ required: true, message: "请上传图标" }]
      },
      searchData: {
        Name: null,
        TypeId: null,
        StandardMedalId: null,
        Status: null,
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
    edit(row) {
      if (row) {
        this.$router.push(`EditMedal?mallid=${this.mallId}&Id=${row.ID}&StandardMedalId=${row.StandardMedalId}`);
      } else {
        this.$router.push(`SaveMedal?mallid=${this.mallId}`);
      }
    },
    ChangeStatus(row) {
      let tempstatus = 0;
      if (row.Status == 0) {
        tempstatus = 1;
      }
      if (row.Status == 1) {
        tempstatus = 0;
      }
      MedalChangeStatus({ ID: row.ID, Value: tempstatus }).then(res => {
        if (res.d) {
          row.Status = tempstatus;
        } 
      });
    },
    MedalList: MedalList,
    StandardMedalName(id) {
      let temp = this.StandardMedal.filter(x => x.id == id);
      if (temp.length > 0) {
        return `${id},${temp[0].name}`;
      }
      return "";
    },
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该勋章?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelMedal({ ID: row.ID }).then(res => {
            if (res.d) {
              then.$refs.customTab.getList();
              then.$message({
                type: "success",
                message: "删除成功!"
              });
            } else {
              then.$message.error(res.e);
            }
          });
        })
        .catch(() => {});
    }
  },
  mounted() {
    DropDown({}).then(res => {
      this.types = res.d;
    });
    getMedalList({}, data => {
      data.params.mallID = data.params.MallID;
    }).then(res => {
      this.StandardMedal = res.d;
    });
  }
};
</script>
<style scoped>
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
