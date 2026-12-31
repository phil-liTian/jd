<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="80"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="广告标题" prop="advertisingTitle">
        <el-input v-clearEmoij v-model.trim="listQuery.advertisingTitle" placeholder="请输入广告标题" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="广告状态" prop="status">
        <el-select
          v-model="listQuery.status"
          placeholder="请选择广告状态"
          clearable
        >
          <el-option
            v-for="item in advertisingOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>
    </el-form>
    <div class="addNew_btn">
      <el-button type="primary" v-permission="['POST /admin/advertisingManagement/saveOrUpdate']" @click="addFrom">创建广告素材</el-button>
      <el-button type="primary" v-permission="['POST /admin/advertisingManagement/saveAdvertisingPut']" @click="advertisingOptionsPutting()">广告投放一览</el-button>

    </div>
    <!-- 查询结果 -->
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" min-width="80" label="广告ID" prop="id" />

      <el-table-column align="center" width="150px" show-overflow-tooltip="" label="广告标题" prop="advertisingTitle" />

      <el-table-column align="center" width="120px" label="广告图片" prop="advertisingImgUrl">
        <template v-slot="scope">
          <el-image v-if="scope.row.advertisingImgUrl" :src="scope.row.advertisingImgUrl" style="width: 100px; height: 60px" alt="" fit="contain" />
        </template>
      </el-table-column>

      <el-table-column align="center" width="200px" label="生效时间">
        <template v-slot="scope">
          <div>{{ scope.row.effectiveBeginTime }}至</div>
          <div>{{ scope.row.effectiveEndTime }}</div>
        </template>
      </el-table-column>
      <!--      <el-table-column align="center" width="100px" label="广告位置">
        <template v-slot="scope">
          <div>{{ advertisingTypeList?.find(i => i.value === scope.row.advertisingType)?.label ?? '&#45;&#45;' }}</div>
        </template>
      </el-table-column>-->

      <el-table-column align="center" show-overflow-tooltip="" width="150" label="跳转链接" prop="advertisingSkipUrl">
        <template v-slot="scope">
          {{ formatValue(scope.row.advertisingSkipUrl) }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="PV" prop="pv" />
      <el-table-column align="center" label="UV" prop="uv" />
      <el-table-column align="center" label="最后编辑" prop="updateByUserName" />
      <el-table-column align="center" width="130" label="最后更新时间" prop="updateTime" />
      <el-table-column align="center" label="生效状态">
        <template v-slot="scope">
          <span>{{ filterRow(scope.row.effectiveEndTime) }}</span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" width="260" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            v-if="filterRow(scope.row.effectiveEndTime) === '已生效'"
            type="primary"
            size="small"
            v-permission="['POST /admin/advertisingManagement/saveAdvertisingPut']"
            @click="toPut(scope.row)">广告投放
          </el-button>
          <el-button
            v-if="filterRow(scope.row.effectiveEndTime) === '已生效'"
            type="primary"
            v-permission="['POST /admin/advertisingManagement/saveOrUpdate']"
            size="small"
            @click="updateFrom(scope.row)">编辑
          </el-button>
          <el-button
            v-permission="['GET /admin/advertisingManagement/del']"
            type="danger"
            size="small"
            @click="del(scope.row.id)">删除
          </el-button>
        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />
  </div>
  <!-- 添加或修改对话框 -->
  <lz-dialog style="width: 800px" :title="textMap[dialogStatus]" v-model="dialogFormVisible">
    <el-form
      ref="dataForm"
      :rules="rules"
      :model="dataForm"
      label-position="left"
      label-width="130px"
      style="margin-left:50px;">
      <el-form-item label="广告标题" prop="advertisingTitle">
        <el-input v-clearEmoij style="width: 458px" v-model.trim="dataForm.advertisingTitle" type="text" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item label="广告类型" prop="advertisingType">
        <el-select style="width: 458px" v-model="dataForm.advertisingType" @change="selectChange" type="text" maxlength="10" show-word-limit>
          <el-option
            v-for="item in advertisingTypeList"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="生效时间" prop="effectiveEndTime">
        <el-date-picker
          disabled
          v-model="dataForm.effectiveBeginTime"
          format="YYYY-MM-DD HH:mm:ss"
          value-format="YYYY-MM-DD HH:mm:ss"
          type="datetime"
          placeholder="生效开始时间"
        />
        <span style="margin-right: 10px; margin-left: 5px;"> ~ </span>
        <el-date-picker
          v-model="dataForm.effectiveEndTime"
          :disabled-date="disabledDate"
          format="YYYY-MM-DD HH:mm:ss"
          value-format="YYYY-MM-DD HH:mm:ss"
          type="datetime"
          :editable="false"
          @change="changeEndTime"
          placeholder="生效结束时间"
        />
        <!--        <el-date-picker-->
        <!--          v-model="dataForm.effectiveTime"-->
        <!--          type="datetimerange"-->
        <!--          :picker-options="pickerOptions0"-->
        <!--          class="basic-basicdata-content-timeinput"-->
        <!--          :clearable="false"-->
        <!--          @change="selectTime"-->
        <!--          end-placeholder="请选择结束生效时间" />-->

        <!--        <el-input style="width: 350px" v-model="dataForm.effectiveTime" type="text" maxlength="10" show-word-limit />-->
      </el-form-item>
      <el-form-item label="广告图片" prop="advertisingImgUrl">
        <!--        :maxFileSize mb限制-->
        <!--        <pic-select v-model="popup.logoUrl" :picWidth="630" :picHeight="660" picFormatTip="图片尺寸630*660，1M以内jpg、jpeg、gif、png格式图片上传" @change="handlePic3Change" />-->
        <pic-select v-model="dataForm.advertisingImgUrl" :max-file-size="5" @change="handlePicChange" :picWidth="0" :picHeight="0" :picFormatTip="`仅支持jpg/jpeg/png格式，建议尺寸： ${imgSizeList.find(i => i.value === dataForm.advertisingType)?.label ?? '710*260'}，大小不超过2MB`" :maxFileSize="5" />
      </el-form-item>
      <el-form-item label="链接">
        <el-input v-clearEmoij clearable style="width: 458px" v-model.trim="dataForm.advertisingSkipUrl" type="text" maxlength="100" show-word-limit />
        <div>
          <div style="font-size: 12px;">
            内部链接示例：/pages/activity/activityList （活动专题页）
          </div>
          <div style="font-size: 12px; margin-top: -15px">
            外部链接示例：https://www.baidu.com（域名需要小程序开白）
          </div>
        </div>
      </el-form-item>

    </el-form>
    <template #footer>
      <span style="display: flex; justify-content: center">
        <el-button type="primary" @click="submit" v-debounce>确定</el-button>
        <el-button @click="dialogFormVisible = false">取消</el-button>
      </span>
    </template>

  </lz-dialog>

  <!-- 广告投放对话框 -->
  <lz-dialog style="width: 800px" @close="filterText = ''" title="广告投放" v-model="dialogFormAdvertising">
    <lz-tip-pane>
      广告投放说明：<br>
      1、同一个广告位置投放的广告默认展示在最后一个位置<br>
      2、每个广告位置最多可以添加6个广告，超出数量的广告，将不能投放
    </lz-tip-pane>
    <div class="advertising-put-in">
      <div class="advertising-put-in-title">广告位置</div>
      <el-row
        class="advertising-put-in-window"
        :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
        <el-col :span="24" class="put-in-window-row-half">
          <el-input style="width: 400px" v-clearEmoij v-model.trim="filterText" placeholder="请输入名称" maxlength="30" show-word-limit />
          <el-scrollbar class="grid-content ep-bg-purple" v-if="dialogFormAdvertising" style="height: 400px;margin-top: 20px">
            <el-tree
              v-show="showTree1"
              ref="treeRef"
              :data="treeData"
              :default-checked-keys="treeDataDefault"
              show-checkbox
              :emptyText="emptyText"
              node-key="id"
              highlight-current
              accordion
              :filter-node-method="filterNode"
              @check="handleNodeClick"
              :props="{ label: 'name', children: 'childNode', disabled: 'disabled1' }"
            />
            <el-tree
              v-show="showTree2"
              ref="treeRef1"
              :data="treeData1"
              :default-checked-keys="treeDataDefault1"
              show-checkbox
              :emptyText="emptyText"
              node-key="id"
              highlight-current
              accordion
              :filter-node-method="filterNode"
              @check="handleNodeClick"
              :props="{ label: 'name', children: 'childNode', disabled: 'disabled1' }"
            />

          </el-scrollbar>
        </el-col>
        <!--        <el-col :span="12" class="put-in-window-row-half">
          <div class="grid-content ep-bg-purple-light">
            <div>
              <el-input v-clearEmoij v-model.trim="searchData" clearable size="mini" style="width: 290px;" placeholder="请输门店名称" maxlength="30" show-word-limit />
              <el-button type="primary" @click="searchList()" size="mini" style="margin-left: 20px">查询</el-button>
            </div>
            <div style="display: flex;justify-content: right;margin: 10px 0;">
              <el-button type="text" @click="clearAll()" size="mini" style="margin-left: 20px">全部清除</el-button>
            </div>
            <div>
              <el-tabs stretch="false" style="margin: 0 20px" v-model="activeNum">
                <el-tab-pane label="首页/商城" name="0">
                  <el-scrollbar class="put-in-window-scroll">
                    <el-tag
                      v-for="tag in selectList"
                      :key="tag.name"
                      v-show="(tag.type === 1 || tag.type === 2 || tag.type === 6) && tag.search"
                      closable
                      size="medium"
                      style="width: 100%;margin: 5px 0;height:30px;justify-content: space-between"
                      @close='closeTag(tag, tag.type)'
                      :type="tag.type">
                      {{ tag.name }}
                    </el-tag>
                    <div style="text-align: center" v-show="selectList.filter(item => item.type === 1 || item.type === 2 || item.type === 6).length <= 0">暂无数据</div>
                  </el-scrollbar>
                </el-tab-pane>
                &lt;!&ndash;                <el-tab-pane label="服务区" name="1">&ndash;&gt;
                &lt;!&ndash;                  <el-scrollbar class="put-in-window-scroll">&ndash;&gt;
                &lt;!&ndash;                    <el-tag&ndash;&gt;
                &lt;!&ndash;                      v-for="tag in selectList"&ndash;&gt;
                &lt;!&ndash;                      :key="tag.name"&ndash;&gt;
                &lt;!&ndash;                      v-show="tag.type === 3 && tag.search"&ndash;&gt;
                &lt;!&ndash;                      closable&ndash;&gt;
                &lt;!&ndash;                      size="medium"&ndash;&gt;
                &lt;!&ndash;                      style="width: 100%;margin: 5px 0;justify-content: space-between;height:30px"&ndash;&gt;
                &lt;!&ndash;                      @close='closeTag(tag, tag.type)'&ndash;&gt;
                &lt;!&ndash;                      :type="tag.type">&ndash;&gt;
                &lt;!&ndash;                      {{ tag.name }}&ndash;&gt;
                &lt;!&ndash;                    </el-tag>&ndash;&gt;
                &lt;!&ndash;                    <div style="text-align: center" v-show="selectList.filter(item => item.type === 3).length <= 0">暂无数据</div>&ndash;&gt;
                &lt;!&ndash;                  </el-scrollbar>&ndash;&gt;
                &lt;!&ndash;                </el-tab-pane>&ndash;&gt;
                &lt;!&ndash; <el-tab-pane label="门店" name="2">
                  <el-scrollbar class="put-in-window-scroll">
                    <el-tag
                      v-for="tag in selectList"
                      :key="tag.id"
                      v-show="tag.type === 4 && tag.search"
                      closable
                      size="medium"
                      @close='closeTag(tag, tag.type)'
                      style="width: 100%;margin: 5px 0;justify-content: space-between;height:30px">
                      {{ tag.name }}
                    </el-tag>
                    <div style="text-align: center" v-show="selectList.filter(item => item.type === 4).length <= 0">暂无数据</div>
                  </el-scrollbar>
                </el-tab-pane> &ndash;&gt;
              </el-tabs>
            </div>
          </div>
        </el-col>-->
      </el-row>
    </div>
    <template #footer>
      <span style="display: flex; justify-content: center">
        <el-button type="primary" @click="putInCheck" v-debounce>确定</el-button>
        <el-button @click="dialogFormAdvertising = false">取消</el-button>
      </span>
    </template>
  </lz-dialog>

  <!-- 一览对话框 -->
  <!--  <lz-dialog style="width: 90vw" title="广告投放一览" v-model="dialogFormPutIn">-->
  <!--    <advertisement-putting v-if="dialogFormPutIn" />-->
  <!--    <div class="dialog-footer">-->
  <!--      <slot name="footer" />-->
  <!--      <el-button @click="dialogFormPutIn = false">取消</el-button>-->
  <!--    </div>-->
  <!--  </lz-dialog>-->

  <!-- 投放检查弹窗 -->
  <lz-dialog style="width: 500px" title="广告投放一览" v-model="checkProp">
    <div>以下广告位置已满6个广告，无法投放，是否继续投放？</div>
    <div>不可投放广告位置如下：</div>
    <div v-if="!!failList">{{failList}}</div>
    <div class="dialog-footer">
      <slot name="footer" />
      <el-button @click="putIn">确认</el-button>
      <el-button @click="checkProp = false">取消</el-button>
    </div>
  </lz-dialog>
</template>

<style lang="scss" scoped>
.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}

