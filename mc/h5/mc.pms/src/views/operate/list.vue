<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large" class="search-form" :rules="rules" :model="searchData">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目" prop="mallId">
                  <!-- <el-select v-model="searchData.mallId" style="width: 100%" clearable placeholder="请选择" filterable>
                    <el-option v-for="item in mallList" :key="item.id" :label="'[' + item.id + ']' + item.name" :value="item.id" />
                  </el-select> -->
                  <select-v2 :data="mallList" v-model="searchData.mallId" placeholder="请选择" clearable></select-v2>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="客户主责区域" prop="signAreaId">
                  <el-select v-model="searchData.signAreaId" clearable placeholder="请选择客户主责区域" style="width: 100%">
                    <el-option label="全部" value=""></el-option>
                    <el-option v-for="item in signAreaOptions" :key="item.code" :label="item.name" :value="item.code" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="运营区域" prop="optAreaId">
                  <el-select v-model="searchData.optAreaId" placeholder="请选择运营区域" style="width: 100%" clearable>
                    <el-option label="全部" value=""></el-option>
                    <el-option v-for="item in optAreaOptions" :key="item.code" :label="item.name" :value="item.code" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目分级" prop="projectTypeId">
                  <el-select v-model="searchData.projectTypeId" style="width: 100%">
                    <el-option label="全部" value=""></el-option>
                    <el-option v-for="item in projectTypeOptions" :key="item.code" :label="'(' + item.code + ')' + item.name" :value="item.code"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目能级" prop="projectLevelId">
                  <el-select v-model="searchData.projectLevelId" style="width: 100%">
                    <el-option label="全部" value=""></el-option>
                    <el-option v-for="item in projectLevelOptions" :key="item.code" :label="'(' + item.code + ')' + item.name" :value="item.code"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="流失情况" prop="lossStatus">
                  <el-select v-model="searchData.lossStatus" placeholder="请选择流失情况" clearable="" style="width: 100%">
                    <el-option label="全部" value=""></el-option>
                    <el-option v-for="item in lossStatusOptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="服务到期时间" prop="mallEndTime">
                  <el-date-picker v-model="searchData.mallEndTime" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" value-format="yyyy-MM-dd" style="width: 100%">
                  </el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属集团" prop="lossStatus">
                  <!-- <el-select v-model="searchData.groupId" placeholder="请选择" clearable filterable style="width: 100%">
                    <el-option v-for="item in groupList" :key="item.id" :label="item.name" :value="item.id"></el-option>
                  </el-select> -->
                  <select-v2 :data="groupList" v-model="searchData.groupId" placeholder="请选择" clearable></select-v2>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目类型" prop="itemTypePrimaryId">
                  <el-select v-model="searchData.itemTypePrimaryId" placeholder="请选择" clearable filterable style="width: 100%">
                    <el-option v-for="item in itemPrimaryOptions" :key="item.code" :label="'(' + item.code + ')' + item.name" :value="item.code"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="使用环境" prop="mallEntType">
                  <el-select v-model="searchData.mallEntType" style="width: 100%" clearable>
                    <el-option value="" label="全部"></el-option>
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目经理" prop="">
                  <select-v2 :data="custManagerOptions" v-model="searchData.projectManagerId" placeholder="请选择项目经理" clearable></select-v2>
                  <!-- <el-select v-model="searchData.projectManagerId" placeholder="请选择项目经理" clearable filterable style="width: 100%">
                    <el-option v-for="item in custManagerOptions" :key="item.id" :label="`[${item.name}]${item.realName|| item.nickName}`" :value="item.id">
                    </el-option>
                  </el-select> -->
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="运营经理" prop="">
                  <select-v2 :data="custManagerOptions" v-model="searchData.custManagerId" placeholder="请选择运营经理" clearable></select-v2>
                  <!-- <el-select v-model="searchData.custManagerId" placeholder="请选择运营经理" clearable filterable style="width: 100%">
                    <el-option v-for="item in custManagerOptions" :key="item.id" :label="`[${item.name}]${item.realName|| item.nickName}`" :value="item.id">
                    </el-option>
                  </el-select> -->
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle">
                查询
              </el-button>
              <el-button type="text" size="small" @click="seniorHandle">高级筛选</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button icon="el-icon-refresh" plain size="small" type="primary" @click="refreshHandle" v-if="checkPermission('RefreshMallOperate')">
            刷新
          </el-button>
          <el-button icon="el-icon-download" plain size="small" type="primary" @click="exportHandle" v-if="checkPermission('ExportMallOperateList')">
            导出
          </el-button>
        </div>
        <div class="mg-result-box">
          <transition name="fade">
            <el-table ref="multipleTable" v-if="table.pageData.length" :data="table.pageData" stripe>
              <el-table-column label="ID" prop="mallId" width="80" fixed="left" />
              <el-table-column label="项目名称" prop="mallName" width="200" fixed="left" />
              <el-table-column label="状态" prop="mallStatus" width="100">
                <template slot-scope="scope">
                  <el-tag :type="scope.row.mallStatus == 1 ? 'success' : 'danger'">
                    {{ scope.row.mallStatus == 1 ? "正常" : "冻结" }}</el-tag>
                </template>
              </el-table-column>
              <el-table-column label="使用环境" prop="mallEntType" width="100">
                <template slot-scope="scope">
                  {{ scope.row.mallEntType == 1 ? "正式" : "测试" }}
                </template>
              </el-table-column>
              <el-table-column label="上线状态" prop="mallOnlineStatus" width="100">
                <template slot-scope="scope">
                  {{ scope.row.mallOnlineStatus == 1 ? "已上线" : "待上线" }}
                </template>
              </el-table-column>
              <el-table-column label="项目类型" prop="itemTypePrimary" width="100">
              </el-table-column>
              <el-table-column label="省市" prop="mallProvince" width="100"> </el-table-column>
              <el-table-column label="城市" width="100" prop="mallCity" />
              <el-table-column label="城市等级" prop="mallCityLevel" min-width="100">
                <template slot-scope="scope">
                  {{ cityLevelEnum[scope.row.mallCityLevel] }}
                </template>
              </el-table-column>
              <el-table-column label="区县" prop="mallDistrict" width="100"> </el-table-column>
              <el-table-column label="项目地址" prop="mallAddress" width="200"> </el-table-column>
              <el-table-column label="客户主责区域" prop="signArea" width="120" />
              <el-table-column label="签约片区" prop="signAreaCity" width="100"> </el-table-column>
              <el-table-column label="运营区域" prop="optArea" width="100"> </el-table-column>
              <el-table-column label="运营片区" prop="optAreaCity" width="100"> </el-table-column>
              <el-table-column label="项目分级" prop="projectType" width="100"> </el-table-column>
              <el-table-column label="项目能级" prop="projectLevel" width="100"> </el-table-column>
              <el-table-column label="所属集团" prop="groupName" width="150"> </el-table-column>
              <el-table-column label="系统开通时间" prop="mallStartTime" width="180">
              </el-table-column>
              <el-table-column label="系统上线时间" prop="mallOnlineTime" width="180">
              </el-table-column>
              <el-table-column label="系统终验时间" prop="mallCheckTime" width="180">
              </el-table-column>
              <el-table-column label="服务到期时间" prop="mallEndTime" width="180">
              </el-table-column>
              <el-table-column label="商务经理" prop="bizManager" width="200">
                <template slot-scope="scope">
                  <span v-if="scope.row.bizManagerName">[{{ scope.row.bizManager }}]</span>
                  <span v-else>{{ scope.row.bizManager }}</span>
                  <span v-if="scope.row.bizManagerName">{{ scope.row.bizManagerName }}</span>
                </template>
              </el-table-column>
              <el-table-column label="项目经理" prop="projectManager" width="200">
                <template slot-scope="scope">
                  <span v-if="scope.row.projectManagerName">[{{ scope.row.projectManager }}]</span>
                  <span v-else>{{ scope.row.projectManager }}</span>
                  <span v-if="scope.row.projectManagerName">{{ scope.row.projectManagerName }}</span>
                </template>
              </el-table-column>
              <el-table-column label="运营经理" prop="custManager" width="200">
                <template slot-scope="scope">
                  <span v-if="scope.row.custManagerName">[{{ scope.row.custManager }}]</span>
                  <span v-else>{{ scope.row.custManager }}</span>
                  <span v-if="scope.row.custManagerName">{{ scope.row.custManagerName }}</span>
                </template>
              </el-table-column>
              <el-table-column label="客户负责人" prop="managerName" width="100"> </el-table-column>
              <el-table-column label="负责人职位" prop="managerPosition" width="100">
              </el-table-column>
              <el-table-column label="负责人电话" prop="managerPhone" width="120">
              </el-table-column>
              <el-table-column label="负责人邮箱" prop="managerEmail" width="150">
              </el-table-column>
              <el-table-column label="客户对接人" prop="connectorName" width="100">
              </el-table-column>
              <el-table-column label="对接人职位" prop="connectorPosition" width="100" />
              <el-table-column label="对接人电话" prop="connectorPhone" width="120" />
              <el-table-column label="对接人邮箱" prop="connectorEmail" width="150" />
              <el-table-column label="项目面积" prop="mallArea" width="100" />
              <el-table-column label="开业时间" prop="mallOpenTime" width="180" />
              <el-table-column label="流失情况" prop="lossStatus" width="100">
                <template slot-scope="scope">
                  {{ lossStatusEnum[scope.row.lossStatus] }}
                </template></el-table-column>
              <el-table-column label="流失时间" prop="lossTime" width="100" />
              <el-table-column label="流失原因" prop="lossReason" width="200" />
              <el-table-column label="流失原因分类" prop="lossType" width="150" />
              <el-table-column label="第三方供应商" prop="thirdSupplier" width="150" />
              <el-table-column label="操作" fixed="right" width="230"><template slot-scope="scope">
                  <el-button type="text" size="small" @click="edit(scope.row)" v-if="checkPermission('UpdateMallOperate')">编辑</el-button>
                  <el-button type="text" size="small" @click="showLossStatusDialog(scope.row)" v-if="checkPermission('LossStatusConfirm')">流失情况</el-button>
                  <el-button type="text" size="small" @click="showDisableDialog(scope.row)" v-if="scope.row.mallStatus == 1 && checkPermission('DisableMall')">冻结</el-button>
                  <el-button type="text" size="small" @click="showEnableDialog(scope.row)" v-if="scope.row.mallStatus == 0 && checkPermission('EnableMall')">启用</el-button>
                  <!-- <el-button
                    type="text"
                    size="small"
                    @click="showOnlineConfirmDialog(scope.row)"
                    v-if="checkPermission('OnlineConfirm')"
                    >上线确认</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="showLastCheckDialog(scope.row)"
                    v-if="checkPermission('LastCheckConfirm')"
                    >终验确认</el-button
                  > -->
                  <!-- <el-button
                    type="text"
                    size="small"
                    @click="showAttachmentDialog(scope.row)"
                    v-if="checkPermission('AttachmentManage')"
                    >附件管理</el-button
                  > -->
                  <el-button type="text" size="small" @click="goProjBoard(scope.row)" v-if="checkPermission('MallBulletinBoard')">项目看板</el-button>
                </template></el-table-column>
            </el-table>
          </transition>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        <div class="mg-pagination-box">
          <Pagination v-show="table.total > 0" :total="table.total" :autoScroll="false" :page.sync="table.pageIndex" :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <el-drawer ref="drawer" size="600px" title="项目信息列表-高级筛选" :before-close="handleClose" :visible.sync="isShow" direction="rtl" custom-class="demo-drawer">
      <div slot="title" class="demo-title">项目信息列表-高级筛选</div>
      <div class="demo-drawer__content" :style="{ height: contentHeight + 'px' }">
        <el-form ref="filterform" :model="form" label-width="140px" size="large" :rules="rules">
          <p class="line-tag mg-b-20">项目基础信息</p>
          <el-form-item label="城市" prop="mallCityId">
            <select-v2 :data="cityList" class="wd-350" v-model=" form.mallCityId" placeholder="请选择" clearable></select-v2>
            <!-- <el-select v-model="form.mallCityId" class="wd-350" filterable clearable placeholder="请选择">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in cityList" :key="item.id" :value="item.id" :label="item.name" />
            </el-select> -->
          </el-form-item>
          <el-form-item label="项目" prop="mallId">
            <!-- <el-select v-model="form.mallId" class="wd-350" clearable placeholder="请选择" filterable>
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in mallList" :key="item.id" :label="'[' + item.id + ']' + item.name" :value="item.id" />
            </el-select> -->
            <select-v2 :data="mallListAll" class="wd-350" v-model=" form.mallId" placeholder="请选择" clearable></select-v2>
          </el-form-item>
          <el-form-item label="上线状态" prop="mallOnlineStatus">
            <el-select v-model="form.mallOnlineStatus" class="wd-350" clearable placeholder="请选择">
              <el-option value="" label="全部" />
              <el-option :value="1" label="已上线" />
              <el-option :value="0" label="待上线" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目状态" prop="mallStatus">
            <el-select v-model="form.mallStatus" clearable placeholder="请选择" class="wd-350">
              <el-option value="" label="全部" />
              <el-option :value="1" label="正常" />
              <el-option :value="0" label="冻结" />
            </el-select>
          </el-form-item>
          <el-form-item label="使用环境" prop="mallEntType">
            <el-select v-model="form.mallEntType" placeholder="请选择" clearable class="wd-350">
              <el-option value="" label="全部"></el-option>
              <el-option :value="1" label="正式"></el-option>
              <el-option :value="2" label="测试"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="关键词" prop="dynamicWord">
            <el-input v-model="form.dynamicWord" clearable autocomplete="off" class="wd-350" placeholder="名称/英文名称/ID" />
          </el-form-item>
          <p class="line-tag mg-b-20">维保信息</p>

          <el-form-item label="维保状态">
            <el-select v-model="form.maintStatus" placeholder="请选择维保状态" clearable class="wd-350">
              <el-option value="" label="全部" />
              <el-option :value="0" label="待确认" />
              <el-option :value="1" label="正常" />
              <el-option :value="2" label="即将到期" />
              <el-option :value="3" label="已延期" />
              <el-option :value="4" label="已过期" />
              <el-option :value="5" label="已停用" />
            </el-select>
          </el-form-item>
          <el-form-item label="紧急延期">
            <el-select v-model="form.operateFlag" placeholder="请选择紧急延期" clearable class="wd-350">
              <el-option value="" label="全部" />
              <el-option :value="1" label="已开启" />
              <el-option :value="0" label="未开启" />
            </el-select>
          </el-form-item>
          <el-form-item label="当前生效时段" prop="nomalTime">
            <el-date-picker v-model="form.nomalTime" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" value-format="yyyy-MM-dd">
            </el-date-picker>
          </el-form-item>
          <p class="line-tag mg-b-20">运营信息</p>
          <el-form-item label="客户主责区域" prop="signAreaId">
            <el-select v-model="form.signAreaId" clearable placeholder="请选择客户主责区域" class="wd-350">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in signAreaOptions" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
          </el-form-item>
          <el-form-item label="签约片区" prop="signAreaCityId">
            <el-select v-model="form.signAreaCityId" placeholder="请选择签约片区" class="wd-350">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in signAreaCityOptions" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
          </el-form-item>
          <el-form-item label="运营区域" prop="optAreaId">
            <el-select v-model="form.optAreaId" placeholder="请选择运营区域" class="wd-350" clearable="">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in optAreaOptions" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
          </el-form-item>
          <el-form-item label="运营片区" prop="optAreaCityId">
            <el-select v-model="form.optAreaCityId" placeholder="请选择运营片区" class="wd-350">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in optAreaCityOptions" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目分级" prop="projectTypeId">
            <el-select v-model="form.projectTypeId" class="wd-350">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in projectTypeOptions" :key="item.code" :label="'(' + item.code + ')' + item.name" :value="item.code"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="项目能级" prop="projectLevelId">
            <el-select v-model="form.projectLevelId" class="wd-350">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in projectLevelOptions" :key="item.code" :label="'(' + item.code + ')' + item.name" :value="item.code"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="流失情况" prop="lossStatus">
            <el-select v-model="form.lossStatus" placeholder="请选择流失情况" clearable="" class="wd-350">
              <el-option label="全部" value=""></el-option>
              <el-option v-for="item in lossStatusOptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-form>
      </div>
      <div class="demo-drawer__footer pd-r-20">
        <el-button class="mg-t-30" type="primary" size="medium" @click="confirmHandle">确 定</el-button>
        <el-button size="medium" @click="cancelHandle">取 消</el-button>
      </div>
    </el-drawer>

    <LossStatusDialog ref="LossStatusDialog" :visible.sync="lossStatusDialogVisable"></LossStatusDialog>

    <!-- <OnlineConfirmDialog
      ref="OnlineConfirmDialog"
      :visible.sync="onlineConfirmDialogVisable"
    ></OnlineConfirmDialog> -->

    <!-- <LastCheckDialog ref="LastCheckDialog" :visible.sync="lastCheckDialogVisable"></LastCheckDialog> -->

    <AttachmentDialog ref="AttachmentDialog"></AttachmentDialog>

    <!-- 启用提醒弹窗 -->
    <el-dialog title="提示" :visible.sync="enableDialogVisible" width="30%" @close="enableDialogVisible = false">
      <span>确认启用该项目吗？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="enableDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="updateMallStatus(1)">确 定</el-button>
      </span>
    </el-dialog>

    <!-- 冻结提醒弹窗 -->
    <el-dialog title="提示" :visible.sync="disableDialogVisible" width="30%" @close="disableDialogVisible = false">
      <span>确认冻结该项目吗？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="disableDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="updateMallStatus(0)">确 定</el-button>
      </span>
    </el-dialog>

    <!-- 流程情况确认 -->
    <el-dialog title="流程情况确认" :visible.sync="lossStatusConfirmDialogVisible" width="30%" @close="lossStatusConfirmDialogVisible = false">
      <span>是否需要变更流失情况？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="lossStatusConfirmDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="showLossStatusDialog2()">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  getMallBriList,
  getMultipleBasicData,
  getRegionListByLevel,
  getGroupBriList,
  getCmsUserList
} from "@/api/service";
import { getList, updateMallStatus } from "@/api/operate";
import EmptyArea from "@/components/MP/empty";
import SelectV2 from "@/components/SelectV2";
import LossStatusDialog from "./components/lossStatus";
import LastCheckDialog from "./components/lastCheck";
import OnlineConfirmDialog from "./components/onlineConfirm";
import AttachmentDialog from "./components/attachment";
export default {
  name: "OperateList",
  components: {
    Pagination,
    EmptyArea,
    LossStatusDialog,
    LastCheckDialog,
    OnlineConfirmDialog,
    AttachmentDialog,
    SelectV2
  },
  data() {
    return {
      lossStatusEnum: {
        1: "未流失",
        2: "已流失",
        3: "潜在流失"
      },
      cityLevelEnum: {
        1: "一线城市",
        2: "二线城市",
        3: "三线城市",
        4: "四线城市",
        5: "五线城市",
        11: "新一线城市"
      },
      lossStatusOptions: [
        {
          label: "未流失",
          value: 1
        },
        {
          label: "已流失",
          value: 2
        },
        {
          label: "潜在流失",
          value: 3
        }
      ],

      searchData: {
        mallEntType: 1
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      cityList: [],
      mallList: [],
      mallListAll: [],
      groupList: [],
      optAreaOptions: [],
      optAreaCityOptions: [],
      signAreaOptions: [],
      signAreaCityOptions: [],
      projectTypeOptions: [],
      projectLevelOptions: [],
      itemPrimaryOptions: [],
      lastQuery: 1,
      rules: {},
      form: {},
      isShow: false,
      isAdvancedSearch: false,
      contentHeight: window.innerHeight - 158,
      lossStatusDialogVisable: false,
      lastCheckDialogVisable: false,
      onlineConfirmDialogVisable: false,
      disableDialogVisible: false,
      enableDialogVisible: false,
      lossStatusConfirmDialogVisible: false,
      attachmentDialogVisible: false,
      ableId: null,
      ableMallId: null,
      ableRow: null,
      custManagerOptions: []
    };
  },
  mounted() {
    this.getMultipleBasicData();
    this.getMallBriList();
    this.getGroupBriList();
    this.getRegionListByLevel();
    this.searchHandle();
    this.getCmsUserList();
  },
  methods: {
    async getCmsUserList() {
      const res = await getCmsUserList({});
      if (res.m === 1 && res.d?.data) {
        // this.custManagerOptions = res.d.data;
        this.custManagerOptions = res.d.data.map(item => {
          return {
            value: item.id + "",
            label: `[${item.name}]${item.realName || item.nickName}`
          };
        });
      }
    },
    async getMultipleBasicData() {
      // 1-运营区域 12-运营片区 13-项目分级 14-项目能级 22-项目一级分类
      let req = { codeArray: [1, 12, 13, 14, 22] };
      let res = await getMultipleBasicData(req);

      this.optAreaOptions = res.d.data["1"] || {};
      this.signAreaOptions = res.d.data["1"] || {};
      this.optAreaCityOptions = res.d.data["12"] || {};
      this.signAreaCityOptions = res.d.data["12"] || {};
      this.projectTypeOptions = res.d.data["13"] || {};
      this.projectLevelOptions = res.d.data["14"] || {};
      this.itemPrimaryOptions = res.d.data["22"] || {};
    },
    // 分页函数
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList(this.lastQuery);
    },
    // 高级查询框展示和复制
    seniorHandle() {
      this.form = { ...this.form, ...this.searchData };
      this.isShow = true;
    },
    handleClose() {
      this.isShow = false;
    },
    cancelHandle() {
      this.isShow = false;
    },
    // 刷新
    refreshHandle() {
      if (this.lastQuery == 1) {
        this.searchHandle();
      } else {
        this.confirmHandle();
      }
    },
    // 普通查询
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList(1);
      this.lastQuery = 1;
    },
    // 高级查询
    confirmHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.isShow = false;
      this.getList(2);
      this.lastQuery = 2;
    },
    // 查询商场列表
    async getMallBriList() {
      let res = await getMallBriList();
      //this.mallList = res.d.data || {};
      const result = res.d.data || [];
      this.mallList = result.map(item => {
        return {
          value: item.id + "",
          label: `[${item.id}]${item.name}`
        };
      });
      let all = [{ value: "", label: "全部" }];
      this.mallListAll = [...all, ...this.mallList];
    },
    selectChange(val) {
      console.log("下拉框选择的值", val);
    },
    //加载集团下拉数据
    async getGroupBriList() {
      let res = await getGroupBriList();
      // this.groupList = res.d.data || {};
      const result = res.d.data || [];
      this.groupList = result.map(item => {
        return {
          value: item.id + "",
          label: item.name
        };
      });
    },
    // 查询城市列表
    async getRegionListByLevel() {
      let req = { level: 2 };
      let res = await getRegionListByLevel(req);
      //this.cityList = res.d.d.data || {};
      const result = res.d.d.data || [];
      let citys = result.map(item => {
        return {
          value: item.id + "",
          label: item.name
        };
      });
      let all = [{ value: "", label: "全部" }];
      this.cityList = [...all, ...citys];
    },
    // 调用后台列表查询接口
    async getList(type) {
      let submitdata = {};
      // 1-普通查询 2-高级筛选
      if (1 == type) {
        submitdata = { ...this.searchData, ...this.table };
        if (submitdata.mallEndTime != null) {
          submitdata.startDate = submitdata.mallEndTime[0];
          submitdata.endDate = submitdata.mallEndTime[1];
        }
      } else {
        submitdata = { ...this.form, ...this.table };
        if (submitdata.nomalTime != null) {
          submitdata.nomalStartDate = submitdata.nomalTime[0];
          submitdata.nomalEndDate = submitdata.nomalTime[1];
        }
      }

      let res = await getList(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    // 导出excel
    async exportHandle() {
      let submitdata = {};
      // 1-普通查询 2-高级筛选
      if (1 == this.lastQuery) {
        submitdata = { ...this.searchData };
        if (submitdata.mallEndTime != null) {
          submitdata.startDate = submitdata.mallEndTime[0];
          submitdata.endDate = submitdata.mallEndTime[1];
        }
      } else {
        submitdata = { ...this.form };
        if (submitdata.nomalTime != null) {
          submitdata.nomalStartDate = submitdata.nomalTime[0];
          submitdata.nomalEndDate = submitdata.nomalTime[1];
        }
      }

      location.href = `${
        process.env.VUE_APP_PMSAPI
      }/operateInfo/info/getOperateExcel${this.obj2Param(submitdata)}`;
    },
    // 编辑
    edit(row) {
      this.$router.push({
        name: "operateEdit",
        query: { id: row.id }
      });
    },
    // 把参数拼接成url
    obj2Param(obj) {
      var url = "";
      for (var key in obj) {
        if (obj[key] != null) {
          url += "&" + key + "=" + obj[key];
        }
      }
      if (url != "") {
        url.slice(0, 1);
        url = "?" + url;
      }
      return url;
    },
    //打开流失情况维护弹窗
    showLossStatusDialog(row) {
      this.lossStatusDialogVisable = true;
      this.$refs.LossStatusDialog.onOpen(row, this.lastQuery);
    },
    showLossStatusDialog2() {
      this.lossStatusConfirmDialogVisible = false;
      this.lossStatusDialogVisable = true;
      this.$refs.LossStatusDialog.onOpen(this.ableRow, this.lastQuery);
    },
    //打开上线确认维护弹窗
    showOnlineConfirmDialog(row) {
      this.onlineConfirmDialogVisable = true;
      this.$refs.OnlineConfirmDialog.onOpen(row, this.lastQuery);
    },
    //打开终验确认维护弹窗
    showLastCheckDialog(row) {
      this.lastCheckDialogVisable = true;
      this.$refs.LastCheckDialog.onOpen(row, this.lastQuery);
    },
    showEnableDialog(row) {
      this.enableDialogVisible = true;
      this.ableId = row.id;
      this.ableMallId = row.mallId;
      this.ableRow = row;
    },
    showDisableDialog(row) {
      this.disableDialogVisible = true;
      this.ableId = row.id;
      this.ableMallId = row.mallId;
      this.ableRow = row;
    },
    updateMallStatus(status) {
      var req = { id: this.ableId, mallId: this.ableMallId, mallStatus: status };
      updateMallStatus(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.getList(this.lastQuery);
          this.showLossStatusConfirm();
        } else {
          this.$message.error(msg);
        }
      });
    },
    showLossStatusConfirm() {
      this.enableDialogVisible = false;
      this.disableDialogVisible = false;
      this.lossStatusConfirmDialogVisible = true;
    },
    showAttachmentDialog(row) {
      this.$refs.AttachmentDialog.onOpen(row);
    },
    goProjBoard(row) {
      window.open(
        `${process.env.VUE_APP_ROOT}a/pms2/projectboard/index?mallId=${row.mallId}`,
        "_blank"
      );
    }
  }
};
</script>
<style scoped lang="scss">
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
}
.demo-drawer__footer {
  text-align: right;
}
.mg-search-num {
  color: #909399;
}
.demo-title {
  font-size: 18px;
  color: #444;
}
::v-deep.birthMonthDay-Select {
  .el-icon-d-arrow-left,
  .el-icon-d-arrow-right {
    display: none;
  }
}

.wd-158 {
  width: 158px;
}
</style>
