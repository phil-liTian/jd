/*
 * @Author: phil
 * @Date: 2026-01-04 21:16:48
 */
/// <reference path="../types/app.d.ts" />
/// <reference path="../types/env.d.ts" />
/// <reference path="../types/common.d.ts" />

import json5 from "json5";
export function createServiceConfig(env: Env.ImportMeta) {
  const { VITE_OTHER_SERVICE_BASE_URL, VITE_SERVICE_BASE_URL } = env;

  let other = {} as Record<App.Service.OtherBaseURLKey, string>;
  try {
    other = json5.parse(VITE_OTHER_SERVICE_BASE_URL);
  } catch {
    // eslint-disable-next-line no-console
    console.error('VITE_OTHER_SERVICE_BASE_URL is not a valid json5 string');
  }

  const httpConfig: App.Service.SimpleServiceConfig =  {
    baseURL: VITE_SERVICE_BASE_URL,
    other
  }

  const otherHttpKeys = Object.keys(httpConfig.other) as App.Service.OtherBaseURLKey[]

  const otherConfig: App.Service.OtherServiceConfigItem[] = otherHttpKeys.map(key => {
    return {
      baseURL: httpConfig.other[key],
      key,
      proxyPattern: createProxyPattern(key)
    }
  })
  

  const config = {
    baseURL: httpConfig.baseURL,
    other: otherConfig,
    proxyPattern: createProxyPattern()
  }

  return config

}


function createProxyPattern(key?: App.Service.OtherBaseURLKey) {
  if (!key) {
    return '/proxy-default';
  }

  return `/proxy-${key}`;
}