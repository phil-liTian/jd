import { ElMessageBox, ElMessage } from 'element-plus'

const getBaseOptions = () => {
  return {
    confirmButtonText: '确认',
    center: true,
  }
}

const createModalOptions = (options, type) => {
  return {
    type,
    ...getBaseOptions(),
    ...options,
  }
}

const createConfirm = (options) => {
  const opt = {
    centered: true,
    ...options,
  }

  return ElMessageBox.confirm(opt.message, opt.type || 'warning', opt)
}

// error
const createErrorModal = (options) => {
  return ElMessageBox(createModalOptions(options, 'error'))
}

// info
const createInfoModal = (options) => {
  return ElMessageBox(createModalOptions(options, 'info'))
}

// success
const createSuccessModal = (options) => {
  return ElMessageBox(createModalOptions(options, 'success'))
}

// warning
const createWarningModal = (options) => {
  return ElMessageBox(createModalOptions(options, 'warning'))
}

export const useMessage = () => {
  return {
    ElMessage,
    createConfirm,
    createErrorModal,
    createInfoModal,
    createWarningModal,
    createSuccessModal,
  }
}
