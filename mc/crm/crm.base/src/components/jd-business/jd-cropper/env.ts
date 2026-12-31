/*
 * @Author: phil
 * @Date: 2026-07-28
 */
/**
 * jd-cropper 环境变量集中出口
 *
 * 将原 mc_cropper_v3 中散落的 mallcoo 上传域名硬编码统一抽取到 .env，
 * 按环境（development/preview/production）区分。组件运行时读取 import.meta.env，
 * 缺省时回退到生产默认域名。
 */
import axios from 'axios';

const env = import.meta.env;

/** 图片展示/结果域名（原 upload 回包的 imgurl 域） */
export const IMG_URL: string = env.VITE_APP_IMG_URL || '';

/**
 * 图片上传服务基址（与 jd-richText 共用 VITE_APP_UPLOAD_URL）。
 * env 中存完整 origin（含协议，可带尾斜杠），如 https://upload3.mallcoo.cn/。
 */
export const UPLOAD_URL: string = env.VITE_APP_UPLOAD_URL || '';

/** Base64 上传接口路径，固定拼接在 UPLOAD_URL 之后 */
const UPLOAD_PATH = '/UpLoad/UpLoadBase64';

/**
 * 兜底上传地址：/UpLoad/UpLoadBase64 之前的基址从 .env 的 VITE_APP_UPLOAD_URL 读取
 * （完整 origin，含协议），仅当 env 未配置时回退到生产默认域名。
 */
function getFallbackUploadUrl(): string {
  const base = UPLOAD_URL.replace(/\/$/, '');
  if (base) return `${base}${UPLOAD_PATH}`;
  return `https://upload3.mallcoo.cn${UPLOAD_PATH}`;
}

/**
 * 解析最终上传地址：options.uploadUrl > VITE_APP_UPLOAD_URL + 'UpLoad/UpLoadBase64' > 兜底默认域名
 */
export function resolveUploadUrl(customUrl?: string): string {
  if (customUrl) return customUrl;
  return getFallbackUploadUrl();
}

/** 上传用的 axios 实例（multipart/form-data，带 SSOCookie） */
const uploadHttp = axios.create({
  timeout: 50000,
  headers: {
    'Content-Type': 'multipart/form-data',
    SSOCookie: typeof document !== 'undefined' ? document.cookie : '',
  },
});

export interface UploadResult {
  [key: string]: any;
}

/**
 * 上传 Base64 图片数据
 * @param data base64 字符串
 * @param folder 上传文件夹，默认 'sp_mall'
 * @param customUrl 自定义上传地址（可选）
 */
export async function uploadBase64(data: string, folder = 'sp_mall', customUrl?: string): Promise<UploadResult> {
  const url = resolveUploadUrl(customUrl);
  const formData = new FormData();
  formData.append('data', data);
  formData.append('folder', folder);
  const res = await uploadHttp({ method: 'post', url, data: formData });
  return res.data;
}
