<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="话题名称">
                  <el-input
                    v-model="searchData.name"
                    autocomplete="off"
                    placeholder="请输入话题名称"
                    style="width: 80%"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建时间">
                  <custom-date-time
                    ref="searchDataTime"
                    v-model="searchData"
                    beginKey="startTime"
                    endKey="endTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="createTime" width="180" label="添加时间"></el-table-column>
          <el-table-column prop="name" label="话题名称"></el-table-column>
          <el-table-column prop="startHeat" label="起始点击数"></el-table-column>
          <el-table-column prop="realityHeat" label="真实点击数"></el-table-column>
          <el-table-column prop="weight" label="显示点击数">
            <template slot-scope="{ row }">
              <span> {{ row.realityHeat + row.startHeat }} </span>
            </template>
          </el-table-column>
          <el-table-column prop="weights" label="权重"></el-table-column>
          <el-table-column prop="explain" label="关联活动">
            <template slot-scope="{ row }">
              <span> {{ row.topicActivity ? row.topicActivity.name : "未关联活动" }} </span>
            </template>
          </el-table-column>
          <el-table-column prop="explain" label="上架状态">
            <template slot-scope="{ row }">
              <span> {{ row.exhibitStatus == 0 ? "未上架" : "上架" }} </span>
            </template></el-table-column
          >

          <el-table-column prop="applyTimeStr" width="280" label="最后修改人/修改时间">
            <template slot-scope="{ row }">
              <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
            </template>
          </el-table-column>
          <el-table-column prop="applyTimeStr" width="280" label="操作">
            <template slot-scope="{ row }">
              <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
              <el-button @click="del(row.id)" type="text" size="small">删除</el-button>
              <el-button
                @click="changeStatus(row.id, row.exhibitStatus == 0 ? 1 : 0)"
                type="text"
                size="small"
                >{{ row.exhibitStatus == 0 ? "上架" : "下架" }}</el-button
              >
              <el-button @click="union(row.id, row.topicActivity)" type="text" size="small"
                >关联活动</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
      <el-dialog title="编辑话题" :visible.sync="showEdit" width="30%">
        <el-form label-position="right" label-width="130px" :model="formData">
          <el-form-item label="话题名称">
            <el-input
              v-model="formData.name"
              autocomplete="off"
              placeholder="请输入话题名称"
              style="width: 80%"
            ></el-input>
          </el-form-item>
          <el-form-item label="主图">
            <custom-upload
              :height="288"
              :width="288"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              fKey="topicImg"
              v-model="formData"
            ></custom-upload>
          </el-form-item>
          <el-form-item label="起始点击数">
            <el-input-number
              style="width: 80%"
              :controls="false"
              placeholder="请输入起始点击数"
              v-model="formData.startHeat"
              :min="0"
            ></el-input-number>
          </el-form-item>
          <el-form-item label="权重">
            <el-input-number
              style="width: 80%"
              :controls="false"
              placeholder="请输入权重"
              v-model="formData.weights"
              :min="0"
            ></el-input-number>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="showEdit = false">取 消</el-button>
          <el-button type="primary" @click="Savetopic">确 定</el-button>
        </div>
      </el-dialog>

      <el-dialog title="关联活动" :visible.sync="showUnion" width="30%">
        <el-form label-position="right" label-width="130px" :model="topicActivity">
          <el-form-item label="活动名称">
            <el-input
              v-model="topicActivity.name"
              autocomplete="off"
              placeholder="请输入活动名称"
              style="width: 80%"
            ></el-input>
          </el-form-item>
          <el-form-item label="主图">
            <custom-upload
              :height="288"
              :width="288"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              fKey="activityImg"
              v-model="topicActivity"
            ></custom-upload>
          </el-form-item>

          <el-form-item label="关联活动">
            <el-link @click="openSelectActivity = true" type="primary">{{
              topicActivity.activityId ? "活动id:" + topicActivity.activityId : "关联"
            }}</el-link>
          </el-form-item>
          <el-form-item label="备注">
            <el-input
              type="textarea"
              v-model="topicActivity.remark"
              autocomplete="off"
              placeholder="请输入备注"
              style="width: 80%"
            ></el-input>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="showEdit = false">取 消</el-button>
          <el-button type="primary" @click="SaveActivity">确 定</el-button>
        </div>
      </el-dialog>
      <el-dialog title="" :visible.sync="openSelectActivity" width="80%" center>
        <detail143
          :mallId="mallId"
          :detailType="43"
          @selectDetailHandle="selectDetailHandle"
        ></detail143>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import detail143 from "@/components/System/detail43.vue";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import {
  topicList,
  saveTopic,
  delTopic,
  changeExhibitStatus,
  unionActivity
} from "@/api/heyue-api";

export default {
  components: {
    customTable,
    customUpload,
    detail143,
    customDateTime
  },
  data() {
    return {
      formData: {
        id: null,
        name: null,
        startHeat: null,
        topicImg: null,
        weights: null
      },
      searchData: {
        name: null,
        startTime:null,
        endTime:null
      },
      showEdit: false,
      showUnion: false,
      topicActivity: {},
      openSelectActivity: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    searchList: topicList,
    edit(row) {
      if (row) {
        this.formData = row;
      } else {
        this.formData = {
          id: null,
          name: null,
          startHeat: null,
          topicImg: null,
          weights: null
        };
      }
      this.showEdit = true;
    },
    del(id) {
      this.$confirm("是否删除话题?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          delTopic({ id: id }).then(res => {
            if (res.d.data) {
              this.$refs.customTab.getList();
              this.$message({
                type: "success",
                message: "删除成功!"
              });
            } else {
              this.$message.error(res.e);
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    Savetopic() {
      saveTopic(this.formData).then(res => {
        if (res.d.data) {
          this.showEdit = false;
          this.$refs.customTab.getList();
          this.$message({
            message: "保存成功",
            type: "success"
          });
        }
      });
    },
    changeStatus(id, status) {
      changeExhibitStatus({
        exhibitStatus: status,
        id: id
      }).then(res => {
        if (res.d.data) {
          this.$refs.customTab.getList();
          this.$message({
            message: "修改成功",
            type: "success"
          });
        }
      });
    },
    union(id, topicActivity) {
      if (topicActivity == null) {
        topicActivity = {
          activityId: 0,
          activityImg: null,
          name: null,
          remark: null
        };
      }
      this.topicActivity = topicActivity;
      this.topicActivity.id = id;
      this.showUnion = true;
    },
    selectDetailHandle(e) {
      this.topicActivity.activityId = e.ID;
      this.openSelectActivity = false;
    },
    SaveActivity() {
      unionActivity(this.topicActivity).then(res => {
        if (res.d.data) {
          this.$refs.customTab.getList();
          this.$message({
            message: "关联成功",
            type: "success"
          });
          this.showUnion = false;
        }
      });
    }
  }
};
</script>
