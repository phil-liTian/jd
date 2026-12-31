const cacheMap = new WeakMap();
export function useVModel(props: any, propName: any, emit: any) {
  return computed({
    get() {
      const propValue = props[propName];
      if (typeof propValue === 'object' && propValue !== null) {
        if (cacheMap.has(propValue)) {
          return cacheMap.get(propValue);
        }
        const proxy = new Proxy(propValue, {
          get(target, key) {
            return Reflect.get(target, key);
          },
          set(target, key, value) {
            emit('update:' + propName, {
              ...target,
              [key]: value,
            });
            return true;
          },
        });
        cacheMap.set(propValue, proxy);
        return proxy;
      } else {
        return propValue;
      }
    },
    set(val) {
      emit('update:' + propName, val);
    },
  });
}
import { ElMessageBox } from 'element-plus';
import { isNullOrEmpty } from 'remoteApp/JDUtils';
import config from './envconfig';
/**
 * 导出功能集中处理
 */
export function handlerExportCommon(res: any, gourl?: string) {
  let tipsObj = { type: 'success', text: '' };
  if (res?.bizCode === 1 || res.Code === 1) {
    tipsObj.text = '任务生成成功, 是否前往下载中心?';
  } else {
    const errormsg = isNullOrEmpty(res?.msg || res?.Message) ? '' : res?.msg || res?.Message;
    tipsObj = { type: 'success', text: errormsg + '任务生成成功, 是否前往下载中心?' };
  }
  ElMessageBox({
    title: '提示',
    message: tipsObj.text,
    type: tipsObj.type === 'error' ? 'error' : 'success',
    showCancelButton: true,
    center: true,
  }).then(() => {
    // 跳转到下载中心
    const url = `${config.local}/a/shopping/DownLoadCenter/Index`;
    window.open(isNullOrEmpty(gourl) ? url : gourl);
    console.log('跳转到下载中心');
  });
}