.advertising-put-in {
  margin-top: 20px;
  display: flex;

  .advertising-put-in-title {
    position: relative;
    margin-left: 10px;
  }

  .advertising-put-in-window {
    width: 600px;
    padding: 10px;
    min-height: 500px;
    margin: 0 0 100px 20px;

    .put-in-window-row-half {
      padding: 10px;
    }

    /*.put-in-window-row-half:first-child {
      border-right: 2px solid #ccc;
    }*/
  }

  .put-in-window-scroll {
    max-height: 310px;
  }

  .put-in-window-scroll::-webkit-scrollbar {
    display: none
  }

  .advertising-put-in-title:before {
    content: '*';
    color: #f56c6c;
    position: absolute;
    top: 2px;
    left: -10px;
  }
}

</style>

<script>
import { getList, saveOrUpdate, del, shopTreeList, saveAdvertisingPut, checkPut, getPutList } from '@/api/advertisingManagement';
import { ElMessage, ElMessageBox } from 'element-plus';
import service from '../../service';
import router from '../../router';
import { isArray } from 'lodash';

export default {
  name: 'advertisingManagement',
  watch: {
    filterText(val) {
      this.$refs.treeRef.filter(val);
      this.$refs.treeRef1.filter(val);
      if (val === '') {
        this.emptyText = '';
      } else {
        this.emptyText = '';
      }
    },
  },
  data() {
    return {
      userInfo: {},
      list: [],
      total: 0,
      listLoading: true,
      dialogFormVisible: false,
      dialogStatus: '',
      textMap: {
        update: '更新广告素材',
        create: '创建广告素材',
      },
      dataForm: {
        userId: '',
        id: '',
        advertisingTitle: '',
        effectiveBeginTime: '',
        effectiveEndTime: '',
        advertisingImgUrl: '',
        advertisingSkipUrl: '',
        advertisingType: '',
      },
      listQuery: {
        pageNo: 1,
        pageSize: 20,
        advertisingTitle: '',
        status: null,
      },
      advertisingOptions: [
        {
          value: '',
          label: '全部',
        }, {
          value: 1,
          label: '已生效',
        }, {
          value: 2,
          label: '已过期',
        }],
      advertisingTypeList: [
        {
          value: 11,
          label: '首页头部广告',
        }, {
          value: 12,
          label: '首页腰部广告',
        }, {
          value: 13,
          label: '交投专区广告',
        }, {
          value: 14,
          label: '活动专区广告',
        },
      ],
      imgSizeList: [
        {
          value: 11,
          label: '790*950',
        }, {
          value: 12,
          label: '720*150',
        }, {
          value: 13,
          label: '790*440',
        }, {
          value: 14,
          label: '790*720',
        },
      ],
      channelOptions: [],
      detailDialogVisible: false,
      goodsDetail: '',
      orderDialogVisible: false,
      orderDetail: {
        orderDetailList: [],
      },
      rules: {
        advertisingTitle: [
          {
            required: true,
            message: '广告标题不能为空',
            trigger: 'blur',
          },
        ],
        effectiveEndTime: [
          {
            required: true,
            message: '生效时间不能为空',
            trigger: ['blur', 'change'],
          },
        ],
        advertisingImgUrl: [
          {
            required: true,
            message: '广告图片不能为空',
            trigger: ['blur', 'change'],
          },
        ],
        advertisingType: [
          {
            required: true,
            message: '广告位置不能为空',
            trigger: 'blur',
          },
        ],
      },
      refundDialogVisible: false,
      serveDialogVisible: false,
      logisticsDialogVisible: false,
      downloadLoading: false,
      shopDict: {},
      rowDetail: {},
      afterSaleType: 1,
      refundLoading: false,
      // 广告投放start
      dialogFormAdvertising: false,
      filterText: '',
      selectList: [],
      selectListTemp: [],
      activeNum: '0',
      dialogFormPutIn: false,
      treeData: [],
      treeData1: [],
      treeDataDefault: [],
      treeDataDefault1: [],
      searchData: '',
      putId: '',
      firstCheck: [],
      failList: '',
      appShopPage: [],
      serviceList: [],
      shopList: [],
      checkProp: false,
      showTree1: true,
      showTree2: true,
      emptyText: '',
      tempServiceList: 0,
    };
  },
  created() {
    localStorage.getItem('user');
    this.userInfo = JSON.parse(localStorage.getItem('user'));
    this.getList();
    this.getTreeList();
  },
  methods: {
    // 清除表单验证
    handlePicChange() {
      this.$refs.dataForm.clearValidate('advertisingImgUrl');
    },
    disabledDate(time) {
      return time.getTime() < Date.now() - 8.64e7;
    },
    formatValue(val) {
      return val ?? '—';
    },
    filterRow(val) {
      const newDate = new Date().getTime();
      const selectDate = new Date(val).getTime();
      if (newDate > selectDate) {
        return '已过期';
      }
      return '已生效';
    },
    toPut(row) {
      this.selectList.length = 0;
      this.activeNum = '0';
      this.searchData = '';
      this.treeDataDefault.length = 0;
      this.treeDataDefault1.length = 0;
      this.putId = row.id;
      this.getShowData();
      this.dialogFormAdvertising = true;
    },
    getList() {
      this.listLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.list = response.data.data.records;
          this.total = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
    },
    search() {
      this.listQuery.pageNo = 1;
      this.getList();
    },
    reset() {
      this.listQuery.advertisingTitle = '';
      this.listQuery.status = null;
      this.getList();
    },
    clearFrom() {
      Object.keys(this.dataForm)
        .forEach((key) => {
          this.dataForm[key] = '';
        });
      if (this.$refs.dataForm !== undefined) {
        this.$refs.dataForm.clearValidate();
      }
    },
    addFrom() {
      this.dialogStatus = 'create';
      this.dialogFormVisible = true;
      this.clearFrom();
      this.dataForm.effectiveBeginTime = this.formattedTime(new Date().getTime());
    },
    updateFrom(row) {
      this.dialogStatus = 'update';
      this.dialogFormVisible = true;
      this.clearFrom();
      this.dataForm = { ...row };
    },
    selectChange() {
      this.$refs.dataForm.clearValidate('advertisingType');
    },
    submit() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          const reg = /^(https|\/pages)/g;
          if (this.dataForm.advertisingSkipUrl !== '' && !this.dataForm.advertisingSkipUrl.match(reg)) {
            ElMessage.error({ message: '请按示例格式配置链接地址' });
            return;
          }
          this.dataForm.userId = this.userInfo.user.id;
          saveOrUpdate(this.dataForm)
            .then((response) => {
              this.dialogFormVisible = false;
              this.getList();
              ElMessage.success({
                title: '成功',
                message: '操作成功',
              });
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },
    changeEndTime(val) {
      const date = new Date(val).getTime();
      const now = new Date().getTime();
      if (date < now) {
        ElMessage.error('结束时间不能小开始时间');
        this.dataForm.effectiveEndTime = '';
      }
    },
    // 时间格式化
    formattedTime(val) {
      const date = new Date(val);
      const year = date.getFullYear();
      const month = (`0${date.getMonth() + 1}`).slice(-2);
      const day = (`0${date.getDate()}`).slice(-2);
      const hour = (`0${date.getHours()}`).slice(-2);
      const minute = (`0${date.getMinutes()}`).slice(-2);
      const second = (`0${date.getSeconds()}`).slice(-2);
      return `${year}-${month}-${day} ${hour}:${minute}:${second}`;
    },
    del(id) {
      ElMessageBox.confirm('是否确认删除该广告?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          const param = {
            id,
            userId: this.userInfo.user.id,
          };
          del(param)
            .then((response) => {
              ElMessage.success('删除成功');
              this.getList();
            })
            .catch(() => {
              ElMessage.error('删除失败');
            });
        });
    },
    getElderName(list = [], str) {
      if (list.length > 0) {
        list.forEach((item) => {
          item.searchStr = str + item.name;
          if (isArray(item.childNode) && item.childNode.length > 0) {
            this.getElderName(item.childNode, item.searchStr);
          }
        });
      }
    },

    /* 广告投放start */
    getTreeList() {
      const that = this;
      shopTreeList({ shopName: '' })
        .then((res) => {
          if (res.data.errno === 0) {
            that.treeData = res.data.data;
            that.treeData.forEach((item, index) => {
              if (item.type === 3) {
                that.treeData.splice(index, 1);
              }
            });
            that.treeData1 = that.treeData.filter((item) => item.type === 4);
            that.treeData = that.treeData.filter((item) => item.type !== 4);
            that.getElderName(that.treeData, '');
            that.getElderName(that.treeData1, '');
          }
        });
    },

    handleNodeClick(obj, chekedList) {
      console.log(obj);
      console.log(chekedList);
      // this.treeDataDefault = chekedList.checkedKeys;
      let tempArr = [];
      if (obj.type === 4) {
        tempArr = this.selectList.filter((item) => item.type !== 4);
      } else {
        tempArr = this.selectList.filter((item) => item.type === 4);
      }
      this.selectList.length = 0;
      const tempArr1 = chekedList.checkedNodes.filter((item, index) => {
        item.search = true;
        return item.childNode === null || !Object.hasOwn(item, 'childNode');
      });
      if (obj.type === 4) {
        this.selectList = [...tempArr, ...tempArr1];
      } else {
        this.selectList = [...tempArr1, ...tempArr];
      }

      console.log(this.selectList);
    },

    filterNode(value, data) {
      if (!value) return true;
      return data.searchStr.indexOf(value) !== -1;
    },

    closeTag(row, type) {
      console.log(row);
      if (type === 4) {
        this.$refs.treeRef1.setChecked(row.id, false, true);
      } else {
        this.$refs.treeRef.setChecked(row.id, false, true);
      }
      this.selectList = this.selectList.filter((item) => item.id !== row.id);
    },

    searchList() {
      if (this.searchData === '') {
        this.selectList.forEach((item) => {
          item.search = true;
        });
        return;
      }
      this.selectList.forEach((item) => {
        if (item.name.split(this.searchData).length > 1) {
          item.search = true;
        } else {
          item.search = false;
        }
      });
      console.log(this.selectList);
    },

    clearAll() {
      const tempArr = this.selectList;
      this.$refs.treeRef.setCheckedKeys([]);
      this.$refs.treeRef1.setCheckedKeys([]);
      tempArr.length = 0;
    },

    putIn() {
      const _this = this;
      if (this.selectListTemp.length <= 0 && this.tempServiceList <= 0) {
        ElMessage.warning('暂无可投放位置，请重新选择后投放');
        _this.checkProp = false;
      } else {
        saveAdvertisingPut({
          advertisingId: this.putId,
          putList: this.selectListTemp,
        })
          .then((res) => {
            if (res.data.errno === 0) {
              _this.dialogFormAdvertising = false;
              _this.checkProp = false;
              if (this.tempServiceList > 0 && this.selectListTemp.length === 0) {
                ElMessage.success('清空成功!');
              } else {
                ElMessage.success('投放成功!');
              }
            }
          })
          .catch((res) => {
            ElMessage.error(res.data.message);
          });
      }
    },

    putInCheck() {
      let tempArr = [];
      const _this = this;
      tempArr = this.selectList.map((item) => ({
        advertisingId: this.putId, // 广告id
        putType: item.type, // 投放类型(1：小程序首页，2：小程序商城页，3：服务区，4：门店，5：自定义页面)
        putTargetId: item.id, // 投放目标id
        putTargetName: item.name, // 投放目标名称
      }));
      checkPut(tempArr)
        .then((res) => {
          this.failList = '';
          this.firstCheck = [];
          this.appShopPage = [];
          this.serviceList = [];
          this.shopList = [];
          this.selectListTemp = [];
          if (res.data.errno === 0) {
            if (res.data.data.successList.length > 0) {
              _this.selectListTemp = res.data.data.successList;
            }
            if (res.data.data.failList.length > 0) {
              this.failList = res.data.data.failList.map((item) => item?.putTargetName).join('，') ?? '';
              res.data.data.failList.forEach((item) => {
                switch (item.putType) {
                  case 1:
                    this.firstCheck.push(item);
                    break;
                  case 2:
                    this.appShopPage.push(item);
                    break;
                  case 3:
                    this.serviceList.push(item);
                    break;
                  case 4:
                    this.shopList.push(item);
                    break;
                  default:
                    break;
                }
                this.checkProp = true;
              });
            } else {
              ElMessageBox.confirm('确定投放？', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning',
              })
                .then(() => {
                  _this.putIn();
                })
                .catch(() => {
                });
            }
          }
        })
        .catch((res) => {
          ElMessage.error(res.data.message);
        });
    },

    getShowData() {
      const _this = this;
      getPutList({ advertisingId: this.putId })
        .then((res) => {
          if (res.data.errno === 0) {
            _this.selectList.length = 0;
            _this.treeDataDefault1.length = 0;
            _this.treeDataDefault.length = 0;
            _this.tempServiceList = 0;

            _this.selectList = res.data.data.map((item) => ({
              type: item.putType, // 投放类型(1：小程序首页，2：小程序商城页，3：服务区，4：门店，5：自定义页面)
              id: item.putTargetId, // 投放目标id
              name: item.putTargetName,
              search: true,
            }));
            _this.tempServiceList = _this.selectList.length;
            _this.treeDataDefault1 = res.data.data.filter((item) => item.putType === 4)
              .map((item) => item.putTargetId);
            _this.treeDataDefault = res.data.data.filter((item) => item.putType !== 4)
              .map((item) => item.putTargetId);
            console.log(_this.treeDataDefault1, _this.treeDataDefault);
          }
        })
        .catch((res) => {
          ElMessage.error(res.data.message);
        });
    },
    /* 广告投放end */

    advertisingOptionsPutting() {
      router.push('/marketingCenter/advertisementPutting');
    },
  },
};
</script>
