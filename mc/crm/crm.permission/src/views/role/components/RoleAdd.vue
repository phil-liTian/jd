<!--
 * @Author: phil
 * @Date: 2025-12-01 16:25:34
-->
<template>
  <jd-modal
    v-model:show="visible"
    ref="modalRef"
    :showFooter="false"
    width="400px"
    :title="roleInfo.id ? '编辑角色' : '新增角色'"
  >
    <JDForm
      :key="roleInfo.id"
      @register="register"
      @reset="handleCancel"
      @submit="handleAddRole"
      :showSearchIcon="false"
      resetButtonTxt="取消"
      :schemas="formItems"
      :formData="roleInfo"
    ></JDForm>
  </jd-modal>
</template>

<script setup>
  import JdModal from 'remoteApp/JDModal';
  import { JDForm, useForm } from 'remoteApp/JDForm';
  import RoleReq from '@a/role/index';
  import { initFormItems } from './data.config';
  import { computed } from 'vue';
  import { useMessage } from 'remoteApp/JDHooks';

  const emits = defineEmits(['update:show', 'refresh']);
  const { createMessage } = useMessage();
  const props = defineProps({
    show: {
      type: Boolean,
      default: false,
    },
    roleInfo: {
      type: Object,
      default: () => ({}),
    },
  });

  const basicCode = ref();
  console.log('props.roleInfo', props.roleInfo);

  const formItems = computed(() => initFormItems(basicCode, props.roleInfo));

  const [register, { reset, initDefault }] = useForm();

  const getBasicCode = async () => {
    const res = await RoleReq.requestPostRoleGenerateCode();
    if (res.data.roleCode) {
      basicCode.value = res.data.roleCode;
    }
  };

  const visible = computed({
    get() {
      if (props.roleInfo?.id) {
        // TODO
        // initDefault();
      } else if (props.show) {
        getBasicCode();
      }
      return props.show;
    },
    set(val) {
      emits('update:show', val);
    },
  });

  watch(
    () => visible.value,
    visible => {
      if (visible) {
        setTimeout(() => {
          console.log('a=======', props.roleInfo);

          initDefault(props.roleInfo);
        }, 80);
      }
    }
  );

  const handleCancel = () => {
    visible.value = false;
  };

  const handleAddRole = async data => {
    const { roleInfo } = props;
    if (roleInfo.id) {
      // 更新
      await RoleReq.requestPostRoleUpdateBasic({ ...data, roleId: roleInfo.id });
      reset();
      createMessage('角色更新成功');
    } else {
      await RoleReq.requestPostRoleInsert(data);
      reset();
      createMessage('角色创建成功');
    }

    handleCancel();
    setTimeout(() => {
      emits('refresh');
    }, 10);
  };
</script>

<style scoped lang="less"></style>
