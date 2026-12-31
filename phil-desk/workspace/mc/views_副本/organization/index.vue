<template>
  <div class="organization-container">
    <!-- 左侧组织结构树 -->
    <div class="organization-tree">
      <h2 class="tree-title">组织架构</h2>

      <div class="search-box">
        <el-input
          size="large"
          placeholder="请输入组织名称"
          v-model="searchValue"
          :prefix-icon="Search"
        />
        <el-button
          v-if="!organizationData.length"
          size="large"
          @click="showForm = true"
          plain
          :icon="Plus"
        ></el-button>
      </div>

      <div class="tree-content">
        <el-tree
          ref="treeRef"
          :data="organizationData"
          lazy
          :load="load"
          node-key="id"
          :props="defaultProps"
          :expand-on-click-node="false"
          @node-click="handleNodeClick"
        >
          <template #default="{ node, data }">
            <div class="tree-node">
              <span class="node-content">
                <span :class="['node-name', `level-${data.level || 1}`]">{{ node.label }}</span>
              </span>
              <div class="node-actions">
                <div class="comm-icon" v-if="data.level !== 3">
                  <el-dropdown trigger="click" placement="bottom-start">
                    <img
                      class="icon"
                      src="https://i1.mallcoo.cn/sp_mall/8262r3bb-7f0c-4dcb-9c0e-ad34dd911597.png"
                      alt="添加"
                    />
                    <template #dropdown>
                      <el-dropdown-menu>
                        <el-dropdown-item @click="handleAddProject(node)">
                          <img
                            src="https://i1.mallcoo.cn/sp_mall/866eu02f-821b-451d-bb51-791adc8057db.png"
                            :style="{ width: '20px', height: '20px', marginRight: '8px' }"
                          />
                          <span>项目</span>
                        </el-dropdown-item>
                        <el-dropdown-item @click="handleAddGroup(node)">
                          <img
                            src="https://i1.mallcoo.cn/sp_mall/8369u9ec-efc1-45be-b3f9-aec9283949cd.png"
                            :style="{ width: '20px', height: '20px', marginRight: '8px' }"
                          />
                          <span>分组</span>
                        </el-dropdown-item>
                      </el-dropdown-menu>
                    </template>
                  </el-dropdown>
                </div>
                <div class="comm-icon" v-if="data.level !== 3">
                  <el-dropdown trigger="click" placement="bottom-start">
                    <img
                      class="icon"
                      src="https://i1.mallcoo.cn/sp_mall/886er933-f36c-4169-bd5e-4cb8bddff24f.png"
                      alt="操作"
                    />
                    <template #dropdown>
                      <el-dropdown-menu>
                        <el-dropdown-item @click="handleDelete(data.id, node)">
                          <!-- <el-icon><Delete /></el-icon> -->
                          <img
                            src="https://i1.mallcoo.cn/sp_mall/8462re69-8a01-415f-97f7-840f132fef3c.png"
                            :style="{ width: '16px', height: '16px', marginRight: '4px' }"
                          />
                          <span>删除</span>
                        </el-dropdown-item>
                      </el-dropdown-menu>
                    </template>
                  </el-dropdown>
                </div>
              </div>
            </div>
          </template>
        </el-tree>

        <div class="tree-footer">
          <span
            >{{ organizationCount.groupCount }}个集团,
            {{ organizationCount.projectCount }}个项目</span
          >
        </div>
      </div>
    </div>

    <!-- 右侧组织详情和成员列表 -->
    <div class="organization-detail" v-if="currentOrganization" :key="currentOrganization.id">
      <div class="detail-header">
        <h2 class="org-name">{{ currentOrganization.name }}</h2>
        <el-button plain @click="handleEditOrganization">编辑</el-button>
      </div>

      <div class="org-info">
        <p><span class="info-label">{{ orgCodeLabel }}：</span>{{ currentOrganization.orgCode }}</p>
        <p><span class="info-label">描述：</span>{{ currentOrganization.desc }}</p>
        <!-- <p><span class="info-label">集团会员积分模式：</span>集团下部分项目会员体系</p> -->
      </div>

      <!-- 成员表格 -->
      <JDTable
        :showForm="false"
        :columns="memberTableColumns"
        @btnClick="handleBtnClick"
        @register="register"
        :api="
          params =>
            OrganizationAPI.requestPostOrganizationGetBindUsers({
              id: currentOrganization.id,
              ...params,
            })
        "
        border
        stripe
      >
        <template #toolBar>
          <JDButton type="primary" plain @click="showRoleSelect = true">添加成员</JDButton>
        </template>
        <template #operation="{ row }">
          <el-button type="text" @click="handleView(row)">查看</el-button>
          <el-button type="text" @click="handleRemove(row)" style="color: #ff4d4f"
            >移除成员</el-button
          >
        </template>
      </JDTable>
    </div>

    <OrganizationForm
      v-model:visible="showForm"
      :type="formType"
      :is-edit="isEditMode"
      :initial-data="currentOrganization"
      :parentId="currentOrganizationId"
      @submit="loadData"
    />
    <role-selector v-model:show="showRoleSelect" @confirm="handleConfirm" />
  </div>
