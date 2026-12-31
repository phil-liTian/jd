<!--
 * @Author: phil
 * @Date: 2026-01-04 20:09:03
-->
<template>
  <JDModal
    @register="register"
    title="批量设置"
    :showFooter="false"
    show-close
    width="700px"
    @close="handleClose"
  >
    <JDForm
      @reset="handleCancel"
      @register="formRegister"
      @submit="handleOk"
      :showResetButton="false"
      :schemas="schemas"
      resetButtonTxt="取消"
      submitButtonTxt="保存"
    >
    </JDForm>
  </JDModal>
</template>

<script setup>
  import JDModal, { useModal } from 'remoteApp/JDModal';
  import { JDForm, useForm } from 'remoteApp/JDForm';
  import { useMessage } from 'remoteApp/JDHooks';
  import roleReq from '@a/role/index';
  const emits = defineEmits(['update:show', 'refresh']);
  const { createMessage } = useMessage();
  const props = defineProps({
    tableList: {
      type: Array,
      default: () => [],
    },
    roleInfo: {
      type: Object,
      default: () => ({}),
    },
    ruleId: {
      type: [Number, undefined],
      default: undefined,
    },
    appType: {
      type: Number,
      default: null,
    }
  });
  const schemas = computed(() => {
    return [
      {
        prop: 'batchTableRequests',
        label: '选择需要设置的数据表',
        component: 'select',
        required: true,
        labelWidth: 200,
        componentProps: {
          options: props.tableList,
          multiple: true,
          filterable: true,
          collapseTags: true,
          maxCollapseTags: 3,
          props: {
            label: 'tableName',
            value: 'tableId',
          },
        },
      },
      {
        prop: 'actionType',
        label: '批量设置数据范围为',
        component: 'radioGroup',
        required: true,
        labelWidth: 200,
        defaultValue: 2,
        componentProps: {
          options: [
            { label: '全部可见', value: 1 },
            { label: '均不可见', value: 2 },
          ],
        },
      },
    ];
  });

  const [register, { handleCancel }] = useModal();
  const [formRegister, { reset }] = useForm();

  const handleOk = async value => {
    const { name, id } = props.roleInfo;
    const { ruleId, appType } = props;

    const { actionType } = value;
    const data = {
      appType,
      roleName: name,
      roleId: id,
      actionType,
      batchTableRequests: props.tableList
        .filter(v => value.batchTableRequests.includes(v.tableId))
        .map(item => {
          return { physicalTableName: item.physicsTableCode, tableName: item.tableName };
        }),
    };

    if (ruleId) {
      data.id = ruleId;
    }
    await roleReq.requestBatchAddRoleDataPermission(data);
    emits('refresh');
    createMessage('批量设置成功');
    handleClose();
  };

  const handleClose = () => {
    emits('update:show', false);
    reset();
  };
</script>

<style scoped lang="less"></style>
