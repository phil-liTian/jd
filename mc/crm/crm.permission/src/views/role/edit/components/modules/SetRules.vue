<!--
 * @Author: phil
 * @Date: 2025-12-11 14:02:01
-->
<template>
  <JDModal
    class="set-rules-modal"
    width="1000px"
    title="数据权限规则"
    height="80vh"
    show-close
    @ok="handleSave"
    @close="handleClose"
    @opened="handleOpen"
  >
    <div class="select-item">
      <span>选择应用</span>
      <el-select
        size="large"
        :disabled="!!ruleId"
        :options="appList"
        :model-value="ruleData.appType"
        @change="handleChangeApp"
        :props="{ label: 'appName', value: 'appCode' }"
      ></el-select>
    </div>

    <div class="set-rules-wrapper">
      <div class="set-rules-left">
        <div class="title">
          选择数据表/模型
          <span class="batch-btn" @click="showBatchSetFlag = true">批量设置</span>
        </div>
        <el-input placeholder="搜索数据表" v-model="keyword"></el-input>
        <div class="table-list" v-loading="isTableLoading">
          <!-- 数据列表 -->
            <span
              v-for="item in tableList"
              @click="handleTableClick(item)"
              :class="item.physicsTableCode === ruleData.physicsTableCode ? 'active' : ''"
              :key="item.physicsTableCode"
              >{{ item.tableName }}</span
            >
            <!-- 空状态 -->
            <div v-if="tableList.length === 0 && !isTableLoading" class="empty-state">
              <i class="el-icon-document"></i>
              <span>暂无数据表</span>
            </div>
        </div>
      </div>

      <div class="set-rules-right">
        <div class="title">数据范围设置 <span class="tip">仅可见满足以下条件的数据</span></div>

        <el-radio-group v-model="ruleData.actionType">
          <el-radio :value="1"> 全部可见 </el-radio>
          <el-radio :value="2"> 均不可见 </el-radio>
          <el-radio :value="3">
            自定义数据范围
            <span :style="{ color: '#4ba5ea' }" @click="showDataRangeFlag = true">设置</span>
          </el-radio>
        </el-radio-group>

        <template v-if="ruleData.actionType !== 2">
          <template v-if="ruleData.actionType === 3 && fieldConditionDTOList.length">
            <div :style="{ marginTop: '10px' }" class="title">数据范围</div>
            <div class="or-rule-wrap" v-for="(item, index) in fieldConditionDTOList" :key="item">
              <RuleItem type="detail" :columns="tableData" :rules="item" />
              <div class="or" v-if="index !== fieldConditionDTOList.length - 1">
                <span>或</span>
              </div>
            </div>
          </template>

          <div class="title" :style="{ marginTop: '10px' }">
            字段权限设置
            <span class="tip">
              字段不允许查看时，在列表中不可见；字段不允许编辑时，在新增/编辑实例时不可修改</span
            >
          </div>

          <!-- 字段权限设置表格 -->
          <div class="word-permission-set-table">
            <div class="table-header">
              <span class="table-cell" v-for="item in tableColumns" :key="item.key">
                <template v-if="item.key === 'marketing'">{{ item.label }}</template>
                <template v-else>
                  <el-checkbox
                    :model-value="isColumnAllSelected(item.key)"
                    @change="checked => handleColumnSelect(item.key, checked)"
                  >
                    {{ item.label }}
                  </el-checkbox>
                </template>
              </span>
            </div>

            <!-- 表格内容区域 -->
            <div class="table-body">
              <div class="table-row" v-for="(row, rowIndex) in tableData" :key="rowIndex">
                <span class="table-cell">{{ row.fieldName }}</span>
                <span class="table-cell">
                  <el-checkbox
                    v-model="row.allowView"
                    @change="handlePermissionChange(row, 'allowView')"
                  />
                </span>
                <span class="table-cell">
                  <el-checkbox
                    v-model="row.allowEdit"
                    @change="handlePermissionChange(row, 'allowEdit')"
                  />
                </span>
                <span class="table-cell">
                  <el-checkbox
                    v-model="row.needDesensitize"
                    @change="handlePermissionChange(row, 'needDesensitize')"
                  />
                </span>
              </div>
            </div>
          </div>
        </template>
      </div>
    </div>

    <DataRangeSet
      v-model:show="showDataRangeFlag"
      :rangeList="fieldConditionDTOList"
      :columns="tableData"
      @ok="handleSaveDataRange"
    />
    <BatchSet
      v-model:show="showBatchSetFlag"
      :roleInfo="roleInfo"
      :appType="ruleData.appType"
      :ruleId="ruleId"
      :tableList="allTableList"
      @refresh="handleRefresh"
    />
  </JDModal>
