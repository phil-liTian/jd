<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="MedalTypeList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="5">
                <el-form-item label="分类名称">
                  <el-input placeholder="分类名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="5">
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
          <el-button plain size="small" @click="addVisible = !addVisible" type="primary"
            >新增分类</el-button
          >
        </template>
        <template #TableContent>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="Name" label="分类名称"></el-table-column>
          <el-table-column prop="CardTypeName" label="有效时段" width="360">
            <template slot-scope="{ row }">
              <span v-if="row.limit">{{ row.Begin }}至{{ row.End }}</span>
            </template>
          </el-table-column>

          <el-table-column prop="txtStatus" label="状态">
            <template slot-scope="{ row }">
              <span
                ><label :class="`status status${row.CStatus}`">·</label>
                {{ status[row.CStatus] }}</span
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
              <el-button type="text" size="small" v-show="row.Status == 0" @click="endit(row)"
                >编辑</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog :title="'新增分类'" :visible.sync="addVisible" width="600px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="100px" class="addModel">
        <el-form-item label="是否限定" prop="limit">
          <el-radio-group v-model="addModel.limit">
            <el-radio :label="false">否</el-radio>
            <el-radio :label="true">是</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="分类名称" prop="Name">
          <el-input v-model="addModel.Name" placeholder="分类名称"></el-input>
        </el-form-item>
        <el-form-item label="logo" prop="Logo">
          <customUpload
            :height="288"
            :width="288"
            :Iconfontsize="48"
            :ShowSty="{
              width: 80,
              height: 80
            }"
            fKey="Logo"
            v-model="addModel"
          ></customUpload>
        </el-form-item>
        <div v-show="addModel.limit">
          <el-form-item label="有效时段" prop="Begin">
            <custom-date-time ref="custombeginEnd" v-model="addModel" beginKey="Begin" endKey="End">
            </custom-date-time>
          </el-form-item>
          <el-form-item label="图片" prop="ImgPath">
            <custom-upload
              :height="288"
              :width="288"
              :Iconfontsize="60"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              fKey="ImgPath"
              v-model="addModel"
            ></custom-upload>
          </el-form-item>
          <el-form-item label="文案内容" prop="Content">
            <el-input v-model="addModel.Content" placeholder="文案内容"></el-input>
          </el-form-item>
        </div>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnsave">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTime";
import { MedalTypeList, MedalTypeEdit, ChangeStatus } from "@/api/ifs-api";
import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customUpload,
    customDateTime
  },
  watch: {
    "addModel.limit": {
      handler(v1, v2) {
        if (v1) {
          this.rules.Begin.push({
            required: true
          });
          this.rules.ImgPath.push({
            required: true
          });
        } else {
          this.rules.Begin.splice(1, 1);
          this.rules.ImgPath.splice(1, 1);
        }
        console.info(v1, v2);
      }
    },
    deep: true
  },
  data() {
    let that = this;
    var validatelimit = (rule, value, callback) => {
      if (that.addModel.limit && !value) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    };
    return {
      status: {
        "-1": "未开始",
        0: "禁用",
        1: "启用",
        2: "过期"
      },
      rules: {
        limit: [{ required: true, trigger: "blur" }],
        Name: [{ required: true, message: "分类名称", trigger: "blur" }],
        Logo: [{ required: true, message: "请上传图标" }],
        Begin: [{ validator: validatelimit, message: "限定时必须选择限定时段", trigger: "blur" }],
        ImgPath: [{ validator: validatelimit, message: "限定时必须选择图片", trigger: "blur" }]
      },
      datebeginend: [],
      addModel: {
        limit: false,
        Name: null,
        Logo: null,
        Begin: null,
        End: null,
        ImgPath: null,
        Content: null
      },
      typeStatus: [
        { k: "禁用", v: 0 },
        { k: "启用", v: 1 },
        { k: "未开始", v: -1 },
        { k: "过期", v: 2 }
      ],
      searchData: {
        Name: null,
        Status: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      addVisible: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    endit(row) {
      this.addModel = row;
      this.addVisible = true;
      let that = this;
      setTimeout(() => {
        that.$refs.custombeginEnd.setVal([that.addModel.Begin, that.addModel.End]);
      }, 300);
    },
    btnsave() {
      MedalTypeEdit(this.addModel).then(res => {
        if (res.d) {
          this.$refs.customTab.getList();
          this.$message.success("保存成功");
          this.addVisible = !this.addVisible;
        } else {
          this.$message.error(res.e);
        }
      });
    },
    ChangeStatus(row) {
      let tempstatus = 0;
      if (row.Status == 0) {
        tempstatus = 1;
      }
      if (row.Status == 1) {
        tempstatus = 0;
      }
      ChangeStatus({ ID: row.ID, Value: tempstatus }).then(res => {
        if (res.d) {
          if (row.limit) {
            this.$refs.customTab.getList();
          } else {
            row.Status = tempstatus;
            row.CStatus = tempstatus;
          }
        }
      });
    },
    MedalTypeList: MedalTypeList
  }
};
</script>
<style scoped>
.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}
.status2 {
  color: rgb(24, 144, 255);
}
.status1 {
  color: green;
}
.status0 {
  color: red;
}
.status-1 {
  color: rgb(112, 109, 105);
}
</style>