</template>

<script lang="ts" setup>
  import { ref, onMounted, watch } from 'vue';
  import { ElInput, ElButton, ElDropdown, ElDropdownItem, ElTree, ElMessage, ElMessageBox } from 'element-plus';
  import { Plus, Search } from '@element-plus/icons-vue';
  import { JDTable, useTable } from 'remoteApp/JDTable';
  import JDButton from 'remoteApp/JDButton';
  import OrganizationForm from './components/organization-form.vue';
  import { memberTableColumns } from './data.config';
  import RoleSelector from '@c/roleSelector/index.vue';
  import OrganizationAPI from '@/apis/organization';
  import { OrganizationType } from '@/apis/organization';
  import { useDebounce } from 'remoteApp/JDUtils';

  defineOptions({
    name: 'OrganizationIndex',
  });

  const searchValue = ref('');
  const showForm = ref(false);
  const showRoleSelect = ref(false);
  const isLoading = ref(false);
  const organizationData = ref<any>([]);
  const formType = ref<OrganizationType>(OrganizationType.GROUP);
  const isEditMode = ref(false);
  const currentOrganization = ref<any>(null);
  const currentOrganizationId = ref(0);
  const organizationCount = ref({ groupCount: 0, projectCount: 0 });
  const treeRef = ref();
  const currentNode = ref();

  // 注册表格实例
  const [register, { reload }] = useTable();

  // 动态组织编码标签
  const orgCodeLabel = computed(() => {
    if (!currentOrganization.value?.type) return '组织编码';
    
    switch (currentOrganization.value.type) {
      case OrganizationType.GROUP:
        return '集团编码';
      case OrganizationType.PROJECT_GROUP:
        return '项目组编码';
      case OrganizationType.PROJECT:
        return '项目编码';
      case OrganizationType.MERCHANT:
        return '商户编码';
      default:
        return '组织编码';
    }
  });

  // 成员表格列配置
  // const memberTableColumns = memberTableColumnsSimple;

  // 树节点配置
  const defaultProps = ref({
    children: 'children',
    label: 'label',
    isLeaf: 'isLeaf',
  });

  /**
   * 转换组织数据为树形结构
   */
  const transformOrganizationData = (organizations: any[]) => {
    const orgMap = new Map();
    const result: any[] = [];

    // 首先创建所有组织的映射
    organizations.forEach(org => {
      orgMap.set(org.id, {
        id: org.id,
        label: org.name,
        level: getOrganizationLevel(org.type),
        // children: [],
        isLeaf: !org.hasChild,
        ...org,
      });
    });

    // 构建树形结构
    organizations.forEach(org => {
      const node = orgMap.get(org.id);
      if (org.parentId && orgMap.has(org.parentId)) {
        // 有父级，添加到父级的children中
        const parentNode = orgMap.get(org.parentId);
        parentNode.children.push(node);
      } else {
        // 没有父级，作为根节点
        result.push(node);
      }
    });

    console.log('result', result);

    return result;
  };

  /**
   * 获取组织层级
   */
  const getOrganizationLevel = (type?: OrganizationType) => {
    switch (type) {
      case OrganizationType.GROUP:
        return 1;
      case OrganizationType.PROJECT_GROUP:
        return 2;
      case OrganizationType.PROJECT:
        return 3;
      case OrganizationType.MERCHANT:
        return 4;
      default:
        return 1;
    }
  };

  /**
   * 加载组织架构数据
   */
  const loadOrganizationData = async (keyword: string = '') => {
    try {
      isLoading.value = true;
      const response = await OrganizationAPI.requestGetOrganizationList(keyword);
      console.log('response', response);
      organizationData.value = transformOrganizationData(response.data || []);
    } catch (error) {
      console.error('加载组织架构数据失败:', error);
      ElMessage.error('加载组织架构数据失败');
    } finally {
      isLoading.value = false;
    }
  };

  /**
   * 获取组织数量统计
   */
  const loadOrganizationCount = async () => {
    try {
      const response = await OrganizationAPI.requestPostOrganizationGetCount();
      organizationCount.value = {
        groupCount: response.data?.organizationCount || 0,
        projectCount: response.data?.projectCount || 0,
      };
    } catch (error) {
      console.error('获取组织数量统计失败:', error);
      // 静默处理错误，不影响页面主要功能
      organizationCount.value = { groupCount: 0, projectCount: 0 };
    }
  };

  const debouncedSearch = useDebounce(val => {
    loadOrganizationData(val);
  }, 500);

  watch(searchValue, val => {
    debouncedSearch(val);
  });

  // 组件挂载时加载数据
  onMounted(() => {
    loadOrganizationData();
    loadOrganizationCount();
  });

  // 处理添加项目
  const handleAddProject = (node: any) => {
    isEditMode.value = false;
    currentNode.value = node;
    // currentOrganization.value = null;
    showForm.value = true;
    formType.value = OrganizationType.PROJECT;
  };

  // 处理添加分组
  const handleAddGroup = node => {
    console.log('添加分组');
    isEditMode.value = false;
    currentNode.value = node;
    currentOrganization.value = null;
    showForm.value = true;
    formType.value = OrganizationType.PROJECT_GROUP;
  };

  // 处理编辑组织机构
  const handleEditOrganization = () => {
    console.log('编辑组织机构');
    isEditMode.value = true;
    // 这里使用当前选中的组织机构数据，暂时使用模拟数据
    // currentOrganization.value = {
    //   id: 1,
    //   name: '猫酷集团商场',
    //   orgCode: '100255548484',
    //   description: '已取货已取货已取货已取货已取货已取货',
    //   type: OrganizationType.GROUP
    // };
    formType.value = currentOrganization.value.type;
    // formType.value = OrganizationType.GROUP;
    showForm.value = true;
  };

  /**
   * 处理节点点击事件
   * 只有在点击父级节点且有hasChild时才加载子节点数据
   */
  const handleNodeClick = async (data, node) => {
    currentOrganization.value = data;
    currentOrganizationId.value = data.id;

    // 只有在有子节点且当前节点未展开时才加载数据
    if (data.hasChild && !node.expanded) {
      // 触发懒加载
      node.expand();
    }
  };

  /**
   * 懒加载方法
   * 现在只在手动调用时加载数据，而不是自动加载
   */
  const load = async (node, resolve) => {
    // 如果是根节点或已经加载过的节点，直接返回空数组
    if (!node.data?.id) {
      resolve([]);
      return;
    }

    try {
      const res = await OrganizationAPI.requestGetOrganizationListByParentId(node.data.id);
      // 转换数据格式
      const childNodes = res.data.map(item => ({
        id: item.id,
        label: item.name,
        level: getOrganizationLevel(item.type),
        // children: [],
        isLeaf: !item.hasChild, // 根据 hasChild 属性设置 isLeaf
        ...item,
      }));
      console.log('childNodes', childNodes);

      resolve(childNodes);
    } catch (error) {
      console.error('加载子节点数据失败:', error);
      ElMessage.error('加载子节点数据失败');
      resolve([]);
    }
  };

  const loadData = async () => {
    const node = currentNode.value;
    // 2. 获取被删除节点的父节点（关键：仅操作父节点）
    const parentNode = node.parent;
    // 非根节点才处理（根节点父节点为null，你明确不刷新根节点，直接跳过）
    if (parentNode && parentNode.level > 0) {
      // 3. 重置父节点懒加载状态（关键：清除已加载标记，否则不会重新加载）
      parentNode.loaded = false;
      // 4. 复用loadNode懒加载回调，重新加载父节点的最新子节点
      // resolve回调中直接调用updateKeyChildren更新视图
      console.log('treeRef.value', treeRef.value);

      load(parentNode, newChildNodes => {
        treeRef.value.updateKeyChildren(
          parentNode.data.id, // 父节点唯一标识（node-key对应值）
          newChildNodes // 重新加载的最新子节点数组
        );
      });
    }

    loadOrganizationCount();
  };

  // 处理删除
  const handleDelete = async (id: number, node: any) => {
    // 这里添加删除的逻辑，例如显示确认对话框
    await OrganizationAPI.requestPostOrganizationDelete(id);
    ElMessage.success('删除成功');
    // loadOrganizationData()
    currentNode.value = node;
    loadData();

    // 2. 获取被删除节点的父节点（关键：仅操作父节点）
    // const parentNode = node.parent;
    // // 非根节点才处理（根节点父节点为null，你明确不刷新根节点，直接跳过）
    // if (parentNode && parentNode.level > 0) {
    //   // 3. 重置父节点懒加载状态（关键：清除已加载标记，否则不会重新加载）
    //   parentNode.loaded = false;
    //   // 4. 复用loadNode懒加载回调，重新加载父节点的最新子节点
    //   // resolve回调中直接调用updateKeyChildren更新视图
    //   console.log('treeRef.value', treeRef.value);

    //   load(parentNode, newChildNodes => {
    //     treeRef.value.updateKeyChildren(
    //       parentNode.data.id, // 父节点唯一标识（node-key对应值）
    //       newChildNodes // 重新加载的最新子节点数组
    //     );
    //   });
    // }

    // loadOrganizationCount();
  };

  // 表格按钮点击事件
  const handleBtnClick = ({ item, row }) => {
    if (item.key === 'delete') {
      handleRemove(row);
    }
  };

  // 表格注册事件
  // 查看成员详情
  const handleView = row => {
    console.log('View member details:', row);
    // 查看成员详情的逻辑
  };

  // 移除成员
  const handleRemove = async row => {
    console.log('Remove member:', row);

    try {
      // 显示确认对话框
      await ElMessageBox.confirm(
        `确定要移除成员 "${row.nickName}" 吗？`,
        '移除确认',
        {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        }
      );

      // 调用API移除成员
      await OrganizationAPI.requestPostOrganizationRemoveUserFromOrganization({
        organizationId: currentOrganizationId.value,
        userId: row.userId,
      });

      ElMessage.success('成员移除成功');

      // 使用reload方法刷新表格数据
      reload();
    } catch (error) {
      // 用户取消操作
      if (error === 'cancel') {
        console.log('用户取消了移除操作');
        return;
      }
      
      console.error('移除成员失败:', error);
      ElMessage.error('移除成员失败');
    }
  };

  /**
   * 处理角色选择器确认事件 - 绑定用户到组织
   */
  const handleConfirm = async ({ userIds }) => {
    // 检查是否选择了用户
    if (!userIds || userIds.length === 0) {
      ElMessage.warning('请选择要绑定的用户');
      return;
    }

    try {
      // 调用绑定用户接口
      await OrganizationAPI.requestPostOrganizationBindUsers({
        organizationId: currentOrganization.value.id,
        userIds: userIds,
      });

      ElMessage.success(`绑定成功`);

      // 关闭角色选择器
      showRoleSelect.value = false;

      // 刷新成员列表
      // TODO: 这里需要刷新右侧的成员表格数据
      // 由于当前表格是通过JDTable组件实现的，需要调用其刷新方法
      // 或者重新加载当前组织的成员数据
      reload();
    } catch (error) {
      console.error('绑定用户失败:', error);
      ElMessage.error('绑定用户失败，请稍后重试');
    }
  };