</template>

<script setup>
  import { ref, defineEmits, reactive } from 'vue';
  import JDModal from 'remoteApp/JDModal';
  import { useDebounce, fastDeepClone } from 'remoteApp/JDUtils';
  import { useMessage } from 'remoteApp/JDHooks';
  import RuleItem from './RuleItem.vue';
  import { tableColumns } from '../data-permission.config';
  import roleReq from '@a/role/index';
  import DataRangeSet from './DataRangeSet.vue';
  import BatchSet from './BatchSet.vue';

  const { createConfirmModal, createMessage } = useMessage();

  const props = defineProps({
    roleInfo: {
      type: Object,
      default: () => ({}),
    },
    ruleId: {
      type: [Number, undefined],
      default: undefined,
    },
    ruleList: {
      type: Array,
      default: () => [],
    },
    appList: {
      type: Array,
      default: () => [],
    },
  });

  const ruleData = reactive({
    appType: 1,
    physicsTableCode: '',
    actionType: 2,
  });
  
  // 用于存储原始数据快照，用于比较是否发生修改
  const originalRuleData = ref(null);
  const originalTableData = ref(null);
  const ruleDetail = ref();
  const refreshFlag = ref(false);
  // 定义组件事件
  const emit = defineEmits(['permission-change', 'save']);
  const tableList = ref([]);
  const showDataRangeFlag = ref(false);
  const showBatchSetFlag = ref(false);
  const keyword = ref('');
  const allTableList = ref([]);
  const fieldConditionDTOList = ref([]);
  const isTableLoading = ref(false); // 表格列表加载状态
  const tableName = computed(() => {
    return tableList.value.find(item => item.physicsTableCode === ruleData.physicsTableCode)
      ?.tableName;
  });

  let selectedTableList = [];

  watch(() => props.appList, list => {
    if ( list.length > 0 ) {
      ruleData.appType = list.find(v => !v.disabled)?.appCode || 1
    }
  })

  // 列选中状态管理
  const columnSelectionState = reactive({
    allowView: true,
    allowEdit: false,
    needDesensitize: false,
  });

  // 处理列选中/取消选中
  const handleColumnSelect = (columnKey, checked) => {
    if (!tableData.value || tableData.value.length === 0) return;

    // 更新列选中状态
    columnSelectionState[columnKey] = checked;

    // 批量更新该列的所有行数据
    tableData.value.forEach(row => {
      if (columnKey === 'allowView') {
        row.allowView = checked;
      } else if (columnKey === 'allowEdit') {
        row.allowEdit = checked;
      } else if (columnKey === 'needDesensitize') {
        row.needDesensitize = checked;
      }
    });

    // 触发权限变更事件
    handlePermissionChange();
  };

  // 检查列是否全部选中
  const isColumnAllSelected = columnKey => {
    if (!tableData.value || tableData.value.length === 0) return false;

    return tableData.value.every(row => {
      if (columnKey === 'allowView') return row.allowView;
      if (columnKey === 'allowEdit') return row.allowEdit;
      if (columnKey === 'needDesensitize') return row.needDesensitize;
      return false;
    });
  };

  const handleOpen = async () => {
    props.ruleId && (await getRuleDetailById());
    fetchTableList();
  };

  const handleRefresh = () => {
    refreshFlag.value = true
    getRuleDetailById();
  }

  // 查询规则详情
  const getRuleDetailById = async () => {
    const { ruleId } = props;
    
    if (!ruleId && tableList.value.length > 0) {
      getRuleTableDetail(tableList.value[0]);
      return;
    }
    try {
      const { data: detail } = await roleReq.requestGetRoleDataPermissionDetail({
        id: ruleId,
      });
      // 处理返回的数据
      // 更新表单数据
      ruleData.id = detail.id;
      ruleData.appType = detail.appType || 1;

      // 匹配tableData中的字段数据
      selectedTableList = detail.roleDataPermissionTableDTOS.map(v => v.physicalTableName);

      // return detail;
      ruleDetail.value = detail;
    } catch (error) {
      console.error('获取规则详情失败:', error);
      ElMessage.error('获取规则详情失败');
      return null;
    }
  };

  const getBaseInfo = computed(() => {
    return {
      physicalTableName: tableName.value,
      tableName: tableName.value,
      roleId: props.roleInfo.id,
      roleName: props.roleInfo.name,
    };
  });

  // 表格数据 - 示例数据
  const tableData = ref([]);

  const debouncedSearch = useDebounce(val => {
    if (val) {
      tableList.value = allTableList.value.filter(item => item.tableName.includes(val));
    } else {
      tableList.value = allTableList.value;
    }
  }, 500);

  watch(keyword, val => {
    debouncedSearch(val);
  });

  const getRuleTableDetail = async ({ physicsTableCode, tableId }) => {
    if (!selectedTableList.includes(physicsTableCode)) {
      resetRuleData();
      return;
    }
    const { ruleId } = props;
    if ( !ruleId ) return

    const data = {
      /** 物理表名 */
      physicalTableName: physicsTableCode,
      /** 角色数据权限ID */
      roleDataPermissionId: ruleId,
      /** 角色数据权限表ID */
      roleDataPermissionTableId: tableId,
    };
    const res = await roleReq.requestGetFieldPermission(data);
    
    // 保存原始数据快照，用于比较是否发生修改
    if (res.data) {
      originalRuleData.value = {
        actionType: res.data.actionType || 2,
        fieldConditionDTOList: res.data.fieldConditionDTOList || []
      };
    }
    matchFieldPermission(res.data);
  };

  const resetRuleData = () => {
    // 默认均不可见
    ruleData.actionType = 2;
    fieldConditionDTOList.value = [];
    tableList.value.map(item => {
      Object.assign(item, { allowEdit: false, allowView: true, needDesensitize: false });
    });

    originalRuleData.value = {
      actionType: 2,
      fieldConditionDTOList: []
    };

  };

  const matchFieldPermission = data => {
    if ( !data ) return;
    ruleData.actionType = data.actionType || 2;
    fieldConditionDTOList.value = data.fieldConditionDTOList || [];
    tableData.value.forEach(item => {
      const permissionItem = data.fieldPermissionDTOList?.find(v => v.fieldCode == item.fieldCode);
      Object.assign(item, { allowEdit: false, allowView: false, needDesensitize: false });
      
      if (permissionItem) {
        // item = permissionItem;
        Object.assign(item, permissionItem);
      }
    });

    originalTableData.value = fastDeepClone(tableData.value || []);
  };

  const handleChangeApp = appType => {
    createConfirm().then((res) => {
      if (res.startsWith('confirm')) {
        ruleData.appType = appType;
        fetchTableList();
      }
    }).catch(() => {});
  };

  // 检查数据是否发生修改
  const checkIfDataModified = () => {
    if (!originalRuleData.value) {
      return false;
    }
    // 比较ruleData的关键字段
    const ruleDataChanged = ruleData.actionType !== originalRuleData.value.actionType || JSON.stringify(fieldConditionDTOList.value) !== JSON.stringify(originalRuleData.value.fieldConditionDTOList);

    // 比较tableData
    const tableDataChanged = JSON.stringify(tableData.value) !== JSON.stringify(originalTableData.value);
    
    return ruleDataChanged || tableDataChanged;
  };

  const createConfirm = () => {
    
    // 使用新的数据比较逻辑
    const isModified = checkIfDataModified();
    
    return isModified
      ? createConfirmModal(
          '提示：当前配置未保存，切换页面后，配置的内容将不可找回，是否确认切换？',
          '温馨提示'
        )
      : Promise.resolve('confirm_direction');
  };

  // 处理权限变更
  const handlePermissionChange = (row, permissionType) => {
    // 如果关闭查看权限，则自动关闭编辑权限
    if (permissionType === 'allowView' && !row.allowView) {
      row.allowEdit = false;
    }

    // 触发自定义事件
    // emit('permission-change', {
    //   field: row.fieldName,
    //   permission: permissionType,
    //   value: row[permissionType],
    // });
  };

  const handleTableClick = item => {
    createConfirm().then(async res => {
      if (res === 'confirm' || res === 'confirm_direction') {
        ruleData.physicsTableCode = item.physicsTableCode;
        await getTableColumns(item.physicsTableCode);
        getRuleTableDetail(item);
      }
    });
  };

  const fetchTableList = async () => {
    isTableLoading.value = true;
    const res = await roleReq.requestGetCrmTableStructure({ appTypeCode: ruleData.appType || 1 });
    tableList.value = res?.data || [];
    ruleData.physicsTableCode = tableList.value[0]?.physicsTableCode;
    allTableList.value = fastDeepClone(tableList.value);
    await getTableColumns(ruleData.physicsTableCode);
    getRuleTableDetail(tableList.value[0]);
    isTableLoading.value = false;
  };

  const getTableColumns = async physicsTableCode => {
    const res = await roleReq.requestGetCrmTableDetail({
      appTypeCode: ruleData.appType || 1,
      tableId: tableList.value.find(v => v.physicsTableCode == physicsTableCode)?.tableId,
    });
    tableData.value = (res?.data || []).map(item => {
      return {
        ...item,
        allowEdit: true,
        allowView: true,
        needDesensitize: true,
      }
    });
    originalTableData.value = fastDeepClone(tableData.value);
  };

  const handleSaveDataRange = list => {
    showDataRangeFlag.value = false;
    fieldConditionDTOList.value = list;
  };

  const handleClose = () => {
    fieldConditionDTOList.value = [];
    ruleData.actionType = 2;
    if ( refreshFlag.value ) {
      emit('save');
    }
    refreshFlag.value = false
  };

  const handleSave = async (closable = true) => {
    if (props.appList.every(v => v.disabled) && !ruleData.id) {
      createMessage('当前没有可用的应用，请先创建应用', 'error');
      return;
    }

    const data = {
      ...ruleData,
      ...(getBaseInfo.value || {}),
      physicalTableName: ruleData.physicsTableCode,
    };
    // if (ruleDetail.value?.id) {
    //   data.id = ruleDetail.value.id;
    // }

    if (ruleData.actionType !== 2) {
      data.fieldPermissionDTOList = tableData.value;

      if (ruleData.actionType === 3) {
        if ( !fieldConditionDTOList.value.length ) {
          createMessage('自定义数据范围未设置, 请设置后保存', 'error');
          return
        }
        
        data.fieldConditionDTOList = fieldConditionDTOList.value;
      }
    }

    const res = await roleReq.requestAddOrUpdateRoleDataPermission(data);
    if (res.msg && res.bazCode === 1) {
      createMessage(res.msg, 'error');
      return;
    }

    createMessage(`数据权限${ruleData.id ? '更新' : '创建'}成功`);
    if (closable) {
      emit('save');
    }
  };
