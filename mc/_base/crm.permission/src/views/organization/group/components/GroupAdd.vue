<template>
  <jd-modal
    v-model:show="visible"
    ref="modalRef"
    :showFooter="false"
    width="500px"
    :title="groupInfo.id ? '编辑项目组' : '新增项目组'"
  >
    <JDForm
      :key="groupInfo.id"
      @register="register"
      @reset="handleCancel"
      @submit="handleAddGroup"
      :showSearchIcon="false"
      resetButtonTxt="取消"
      :schemas="formItems"
      :formData="groupInfo"
    ></JDForm>
  </jd-modal>
</template>

<script setup>
  import JdModal from 'remoteApp/JDModal';
  import { JDForm, useForm } from 'remoteApp/JDForm';
  import { initFormItems } from './data.config';
  import { computed, ref, watch } from 'vue';
  import { useMessage } from 'remoteApp/JDHooks';
  import BusinessPoolReq from '@/apis/organization/businessPool';
  import ProjectReq from '@/apis/project/index';

  const emits = defineEmits(['update:show', 'refresh']);
  const { createMessage } = useMessage();
  const props = defineProps({
    show: {
      type: Boolean,
      default: false,
    },
    groupInfo: {
      type: Object,
      default: () => ({}),
    },
    // 集团列表数据
    groupList: {
      type: Array,
      default: () => [],
    },
  });

  // 项目列表数据
  const projectList = ref([]);

  // 获取项目列表数据
  const fetchProjectList = async () => {
    try {
      const response = await ProjectReq.requestGetProjectList({
        pageNum: 1,
        pageSize: 1000, // 获取所有项目
      });

      if (response?.length) {
        projectList.value = response.map(item => ({
          label: item.name,
          value: item.id,
          ...item,
        }));

        console.log('projectList.value', projectList.value);
      }
    } catch (error) {
      console.error('获取项目列表失败:', error);
      createMessage('获取项目列表失败', 'error');
    }
  };

  // 监听弹窗显示状态，显示时加载项目列表
  watch(
    () => props.show,
    newVal => {
      if (newVal) {
        fetchProjectList();
      }
    }
  );

  const formItems = computed(() => initFormItems(projectList.value));

  const [register] = useForm();

  const visible = computed({
    get() {
      return props.show;
    },
    set(val) {
      emits('update:show', val);
    },
  });

  const handleCancel = () => {
    visible.value = false;
    // reset();
  };

  const handleAddGroup = async data => {
    try {
      const { groupInfo } = props;
      const submitData = {
        ...data,
        id: groupInfo.id || undefined,
      };

      // 调用业务池新增或更新接口
      await BusinessPoolReq.requestPostBusinessPoolAddOrUpdate(submitData);

      // 根据是否有ID判断是新增还是更新
      const operationType = groupInfo.id ? '更新' : '新增';
      createMessage(`项目组${operationType}成功`);

      handleCancel();
      setTimeout(() => {
        emits('refresh');
      }, 10);
    } catch (error) {
      console.error('保存项目组失败:', error);
      createMessage('保存项目组失败，请稍后重试', 'error');
    }
  };
</script>

<style scoped lang="less"></style>
