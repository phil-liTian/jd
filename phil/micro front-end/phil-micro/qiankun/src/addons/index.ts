/*
 * @Author: phil
 * @Date: 2025-10-24 11:13:07
 */
import { concat, mergeWith } from "lodash";
import type { FrameworkLifeCycles, ObjectType } from "../interface";
import getEngineFlagAddon from "./engineFlag";
import getRuntimePublicPathAddOn from "./runtimePublicPath";

export default function getAddOns<T extends ObjectType>(
  global: Window,
  publicPath: string
): FrameworkLifeCycles<T> {
  return mergeWith(
    {},
    getEngineFlagAddon(global),
    getRuntimePublicPathAddOn(global, publicPath),
    (v1, v2) => concat(v1 ?? [], v2 ?? [])
  );
}