</script>

<style scoped lang="less">
  .set-rules-modal {
    .select-item {
      display: flex;
      align-items: center;
      margin: 0 100px;
      margin-bottom: 20px;

      > span {
        display: inline-block;
        width: 100px;
        text-align: right;
        margin-right: 10px;
      }
    }

    .set-rules-wrapper {
      display: flex;
      .set-rules-left {
        width: 300px;
        margin-right: 30px;
        padding: 10px 20px;
        border: 1px solid #ccc;

        .table-list {
          display: flex;
          flex-direction: column;
          height: 500px;
          overflow-y: auto;
          padding-top: 20px;
          > span {
            margin-bottom: 16px;
            cursor: pointer;
            &.active {
              color: #4ba5ea;
            }
          }
        }
      }

      .set-rules-right {
        padding-right: 50px;
        height: 600px;
        overflow-y: auto;
        width: 100%;
        .or-rule-wrap {
          position: relative;
          padding-bottom: 20px;
          .or {
            position: absolute;
            // top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            height: 1px;
            width: 100%;
            background-color: #e4e7ed;

            span {
              position: absolute;
              left: 50%;
              top: 50%;
              transform: translate(-50%, -50%);
              background-color: #e1e3e6;
              padding: 2px;
              color: #999999;
            }
          }
        }

        /* 字段权限设置表格样式 */
        .word-permission-set-table {
          border: 1px solid #e4e7ed;
          border-radius: 4px;
          overflow: hidden;
          background-color: #fff;
          width: calc(100% - 50px);

          /* 表格头部 */
          .table-header {
            display: flex;
            background-color: #f5f7fa;
            border-bottom: 1px solid #e4e7ed;

            .table-cell {
              height: 47px;
              line-height: 47px;
              font-weight: 600;
              color: #606266;
              border-right: 1px solid #e4e7ed;
              text-align: center;

              &:last-child {
                border-right: none;
              }
            }
          }

          /* 表格内容区域 */
          .table-body {
            .table-row {
              display: flex;
              border-bottom: 1px solid #e4e7ed;

              &:nth-child(2n) {
                background-color: #f5f7fa;
              }

              &:last-child {
                border-bottom: none;
              }

              &:hover {
                background-color: #f5f7fa;
              }

              .table-cell {
                height: 48px;
                color: #606266;
                border-right: 1px solid #e4e7ed;
                display: flex;
                align-items: center;
                justify-content: center;

                &:first-child {
                  font-weight: 500;
                  color: #303133;
                }

                &:last-child {
                  border-right: none;
                }
              }
            }
          }

          /* 根据列数设置宽度 */
          .table-cell {
            flex: 1;

            &:first-child {
              flex: 2;
              justify-content: flex-start;
            }
          }
        }
      }

      .title {
        display: flex;
        margin-bottom: 20px;
        font-size: 16px;
        color: #000;
        white-space: nowrap;
        .tip {
          margin-left: 2px;
          color: #999999;
          font-size: 12px;
        }

        .batch-btn {
          margin-left: auto;
          font-size: 12px;
          color: #4ba5ea;
          cursor: pointer;
        }
      }
    }
  }
</style>