</script>

<style lang="less">
  .organization-container {
    display: flex;
    height: 100%;
    width: 100%;
    overflow: hidden;
    background-color: #fff;
    // 左侧组织结构树样式
    .organization-tree {
      width: 292px;
      border-right: 10px solid #f7f8f9;
      padding: 10px;
      display: flex;
      flex-direction: column;

      .tree-title {
        font-size: 16px;
        font-weight: 500;
        margin-bottom: 16px;
        color: #1f2d3d;
      }

      .search-box {
        display: flex;
        gap: 8px;
        margin-bottom: 20px;

        .el-input {
          flex: 1;
        }
      }

      .tree-content {
        position: relative;
        flex: 1;
        overflow-y: auto;

        .el-tree-node__content {
          height: 40px;
        }
        .el-tree {
          padding: 0;
          width: 100%;
        }

        .tree-node {
          display: flex;
          align-items: center;
          justify-content: space-between;
          padding: 8px 0;
          cursor: pointer;
          position: relative;
          width: 100%;
          padding-right: 12px;

          .node-content {
            height: 40px;
          }

          .node-name {
            display: inline-flex;
            align-items: center;
            height: 40px;
            line-height: 40px;
            padding-left: 4px;

            /* 不同层级的图标样式 */
            &.level-1::before {
              content: '';
              display: inline-block;
              width: 16px;
              height: 16px;
              background: url('https://i1.mallcoo.cn/sp_mall/8c62rb83-67a2-490a-87a0-f759a096a673.png')
                no-repeat center;
              background-size: contain;
              margin-right: 8px;
            }

            &.level-3::before {
              content: '';
              display: inline-block;
              width: 16px;
              height: 16px;
              background: url('https://i1.mallcoo.cn/sp_mall/8e60r669-39c4-41b0-a2e3-c58a5579f021.png')
                no-repeat center;
              background-size: contain;
              margin-right: 8px;
              filter: hue-rotate(90deg); /* 第二层使用不同的颜色 */
            }

            &.level-2::before {
              content: '';
              display: inline-block;
              width: 16px;
              height: 16px;
              background: url('https://i1.mallcoo.cn/sp_mall/8f62r769-ab59-40be-8612-b06e6cfb917c.png')
                no-repeat center;
              background-size: contain;
              margin-right: 8px;
              filter: hue-rotate(180deg); /* 第三层使用不同的颜色 */
            }
          }

          .node-actions {
            display: flex;
            opacity: 0;
            transition: opacity 0.2s;

            .el-button {
              padding: 0;
            }
            .comm-icon {
              display: flex;
              align-items: center;
              justify-content: center;
              width: 24px;
              height: 24px;
              background-color: #e8eaed;
              border-radius: 4px;

              &:not(:first-child) {
                margin-left: 4px;
              }

              .icon {
                width: 16px;
                height: 16px;
              }
            }
          }
        }

        /* 保持el-tree节点悬浮效果 */
        .el-tree-node__content {
          position: relative;

          // &:hover {
          //   background-color: #f5f7fa;
          // }
        }

        /* 使用更具体的选择器来保持悬浮效果 */
        .el-tree-node {
          &.is-current {
            > .el-tree-node__content {
              background-color: #f5f7fa;

              .node-actions {
                // opacity: 1;
              }
            }
          }

          /* 当dropdown激活时保持背景色 */
          &.is-drop-target {
            > .el-tree-node__content {
              background-color: #f5f7fa;
            }
          }
        }

        /* 确保操作按钮区域悬浮时保持可见 */
        .tree-node {
          &:hover {
            background-color: transparent;

            .node-actions {
              opacity: 1;
            }
          }
        }

        .tree-footer {
          position: absolute;
          bottom: 0px;
          left: 50%;
          transform: translateX(-50%);
          margin-top: 16px;
          font-size: 12px;
          color: #8392a5;
        }
      }
    }

    // 右侧组织详情样式
    .organization-detail {
      flex: 1;
      padding: 24px;
      overflow-y: auto;

      .detail-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 20px;

        .org-name {
          font-size: 20px;
          font-weight: 500;
          color: #1f2d3d;
        }

        .edit-btn {
          color: #1890ff;
        }
      }

      .org-info {
        display: flex;
        background: #f7f8fa;
        padding: 16px;
        border-radius: 4px;
        margin-bottom: 24px;
        flex-wrap: wrap;
        white-space: nowrap;

        p {
          margin: 8px 0;
          line-height: 1.5;
          width: 50%;

          .info-label {
            color: #8392a5;
            display: inline-block;
          }
        }
      }

      .member-actions {
        margin-bottom: 16px;
        text-align: right;
      }

      .member-table-placeholder {
        height: 360px;
        border: 1px dashed #e8e8e8;
        border-radius: 4px;
        display: flex;
        align-items: center;
        justify-content: center;
        flex-direction: column;
        color: #8392a5;
        margin-bottom: 24px;

        .placeholder-content {
          text-align: center;

          i {
            font-size: 32px;
            margin-bottom: 8px;
          }
        }
      }

      .pagination {
        text-align: right;
      }
    }
  }
</style>
