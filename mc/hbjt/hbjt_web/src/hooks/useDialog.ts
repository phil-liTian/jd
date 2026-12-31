/**
 * @Author: jinyue
 * @Date: 2024/11/14
 * @Desc: 管理对话框的状态
 */
import { ref } from 'vue';

export default function useDialog() {
  const visible = ref(false);
  const loading = ref(false);
  const openDialog = () => (visible.value = true);
  const closeDialog = () => (visible.value = false);
  const openLoading = () => (loading.value = true);
  const closeLoading = () => (loading.value = false);
  return {
    visible,
    openDialog,
    closeDialog,
    openLoading,
    closeLoading,
  };
}
