/*
 * @Author: phil
 * @Date: 2025-08-19 17:54:06
 */
import { Input } from 'ant-design-vue';
import type { Component } from 'vue';

export const componentMap = new Map<string, Component>();

componentMap.set('Input', Input);
