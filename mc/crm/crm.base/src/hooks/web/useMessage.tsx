import { ElMessage, ElMessageBox } from 'element-plus';

function createMessage(message, type, showClose = false) {
  return ElMessage({
    type: type || 'success',
    message,
    showClose,
  });
}

function createMessageBoxOptions(opt) {
  return {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    ...opt,
  };
}

function createSuccessModal(opt) {
  return ElMessageBox(
    createMessageBoxOptions({
      type: 'success',
      ...opt,
    })
  );
}

function createInfoModal(opt) {
  return ElMessageBox(
    createMessageBoxOptions({
      type: 'info',
      ...opt,
    })
  );
}

function createWarningModal(opt) {
  return ElMessageBox(
    createMessageBoxOptions({
      type: 'warning',
      ...opt,
    })
  );
}

function createErrorModal(opt) {
  return ElMessageBox(
    createMessageBoxOptions({
      type: 'error',
      ...opt,
    })
  );
}

function createConfirmModal(message, title = '温馨提示', opt = {}) {
  return ElMessageBox.confirm(message, title, createMessageBoxOptions(opt));
}

export function useMessage() {
  return {
    createMessage,
    createSuccessModal,
    createErrorModal,
    createInfoModal,
    createWarningModal,
    createConfirmModal,
  };
}
